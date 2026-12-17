# Testing

This page explains what is tested, where each check runs, and how to run it. For installing the toolchain and deploying the extension, see [Developer Setup](DEVELOPER-SETUP.md).

The provider exposes one top-level **Playnite** command. Search games, Recently played, and Favorites are keyboard-selectable views within that page. The installed-game fallback is a separate host-managed result. Automated checks use synthetic data and do not run the installed Command Palette UI, read a personal Playnite library, or start a real game. Use the [installed-host smoke test](CMDPAL-SEARCH-SMOKE-TEST.md) for those checks.

## Test projects

| Project | Target | References | Needs Playnite installed? |
|---|---|---|---|
| `PlayniteCmdPal.Core.Tests` | `net10.0` | `PlayniteCmdPal.Core` | No |
| `PlayniteCmdPal.Command.Tests` | `net10.0-windows10.0.26100.0` | Core/read-only adapter, linked production provider/commands/artwork loader, Command Palette SDK | No |
| `PlayniteCmdPal.Playnite.Tests` | `net10.0` | `PlayniteCmdPal.Playnite`, `PlayniteCmdPal.Snapshot` | No |

`PlayniteCmdPal.Core.Tests` and `PlayniteCmdPal.Playnite.Tests` do not reference `PlayniteCmdPal/` (the CmdPal host) or `PlayniteCmdPal.PlaynitePlugin/` (the `net462` companion plugin). `PlayniteCmdPal.Command.Tests` links production `ToggleFavoriteCommand.cs`, `LaunchGameCommand.cs`, `PlayniteCmdPalCommandsProvider.cs`, and `ArtworkIconLoader.cs` into a focused Windows test assembly. The provider's navigation-construction partial is deliberately not linked: tests inject synthetic navigation, catalog, timer, decoder, and process dispatch into the real provider logic instead of starting pages/reading preferences. They exercise actual SDK root arrays, `ItemsChanged`, command lookup, rows/icons, and invocation without loading the WinUI host or starting Playnite/a real game. The companion plugin is compiled; its SDK usage is exercised indirectly through the shared snapshot assembly.

Test data is generated in the test process and written to a temporary directory (`%TEMP%\PlayniteCmdPal.Tests\<guid>`). Each test class that touches disk owns and deletes its directory. No test reads `%LOCALAPPDATA%`, Playnite storage, `playnite.log`, or any real library export.

## Coverage map

### Domain and search (`PlayniteCmdPal.Core.Tests`)

| File | Covers |
|---|---|
| `GameEntryTests` | Required-field validation and parameter names, optional fields defaulting to unknown, record value equality/hashing, `with` expressions preserving identity, display text not being normalized by the model. |
| `FavoritesStoreTests` | Missing-file behavior, pin/unpin by stable ID, persistence after store recreation, versioned JSON, successful-write temporary-file cleanup, malformed JSON recovery (including array, `null`, string, and numeric root values), missing-schema recovery and malformed schema-version recovery (null, string, boolean, object, array, and fractional number), missing-game filtering without deleting saved IDs, future-schema preservation before payload deserialization, and failed-write rollback plus temporary-file cleanup. The malformed-root and malformed-schema-version theories verify both read APIs recover to an empty set and that a subsequent toggle replaces invalid input with a valid version-1 object document. Schema-version validation checks `JsonValueKind.Number` before integer conversion, avoiding `InvalidOperationException` for non-numeric JSON kinds. |
| `LatestRequestGateTests` | Deterministic overlapping-request ordering: a stale request cannot publish after a newer query takes ownership. |
| `PageItemsChangedCountTests` | Preserved-list notifications report the retained item count when a background request interrupts an explicit refresh; non-interrupting background refreshes remain silent and replacement requests report the new item count. |
| `RecentlyPlayedGamesTests` | Newest-first ordering by UTC instant, stable tie-breakers, UTC/local/unspecified handling, relative-time formatting across minute/hour/day/week/month/year boundaries and future timestamps, status/recovery item retention during search, and empty-library/all-invalid/no-history states. |
| `GameSearchTests` | Baseline ranking order (exact, prefix, word-prefix, substring), case-insensitivity, duplicate titles, tie-breaks, blank/null query, empty catalog, invalid entries. |
| `GameSearchRankingTests` | Query trimming versus untrimmed stored titles, multi-word and partial queries, word-boundary rules (only non-alphanumeric characters start a word), earliest-match index ordering, ordinal ID ordering for duplicate titles, canonical duplicate-ID selection independent of input order, returned collection immutability, single enumeration of the catalog, argument precedence (blank query short-circuits), and a 5,000-entry determinism check. |

### Command results and provider registration (`PlayniteCmdPal.Command.Tests`)

| File | Covers |
|---|---|
| `ToggleFavoriteCommandTests` | Successful and failed pin/unpin invocations return `CommandResult.KeepOpen()`; the notification is displayed separately, preserving the current page stack and query. |
| `LaunchGameCommandTests` | Exact canonical-ID URI and shell-dispatch options, invalid-ID rejection without dispatch, and actionable process/URI-handler failure feedback. |
| `PlayniteTopLevelCommandsTests` | The actual SDK provider exposes exactly one unified Playnite navigation item at top level and one cached dynamic fallback. It also verifies that `playnite` does not produce a game row, an exact installed title produces a fallback with the saved icon and **Open with Playnite** only, uninstalled-only titles remain hidden, and launch uses the stable ID. |
| `CompanionPluginInstallationDetectorTests` | Detects the companion only when its exact manifest ID and module DLL are present, searches standard, custom `--userdatadir`, and portable extension roots, parses quoted and unquoted custom user-data paths, rejects unrelated or incomplete installs, and verifies the persistent setup page exposes the direct-download and Releases fallback links plus the documented drag-and-drop flow. |
| `PlayniteLibraryViewsTests` | Search uses the full catalog and metadata filters; Favorites narrows by stable saved IDs and preserves search ranking; Recently Played excludes games without activity, trims title queries, and preserves authoritative newest-first ordering; invalid inputs/modes fail explicitly. |
| `CatalogFilterStateTests` | Independent filter dimensions, canonicalization, stale-option pruning, detached snapshots, atomic toggles, notifications outside the state lock, and concurrent catalog/selection access. |
| `CatalogFilterPreferencesTests` | Real file save/load round trips, restoration into a fresh filter state after catalog load, first-run defaults, corrupt and partial JSON recovery, and failed atomic writes without temporary-file leakage. |
| `PlayniteLibraryNavigationStateTests` | Initial Search state, view switching, preservation of shared search text across Recently Played/Favorites, no-op switches, and invalid view rejection. |
| `PlayniteLibraryRequestCoordinatorTests` | New requests cancel and invalidate prior view/search/artwork leases; disposal cancels the current request and rejects future requests. |
| `PlayniteGameFallbackTests` | Actual fallback-handler callback and title/action, exact/partial/no-match/installed-title ambiguity, installed/uninstalled duplicate policy, stable-ID revalidation, retained command/query/invocation/disposal races, read/launch failures, async saved-icon property notification, neutral icon behavior, cover exclusion, obsolete icon cancellation, and cross-thread/reentrant property changes. All catalog data, artwork, and dispatch are synthetic. |

### Global direct-launch policy

| File | Project | Covers |
|---|---|---|
| `TopLevelGameEligibilityTests` | Core | Canonical stable-ID deduplication, invalid/conflicting identity rejection, deterministic ordering, and preservation of distinct equal-title IDs for library browsing. |
| `InstalledGameMatchTests` | Core | Exact unique installed title; case-insensitive trimmed query; exclusion of uninstalled/unknown state; uninstalled duplicates do not block an installed match; multiple installed same-title IDs, invalid/conflicting records, partial and blank queries fail closed. |
| `PlayniteDirectLaunchTests` | Playnite/adapter | Healthy exact installed-title match, forced same-ID revalidation, uninstalled/ambiguous suppression, removal/rename/replacement/uninstall, optional artwork/activity updates, stale/partial/failed snapshot rejection, and cancellation. |

These tests are synthetic, not installed-host integration tests. The [global-search design](CMDPAL-GLOBAL-SEARCH.md) uses the pinned SDK's fallback callback, not provider-level query injection. Record the installed CmdPal version, query `playnite`, fallback-section coexistence with another Results/Apps item, installed/uninstalled/ambiguous title behavior, saved and neutral icon rendering, query/icon lifecycle, and actual Playnite launch. Do not assert adjacency or a particular rank. Existing `scripts/ci.ps1` discovers the tests without a new workflow step.

### Command Palette artwork

| File | Covers |
|---|---|
| `ArtworkIconLoaderTests` | Saved Playnite icon is the sole UI artwork source (cover artwork is never substituted), missing/invalid icon fallback, missing artwork isolation, successful-result caching, bounded LRU eviction, catalog-refresh invalidation, concurrent requests sharing one decode, rejection of malformed opaque identifiers, retry after transient resolver failure, cancellation of abandoned shared work, and preservation of shared work while another caller still needs it. |
| `ArtworkCacheGenerationTests` | Producer-side Playnite reference/path validation, reparse-point and size checks, supported-signature detection, ICO directory/entry-range validation, injected ICO-to-PNG conversion contract, converted-PNG validation, content-addressed cache publication, cache-capacity handling, cleanup, and exact-stage diagnostics for conversion/import failures. |

Manual verification requires a real Playnite library and the packaged Command Palette extension:

1. Search for games with saved Playnite icons and confirm each result shows the matching icon, including games that are not installed. Confirm cover artwork is never substituted for a missing icon.
2. Check games with no saved icon, a missing cache file, and an unreadable/unsupported image; confirm a consistent fallback appears and search/launch still work. Include an ICO-backed icon and confirm the companion plugin converts it to PNG before publication.
3. Keep a search query open while the catalog refreshes after changing a game's artwork in Playnite. Confirm the new image appears and the previous image is not reused.
4. Confirm typing remains responsive while images load; rapidly change the query and confirm obsolete artwork work is cancelled, artwork from the earlier query never appears in newer results, and the latest query is not delayed by an obsolete queue.
5. Confirm Enter still launches the selected game and source, platform, installed state, duplicate-title disambiguation, and More actions remain intact.
6. Repeat at 100% and 150% (or higher) Windows display scaling. Confirm icons remain correctly sized and do not clip or displace title/subtitle text.

Record the PowerToys version, Windows build, display scaling, and outcome. Do not include real game names, IDs, or library paths in committed evidence.
One installed game with an ICO-backed Playnite icon has been verified in the installed host. That does not verify other formats, uninstalled games, error fallbacks, refresh and cancellation, Favorites lifecycle, or display scaling. Run the relevant checks above before claiming broader coverage.
### Unified Playnite page and Favorites UI smoke test (manual)

Run with a local Playnite library and the PowerToys Command Palette extension:

1. Open the single top-level **Playnite** command. Confirm the page shows Search games, Recently played, and Favorites view selectors without returning to the Command Palette home page.
2. In **Search games**, open a game's More actions and choose **Pin to favorites**. Confirm the toast appears, the palette stays on the same page with the same query, and the game remains launchable.
3. Switch to **Favorites** using the in-page selector. Confirm the newly pinned game appears immediately. Unpin it and confirm the toast appears while the unified page remains open and the game disappears immediately; switch back to Search games and pin it again.
4. Search Favorites for a non-matching title and confirm the no-match state; clear the query and confirm the pinned game returns.
5. Use only the keyboard to move between all three view selectors and press Enter. Confirm each view changes in place, the page remains open, and game selection/launch still works.
6. In each of Search games, Recently played, and Favorites, open Filters and verify the same installed/source/platform selections are shown and applied immediately. Change selections in one view, switch to both other views, and confirm the selections remain active. Confirm Recently played still preserves newest-first ordering and relative-time badges, and Favorites still responds to pin/unpin without leaving the page.
7. Close and reopen the Playnite page (and separately restart Command Palette); confirm the installed/source/platform selections are restored and applied in all three views.
8. Restart the Command Palette extension and Playnite, then confirm the favorite remains.
9. Remove a favorited game from the current Playnite library (or test with a known missing ID) and confirm it is hidden from Favorites without deleting its saved preference.
10. With an unsupported future-schema or unreadable preferences file, confirm normal Search results still appear and can still launch; the Favorites view should report that preferences are unavailable rather than breaking the result list. Confirm the error state leaves the unified page/query open.
11. Rapidly change the Favorites query and pin/unpin several games while artwork is loading. Confirm obsolete requests are cancelled, the page never remains stuck on its loading status, and current favorite artwork appears.
12. Open and close the unified page repeatedly, then pin/unpin a game. Confirm retired page instances do not refresh or retain active work.

Capture screenshots of Search actions, populated Favorites, and empty/no-match states using a test library. A short before/after capture of pinning and unpinning without editing the query is useful evidence. Redact personal game data before sharing.

### Snapshot contract (`PlayniteCmdPal.Playnite.Tests`)

| File | Covers |
|---|---|
| `CatalogSnapshotContractTests` | Non-UTC timestamps rejected, UTC converted from another offset accepted, defensive copy of the game list, read-only collections, duplicate/null records, `MaxGames` boundary, canonical-GUID identity rules (trimming must not change identity), name and optional-field normalization, install-state preservation, and the pinned schema constants. |
| `CatalogSnapshotParserTests` | Envelope validation, timestamp formats, allowlisted fields, unsupported schema, over-limit records, JSON depth, serializer round trip. |
| `CatalogSnapshotParserProtocolTests` | Property order independence, empty input, trailing content, near-miss property names not being allowlisted, Unicode escapes, `null` versus absent optional fields, wrong optional-field types, missing required fields skipping only that record, non-object array items, first-valid-record-wins for duplicate IDs, model-validation failures counted as skipped, unsupported schema reported as `UnsupportedSchema`, non-numeric schema reported as `Malformed`, calendar/timezone-invalid timestamps, the exact 32 MiB and 100,000-record limits, and parsed results surviving mutation of the input buffer. |
| `LastActivitySnapshotTests` | V2 `lastActivity` round-trips for UTC, local, and unspecified `DateTime` kinds; artwork identifiers and `lastActivity` coexist in one v2 record; missing values remain null; malformed dates skip only their record; v1 rejects v2-only fields. |
| `CatalogSnapshotSerializerTests` | Escaping and round trip, isolated surrogate replacement, empty library, cancellation, write-failure visibility, and the `System.Text.Json`-free reference check for the shared assembly. |
| `CatalogSnapshotSerializerContractTests` | Argument validation before writing, envelope field set and order, UTC wire format, no BOM, per-record field set, deterministic output, destination left open, non-writable destination failure. |

### Publication and refresh

| File | Covers |
|---|---|
| `SnapshotFilePublisherTests` | Atomic create/replace, canceled publication preserving the previous file, concurrent publications, oversized publication cleanup. |
| `SnapshotFilePublisherContractTests` | Validation before filesystem contact, pre-canceled publication creating nothing, repeated replacement, overwriting a corrupt file, concurrent first-creation races, omitted optional fields, and temporary files never remaining after a failed replacement. |
| `CatalogExportCoordinatorTests` | Burst coalescing, follow-up scheduling, failure isolation, dispose semantics. |
| `CatalogExportCoordinatorLifecycleTests` | Constructor validation, zero debounce, requests made before the loop starts, a burst inside the debounce window collapsing to one export, requests during an export scheduling exactly one follow-up, exports never overlapping, error reporting without escaping the loop, faulted-task handling, disposal canceling the delegate's token, single-run enforcement, idempotent disposal, and disposing before or while running. |
| `PlayniteCatalogAdapterTests` | Missing file, mapping of artwork and `LastActivity` to `GameEntry`, empty library, staleness boundary, last-known-good retention, v1 fallback/rollback, v2 preference, old-v2/new-v1/new-v2 publication interleaving with bounded three-attempt v2 revalidation at 25 ms intervals, initially missing v2 revalidation, cache interval, coalescing, skipped records. |
| `PlayniteCatalogAdapterPolicyTests` | Default path and policy constants, the adapter never creating or deleting the snapshot, reading while a writer holds the file open, a directory at the snapshot path being reported as unavailable rather than missing, invalid records keeping the library usable, empty/unsupported files, adapter output ranking through `GameSearch`, interval boundary behavior, repeated failures retaining the same last-known-good data, concurrent callers sharing a read, pre-canceled callers, immutability of returned results, and a 2,000-game round trip through the real publisher and adapter. |

## What runs where

| Check | Local | Windows CI | CodeQL workflow | Requires Windows | Requires Playnite / PowerToys |
|---|---|---|---|---|---|
| `dotnet restore` / `dotnet build` (Release) | Yes, via `scripts/ci.ps1` | Yes | Yes | Yes (MSIX/WinUI targets) | No |
| `PlayniteCmdPal.Core.Tests` | Yes | Yes | Yes | No (runs on any OS with the .NET 10 SDK, but the repository's shared script is Windows-only) | No |
| `PlayniteCmdPal.Command.Tests` | Yes (Windows) | Yes | Yes | Yes (Command Palette SDK target) | No |
| `PlayniteCmdPal.Playnite.Tests` | Yes | Yes | Yes | No for the unit/contract tests; the shared script itself is Windows-only | No |
| .NET Framework v1/v2 artwork and `LastActivity` smoke test (`scripts/test-playnite-snapshot-netfx.ps1`) | Yes | Yes | Yes | Yes (Windows PowerShell 5.1 / .NET Framework CLR) | No |
| CodeQL C# analysis | No | n/a | Yes | Yes (workflow runs on `windows-latest`) | No |
| MSIX deploy + Command Palette extension reload | Manual | No | No | Yes | PowerToys |
| Companion plugin packaging (`scripts/package-playnite-plugin.ps1`) | Yes | Release-candidate jobs only | No | Yes | No (packages and smoke-tests the `.pext`) |
| MSIX inspection and ARM64 install/uninstall | Release packaging procedures | Release-candidate jobs only | No | Yes (ARM64 runner for install/uninstall) | No; does not activate the extension in Command Palette |
| Release tooling self-tests (`scripts/release/tests`) | Yes, via `scripts/ci.ps1` (inspection/preflight) and directly on any OS (full suite) | Yes (cross-platform job) | No | No (the build-orchestration cases use stub tools and skip on Windows) | No |
| Real-library verification (`tools/CatalogVerifier` and the [Catalog Bridge checklist](CATALOG-BRIDGE.md#manual-playnite-verification-still-required)) | Manual | No | No | Yes | Playnite (PowerToys only for the launch UI) |
| Launch-by-ID URI smoke test | Manual | No | No | Yes | Playnite + PowerToys, plus one real game |

Use Windows CI and the .NET Framework smoke step for the exact revision under review. A green run elsewhere does not establish that your machine is configured correctly or that the installed desktop integration works. Record a local pass only if you ran the check yourself.

The real-library and launch smoke tests are intentionally outside the automated suites: they depend on a particular installed Playnite, a particular PowerToys version, and one user's library. Normal CI must never require them.

`scripts/ci.ps1` is the single source of truth for the automated checks. Windows CI and the CodeQL workflow invoke it instead of repeating commands, so a step cannot drift between a developer machine and CI. When you add a check, add it to that script rather than only to the workflow. The only intentional exception is the cross-platform release-tooling job, which runs the same `python -m unittest discover -s scripts/release/tests` command on Ubuntu because the stub-tool build-orchestration cases cannot run on Windows.

## Running the tests

### Everything CI runs

From the repository root in PowerShell on Windows, with Python 3.9 or later and the .NET 10 SDK installed:

```powershell
.\scripts\ci.ps1
```

The script runs the standard-library Python release-tooling tests first, then .NET restore/build, the Core, Playnite adapter, and Command Palette command test projects, and the Windows PowerShell 5.1 .NET Framework snapshot smoke test. Python must be callable as `python` on `PATH`; no third-party Python packages are needed. Node.js/npm are not used by this workflow. It prints the exact command for each step, stops at the first failure, reports the step name and exit code, and returns that exit code.

### Release tooling self-tests

`scripts/release/release_tool.py` builds, signs, inspects and records evidence for the release MSIX packages. Its
self-tests are standard-library Python and cover the inspection pass/fail paths, repository-declaration drift, and
the build orchestration with stub `dotnet`/`signtool` executables:

```powershell
python -m unittest discover -s scripts/release/tests -v
```

They run in `scripts/ci.ps1` on Windows (preflight and inspection cases; stub-tool orchestration cases skip) and in the `release-tools` GitHub Actions job on Ubuntu (full suite). These tests exercise the tooling's failure paths; they do not build or validate an actual Windows package. See the [release packaging gates](RELEASE-PACKAGING.md) for strict package inspection and evidence requirements.

### One test project while iterating

```powershell
dotnet test .\PlayniteCmdPal.Core.Tests\PlayniteCmdPal.Core.Tests.csproj
dotnet test .\PlayniteCmdPal.Command.Tests\PlayniteCmdPal.Command.Tests.csproj
dotnet test .\PlayniteCmdPal.Playnite.Tests\PlayniteCmdPal.Playnite.Tests.csproj
```

Drop `--configuration Release --no-build --no-restore` (used by the script) when you have not built first, or add `--no-restore` after an initial restore for a faster loop.

### A single class or test name

```powershell
dotnet test .\PlayniteCmdPal.Playnite.Tests\PlayniteCmdPal.Playnite.Tests.csproj --filter "FullyQualifiedName~PlayniteCatalogAdapterPolicyTests"
dotnet test .\PlayniteCmdPal.Core.Tests\PlayniteCmdPal.Core.Tests.csproj --filter "FullyQualifiedName~GameSearchRankingTests"
```

### Verbose output for a failing case

```powershell
dotnet test .\PlayniteCmdPal.Core.Tests\PlayniteCmdPal.Core.Tests.csproj --logger "console;verbosity=detailed" --filter "FullyQualifiedName~QueryIsTrimmedBeforeMatching"
```

### Checking test counts

Counts change as tests are added. Use the coverage map above for scope and the test output for the number actually executed on the revision under review.

### Expected outcome

A passing run ends with `Passed! - Failed: 0, Passed: <n>, Skipped: 0, Total: <n>` for each project. Treat a skipped test as a gap: the suites are designed to have no conditional skips and no environment-gated tests, so a skip means the test was disabled and needs review.

## Test conventions

- **Synthetic data only.** Use obvious fictional titles and deterministic GUIDs built in-process. Never copy IDs, titles, source names, or paths from a real library, log, or snapshot.
- **No environment dependence.** Do not read `%LOCALAPPDATA%`, `%APPDATA%`, the registry, the clock, or the network. Pass an explicit path and use a fake `TimeProvider` when time matters.
- **Own your temporary files.** Create `%TEMP%\PlayniteCmdPal.Tests\<guid>` in the constructor and delete it in `Dispose`, ignoring `IOException` during cleanup.
- **Deterministic concurrency tests.** Prefer synchronization primitives (`TaskCompletionSource`, `SemaphoreSlim`) over fixed sleeps. When a test must prove *coalescing*, hold the in-flight export open until every extra request has been issued; a short sleep can let the export finish and split the burst into two exports. `TaskCompletionSource` is not `IDisposable`, so do not declare it with `using`.
- **Repeat concurrency tests after changes.** Re-run `CatalogExportCoordinatorLifecycleTests` in a loop. A single passing run does not establish deterministic behavior.
- **Assert after the loop exits, not after a sleep.** `RunAsync` only completes once the coordinator has stopped, and a stopped coordinator cannot start another export. For "and then nothing else happened" assertions, signal completion from the delegate or the error callback, then `Dispose()` and `await run` before reading the count. In `CatalogExportCoordinatorLifecycleTests` every such assertion now works this way; the only remaining `Task.Delay` is the infinite delay that *is* the cancellation behavior under test, plus the debounce window itself, which is time-based behavior and therefore needs a real interval.
- **Assert one contract per test, with the reason.** When a test pins a rule that a future refactor might be tempted to "fix" (for example, only non-alphanumeric characters start a word match), say so in a comment.
- **Do not assert behavior the code does not promise.** If a case depends on an unverified framework policy (for example, how a particular JSON reader treats a lone surrogate escape), do not encode it as a test. Move it to the "Known gaps" list instead.
- **Keep the suites fast.** Everything runs in seconds; total CI time is dominated by restore and build, not by tests. Avoid tests that would need multi-second timeouts.

## Platform-sensitive assertions

These assertions depend on file-system behavior. If one fails, check platform semantics before treating it as a regression:

- `PlayniteCatalogAdapterPolicyTests.DirectoryPathInsteadOfFileIsReportedAsUnavailableRatherThanMissing` opens a **directory** as if it were the snapshot file. Windows reports that as `UnauthorizedAccessException`; the adapter maps both that and an I/O error to `Unavailable`, so the test holds on either platform.
- `SnapshotFilePublisherContractTests.TemporaryFilesNeverRemainAfterAFailedPublication` occupies the destination with a directory so `File.Replace`/`File.Move` fail deterministically, then asserts no temporary files remain.

Everything else asserts project-defined behavior (validation, ranking, parsing, publication,
caching) and should behave identically on any OS with .NET 10.

The lifecycle tests contain two deliberate uses of time. `RequestsInsideTheDebounceWindowCollapseIntoOneExport`
uses a 200 ms debounce because the window *is* the behavior: no export may start until it
elapses, which is what guarantees the burst lands inside one window. `DisposalCancelsTheTokenHandedToTheExport`
awaits `Task.Delay(Timeout.InfiniteTimeSpan, token)` because the only observable proof of
cancellation is an awaiting operation being canceled. Neither is used to "wait and hope" that an
assertion becomes true.

## Operating-system scope

The manifest declares Windows 10 build 19041 as the package minimum. Microsoft documents Windows 11 for Command Palette, and Windows 10 desktop runtime behavior has not been independently validated. Use Windows 11 for installed-host checks. Windows CI uses a hosted Windows runner; it does not validate an installed PowerToys or Playnite desktop. See the [support matrix](SUPPORT-MATRIX.md) for the distinction between package requirements and tested environments.

## Known gaps

These gaps require a Windows desktop and, in most cases, the installed applications.

- **Clean contributor setup:** the automated path has been exercised independently on Windows 11. A fresh contributor still needs to verify the full flow, including packaged deployment and discovery, companion installation and catalog refresh, and real-library search and launch. Clean testing of the release MSIX does not substitute for this contributor workflow.
- The companion plugin's Playnite event wiring (`OnDatabaseOpened`, game/source/platform collection changes, and relevance filtering of game updates) is compiled but not unit tested. Verify its observable behavior with the [Catalog Bridge checklist](CATALOG-BRIDGE.md#manual-playnite-verification-still-required).
- Installed-host keyboard navigation, filter and Favorites interactions, rendered search, and the fallback-section coexistence, icons, and actual launches remain manual checks. The focused provider tests do not render the host UI. Duplicate extension discovery is a separate diagnostic; see the [installed-host smoke test](CMDPAL-SEARCH-SMOKE-TEST.md).
- No automated test compares the snapshot against a private Playnite library. Use a local test profile for integration checks and do not share its contents.
- An ARM64 install/uninstall smoke does not verify Command Palette activation on ARM64. Repeat package lifecycle and host checks on the exact candidate as required by the [release packaging gates](RELEASE-PACKAGING.md).
### Recently Played activity refresh

1. Open the single top-level **Playnite** command and switch to **Recently played** using the in-page selector. Note the current newest entry.
2. Launch a game from Playnite, close it, and confirm Playnite records a new **Last activity** value.
3. Leave Recently played selected. Allow up to 30 seconds for the companion plugin's periodic export and adapter revalidation; the unified page polls its cache every 10 seconds while this view is active and should update without a full Command Palette reload.
4. Select the **Refresh Playnite catalog** row at the top of the unified Playnite page. Confirm its subtitle changes to **Refreshing Playnite catalog…**, then **Library refreshed successfully** when the new catalog loads. Verify a failed/unavailable refresh reports failure and that the row remains available in loading, unavailable, empty, and populated states; there should be no duplicate refresh command attached to individual game or status rows.
5. Confirm game rows show only relative-time badges (`just now`, `N minutes ago`, `N hours ago`, `N days ago`, `N weeks ago`, `N months ago`, or `N years ago`). No absolute date/time, timezone, or hover tooltip should be exposed.
6. Confirm each Recently Played game row displays the fallback icon immediately, then replaces it with the saved Playnite icon when the artwork is available. Games without a valid saved icon must retain the fallback; cover artwork must not be substituted.
