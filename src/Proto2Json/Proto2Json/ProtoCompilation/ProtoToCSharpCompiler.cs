using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Proto2Json.ProtoCompilation;

internal class ProtoToCSharpCompiler : IProtoToCSharpCompiler
{
    public IEnumerable<string> CompileToCShap(IEnumerable<string> protoFiles)
    {
        var compileResult = new List<string>();

        var protocFilePath = ProtoCFilePath();

        //Get a temporary file path
        //On linux/macos temp files paths are on RAM

        string tempRoot = Path.GetTempPath();
        string protoDir = Path.Combine(tempRoot, "proto_" + Guid.NewGuid());
        string outputDir = Path.Combine(tempRoot, "out_" + Guid.NewGuid());

        try
        {
            var protoFileNames = new List<string>();

            foreach (var protoFile in protoFiles)
            {
                string protoFileName = Path.Combine(protoDir, $"{Path.GetRandomFileName()}.proto");
                File.WriteAllText(protoFileName, protoFile);

                protoFileNames.Add(protoFileName);
            }

            string joinedFiles = string.Join(" ",protoFileNames.Select(pfn => Path.Combine(protoDir, pfn)));

            var processStartInfo = new ProcessStartInfo
            {
                FileName = protocFilePath,
                Arguments = $"--csharp_out={outputDir} --proto_path={protoDir} {joinedFiles}",
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var process = Process.Start(processStartInfo);
            string errors = process.StandardError.ReadToEnd();

            //sufficiently large number for protoc to finish compiling. 120 seconds is a looong time
            process.WaitForExit(TimeSpan.FromSeconds(120).Milliseconds);

            if (process.ExitCode != 0)
            {
                throw new ProtocException(process.ExitCode, $"protoc failed: {errors}");
            }

            string[] generatedFiles = Directory.GetFiles(outputDir, "*.cs");
            foreach (var generatedFile in generatedFiles) 
            { 
                compileResult.Add(File.ReadAllText(generatedFile));
            }
        }
        finally
        {
            SafeDelete(protoDir);
            SafeDelete(outputDir);
        }

        return compileResult;
    }


    private static string ProtoCFilePath()
    {
        if (RuntimeInformation.OSArchitecture != Architecture.X64 &&
            RuntimeInformation.OSArchitecture != Architecture.Arm64)
        {
            throw new PlatformNotSupportedException("Unsupported OS Architecture. Must be 64 bit.");
        }

        string osFolder = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "windows_x64"
              : RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "linux_x64"
              : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "macosx_x64"
              : throw new PlatformNotSupportedException("Unsupported OS platform. Must be Windows/Linux/MacOSX.");

        //Find the protoc executable inside the NuGet package
        string nugetCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".nuget", "packages", "google.protobuf.tools"
        );

        // Get latest installed version
        string versionDir = Directory.GetDirectories(nugetCache).OrderByDescending(d => d).First();

        string protocPath = Path.Combine(versionDir, "tools", osFolder, RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "protoc.exe" : "protoc");

        if (!File.Exists(protocPath))
        {
            throw new FileNotFoundException($"protoc executable not found at {protocPath}.");
        }

        return protocPath;
    }

    private static void SafeDelete(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Cleanup failed for {path}: {ex.Message}");
        }
    }
}
