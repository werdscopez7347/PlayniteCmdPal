# Playnite Catalog Bridge

The companion Playnite plugin publishes an atomic, normalized catalog snapshot. Command Palette reads it through `IReadOnlyPlayniteCatalog` without accessing the Playnite database. See [ADR-005](DECISIONS.md#adr-005-companion-plugin-json-snapshot-for-catalog-access) for the architecture decision and [Artwork transport](ARTWORK-TRANSPORT.md) for artwork validation and cache ownership.

## Components

- `PlayniteCmdPal.Snapshot` (`net462` and `net10.0`): shared v1/v2 contract, allowlisted serializer, atomic file publisher, and debounced export coordinator. It has no Playnite or CmdPal SDK dependency.
- `PlayniteCmdPal.Playnite` (`net10.0`): strict parser and read-only adapter/cache mapping snapshots to `PlayniteCmdPal.Core.GameEntry`.
- `PlayniteCmdPal.PlaynitePlugin` (`net462`): companion Playnite generic plugin that projects `PlayniteApi.Database.Games` and publishes the snapshot.
- `PlayniteCmdPal.Playnite.Tests`: synthetic-file adapter/protocol tests. `scripts/test-playnite-snapshot-netfx.ps1` additionally exercises the actual `net462` writer/publisher in Windows PowerShell 5.1. Neither requires Playnite, PowerToys, or a personal library.

The canonical file is `%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json`. The older `%LOCALAPPDATA%\PlayniteCmdPal\catalog-v1.json` is read-compatible but is not an active producer output. See [snapshot selection](#snapshot-selection) for how the adapter chooses between files. The plugin creates the directory with inherited per-user permissions. The adapter opens the file read-only with `FileShare.ReadWrite | FileShare.Delete`; it never creates, repairs, or deletes the snapshot. Artwork transport, v2 fields, cache lifecycle, and rollout policy are specified in [Artwork transport](ARTWORK-TRANSPORT.md).

## Schema v1

```json
{
  "schemaVersion": 1,
  "generatedAtUtc": "2026-10-30T00:00:00.0000000Z",
  "games": [
    {
      "id": "11111111-1111-4111-8111-111111111111",
      "name": "Example",
      "isInstalled": true,
      "source": "Steam",
      "platform": "PC"
    }
  ]
}
```

`generatedAtUtc` is an ISO-8601 UTC timestamp; fractional seconds are optional, and non-UTC offsets are rejected. `id` is Playnite's stable GUID in lowercase canonical D format and is the only identity key. Empty GUIDs, non-canonical IDs, blank names, missing required fields, wrong field types, duplicate JSON properties, and unknown v1 fields are invalid. `source` and `platform` are optional strings or null; the plugin joins multiple platform names with `, ` in ordinal order. No executable paths, launch actions, icons, or full SDK models are exported.

The parser rejects input over 32 MiB, JSON deeper than 16 levels, unsupported schema versions, malformed envelopes, and arrays over 100,000 records. Invalid individual records and later duplicate IDs are skipped and counted; the first valid record for an ID wins. In v2, malformed optional artwork identifiers are nulled individually; valid game identity and metadata are retained. An empty `games` array is a valid empty library.

## Schema v2

Schema v2 retains the optional `coverArtworkId` and `iconArtworkId` fields described in [Artwork transport](ARTWORK-TRANSPORT.md), and adds optional `lastActivity`. The value is serialized with the round-trip .NET `DateTime` format (`O`) and preserves its `DateTime.Kind`; v1 remains frozen and never contains it. Missing play history is represented by an omitted or null value. The reader interprets `Unspecified` values as local machine time when converting them to UTC instants for ordering and relative-time calculation. The Recently Played UI displays only a relative-time badge (for example, `5 minutes ago`); it does not expose an absolute timestamp, timezone, or hover tooltip. It does not use `Modified` as a substitute.

The Recently played page sorts by descending UTC instant, then title using `OrdinalIgnoreCase`, title using `Ordinal`, and stable Playnite game ID using `Ordinal`. Search filters game rows only; status and warning rows remain visible. If the companion plugin is not detected, the page shows only **Companion plugin setup**; it does not show the catalog, Search games, Recently played, Favorites, or Filters, even if an older catalog snapshot exists. Refresh is available from the setup row's context menu (`Ctrl+K` while the row is selected), not as a separate list row. Once the companion plugin is detected and a catalog is available, the normal views appear. With an empty search field, Search games, Recently played, Favorites, and Filters appear above the library; when a search query is entered, matching game rows appear first and those navigation rows follow. Refresh is available in the context menu (`Ctrl+K`) of the navigation rows and game rows, and on the catalog-unavailable warning row. The adapter re-reads v2 up to three times at 25 ms intervals when v1 appears newer, covering the normal v1-then-v2 publication window before accepting a v1 rollback.

## Snapshot selection

The producer publishes `catalog-v2.json` only. The adapter supports both schema versions and checks the v2 path first.

- A v2 result with a read error other than a missing file (such as a malformed or unsupported snapshot) is surfaced, not hidden by v1.
- A valid v2 snapshot wins if v1 is invalid, absent, older, or tied on `generatedAtUtc`.
- If valid v1 exists and v2 is missing or older, the adapter rereads v2 up to three times, waiting 25 ms between attempts. It uses a valid v2 if its timestamp is at least as recent as v1. Otherwise it uses the valid v1 candidate. This allows for overlapping publication and rollback.

For a deliberate producer downgrade, follow the [rollback procedure](ARTWORK-TRANSPORT.md#producerconsumer-compatibility-and-rollout) rather than relying on timestamps alone.

## Publication and refresh

The plugin requests an export on application start, database open, `OnLibraryUpdated`, game install/uninstall lifecycle events, game collection changes, relevant game updates (including `LastActivity` and artwork-reference changes), and source/platform metadata changes. Requests are debounced by 750 ms and serialized. A request arriving during an export schedules one follow-up export, so the final state is not lost. Each export re-enumerates the database; it does not patch an old snapshot from event payloads.

Projection runs on Playnite's `IMainViewAPI.UIDispatcher` because SDK database objects are affinity-sensitive. Serialization, flush, and file replacement run in the background. The exporter uses .NET Framework's built-in JSON writer and does not reference `System.Text.Json`; the `net10.0` adapter uses its framework's `System.Text.Json` for parsing. Publication is limited to 32 MiB while bytes are written. The publisher writes a complete same-directory temporary file, flushes it to disk, closes it, then uses `File.Replace` (or `File.Move` on first creation). A failed or canceled export leaves the previous snapshot intact and removes only its own temporary file. If the library exceeds 100,000 records, the plugin refuses to publish a truncated catalog.

## Adapter cache policy

- First `GetAsync` loads the file. Later `GetAsync` calls revalidate at most once per 30 seconds; between attempts they return the current in-memory result without file I/O.
- `RefreshAsync` bypasses the interval and is the explicit reconnect/retry trigger. Concurrent callers share one in-flight read.
- A valid snapshot replaces the cache, including a valid empty library.
- A missing, unreadable, malformed, unsupported, oversized, or over-limit later file never replaces last-known-good data. The result remains available if a valid snapshot was previously loaded and carries the current `Issue`.
- With no previous valid snapshot, missing/malformed input is `IsAvailable == false`, not an empty library.
- A snapshot at least 24 hours old is `IsStale == true` but remains searchable. Staleness is recomputed from `generatedAtUtc` on every result, including cached results.
- `SkippedRecordCount` reports invalid records skipped from the last valid snapshot. `IsFromCache` distinguishes cached/retained results from a fresh successful read.
- All adapter file I/O and parsing are asynchronous/background work. Pre-canceled calls return a canceled task; canceling one caller does not cancel a shared in-flight read. Callers must still avoid blocking on the task from the CmdPal UI thread.

There is no file watcher, network listener, IPC, or Playnite database parsing. Reconnection is an explicit refresh or the next interval-based `GetAsync` after the bridge publishes a file.

## User-facing setup and installation detection

The Command Palette page shows **Companion plugin setup** only while the companion plugin is not detected. In that state it is the only list row; the page hides all library views and any old catalog data. Use `Ctrl+K` on the selected setup row and choose **Refresh Playnite catalog** to retry detection/read the catalog. Once the plugin is detected, the setup row disappears. Refresh is not a standalone list row: it is available from the context menu (`Ctrl+K`) on the setup row, navigation rows, game rows, and catalog-unavailable warning row. The extension checks Playnite's standard per-user %APPDATA%\Playnite\Extensions directory, the custom user-data Extensions directory resolved from the active Desktop or Fullscreen process's `--userdatadir` argument, and the Extensions directory beside the active executable for portable installations. Detection requires the companion's exact extension.yaml ID and its declared module DLL; a missing catalog file alone is not treated as proof that the plugin is absent.

If the plugin is not detected, the page explains that the required companion is missing and links to the stable latest-release asset:
`https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext`.
The release workflow publishes the exact asset name `PlayniteCmdPalBridge.pext`. If the download URL is unavailable, check [GitHub Releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases).

Install the package by dragging the `.pext` file onto Playnite's main Desktop window and confirming the prompt, then restart Playnite. The supported command-line alternative is `Playnite.DesktopApp.exe --installext "<path-to-pext>"`. The Add-ons window manages installed extensions but does not provide an install-from-file action. After installation, verify **Add-ons… → Installed → Generic**, keep Playnite running, then return to Command Palette. If the catalog has not appeared yet, select **Companion plugin setup** if the plugin is still undetected, or the catalog-unavailable warning row if the plugin is detected. Press `Ctrl+K` and choose **Refresh Playnite catalog**. The extension never installs or replaces the companion plugin itself.

Portable Playnite installations are detected while their Desktop or Fullscreen process is running. A portable installation that is closed and uses a nonstandard directory, or a plugin registered only through Playnite's custom developer-extension paths, cannot be discovered from the Command Palette process alone; the setup entry remains available while the companion is not detected.

## Build and package the plugin

On Windows with the repository's .NET 10 SDK and .NET Framework 4.6.2 targeting pack:

```powershell
dotnet build .\PlayniteCmdPal.sln -c Release
dotnet test .\PlayniteCmdPal.Playnite.Tests\PlayniteCmdPal.Playnite.Tests.csproj -c Release --no-build
.\scripts\package-playnite-plugin.ps1
```

The packaging script first runs a synthetic .NET Framework smoke test against the published assemblies using Windows PowerShell 5.1, then creates `artifacts/playnite-plugin/PlayniteCmdPalBridge.pext`. Install it by dragging the `.pext` onto the main Playnite window and confirming the install/restart prompts, or by running `Playnite.DesktopApp.exe --installext "<path-to-pext>"`. For development you can instead register `artifacts/playnite-plugin/publish` under Settings → For developers → External extensions → Add, enable it, and restart Playnite. The top-level Add-ons… window manages installed add-ons (this plugin appears under Installed → Generic); it does not provide an install-from-file button. The Menu → Extensions submenu only lists extension-provided commands. Build output and `.pext` files are not committed.

## Validation status

Synthetic tests exercise strict v1/v2 reading, overlapping publication, timestamp-kind handling, status and empty-state composition, and the .NET Framework snapshot publication path. Run the shared checks on the revision being reviewed. CI does not run a live Playnite host, compare real library metadata, or verify host event wiring; use the manual checks below for those behaviors.

## Troubleshooting a missing snapshot

Playnite writes host loading errors to `playnite.log`, but messages and exceptions emitted by extension loggers go to `extensions.log`. For a normal per-user installation, both are under `%APPDATA%\Playnite`; portable installations and custom user-data directories use their Playnite data root instead.

Run `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\diagnose-playnite-bridge.ps1` from the repository root to inspect the installed files, snapshot state, and recent bridge log entries. The diagnostic does not print catalog contents, but logs can contain personal information; review and redact them before sharing.

## Manual Playnite verification still required

Automated tests use synthetic snapshots only. The following read-only verifier uses the real `PlayniteCatalogAdapter` and prints aggregate status and counts, not game names, IDs, or file contents:

```powershell
dotnet run --project .\tools\CatalogVerifier\CatalogVerifier.csproj --configuration Release
```

It checks an initial read, an immediate cached read, and an explicit refresh; valid empty libraries are supported. A differing ID set between the two reads can also mean the library changed concurrently. This check does not compare metadata with Playnite or demonstrate an event-driven refresh.

Remaining real-library verification:

1. Install the packaged bridge in the Playnite version being tested.
2. Start Playnite with a small test library containing duplicate display names and at least one installed and one uninstalled game.
3. Confirm `%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json` appears and contains only the allowlisted fields. Check `lastActivity` and verify that Recently played shows relative time without absolute times, timezone suffixes, or hover timestamps.
4. Run the verifier above or use the Command Palette page; compare stable IDs, names, source/platform, and install state locally with Playnite without sharing library data.
5. Add, rename, and remove a game, then change source/platform metadata and saved artwork. Confirm the snapshot refreshes after the debounce and that no partial file is observable. Check that real artwork is copied into the bridge cache, missing artwork is non-fatal, and an interrupted publication preserves the previous usable snapshot and cache.
6. Close Playnite and back up both snapshot files outside the bridge directory. With both `catalog-v2.json` and `catalog-v1.json` absent, confirm a fresh adapter process reports unavailable. Next, leave v2 absent and place a known-valid v1 fixture at `catalog-v1.json`; confirm a fresh adapter process reads it through the legacy fallback. Restore the backed-up files (or remove the fixture and let Playnite regenerate v2) before restarting Playnite, then confirm explicit refresh reconnects.
7. Record the Playnite/Windows versions and observed outcomes without committing game IDs, titles, or library exports.

The [launch-by-ID URI smoke test](TECHNICAL-DESIGN.md#manual-uri-smoke-test) is separate from bridge verification.

### Recently Played freshness

The companion plugin periodically re-exports the catalog every 30 seconds. This is intentional: Playnite can update a game's `LastActivity` when a game exits without delivering a corresponding game-update event to every plugin subscriber. The periodic export ensures the schema-v2 snapshot eventually reflects that activity. Refresh is exposed through the selected row's context menu (`Ctrl+K`) rather than a dedicated list row. While Recently Played is open, the page polls the adapter cache every 10 seconds; the adapter performs disk revalidation at most once per 30 seconds. Invoking the context-menu command bypasses that interval.
