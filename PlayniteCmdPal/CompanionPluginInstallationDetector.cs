using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;

namespace PlayniteCmdPal;

internal static class CompanionPluginInstallationDetector
{
    private const string ManifestId = "PlayniteCmdPalBridge_9E4CF37F-EF29-495F-9E83-4EA1A389ABD8";

    public static bool IsInstalled() => IsInstalledInAnyRoot(GetCandidateExtensionRoots());

    internal static bool IsInstalledInAnyRoot(IEnumerable<string> extensionRoots)
    {
        ArgumentNullException.ThrowIfNull(extensionRoots);
        foreach (var root in extensionRoots.Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            try
            {
                if (!Directory.Exists(root))
                    continue;
                foreach (var extensionDirectory in Directory.EnumerateDirectories(root))
                {
                    try
                    {
                        if ((File.GetAttributes(extensionDirectory) & FileAttributes.ReparsePoint) != 0)
                            continue;
                        if (IsCompanionManifest(Path.Combine(extensionDirectory, "extension.yaml")))
                            return true;
                    }
                    catch (Exception exception) when (IsExpectedFileSystemException(exception))
                    {
                        // An inaccessible or concurrently removed extension directory is not a match.
                    }
                }
            }
            catch (Exception exception) when (IsExpectedFileSystemException(exception))
            {
                // Continue with the remaining known Playnite extension roots.
            }
        }
        return false;
    }

    private static IEnumerable<string> GetCandidateExtensionRoots()
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var roamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (!string.IsNullOrWhiteSpace(roamingAppData))
            roots.Add(Path.Combine(roamingAppData, "Playnite", "Extensions"));

        // Portable Playnite installations keep Extensions beside the executable.
        foreach (var processName in new[] { "Playnite.DesktopApp", "Playnite.FullscreenApp" })
        {
            Process[] processes;
            try
            {
                processes = Process.GetProcessesByName(processName);
            }
            catch (Exception exception) when (
                exception is InvalidOperationException or Win32Exception or NotSupportedException or
                UnauthorizedAccessException or SecurityException)
            {
                continue;
            }

            foreach (var process in processes)
            {
                using (process)
                {
                    try
                    {
                        var executablePath = process.MainModule?.FileName;
                        var installDirectory = string.IsNullOrWhiteSpace(executablePath)
                            ? null
                            : Path.GetDirectoryName(executablePath);
                        if (!string.IsNullOrWhiteSpace(installDirectory))
                            roots.Add(Path.Combine(installDirectory, "Extensions"));
                    }
                    catch (Exception exception) when (
                        exception is InvalidOperationException or Win32Exception or NotSupportedException or
                        UnauthorizedAccessException or SecurityException)
                    {
                        // Process inspection is best-effort; the standard user extension path remains checked.
                    }
                }
            }
        }
        return roots;
    }

    private static bool IsCompanionManifest(string manifestPath)
    {
        try
        {
            if (!File.Exists(manifestPath))
                return false;
            string? id = null;
            string? module = null;
            foreach (var line in File.ReadLines(manifestPath))
            {
                var separator = line.IndexOf(':');
                if (separator <= 0)
                    continue;
                var key = line[..separator].Trim();
                var value = line[(separator + 1)..].Trim().Trim('"', '\'');
                if (key.Equals("Id", StringComparison.OrdinalIgnoreCase))
                    id = value;
                else if (key.Equals("Module", StringComparison.OrdinalIgnoreCase))
                    module = value;
            }
            if (!string.Equals(id, ManifestId, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(module) ||
                !string.Equals(Path.GetFileName(module), module, StringComparison.Ordinal))
                return false;
            var extensionDirectory = Path.GetDirectoryName(manifestPath);
            return !string.IsNullOrWhiteSpace(extensionDirectory) &&
                   File.Exists(Path.Combine(extensionDirectory, module));
        }
        catch (Exception exception) when (IsExpectedFileSystemException(exception))
        {
            return false;
        }
    }

    private static bool IsExpectedFileSystemException(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or ArgumentException or
            NotSupportedException or SecurityException;
}
