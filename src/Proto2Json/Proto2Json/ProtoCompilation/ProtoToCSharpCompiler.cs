using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Proto2Json.ProtoCompilation
{
    internal class ProtoToCSharpCompiler : IProtoToCSharpCompiler
    {
        public IDictionary<string, string> CompileToCSharp(IEnumerable<string> protofiles)
        {
            throw new NotImplementedException();
        }


        private static string ProtoCFilePath()
        {
            string osFolder;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                osFolder = "windows_x64";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                osFolder = "linux_x64";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                osFolder = "macosx_x64";
            else
                throw new PlatformNotSupportedException("Unsupported OS");

            // 2️⃣ Find the protoc executable inside the NuGet package
            string nugetCache = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".nuget", "packages", "google.protobuf.tools"
            );

            // Get latest installed version
            string versionDir = Directory.GetDirectories(nugetCache).OrderByDescending(d => d).First();

            string protocPath = Path.Combine(versionDir, "tools", osFolder, RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "protoc.exe" : "protoc");

            if (!File.Exists(protocPath))
                throw new FileNotFoundException($"protoc executable not found at {protocPath}");

            return protocPath;
        }
    }
}
