using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace PlayniteCmdPal;

internal sealed partial class CompanionPluginSetupPage : ContentPage
{
    internal const string DownloadUrl =
        "https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext";
    internal const string ReleasesUrl =
        "https://github.com/werdscopez7347/PlayniteCmdPal/releases";

    internal const string InstructionsMarkdown = """
        # Playnite companion plugin

        PlayniteCmdPal needs the separate **PlayniteCmdPal Catalog Bridge** plugin to read your Playnite game library. The Command Palette extension does not install, modify, or replace this plugin automatically.

        [Download PlayniteCmdPalBridge.pext](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext)

        If the direct download is unavailable, [open GitHub Releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases) and download the **PlayniteCmdPalBridge.pext** asset from the latest published release.

        ## Install in Playnite

        1. Download PlayniteCmdPalBridge.pext and keep the file somewhere you can find it.
        2. Open Playnite in Desktop mode and drag the .pext file onto the main Playnite window.
        3. Confirm the extension installation prompt.
        4. Restart Playnite when prompted so the companion plugin can load.
        5. Return to Command Palette and reopen PlayniteCmdPal. If the catalog has not appeared, select **Companion plugin setup**, press **Ctrl+K**, then choose **Refresh Playnite catalog** from the context menu.

        **Alternative:** Playnite also supports installing a package from its command line with **Playnite.DesktopApp.exe --installext "<full path to PlayniteCmdPalBridge.pext>"**. Use the executable from your Playnite installation.

        **Installation note:** The Add-ons window does not provide an install-from-file action; it only manages installed add-ons. To install the package, drag the .pext file onto Playnite's main window and confirm.

        ## Verify installation

        In Playnite, open **Add-ons… → Installed → Generic** and check that **PlayniteCmdPal Catalog Bridge** is listed and enabled. Then restart Playnite and refresh the catalog in Command Palette.

        ## Troubleshooting

        - If the plugin is listed but the library is unavailable, make sure Playnite is running and the plugin is enabled, then restart Playnite.
        - Reopen the PlayniteCmdPal page. Select **Companion plugin setup**, press **Ctrl+K**, and choose **Refresh Playnite catalog** from its context menu.
        - If the plugin is not listed, repeat the installation steps and confirm that Playnite accepted the .pext package.
        - The bridge writes its catalog to **%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json**. If it is still missing after Playnite starts, inspect Playnite's **extensions.log** for companion-plugin loading or export errors. Review logs before sharing them because they may contain personal information.

        The companion plugin only exports a read-only catalog snapshot. Playnite remains the source of truth for your library and launch configuration.
        """;

    public CompanionPluginSetupPage()
    {
        Icon = new IconInfo("\uE8A5");
        Title = "Playnite companion plugin";
        Name = "Setup";
        Commands =
        [
            new CommandContextItem(new OpenUrlCommand(DownloadUrl))
            {
                Title = "Download PlayniteCmdPalBridge.pext",
            },
            new CommandContextItem(new OpenUrlCommand(ReleasesUrl))
            {
                Title = "Open GitHub Releases",
            },
        ];
    }

    public override IContent[] GetContent() => [new MarkdownContent(InstructionsMarkdown)];
}
