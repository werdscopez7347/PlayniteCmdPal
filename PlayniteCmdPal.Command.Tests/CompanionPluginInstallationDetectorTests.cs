using Xunit;

namespace PlayniteCmdPal.Command.Tests;

public sealed class CompanionPluginInstallationDetectorTests : IDisposable
{
    private const string ManifestId = "PlayniteCmdPalBridge_9E4CF37F-EF29-495F-9E83-4EA1A389ABD8";
    private const string ModuleName = "PlayniteCmdPal.PlaynitePlugin.dll";
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "PlayniteCmdPal.Command.Tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void DetectsTheCompanionPluginByManifestIdentityAndModule()
    {
        var extensionDirectory = CreateExtension(_directory, ManifestId, ModuleName);
        Assert.True(CompanionPluginInstallationDetector.IsInstalledInAnyRoot([_directory]));
        Assert.True(File.Exists(Path.Combine(extensionDirectory, ModuleName)));
    }

    [Fact]
    public void DoesNotTreatAnotherPluginOrAnIncompleteInstallAsTheCompanion()
    {
        CreateExtension(_directory, "AnotherPlugin", ModuleName);
        var incompleteRoot = Path.Combine(_directory, "incomplete");
        CreateExtension(incompleteRoot, ManifestId, "missing-plugin.dll");
        Assert.False(CompanionPluginInstallationDetector.IsInstalledInAnyRoot([_directory, incompleteRoot]));
    }

    [Theory]
    [InlineData(@"Playnite.exe --userdatadir ""C:\Playnite Data""", @"C:\Playnite Data")]
    [InlineData(@"Playnite.exe --userdatadir C:\PlayniteData", @"C:\PlayniteData")]
    public void ReadsQuotedAndUnquotedCustomUserDataDirectories(string commandLine, string expectedPath)
    {
        Assert.True(CompanionPluginInstallationDetector.TryGetUserDataDirectory(commandLine, out var actualPath));
        Assert.Equal(Path.GetFullPath(expectedPath), actualPath);
    }

    [Fact]
    public void IgnoresMissingCustomUserDataDirectoryArgument()
    {
        Assert.False(CompanionPluginInstallationDetector.TryGetUserDataDirectory("Playnite.exe --fullscreen", out _));
    }

    [Fact]
    public void ChecksAllKnownExtensionRoots()
    {
        var firstRoot = Path.Combine(_directory, "standard");
        var secondRoot = Path.Combine(_directory, "portable");
        CreateExtension(secondRoot, ManifestId, ModuleName);
        Assert.True(CompanionPluginInstallationDetector.IsInstalledInAnyRoot([firstRoot, secondRoot]));
    }

    [Fact]
    public void SetupPageProvidesPersistentInstructionsAndBothDownloadRoutes()
    {
        var page = new CompanionPluginSetupPage();
        Assert.Equal("Playnite companion plugin", page.Title);
        Assert.Single(page.GetContent());
        Assert.Contains(CompanionPluginSetupPage.DownloadUrl, CompanionPluginSetupPage.InstructionsMarkdown);
        Assert.Contains(CompanionPluginSetupPage.ReleasesUrl, CompanionPluginSetupPage.InstructionsMarkdown);
        Assert.Contains("drag the", CompanionPluginSetupPage.InstructionsMarkdown, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("does not provide an install-from-file", CompanionPluginSetupPage.InstructionsMarkdown);
        Assert.Equal(2, page.Commands.Length);
    }

    private string CreateExtension(string root, string id, string moduleName)
    {
        var extensionDirectory = Path.Combine(root, "Companion");
        Directory.CreateDirectory(extensionDirectory);
        File.WriteAllText(Path.Combine(extensionDirectory, "extension.yaml"),
            $"Id: {id}\nName: PlayniteCmdPal Catalog Bridge\nVersion: 2.0.1\nModule: {moduleName}\nType: GenericPlugin\n");
        if (moduleName == ModuleName)
            File.WriteAllText(Path.Combine(extensionDirectory, moduleName), "synthetic module");
        return extensionDirectory;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}
