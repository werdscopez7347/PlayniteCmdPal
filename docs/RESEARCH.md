# Research references

Use these sources to validate integration assumptions. For current build pins, see [Technical design](TECHNICAL-DESIGN.md) and [the central package file](../Directory.Packages.props). For tested environments and remaining platform validation, see the [support matrix](SUPPORT-MATRIX.md).

## Command Palette

- Microsoft's [extension development guide](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/creating-an-extension) covers the generated project, packaged deployment, and reloading. See also the [extensibility overview](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extensibility-overview) and [PowerToys CmdPal source](https://github.com/microsoft/PowerToys/tree/main/src/modules/cmdpal).
- The [versioned SDK and host evidence](CMDPAL-GLOBAL-SEARCH.md#sdk-and-host-evidence) documents the fallback query callback and host-owned placement. Source inspection is not a desktop validation of placement, icon rendering, or launch.
- The [extension metadata reference](CMDPAL-EXTENSION-METADATA.md) explains why the manifest's `Description` is not UI copy: the examined host uses extension display names and command subtitles, and the [extension manifest schema](https://learn.microsoft.com/en-us/uwp/schemas/appxpackage/uapmanifestschema/element-uap3-appextension) does not require hosts to display the description. Keep the description for package inspection and distribution review.
- Check [current extension gallery requirements](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery) before submission.

## Playnite

- [Command-line and URI arguments](https://api.playnite.link/docs/manual/advanced/cmdlineArguments.html) document `playnite://playnite/start/<gameId>`, `--start <gameId>`, `showgame`, and `search`. [Playnite's routing source](https://github.com/JosefNemec/Playnite/blob/master/source/Playnite/App/PlayniteApplication.cs) provides implementation context. Use the URI and validate actual launch with the [manual smoke test](TECHNICAL-DESIGN.md#manual-uri-smoke-test).
- [`IPlayniteAPI`](https://api.playnite.link/docs/api/Playnite.SDK.IPlayniteAPI.html), [`IGameDatabase`](https://api.playnite.link/docs/api/Playnite.SDK.IGameDatabase.html), and the [library tutorial](https://api.playnite.link/docs/tutorials/extensions/library.html) document database access and game enumeration in a plugin. The reviewed references do not document a general external-process catalog endpoint; that does not rule out third-party or undocumented interfaces. See [Catalog Bridge](CATALOG-BRIDGE.md) for the supported transport.
- [`Game.LastActivity`](https://api.playnite.link/docs/api/Playnite.SDK.Models.Game.html) is nullable last-played metadata, not the `Modified` timestamp. The [Playnite source](https://github.com/JosefNemec/Playnite/blob/master/source/Playnite/GamesEditor.cs) sets it on game launch completion. The SDK does not establish a universal timezone or `DateTime.Kind` contract after persistence. The bridge preserves the available `DateTime` value and does not reconstruct a missing original offset.
- The [SDK artwork references](ARTWORK-TRANSPORT.md#supported-sdk-evidence) explain the documented resolver and the bridge's narrower policy for database-owned artwork.

## Product and distribution

PlayniteCmdPal provides keyboard-first search over Playnite's unified library and uses Playnite's configured launch actions. The [extension gallery](https://microsoft.github.io/CmdPal-Extensions/) gives it a distribution route; an adjacent Steam-focused extension is not the same as unified-library search. Treat demos and community feedback as demand evidence, not gallery size, stars, or downloads alone.

## Remaining verification

- Independently compare exported metadata against real Playnite entries without sharing or committing personal exports. Check real-library refresh, Recently played ordering, and recovery using the [bridge checklist](CATALOG-BRIDGE.md#manual-playnite-verification-still-required).
- Recheck provider refresh and fallback placement, icons, and launch on the current installed PowerToys host. Record exact versions and observed outcomes.
- Check current packaging and gallery requirements. Validate CLI launch separately only if needed; the URI smoke test does not cover it.
