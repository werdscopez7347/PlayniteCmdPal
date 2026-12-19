# Command Palette search, launch, and game-details smoke test

These checks require Windows, the repository's .NET 10 SDK, Microsoft PowerToys Command Palette, the packaged extension, and the Playnite companion bridge. Use a small test library where possible. Do not record or share real game titles, IDs, paths, or catalog contents.

## 1. Automated checks

Run from PowerShell at the repository root:

```powershell
dotnet restore .\PlayniteCmdPal.sln
dotnet test .\PlayniteCmdPal.sln -c Release
dotnet build .\PlayniteCmdPal.sln -c Release
```

The core tests cover deterministic title ranking and validation of the stable-ID launch URI. The Playnite adapter/protocol tests use synthetic snapshots and do not require a personal library.

## 2. Install or update the Playnite bridge

If it is not already installed, build and package the companion plugin:

```powershell
.\scripts\package-playnite-plugin.ps1
```

Install `artifacts/playnite-plugin/PlayniteCmdPalBridge.pext` by dragging it onto the Playnite window and accepting the prompts, or use the Playnite `--installext` command documented in [Catalog Bridge](CATALOG-BRIDGE.md). Restart Playnite and confirm the bridge creates:

```text
%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json
```

Do not upload or commit this file; it contains private library metadata.

## 3. Deploy the Command Palette extension

1. Open `PlayniteCmdPal.sln` in Visual Studio on Windows with the required Windows App SDK/MSIX tooling.
2. Select `Debug` and the platform that matches the machine (`x64` or `ARM64`). See the [support matrix](SUPPORT-MATRIX.md) for ARM64 coverage limits.
3. Use **Build → Deploy** (Build alone does not register/update the packaged extension).
4. Open Command Palette and run **Reload → Reload Command Palette extensions**.
5. Open the **Playnite** command. Its page title should be **Playnite** and its search prompt should appear.

## 4. Search and launch

1. Search for a title known to exist in the local Playnite library.
2. Confirm exact, prefix, word-prefix, and substring matches appear in deterministic relevance order.
3. Confirm each result keeps its stable game identity and shows only available source, platform, and installation metadata.
4. If two games share a title, confirm the metadata and short ID suffix distinguish the results.
5. Select a result and press Enter. Confirm Playnite opens or is reused and starts that game using Playnite's configured launch behaviour. The palette dismissing is not sufficient evidence; verify the intended game actually starts.
6. Repeat with Playnite already running and fully closed (including its tray process).
7. Open the selected result's secondary actions/context menu and choose **Show game details in Playnite**. Confirm the request targets the same stable game ID as the selected result and opens or reuses Playnite's Desktop-mode game details view.
8. Repeat the details action with Playnite already running and fully closed. Record the observed result separately for each state; a successful URI dispatch toast is not proof that the details view finished navigating.

## 5. Failure and refresh states

- Search for a nonexistent title and confirm a clear no-results row appears.
- With a valid empty test library, confirm the empty-library message. Select a navigation row, press `Ctrl+K`, and choose **Refresh Playnite catalog**.
- With the bridge missing, confirm **Companion plugin setup** is the only row. Install or start the bridge, then use `Ctrl+K` → **Refresh Playnite catalog** on the setup row to retry detection. If the bridge is detected but the snapshot is unavailable, use the same command on the catalog-unavailable warning row.
- With a previously valid snapshot followed by a malformed or missing snapshot, confirm the adapter retains the last-known-good catalog and surfaces a warning rather than crashing.
- Confirm a snapshot at least 24 hours old remains searchable on the Playnite page with a stale-data warning. It must not be used for the global direct-launch fallback.
- Confirm invalid/non-canonical game IDs are rejected by the automated launch and show-game URI tests.
- For the secondary details action, verify a missing/unregistered URI handler produces a dispatch-failure toast. A successful `Process.Start`/shell dispatch confirms only that Windows accepted the URI request; manually verify that Playnite actually navigated to the selected game's details.

Use disposable test data for malformed and missing-file checks. To test a genuinely missing catalog, back up both snapshot files from the disposable profile: `catalog-v1.json` can act as a legacy fallback when v2 is absent. Restore the fixtures afterward. Never edit or share a real library export. The adapter's explicit refresh bypasses its normal 30-second read interval.

## 6. Diagnose duplicate extension entries

A transient duplicate discovery entry has been observed after fresh installs even with only one package registration. Fully exiting and reopening PowerToys and Command Palette cleared it in that case. The root cause is unconfirmed. Count **extension entries**, not duplicate game titles. One manifest app extension, one packaged COM class, and one top-level command do not guarantee one entry in the installed host. The manifest uses `AppListEntry="none"` to hide the background host from the normal Windows app list; this is not proof that discovery duplicates are fixed.

1. Record the PowerToys/Command Palette version and the number of entries returned for `Playnite`. Note which entries have a description and which open the usable search page. Capture a redacted screenshot and record the package identity before changing anything.

   ```powershell
   $packageName = 'werdscopez7347.PlayniteforCommandPalette'
   Get-AppxPackage -Name $packageName |
       Select-Object Name, PackageFullName, PackageFamilyName, Publisher, Version, InstallLocation |
       Format-List
   ```

   To inspect registrations for other Windows users, an elevated session can run `Get-AppxPackage -AllUsers -Name $packageName` with the same field selection. This is an inspection step only.

2. Fully exit PowerToys from its notification-area menu, reopen it, and reload Command Palette extensions. Recheck entry count and usability. If the duplicate persists, proceed with a clean development reinstall on a test profile or VM. Uninstalling the extension removes its registration and may remove its package-local preferences; it does not uninstall the separate bridge or remove the Playnite library. Back up any package-local state you need before removal.
3. Exit PowerToys again. Inspect the current-user records with the command above. Verify which registration belongs to this extension, then remove only that registration by its exact full name. If more than one identity or publisher appears relevant, record and compare the full names, publishers, versions, and paths before removing anything. Do not delete unrelated packages.

   ```powershell
   Remove-AppxPackage -Package '<confirmed PackageFullName>'
   Get-AppxPackage -Name $packageName
   ```

4. Once the intended current-user package is absent, use **Build → Deploy** with the packaged Debug profile. Verify that exactly one current-user registration is present and record its identity, publisher, version, and path.
5. Restart PowerToys, reload Command Palette extensions, and search for `Playnite`. Verify the usable entry opens the game search page and returns results. Check that the background host does not appear as a normal Windows Start app. Record the entry count and compare the before/after results.

If restarting or reinstalling leaves one usable entry, report that observation without claiming a proven root cause. If one registered package still produces two entries after reloading extensions, preserve the evidence and investigate Command Palette discovery and activation logs before changing the manifest or game filtering. Do not mark the issue fixed without reproducing the duplicate and verifying the post-cleanup behavior on Windows.

## 7. Report results

Record architecture and the Windows, .NET SDK, Visual Studio, PowerToys, and Playnite versions. Include the commands, package identity/version, and outcomes. Keep automated, deployment, and manual search, launch, and details results separate. A shell-accepted URI or dismissed palette is not proof of game launch or details navigation. Redact personal game data and paths. For a release candidate, follow the [release packaging gates](RELEASE-PACKAGING.md) and repeat the required lifecycle checks on the exact package.
