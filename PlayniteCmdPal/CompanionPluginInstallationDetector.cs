using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.RegularExpressions;

namespace PlayniteCmdPal;

internal static class CompanionPluginInstallationDetector
{
    private const string ManifestId = "PlayniteCmdPalBridge_9E4CF37F-EF29-495F-9E83-4EA1A389ABD8";
    private static readonly Regex UserDataDirectoryArgument = new(
        @"(?:^|\s)--userdatadir\s+(?:""(?<quoted>[^""]+)""|(?<plain>\S+))",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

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

    internal static bool TryGetUserDataDirectory(string? commandLine, out string userDataDirectory)
    {
        userDataDirectory = string.Empty;
        if (string.IsNullOrWhiteSpace(commandLine))
            return false;

        var match = UserDataDirectoryArgument.Match(commandLine);
        if (!match.Success)
            return false;

        var value = match.Groups["quoted"].Success
            ? match.Groups["quoted"].Value
            : match.Groups["plain"].Value;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            userDataDirectory = Path.GetFullPath(value);
            return true;
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return false;
        }
    }

    private static IEnumerable<string> GetCandidateExtensionRoots()
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var roamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (!string.IsNullOrWhiteSpace(roamingAppData))
            roots.Add(Path.Combine(roamingAppData, "Playnite", "Extensions"));

        // Playnite's --userdatadir option relocates the user Extensions directory.
        foreach (var userDataDirectory in GetRunningPlayniteUserDataDirectories())
            roots.Add(Path.Combine(userDataDirectory, "Extensions"));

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

    private static IEnumerable<string> GetRunningPlayniteUserDataDirectories()
    {
        var directories = new List<string>();
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT CommandLine FROM Win32_Process WHERE Name = 'Playnite.DesktopApp.exe' OR Name = 'Playnite.FullscreenApp.exe'");
            using var processes = searcher.Get();
            foreach (ManagementObject process in processes)
            {
                using (process)
                {
                    if (TryGetUserDataDirectory(process["CommandLine"] as string, out var userDataDirectory))
                        directories.Add(userDataDirectory);
                }
            }
        }
        catch (Exception exception) when (
            exception is ManagementException or COMException or UnauthorizedAccessException or
            SecurityException or InvalidOperationException or PlatformNotSupportedException)
        {
            // WMI may be unavailable or access-restricted. Standard and portable roots remain checked.
        }

        return directories;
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
