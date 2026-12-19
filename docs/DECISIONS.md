# Current architecture decisions

## ADR-001: Playnite remains the source of truth

Use Playnite's unified library, stable game GUIDs, and configured launch behavior rather than integrating individual storefronts. Titles are for display and search, not identity.

## ADR-002: C# and official CmdPal template

Use the generated C# extension pattern, official SDK, and packaged COM/MSIX hosting. [Technical design](TECHNICAL-DESIGN.md#build-baseline) lists the current build pins. Keep the template structure unless official guidance requires a change.

## ADR-003: No direct database writes or UI automation

Do not write to Playnite's database, parse its private storage as the supported integration, or automate its UI. Do not add an IPC protocol or network listener without evidence that the local snapshot is insufficient. The extension does not execute paths or shell commands from catalog data.

## ADR-004: Use Playnite's documented launch interface

Validate the selected ID as a GUID and dispatch `playnite://playnite/start/{id:D}`. [Playnite also documents `--start <gameId>`](https://api.playnite.link/docs/manual/advanced/cmdlineArguments.html), but the extension uses the URI and does not implement a CLI fallback. Dispatch acceptance is not proof that the game started. See the [manual URI smoke test](TECHNICAL-DESIGN.md#manual-uri-smoke-test).

## ADR-005: Companion-plugin JSON snapshot for catalog access

A Playnite plugin enumerates `PlayniteApi.Database.Games` through the [SDK](https://api.playnite.link/docs/api/Playnite.SDK.IPlayniteAPI.html) and writes an allowlisted JSON snapshot. The out-of-process Command Palette adapter opens it read-only. The reviewed [database reference](https://api.playnite.link/docs/api/Playnite.SDK.IGameDatabase.html) and [library tutorial](https://api.playnite.link/docs/tutorials/extensions/library.html) do not document a general external catalog endpoint. A snapshot avoids coupling the adapter to private database storage or a live Playnite connection, at the cost of a companion plugin and potentially stale data.

Use per-user Local AppData with inherited permissions. The producer writes `catalog-v2.json`; v1 remains an immutable compatibility contract. Keep the stable ID, name, installation state, and optional source/platform metadata. V2 adds optional last activity and opaque artwork identifiers. Never export the full SDK model, executable paths, configured actions, or source artwork paths. Keep snapshots and personal library data out of Git.

Re-enumerate on export, serialize writes, and atomically publish a flushed same-directory temporary file. Keep the last-known-good catalog on bad input, surface errors, distinguish an unavailable catalog from a valid empty library, and mark snapshots stale at 24 hours. [Catalog Bridge](CATALOG-BRIDGE.md) defines field validation, limits, refresh triggers, cache intervals, and v1/v2 selection. [Artwork transport](ARTWORK-TRANSPORT.md#snapshot-schema-migration) defines the rollback procedure.

## ADR-006: Clock/timer extension is separate

Clock and timer features are out of scope for this repository.

## ADR-007: Project license and release policy

Project-authored material is MIT-licensed. Microsoft PowerToys template code retains its separate MIT notice; other third-party material retains its own terms. Ship the required notices inside the artifacts, not just in the repository. The plugin packaging script refuses to package a `.pext` without its notice file. See [Licensing and release readiness](LICENSING-AND-RELEASE.md) and `scripts/licensing/New-DependencyInventory.ps1`.

Use Semantic Versioning and version-tagged GitHub Releases. Use release descriptions for release notes. For `0.y.z`, bump the minor version for incompatible changes. Use SemVer prerelease identifiers and mark preview builds as prereleases. See the [release workflow](GITHUB-RELEASE-WORKFLOW.md) and [release gates](RELEASE-PACKAGING.md#9-ownership-and-gono-go-checklist) for current distribution checks.

## ADR-008: Local favorites preferences

Store pinned GUIDs in `%LOCALAPPDATA%\PlayniteCmdPal\favorites-v1.json`, scoped to the Windows user and independent of Playnite's install mode. Store only the version and saved IDs, without game metadata or cloud sync. Flush and atomically replace the file. Treat malformed JSON as empty and repair it on the next mutation; do not overwrite unknown future schemas. Keep missing game IDs saved but omit them from Favorites until present again. Pinning does not change Playnite's database, the snapshot, or the companion plugin.

## ADR-009: Bridge-owned artwork cache and schema v2

Cache only approved game-owned Playnite database files resolved by the SDK. Export opaque SHA-256 IDs, never original references, paths, or URLs. Malformed optional IDs are nulled independently. A single producer owns bounded cache generation publication and recovery. Revalidate bytes periodically even when the Playnite reference is unchanged. Do not discard recovery state when cleanup fails. Returned paths are short-lived locators, not leases. Reparse-point and normalized-path checks are defense in depth, not proof against malicious same-user path replacement. Signature checks are not full decoding checks. See [Artwork transport](ARTWORK-TRANSPORT.md) for limits, rollback, and failure behavior.

## ADR-010: Recently Played presentation and refresh

Use Playnite `LastActivity`, not `Modified`. Sort by UTC instant, treating `DateTimeKind.Unspecified` as local machine time. Display only relative age, not an absolute timestamp, timezone, offset, or tooltip. Truncate to whole minutes (<1 hour), hours (<1 day), days (<7 days), weeks (<30 days), months (<365 days), then years. Values under a minute read **just now**; future values use **in …**.

The shared Playnite page exposes **Refresh Playnite catalog** in the selected row’s context menu (`Ctrl+K`), not as a standalone row. See [Catalog Bridge](CATALOG-BRIDGE.md#user-facing-setup-and-installation-detection) for where the action is available. While Recently played is visible, poll the adapter cache every 10 seconds. Normal disk revalidation is capped at once per 30 seconds; explicit refresh bypasses that interval. The companion requests an export every 30 seconds to account for `LastActivity` changes without a reliable game-update notification.

## ADR-013: Installed-game fallback result

Expose one top-level **Playnite** page with in-page view selectors and one reusable `FallbackCommandItem`. Do not register individual games as top-level commands. Show the saved title, subtitle **Open with Playnite**, and saved icon or neutral symbol only for a unique exact installed-title match. Before dispatch, force-refresh the snapshot and require that the same canonical ID remains the unique match. The host owns ranking and placement. See [Global search](CMDPAL-GLOBAL-SEARCH.md) for the full contract and desktop verification checklist.

## ADR-014: Executable release evidence with a reviewed expectations gate

Use `scripts/release/release_tool.py` (Python standard library) to build, sign, and inspect local Release MSIX candidates for `win-x64` and `win-arm64`. Keep release JSON, Markdown, extracted manifests, and SHA-256 sums under the ignored `artifacts/release/<version>/` directory. The tool does not publish or upload artifacts.

Review gates in `scripts/release/release_expectations.json` cover package identity, version, architectures, COM and app extension registration, capabilities, minimum OS, required files, notice copies and runtime notice hashes, dependencies, and forbidden payloads. Strict mode rejects unattributed files. Failure exits nonzero; an unevaluated check is reported as a warning or skip with a reason, not a pass. Preflight enforces the approved targeting pack, trimming, ReadyToRun, publish profile, manifest, notices, and version settings.

For local candidates, use a test certificate matching the manifest Publisher and verify it with `signtool verify /pa /all /v`. The Store path uses Microsoft's post-certification signing and does not store a publisher certificate in the repository. Archive inspection is not installation, activation, or update validation. See [Release packaging](RELEASE-PACKAGING.md) and [MSIX signing](MSIX-SIGNING.md).
