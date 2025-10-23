using Google.Protobuf.Reflection;
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace Proto2Json
{
    public static class Class1
    {
        public static void X()
        {
            string personProto = @"
            syntax = 'proto3';
            package demo;
            import 'address.proto';
            message Person {
                string name = 1;
                int32 age = 2;
                Address home = 3;
            }";

            string addressProto = @"
            syntax = 'proto3';
            package demo;
            message Address {
                string city = 1;
                string country = 2;
            }";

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
        }
    }
}
