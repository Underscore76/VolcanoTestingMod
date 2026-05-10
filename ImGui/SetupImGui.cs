using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using ImGuiNET;

namespace GenerationMod
{
    public class SetupImGui
    {
        private static bool _nativeResolverRegistered;
        public static void Initialize()
        {
            if (_nativeResolverRegistered)
                return;

            NativeLibrary.SetDllImportResolver(typeof(ImGui).Assembly, ResolveNativeLibrary);
            _nativeResolverRegistered = true;
        }

        private static IntPtr ResolveNativeLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (!IsCimguiName(libraryName))
                return IntPtr.Zero;

            string baseDirectory = Path.GetDirectoryName(typeof(ModEntry).Assembly.Location) ?? AppContext.BaseDirectory;
            string ridFolder = GetCurrentRidFolder();
            string fileName = GetNativeLibraryFileName();

            var candidates = new List<string>();
            if (!string.IsNullOrWhiteSpace(ridFolder))
                candidates.Add(Path.Combine(baseDirectory, "runtimes", ridFolder, "native", fileName));

            // Fallback for local/debug runs where output paths may differ.
            candidates.Add(Path.Combine(baseDirectory, fileName));

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate) && NativeLibrary.TryLoad(candidate, out IntPtr handle))
                    return handle;
            }

            return IntPtr.Zero;
        }

        private static bool IsCimguiName(string libraryName)
        {
            return libraryName.Equals("cimgui", StringComparison.OrdinalIgnoreCase)
                || libraryName.Equals("libcimgui", StringComparison.OrdinalIgnoreCase)
                || libraryName.Contains("cimgui", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetCurrentRidFolder()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "osx";

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RuntimeInformation.OSArchitecture switch
                {
                    Architecture.X64 => "win-x64",
                    Architecture.X86 => "win-x86",
                    Architecture.Arm64 => "win-arm64",
                    _ => null
                };
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                return RuntimeInformation.OSArchitecture switch
                {
                    Architecture.X64 => "linux-x64",
                    _ => null
                };
            }

            return null;
        }

        private static string GetNativeLibraryFileName()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "libcimgui.dylib";

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "cimgui.dll";

            return "libcimgui.so";
        }
    }
}