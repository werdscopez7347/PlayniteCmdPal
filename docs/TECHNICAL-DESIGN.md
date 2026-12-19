# Technical design

PlayniteCmdPal uses a companion Playnite plugin to export a read-only catalog snapshot. The Command Palette extension searches that snapshot and asks Playnite to launch games by their stable IDs. Playnite remains authoritative for game identity, metadata, and launch configuration.

## Build baseline

| Setting | Value |
| --- | --- |
| Solution | `PlayniteCmdPal.sln` |
| Extension target framework | `net10.0-windows10.0.26100.0` |
| Declared minimum Windows build | `10.0.19041.0` |
| Build platforms and runtime identifiers | `x64;ARM64`; `win-x64;win-arm64` |
| Windows SDK targeting pack | `Microsoft.Windows.SDK.NET.Ref` `10.0.26100.84` |
| Command Palette SDK | `Microsoft.CommandPalette.Extensions` `0.12.260812002` |
| WinRT packages | `Microsoft.Windows.CsWinRT` `2.3.1`; `Shmuelie.WinRTServer` `2.2.1` |
| MSIX build tools | `Microsoft.Windows.SDK.BuildTools.MSIX` `1.7.261119100` |

The [project file](../PlayniteCmdPal/PlayniteCmdPal.csproj), [shared build properties](../Directory.Build.props), and [central package versions](../Directory.Packages.props) are authoritative. Keep the generated C# COM server and MSIX structure; do not regenerate the template or casually change dependencies. The manifest declares `en-US` explicitly so resource validation does not depend on the build machine locale. Consult the [Command Palette extension guide](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/creating-an-extension) and [extensibility overview](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extensibility-overview) for host integration.

The stable Windows SDK targeting pack is selected for its `lib/net8.0` projection assets enumerated by Microsoft's Windows SDK REDIST list. This compile-time pin does not raise the package's declared minimum OS, and the same pack serves both architectures. Release preflight enforces the pin. See [licensing and release readiness](LICENSING-AND-RELEASE.md), the [package metadata](https://www.nuget.org/packages/Microsoft.Windows.SDK.NET.Ref/10.0.26100.84), [Windows SDK downloads](https://learn.microsoft.com/en-us/windows/apps/windows-sdk/downloads), [Windows SDK versioning](https://learn.microsoft.com/en-us/windows/apps/get-started/versioning-overview), and the [SDK license terms](https://github.com/microsoft/win32metadata/blob/main/licenses/sdk_license.txt). Declared package requirements are not tested runtime minimums; see the [support matrix](SUPPORT-MATRIX.md).

## Architecture and boundaries

| Component | Responsibility |
| --- | --- |
| `PlayniteCmdPal` | Packaged Command Palette provider, library page, fallback, and commands |
| `PlayniteCmdPal.Core` | SDK-independent game model, filtering, ranking, and interfaces |
| `PlayniteCmdPal.Snapshot` | Shared v1/v2 contract, allowlisted serialization, atomic publication, and debounced export coordination |
| `PlayniteCmdPal.Playnite` | Strict snapshot parsing and read-only catalog adapter/cache exposing `IReadOnlyPlayniteCatalog` |
| `PlayniteCmdPal.PlaynitePlugin` | Playnite SDK projection, snapshot writing, and artwork cache ownership |

The [Playnite SDK](https://api.playnite.link/docs/api/Playnite.SDK.IPlayniteAPI.html) and [library extension tutorial](https://api.playnite.link/docs/tutorials/extensions/library.html) document database access inside a Playnite plugin, not a general external-process catalog endpoint. See [ADR-005](DECISIONS.md#adr-005-companion-plugin-json-snapshot-for-catalog-access) for the transport decision and [Catalog Bridge](CATALOG-BRIDGE.md) for the contract, packaging, and verification.

Do not write or parse Playnite's internal database files as the integration contract. Do not use UI automation, named pipes, a network listener, or executable paths from catalog data. Keep the extension local, without telemetry or cloud dependencies. Do not commit personal catalogs, game IDs, or private logs.

## Search and model

The provider exposes one **Playnite** top-level command. It opens a shared `DynamicListPage` with Search games, Recently played, and Favorites. View changes preserve the query and reuse the page's catalog reader, favorites store, and artwork loader. Installation status, source, and platform filters apply across all three views; see [Filters](FILTERS.md).

- Treat the stable Playnite GUID as identity and the title as display/search data. Keep source and platform distinct.
- Rank case-insensitive title matches by exact, prefix, word-prefix, then substring. Ties use match position, stable title ordering, and game ID. Support duplicate titles, empty queries, and empty catalogs explicitly. Keep ranking independently testable.
- Recently played sorts Playnite `LastActivity` newest first and shows a relative-time badge only. It polls the adapter cache every 10 seconds while visible. Favorites stores pins locally by stable game ID.
- Select a row and press `Ctrl+K` to choose **Refresh Playnite catalog**. The command appears on the companion setup row, navigation and game rows, and loading and retryable error rows. It forces a catalog reread and invalidates artwork. There is no standalone refresh row.
- Versioned, cancellable requests ensure that only the latest view, query, favorites refresh, or artwork request can publish results. Filter state uses detached snapshots and synchronized toggles; coalesced preference writes do not hold the page request lock. Raise host notifications outside state locks so synchronous callbacks can re-enter safely. Only the active view row shows **Current view**.

### Installed-game fallback result

Global Command Palette search has one cached dynamic fallback, not per-game top-level commands. It shows a unique installed exact-title match with the saved icon or neutral symbol and the subtitle **Open with Playnite**. Stale, unhealthy, incomplete, malformed, and ambiguous inputs do not produce a row. The host owns placement, and the extension does not modify other providers or promote the result. See [global search](CMDPAL-GLOBAL-SEARCH.md) for matching, forced revalidation, and the installed-host checklist.

## Playnite launch integration

Validate the selected stable ID as a GUID and construct `playnite://playnite/start/{id:D}`. Let Playnite apply the configured launch action; never run a game's executable directly. [Playnite's command-line and URI documentation](https://api.playnite.link/docs/manual/advanced/cmdlineArguments.html) also describes `--start <gameId>`, `showgame`, and `search`. `LaunchGameCommand` uses the URI; the CLI route is not a verified fallback. Shell acceptance is not proof of game launch.

### Manual URI smoke test

1. On Windows, choose an installed game safe to start and obtain its Playnite GUID (not a store ID) from a trusted Playnite-provided source, such as a game shortcut that exposes it. Keep the ID private.
2. Run the following in PowerShell with Playnite already running, then repeat after closing Playnite completely, including the tray process.

   ```powershell
   $id = [guid](Read-Host 'Playnite game GUID')
   Start-Process "playnite://playnite/start/$($id.ToString('D'))"
   ```

3. Confirm the intended game actually starts via Playnite. Record the Playnite and Windows versions, install mode, start state, and outcome without personal library data. Distinguish URI registration/dispatch failure from a Playnite or game-launch failure.

## Playnite-managed game icons

The companion resolves the saved `Game.Icon` using the Playnite SDK. It rejects untrusted paths and unsupported inputs, validates eligible raster files, and converts bounded ICO sources to PNG. The snapshot contains only an opaque digest. The Command Palette consumer resolves only `iconArtworkId`; covers, backgrounds, store assets, executable resources, and launcher icons are not substitutes. It shows the neutral symbol immediately and loads saved icons asynchronously with bounded concurrency, shared in-flight work, and a bounded successful-result cache. Missing or failed artwork never prevents search or launch. Explicit refresh invalidates resolution, and transient failures can be retried. See [Artwork transport](ARTWORK-TRANSPORT.md) for trust boundaries, limits, and manual checks.

## Testing and developer setup

Keep disk and image work off the CmdPal UI thread. Distinguish missing, stale, or malformed catalog input, no matches, launch requested, and launch failure. Use only synthetic data in normal CI. See [Testing](TESTING.md) for coverage, and the [Catalog Bridge checklist](CATALOG-BRIDGE.md#manual-playnite-verification-still-required) and [global-search checklist](CMDPAL-GLOBAL-SEARCH.md#tests-and-manual-verification) for installed-host work.

1. Read [Developer setup](DEVELOPER-SETUP.md) and record `dotnet --info` and the actual Visual Studio version and components.
2. Run `.\scripts\ci.ps1` from PowerShell. It builds the solution, runs the core, adapter, and Command Palette test suites and the release-tooling self-tests, and exercises snapshot publication with Windows PowerShell 5.1.
3. Use the packaged launch profile and **Build > Deploy** in Visual Studio. In Command Palette, select **Reload > Reload Command Palette extensions**.
4. Record exact versions and outcomes with a bug report or PR validation note. Check the [current gallery requirements](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery) before distribution.
