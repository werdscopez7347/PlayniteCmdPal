# Release packaging and Command Palette Gallery readiness

**Status (2026-12-02): Microsoft Store release published; Command Palette Gallery PR #247 submitted; WinGet deferred.** The live Store listing is [Playnite for Command Palette](https://apps.microsoft.com/detail/9NJHQ2QW93NK). GitHub Release [v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9) contains the companion PEXT, checksums, standard Microsoft Store-signed x64/ARM64 MSIX downloads, and separately labelled CI test-signed alternatives. Microsoft Store remains primary. The Gallery contribution is open at [microsoft/CmdPal-Extensions#247](https://github.com/microsoft/CmdPal-Extensions/pull/247) and uses the Store source only. WinGet community manifest PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) remains open but is deferred as an independent channel; it is not a prerequisite for Gallery review or publication.

This document is the release checklist for PlayniteCmdPal. It supersedes the generic examples in the publish-extension skill where those examples conflict with this repository's actual package, manifest, or licensing review.

## 1. Keep the two artifacts separate

This repository produces two different Windows artifacts:

| Artifact | Project / script | Purpose | Distribution status |
|---|---|---|---|
| Command Palette extension | `PlayniteCmdPal/PlayniteCmdPal.csproj`, `PlayniteCmdPal/Package.appxmanifest` | The MSIX-packaged out-of-process Command Palette extension | Published through Microsoft Store; standard Store-signed x64/ARM64 GitHub Release downloads are available |
| Playnite companion plugin | `PlayniteCmdPal.PlaynitePlugin/`, `scripts/package-playnite-plugin.ps1` | Exports the Playnite catalog snapshot consumed by the CmdPal extension; produces a Playnite `.pext` | Separate companion artifact published in the GitHub Release alongside both architecture-specific MSIX packages; users install it separately in Playnite; **not** a Gallery install source |

Do not upload `PlayniteCmdPalBridge.pext` to the Store or list it as the Command Palette extension's Gallery install source. The Gallery installs the CmdPal extension, not its companion Playnite bridge.

The CmdPal project is an MSIX/packaged extension. Its project targets `net10.0-windows10.0.26100.0`, declares `win-x64` and `win-arm64`, and has self-contained publish profiles for both architectures. The package manifest and project both declare version `0.0.9.0`, Partner Center identity `werdscopez7347.PlayniteforCommandPalette`, and publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`. The publisher display name is `werdscopez7347`. The COM registration is an out-of-process executable server (`com:ExeServer`); it is not an InprocServer32 DLL registration. Release builds use the stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84` targeting pack selected centrally in `Directory.Build.props`; `scripts/release/release_tool.py preflight` fails if any of these declarations drift.

## 2. Distribution decision

Microsoft's current guidance says the Extension Gallery is a curated catalogue, not a hosting service. Each listing must point to an extension already published through one of the supported install sources: Microsoft Store or WinGet. Microsoft currently recommends the Store; WinGet is also supported when its manifest uses the `windows-commandpalette-extension` tag.

**Initial distribution decision: Microsoft Store is the primary install channel.** The release workflow packages the x64 and ARM64 architecture-specific MSIX files into one `.msixupload` container for Partner Center. This is a Store-submission container, not an installable MSIX bundle; the Store selects the package best suited to each device. GitHub Releases publish the x64 MSIX, ARM64 MSIX, companion Playnite `.pext`, and a `SHA256SUMS` manifest covering all three binaries. The standard x64 and ARM64 GitHub Release MSIX filenames are Microsoft Store-signed packages fetched from the live Store listing by the promotion workflow. Separate `_test-signed.msix` assets retain the CI test-signed alternatives; Windows does not trust those alternatives by default. `SHA256SUMS` covers the companion PEXT and all four MSIX files. The Microsoft Store remains the recommended installation route after certification. WinGet uses only the Store-signed standard MSIX assets. The three-file manifest is staged and its upstream PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) is open but not merged; clean-environment lifecycle/registration evidence and upstream validation/review remain tracked in WERD-92, which is deferred for now. The Gallery listing remains Store-only and is already submitted in [Gallery PR #247](https://github.com/microsoft/CmdPal-Extensions/pull/247); WinGet acceptance is not a dependency. Do not create an Inno Setup EXE based on the generic example: it changes the project to unpackaged mode and uses an InprocServer32 registration, which does not match this project's packaged out-of-process COM server.

Microsoft Store handles production signing for Store-distributed MSIX packages after certification. The standard GitHub Release v0.0.9 x64 and ARM64 MSIX files are the Store-signed package files themselves; their Microsoft Marketplace signature chains and timestamps were independently verified on Windows. The separate `_test-signed.msix` alternatives remain untrusted by default and are not WinGet installers. WinGet uses only the standard Store-signed assets. Any future package release must pass its own channel-specific review and maintainer approval before publication.

The WERD-92 assessment records the Store-signed v0.0.9 assets and WinGet validation evidence: [WinGet implementation and validation](WINGET-DISTRIBUTION-ASSESSMENT.md). Track upstream PR #493772 there; this Gallery work does not modify or submit the WinGet package.

## 3. Release version and package identity

- Keep the public version in Semantic Versioning form. `scripts/release/release_expectations.json` is the reviewed source of truth: `package.semverVersion` is mapped by preflight to `package.version` using `major.minor.patch.0` (for example, `0.0.9` → `0.0.9.0`). Pre-release/build metadata remains part of the SemVer release label but does not change the numeric MSIX version.
- The current development release version is SemVer `0.0.9`, mapped to MSIX `0.0.9.0`. Preflight fails if the SemVer value is invalid, exceeds MSIX component limits, or does not map to the version declared in `PlayniteCmdPal/Package.appxmanifest` and `PlayniteCmdPal/PlayniteCmdPal.csproj`.
- The release Windows SDK pin is `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84`. This is a stable package whose `lib/net8.0` projection assets are enumerated by Microsoft's [Windows SDK REDIST list](https://learn.microsoft.com/en-us/legal/windows-sdk/redist), which is the basis of the distribution decision. `10.0.26100.87` was evaluated for the stable migration but is not the distribution pin; see the reconciliation note in section 10.
- The Partner Center identity supplied by the maintainer is applied in `PlayniteCmdPal/Package.appxmanifest`: Name `werdscopez7347.PlayniteforCommandPalette`, Publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, and PublisherDisplayName `werdscopez7347`.
- Keep the manifest version, evaluated package version, Store submission version, and release tag aligned.
- Microsoft Store performs production signing for Store-distributed packages. Follow [Microsoft Store package identity and MSIX signing](MSIX-SIGNING.md) for the identity record, Store-managed signing model, package validation, and submission evidence.

## 4. Assets and Gallery metadata

### Existing assets

The repository has an original brand asset pack at `PlayniteCmdPal-Brand-Assets/`. Its `icons/png/app-icon-256.png` is a 256×256 PNG (5,484 bytes), verified against the actual repository blob and used in Gallery PR #247. It fits the Gallery guide's recommended dimensions and 100 KB maximum.

The MSIX-specific exports are in `PlayniteCmdPal-Brand-Assets/icons/png/msix/`. Their integration was completed by [branding PR #18](https://github.com/werdscopez7347/PlayniteCmdPal/pull/18), which has merged into `dev`. The merged `docs/BRANDING.md` and asset-package README define the asset mapping. Before producing a release candidate, verify the manifest-to-file paths and inspect the packaged visuals against that mapping.

### Microsoft Store listing draft

The product name, short/long description, requirements, privacy URL, support URL, and screenshot plan are in [docs/STORE-LISTING.md](STORE-LISTING.md). The Partner Center product ID is `9NJHQ2QW93NK` and the Store listing is live at https://apps.microsoft.com/detail/9NJHQ2QW93NK. The PlayniteCmdPalBridge PEXT remains a separate required Playnite installation; the Store MSIX does not install that plugin.

### Gallery listing submission

The public Gallery metadata is submitted in [microsoft/CmdPal-Extensions PR #247](https://github.com/microsoft/CmdPal-Extensions/pull/247). The project-side [`docs/gallery/extension.json.template`](docs/gallery/extension.json.template) mirrors the submitted entry: ID `werdscopez7347.playnitecmdpal`, display title `Playnite`, confirmed author metadata, package-family detection hint, and Microsoft Store product ID `9NJHQ2QW93NK`. The listing uses the live Store source only; the optional `listed` property is omitted so it defaults to public. WinGet is deferred and is not a prerequisite for this contribution.

The current official Gallery contribution guide and schema require:

- A folder named `extensions/<author>/<extension-name>/`; both path segments use lowercase letters, digits, and hyphens.
- An `extension.json` with required `id`, `title`, `shortDescription`, `description`, `author`, `icon`, and at least one `installSources` entry.
- An ID of `<author>.<extension-name>` matching the folder path.
- A PNG or JPEG icon (SVG is not supported), no larger than 100 KB; 256×256 is recommended.
- Optional tags (up to five, max 30 characters each), categories (up to three from the official enum), and up to five screenshots (PNG/JPEG, max 1 MB each).
- A pull request to `microsoft/CmdPal-Extensions` targeting that repository's `main` branch. Its CI validates the schema, required fields, path/ID match, and icon presence/size. Gallery contributors may need to complete Microsoft's Contributor License Agreement (CLA). The companion `.pext` must be downloaded and installed separately from the GitHub Release; it is not the Gallery install source.

The Gallery PR is a separate contribution to Microsoft's repository. It is not this repository's own gallery-metadata change, which targets this project's `dev` branch.

### Gallery submission status — PR #247

The Store install source is real and verified: product ID `9NJHQ2QW93NK` resolves to the published [Playnite for Command Palette listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK). The public Gallery contribution is open at [microsoft/CmdPal-Extensions#247](https://github.com/microsoft/CmdPal-Extensions/pull/247), targeting `main`, with only `extension.json` and the approved icon. The listing uses the Store source only. WinGet PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) remains open but is deferred and independent; do not add a WinGet install source to the Gallery entry without separate approval. Follow PR #247's CI, CLA prompt (if any), maintainer review, merge, gallery regeneration, and in-app availability.

### Privacy statement

The repository privacy notice is [PRIVACY.md](../PRIVACY.md). It describes the local Playnite catalog snapshot, artwork cache, favorites, filters, and local diagnostic logging. The Microsoft Store listing is live. Keep its Partner Center privacy statement URL pointed at the public repository notice and re-check that the notice remains accessible and matches the released package and dependencies. Do not publish a privacy claim that has not been reviewed against the final package.

## 5. Build and package evidence

The checked-in publish profiles select `win-x64` and `win-arm64`, use self-contained publishing, and disable trimming, ReadyToRun and single-file publishing so the reviewed SDK projection assemblies ship byte-for-byte. The project also has a post-publish target that copies the runtime pack's `THIRD-PARTY-NOTICES.TXT` into the publish output and into the MSIX payload, and fails if the source notice is absent.

The repository's documented automated baseline is:

```powershell
.\scripts\ci.ps1
```

That command restores, builds, runs the core and adapter test projects, and executes the .NET Framework snapshot smoke test. It is not an MSIX packaging test.

A release candidate needs a Windows packaging run for both architectures. That run is automated by the release
tool described in section 10: it builds, signs, inspects and records the evidence bundle. The CI workflow then creates
`artifacts/release/<version>/store-upload/PlayniteCmdPal_<version>_x64_arm64.msixupload` from exactly the x64 and
ARM64 MSIX files. The `.msixupload` is for Partner Center submission only; it is not a direct-install package or a
GitHub Release asset. The optional `.appxsym` symbol archive is omitted, so Partner Center crash-symbol analysis is
not available from this upload. The companion-plugin step also writes `artifacts/playnite-plugin/SHA256SUMS`
containing the PEXT hash for the candidate artifact. The GitHub Release workflow regenerates a release-level `SHA256SUMS` manifest covering the PEXT and both architecture-specific MSIX files. Do not copy a generic `dotnet publish`, MakeAppx or Inno Setup command into release
instructions; use the checked-in pipeline so the commands, tool versions, package hashes, manifest contents and
inspection results are recorded together. The local Visual Studio **Build > Deploy** path in [Developer Setup](DEVELOPER-SETUP.md)
is a development deployment, not proof of a distributable release package.

Do not commit generated packages, certificates, or private keys. The tool writes to `artifacts/release/<version>/`,
which is git-ignored.

## 6. Licensing and release blockers

The current audit in [Licensing and release readiness](LICENSING-AND-RELEASE.md) records the selected Windows SDK package and the remaining public-release obligations.

1. **Windows SDK projection-package evidence (10.0.26100.84).** The earlier change evaluated stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84`; its `lib/net8.0` assets matched the framework paths enumerated in Microsoft's [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist). Release trimming and ReadyToRun were disabled for both RIDs, and the SDK-derived projection DLL in the earlier x64/ARM64 candidate packages matched its package-source hash byte-for-byte. The package, DLL and MSIX hashes, NuGet signature verification, and test evidence in [Licensing and release readiness](LICENSING-AND-RELEASE.md) are historical evidence for version 10.0.26100.84 only. **Those package and DLL hashes do not validate the 10.0.26100.87 evaluation or its package payload.** Individual written Microsoft confirmation is not an engineering prerequisite for this path.

2. **Windows SDK licence conditions — public-release review.** The SDK licence still contains downstream distributor/end-user terms, copyright and indemnification conditions. The Store, GitHub Releases and WinGet terms have been reviewed as context, not legally approved. Do not infer that the package choice alone satisfies every channel-specific obligation. Resolve those conditions as part of public-release approval; no public binary is approved by the package-selection decision alone.

3. **Runtime notices — historical package evidence and current checks.** The earlier filesystem-publish notice files for both RIDs matched their restored runtime-pack notice files (SHA-256 `6D15E10A101C6BFFF2AB4429ED061BF76C456FC4B23AD6B03E0D0F8377148A21`). The earlier x64/ARM64 package-inspection record reported `dotnet-runtime-THIRD-PARTY-NOTICES.txt`, the project `LICENSE`, `THIRD-PARTY-NOTICES.md`, and `Microsoft-PowerToys-LICENSE.txt`; that is historical release-audit evidence and does not establish the contents of the .87 ARM64 package. For the .87 evaluation, both publish outputs contain the runtime notice and the installed x64 MSIX payload was verified to contain it. The final .87 ARM64 MSIX archive still requires its own inspection (item 6). Release notes must still reference the .NET Library License.

4. **Dependency inventory and publish-payload verification — Windows evidence recorded.** The corrected Windows PowerShell 5.1 inventory run of 2026-11-05 reported 4 shipped-runtime, 4 shipped-build, 13 test-only, 0 developer-tool and 0 unclassified packages; its JSON SHA-256 is `A32B318636DC6AC98974524DBD014F5C915C80E967281FC50C5A5C86F51F174C`. The `0.0.8.0` release run regenerated the inventory for the upgraded package graph (`Microsoft.Windows.CsWinRT` 2.3.1, `Shmuelie.WinRTServer` 2.2.1, `Microsoft.CommandPalette.Extensions` 0.12.260812002, `Microsoft.Windows.SDK.BuildTools.MSIX` 1.7.261102100); that JSON's SHA-256 is `037F3AD90E51D062C4C50BEB6310862542AA6FB1722440CC11EEB4FFA13CC853`, and its classification summary and remaining review flags are recorded with the release evidence. At that time, five review flags remained (four in shipped classifications); this is historical inventory evidence, superseded by the fresh 2026-11-29 inventory record in section 10. The inspected publish outputs did not contain the searched BuildTools, ReferenceAssemblies, xUnit or test-platform files. The earlier package-inspection record reports both architecture MSIX archives contained the required notices and `Microsoft.CommandPalette.Extensions.winmd`; that historical result is not an archive-content check of the .87 evaluation build. Disabling WinMD registration harvesting removed APPX1707 while retaining the WinMD payload. The `.pext` archive contains `LICENSE` and `THIRD-PARTY-NOTICES.md`; `System.Text.Json.dll` and `PlayniteSDK.dll` are absent.

5. **Store identity and signing.** Partner Center identity values were confirmed and applied to the manifest; the Store listing is live and the v0.0.9 standard GitHub MSIX assets have verified Microsoft Marketplace signatures. No publisher-managed signing certificate is required for Store distribution. WinGet lifecycle validation and upstream acceptance remain outstanding and are deferred under WERD-92.

6. **Windows SDK targeting pack — .87 was evaluated; the release pin is .84.** The stable migration selected `Microsoft.Windows.SDK.NET.Ref 10.0.26100.87` and validated restore, Release solution build, tests, Visual Studio x64 deployment/activation and x64/ARM64 publishing on Windows 11 build 26200 with .NET SDK 10.0.403 and MSBuild 18.9.15. The distribution decision requires the `.84` package because its `lib/net8.0` projection assets are the group enumerated by the REDIST list; `.87` ships a `lib/net9.0` asset group that the REDIST review did not clear. The release build therefore pins `10.0.26100.84` and keeps the trimming/ReadyToRun restrictions that preserve the two shipped projection DLLs. The migration validation history remains recorded below; it validates the stable targeting-pack migration, not redistribution of `.87`. The release build for both architectures has since run and its hashes are in [the release candidate record](#release-candidate-record).

7. **Clean-machine and integration acceptance:** WERD-82 records x64 clean-VM install/first launch, upgrade/state retention, uninstall/preservation, forward recovery and local downgrade on Windows 11 Pro 26H2 build 26300.9974 with PowerToys 0.102.3101 and Playnite 10.65. This does not validate ARM64 runtime activation, Store certification, or WinGet rollback. WERD-69's independent Windows 11 automated build/test run passed, but the latest issue comment still lists installed-host deployment/discovery, bridge install/catalog refresh, and real-library search/launch checks as remaining. Reconcile the WERD-69/WERD-82 Linear acceptance checklists against their evidence.

A successful CI build does not clear the separate release obligations above. Do not claim the Gallery listing is published until PR #247 is merged, the Gallery catalog has been regenerated, and the extension is verified in Command Palette.

### Windows SDK projection-package update — 2026-11-08

The change that recorded this decision pinned `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84`, retains the `net10.0-windows10.0.26100.0` application target, and disables `PublishTrimmed` and `PublishReadyToRun` in both x64 and ARM64 Release profiles. The package's `lib/net8.0` assets are explicitly enumerated by the REDIST list, and the isolated Windows builds preserved both shipped SDK DLLs byte-for-byte. NuGet signature verification succeeded and the filtered solution tests passed 341 tests; see [Licensing and release readiness](LICENSING-AND-RELEASE.md) for exact evidence.

Individual written Microsoft confirmation is not an engineering prerequisite for this selected package path. The SDK licence's downstream terms and indemnification conditions remain part of the public-release review. The unsigned candidate MSIX packages were not installed or runtime-tested. Windows restore/build/test CI and C# analysis passed on PR #23 head `13a3e94022e69788e6d667ed4f92cf934b935c30` on 2026-11-08. The unsigned MSIX candidates have not yet been installed or runtime-tested. No changes were made to the targeting-pack migration or its source files.
## 7. Installation, update, uninstall, and rollback

### Development install (not public distribution)

For contributor testing, follow [Developer Setup](DEVELOPER-SETUP.md): enable Developer Mode, build and deploy the packaged project from Visual Studio, then use Command Palette's **Reload Command Palette extensions** command. This verifies a development deployment only; it is not the end-user installation flow.

### Public install

The public instructions depend on the selected live install source:

- **Microsoft Store:** install from the live [Store product page](https://apps.microsoft.com/detail/9NJHQ2QW93NK) or its Store action in the Gallery. Product ID: `9NJHQ2QW93NK`.
- **WinGet:** the v0.0.9 signed MSIX manifest is staged and locally validated. Upstream PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) is open and unmerged; clean-environment install/upgrade/uninstall/registration testing and upstream review remain outstanding. Do not treat WinGet as published until the package is merged and available through the community source.

### Update

- **Store:** publish a higher package version through Partner Center; Store handles updates for installed users. Validate an upgrade from the previous released version before submission.
- **WinGet:** publish a new manifest version with verified installer URLs and hashes; validate `winget upgrade` on a clean test machine before listing it as supported.

### Uninstall

- **Store/MSIX:** use Windows **Settings → Apps → Installed apps → PlayniteCmdPal → Uninstall**. Verify the package is removed and that no stale extension entry remains after reloading Command Palette.
- **WinGet:** the candidate package ID is `Werdscopez7347.PlayniteCmdPal`. After upstream acceptance, verify `winget uninstall --id Werdscopez7347.PlayniteCmdPal --exact` removes only the package files and registration it owns.

### Rollback

Do not recommend manually downgrading an MSIX package. For a Store release, prepare a corrected higher-version package using the last known-good source revision and submit it as an update. For WinGet, publish a new higher package version containing the known-good build and validate the upgrade path. Keep the prior signed release and its release notes available for diagnosis; never overwrite a published asset in place.

## 8. Troubleshooting checklist

| Symptom | Checks |
|---|---|
| Extension does not appear after development deployment | Confirm Command Palette is enabled; redeploy the packaged project; run **Reload Command Palette extensions**; inspect Event Viewer and the extension process logs. |
| Package fails to install or register | Confirm package signature trust for the distribution source, exact package identity, architecture, and Store certification state where applicable. |
| Extension activation fails | Confirm the extension CLSID matches in the C# `[Guid]`, `com:Class Id`, and `CreateInstance ClassId`; confirm the manifest still declares the executable COM server and its activation arguments. |
| Gallery entry is visible but install fails | Confirm the listing's install-source type and identifier exactly match the live Store product or accepted WinGet package. The Gallery does not host the binary. |
| WinGet package is not discoverable in Command Palette | Confirm the published WinGet locale manifest includes `windows-commandpalette-extension`; verify the package is installable independently of the Gallery. |
| Upgrade leaves old behaviour or duplicate entries | Verify the package identity has not changed unintentionally, uninstall/reinstall on a clean VM, reload Command Palette, and capture package inventory before and after. |

## 9. Ownership and go/no-go checklist

The repository maintainer owns the release decision and must explicitly approve the exact artifacts and each external publication action. The engineering contributor may execute those explicitly authorized actions after GO, but must not reserve identities, accept legal terms, or access/use private production signing material on the maintainer's behalf.

Before the first public release, the maintainer must confirm:

- [ ] **Windows SDK projection scope:** confirm the `10.0.26100.84` package's `lib/net8.0` assets and exact x64/ARM64 SDK DLL payloads remain within Microsoft's published REDIST scope and unmodified; this evidence does not validate the `10.0.26100.87` evaluation. Complete the documented downstream-terms, copyright, indemnification, and distribution-channel review before public release.
- [ ] The dependency inventory has been regenerated against the current tree and every review flag has a verified package-level resolution or explicit hold; resolve any new or stale flags.
- [ ] Runtime notices are present in both architecture outputs.
- [x] Partner Center identity, Store publication, and x64/ARM64 Store package certification are complete. The standard direct-download MSIX signature chains and hashes are verified; WinGet lifecycle testing and upstream acceptance remain outstanding.
- [ ] A fresh current-tree x64 and ARM64 build passes strict inspection and new hashes are recorded; the 2026-11-19 hashes below are historical and superseded after PR #43.
- [ ] Repeat WERD-69/82 integration and lifecycle validation in the existing disposable Windows 11 x64 VM against the exact current candidate; record Command Palette discovery, PEXT bridge installation/catalog refresh, 47-game search/launch, upgrade/state retention, uninstall/data preservation, recovery and genuine screenshots. Prior package hashes are historical. ARM64 package installation is covered by CI, but ARM64 Command Palette host activation remains untested.
- [ ] Release notes, the [support matrix](SUPPORT-MATRIX.md), support/troubleshooting instructions, version, hashes, and notices are complete.
- [x] Gallery PR [#247](https://github.com/microsoft/CmdPal-Extensions/pull/247) is open with the confirmed Store product ID `9NJHQ2QW93NK`, schema-checked metadata, and verified 256×256 PNG icon (5,484 bytes). The optional `listed` property is omitted, so the listing defaults to public.
- [x] Maintainer authorized the Store-only Gallery contribution; WinGet PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) is deferred and is not a dependency.
- [ ] Complete any required Microsoft CLA prompt, address Gallery CI/review feedback, and verify merge, catalog regeneration, and actual in-app availability.

Until every required item is checked, the project remains **prepared for review, not ready to publish**.

## 10. Release MSIX build and inspection

`scripts/release/release_tool.py` is the reproducible release-candidate pipeline for the Command Palette
extension. It never uploads or publishes anything; it writes a self-contained evidence bundle to
`artifacts/release/<version>/` (git-ignored).

### CI signing-secret handling

The Windows release-candidate job creates a disposable test-signing PFX under the runner's temporary directory. It registers the generated password with the GitHub Actions `add-mask` workflow command before writing the value to `GITHUB_ENV`; this is required because Actions logs step environment values. The test-signing portion of the upload artifact contains only the public `.cer` needed by the ARM64 install smoke test; the PFX and private key are never uploaded. The candidate artifact is retained for 14 days and is named with the exact source commit SHA. The GitHub artifact ZIP digest identifies the container; the evidence bundle's `SHA256SUMS` and per-package hashes identify the actual release files.

| Path | Purpose |
|---|---|
| `scripts/release/release_expectations.json` | Reviewed release gates: package identity, version, architecture, COM/app-extension registration, required payload files, notices, reviewed dependency assemblies, forbidden content, runtime-notice hashes. |
| `scripts/release/release_tool.py` | `preflight`, `inspect` and `build` commands. Standard-library Python 3 only. |
| `scripts/release/tests/` | Self-tests with synthetic MSIX archives and stub build tools. |

### Runtime-notice baseline refresh — 2026-12-17 (.NET 10.0.16)

The 2026-12-17 CI candidate run [50050272195](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/50050272195)
used .NET SDK 10.0.405, which includes the .NET 10.0.16 runtime. The SDK/runtime pairing is confirmed by
the official [.NET 10.0.16 release notes](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md).
The run's uploaded artifact (ID `17115941340`) was inspected directly: both x64 and ARM64 MSIX archives
contain the same 83,209-byte `dotnet-runtime-THIRD-PARTY-NOTICES.txt`, SHA-256
`30223B42688D7BD349B4DCF0008EE14B4F2364A6A7FC504EE2E4276F873C7E20`.

The project MSBuild target copies this file directly from the selected
`Microsoft.NETCore.App.Runtime.<RID>` package directory; it does not rewrite the notice. The previous
reviewed hash (`6D15E10A101C6BFFF2AB4429ED061BF76C456FC4B23AD6B03E0D0F8377148A21`) belonged to the earlier
runtime-pack baseline and is superseded. The new hash is recorded for both RIDs in
`scripts/release/release_expectations.json`. Keep the current patched runtime rather than pinning an older
runtime solely to preserve the previous notice hash. A future runtime-pack update that changes the notice
must receive the same artifact/content review before its expected hash is changed.

This baseline refresh does not itself constitute a successful candidate build. The follow-up PR must pass
strict x64/ARM64 inspection and the ARM64 install smoke test before the CI failure is considered resolved.

### Latest accepted release candidate — 2026-11-29 (PR #50)

The selected candidate is from manual workflow-dispatch run [46244048482](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46244048482), built from PR branch head `fdfadacf8a8a5f499de823064f1d5897dbbe0286`. The branch-head Windows CI run [46244039799](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46244039799) and CodeQL run [46244039761](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46244039761) also passed. All four jobs in the manual candidate run passed: Windows CI, cross-platform release-tool tests, release-candidate build/inspection, and ARM64 Windows install/verify/uninstall.

The hosted build selected .NET SDK `10.0.404` through the repository's .NET 10 `global.json` pin. Both architecture inspections report 29 PASS checks, 0 warnings and 0 failures. The ARM64 Windows runner installed the ARM64 MSIX, verified package identity/architecture/registration, and uninstalled it successfully.

| Artifact | SHA-256 |
| --- | --- |
| x64 `PlayniteCmdPal_0.0.8.0_x64.msix` | `BE57991C8589968F8B731BDAB2BF144D837BC4EF23F304D6FE35B3EC6D5F3E31` |
| ARM64 `PlayniteCmdPal_0.0.8.0_arm64.msix` | `0DBD2811B0ED35630190D8D9DDC5069D64D65E32A51CDE9C0CF758ECE0093E4C` |
| Partner Center `PlayniteCmdPal_0.0.8.0_x64_arm64.msixupload` | `CF7BA04C26338E87EB7F075490F391A24EB5B7D885DCE7E4F303F546D8786411` |
| Companion `PlayniteCmdPalBridge.pext` (2.0.1) | `51918EA98A4D72271BB19EEE4680ABB7FF400539E35BA03BA0A136730959F2E8` |
| Dependency inventory | `472FEE0B357DD78C8DAD1E6619F7401E88F8CA07CCC57ADB2E40C256035FBBDD` |

The fresh inventory reports 4 redistributed runtime packages, 4 build-only packages and 12 test-only packages. Four metadata review flags remain: 3 build-only and 1 test-only; **zero redistributed runtime dependencies have an open review flag**. See [Licensing and release readiness](LICENSING-AND-RELEASE.md) for the package-by-package disposition.

The CI artifact is `playnitecmdpal-release-candidate-fdfadacf8a8a5f499de823064f1d5897dbbe0286`
(artifact ID `15303246860`; SHA-256 `7FB33EF5AF2C04D53964D753C6D0CB57D068CD3E2A8756827405F7ACB6DDD400`).
It expires 2026-12-13 08:48:09 UTC. The public test certificate is SHA-256
`985E4A9EC3FD2D1042FDA4480106385FD5B26E29A07BAB2562A61584E87456C5` and is valid through 2026-12-15 08:47:29 UTC,
two days beyond artifact expiry. Its private key is not uploaded. The MSIX packages are signed with this ephemeral CI
test certificate, not a production publisher certificate. The `.msixupload` is the Partner Center upload container
and contains exactly the x64 and ARM64 MSIX files; it is not a direct-install or GitHub Release asset.

The earlier run 46242726867 is superseded: its two-day test certificate expired before its 14-day artifact retention
window ended. Use artifact `15303246860` for the VM retest.

This is automated packaging evidence, **not publication approval**. WERD-69/82 exact-candidate integration and lifecycle
testing on the user's Windows 11 VM, Partner Center product/listing confirmation, SDK downstream-terms review, and Store
certification remain separate downstream requirements. WERD-83 records the maintainer's GO for M8 release-promotion
work; that decision does not approve external publication. No external publication was performed.

### Main-branch verification run — 2026-11-29 (not accepted)

The first post-promotion `main` run [46263825727](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46263825727) used immutable commit `80fa95d88f56dc5cfcc5e7c78475da2bf027acfc`. All four jobs passed, including strict x64/ARM64 package inspection and the ARM64 install/verify/uninstall smoke test. It produced artifact `playnitecmdpal-release-candidate-80fa95d88f56dc5cfcc5e7c78475da2bf027acfc` (ID `15311153425`, 173,880,767 bytes; container SHA-256 `7E873687B1B20E1BE90DA05780905BA259DB7782E906E10F94EFE480DE98534D`), retained until 2026-12-13 12:47:14 UTC.

**Do not accept or promote this artifact.** The release job printed its disposable test-signing PFX password in the Actions log because it had not been registered for masking. The private PFX remained in runner temporary storage and was not uploaded; the exposed value was a one-run test credential, not a production signing secret. PR #56 adds masking and regression coverage. A new main-commit run after that fix is required before WERD-88 can be completed.

### Historical release candidate record — 2026-11-19

The historical pipeline run was completed on the supported Windows build machine on 2026-11-19. From a clean
checkout, preflight passed its 33 checks, and both packages were built, signed, chain-verified and inspected in
strict mode. These hashes are superseded because PR #43 changed the shipped notices included in the MSIX payload:

| Architecture | Package | SHA-256 | Inspection |
| --- | --- | --- | --- |
| x64 | `PlayniteCmdPal_0.0.8.0_x64.msix` | `C2F101A0D2F9943C4B5318D78FC2DEDCD5F0F570180C47F532379CA25BFDE8C4` | PASS (strict) |
| ARM64 | `PlayniteCmdPal_0.0.8.0_arm64.msix` | `45CEA6BEC5B4B2E2C4E0897C359AB89FA5A3F50E63B877F154D207935BF823D9` | PASS (strict) |

- Package identity `werdscopez7347.PlayniteforCommandPalette`, publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`,
  version `0.0.8.0`, built against `Microsoft.Windows.SDK.NET.Ref` 10.0.26100.84.
- `signtool verify /pa /all /v` succeeded for both; the .NET runtime notice matched the reviewed SHA-256
  `6D15E10A101C6BFFF2AB4429ED061BF76C456FC4B23AD6B03E0D0F8377148A21` on both RIDs.
- Every payload file was attributed through the generated `*.deps.json` to the app, a reviewed package or the .NET
  runtime, and every reviewed package-source hash matched.
- Signing used a disposable self-signed test certificate whose subject equals the manifest Publisher. Store
  distribution is signed by Microsoft after certification, so there is no publisher production certificate; see
  [MSIX signing](MSIX-SIGNING.md). Re-signing is timestamped, so rebuilding from the same commit produces
  equivalent, not byte-identical, packages.
- The bundle — `evidence.json`, `evidence.md`, `SHA256SUMS`, `environment.json`, per-architecture inspection JSON and
  the extracted `AppxManifest.xml` files — lives in the git-ignored `artifacts/release/0.0.8.0/` on the build
  machine. Its `source.commit` records the revision the packages were built from; compare against these hashes when
  verifying a build of your own.

What this record does **not** establish: these packages are not published, Store certification has not been requested,
and the hashes are not valid for the current tree after PR #43. WERD-82 later validated the x64 package lifecycle on a
clean Windows 11 VM, but this does not establish ARM64 runtime activation or Store/WinGet rollback. A fresh current-tree
build and inspection must supersede this historical record before publication.

### Prerequisites for the Windows run

- Windows 11 with the .NET 10 SDK, MSBuild, the Windows SDK build tools (`signtool.exe`, `makeappx.exe`) and the
  Visual Studio MSIX/WinUI components required by the project.
- Python 3.9 or later on `PATH` (`python --version`).
- A clean working tree: `build` refuses to record evidence for an uncommitted revision and prints the changed
  paths. Signing material and MSBuild's `AppPackages/` output are ignored, so only real source changes or
  unclassified files remain. Commit or stash them first; `--allow-dirty` records a diagnostic run whose evidence names no usable
  revision.
- An existing dependency inventory and signing certificate. `build` checks both paths before it publishes
  anything, so a missing file fails in seconds instead of after two MSIX builds.
- A NuGet restore of the solution (the tool compares shipped dependency assemblies byte-for-byte with the
  restored packages in `%USERPROFILE%\.nuget\packages`).
- `signtool.exe` reachable. The Windows SDK installer does not put it on `PATH`, so `build` also searches
  `%ProgramFiles(x86)%\Windows Kits\10\bin\<version>\x64` (newest SDK first) and the App Certification Kit;
  pass `--signtool <path>` if it lives somewhere else. `makeappx.exe` is resolved the same way and recorded for
  the environment evidence.
- A trusted signing certificate. A self-signed test certificate must be imported into the current user's root
  store before `signtool verify` can succeed: `Import-Certificate -FilePath <file.cer> -CertStoreLocation
  Cert:\CurrentUser\Root`. Import the public `.cer`, never the `.pfx`.
- A signing certificate whose subject matches the manifest Publisher, or the Partner Center Store submission
  path. Signing material must stay outside the repository — a copy at the checkout root is ignored by
  `.gitignore` (`*.pfx`, `*.p12`, `*.cer`, `*.pvk`) so it can never be staged by accident, and `build` warns when
  the `--certificate-pfx` path resolves inside the checkout. The PFX password is read from the
  `PLAYNITECMDPAL_MSIX_PFX_PASSWORD` environment variable.

### Commands

```powershell
# 1. Restore, then regenerate the reviewed dependency inventory.
dotnet restore .\PlayniteCmdPal.sln
powershell -File scripts\licensing\New-DependencyInventory.ps1 -Configuration Release

# 2. Check that repository declarations match the reviewed expectations.
python scripts/release/release_tool.py preflight

# 3. Build, sign and inspect both architectures and write the evidence bundle.
$env:PLAYNITECMDPAL_MSIX_PFX_PASSWORD = '<pfx password, never committed>'
python scripts/release/release_tool.py build `
    --inventory artifacts/dependency-inventory.json `
    --certificate-pfx C:\secure\PlayniteCmdPal-test-signing.pfx
```

`Windows PowerShell 5.1` (`powershell.exe`) is present on every supported Windows build machine and is what the
inventory generator targets; substitute `pwsh -File ...` only when PowerShell 7 is installed. The inventory
generator has been run successfully under 5.1 (see [Licensing and release](LICENSING-AND-RELEASE.md)).

The packaging switches below were validated on the supported Windows build machine on 2026-11-19: `dotnet
publish` for `win-x64` produced `PlayniteCmdPal_0.0.8.0_x64_Test\PlayniteCmdPal_0.0.8.0_x64.msix` under
`artifacts/release/0.0.8.0/appx/win-x64`.

The `build` command runs `dotnet publish` with `-p:GenerateAppxPackageOnBuild=true`,
`-p:UapAppxPackageBuildMode=SideloadOnly` and `-p:AppxBundle=Never` for `win-x64` and `win-arm64`, then signs each
package with `signtool`, verifies it with `signtool verify /pa /all /v`, inspects the archive and records the
evidence. A separate `inspect` command re-inspects an archived package without rebuilding:

```powershell
$package = Get-ChildItem artifacts/release/0.0.8.0/appx -Recurse -Filter *x64*.msix | Select-Object -First 1
python scripts/release/release_tool.py inspect $package.FullName --rid win-x64 --strict
```

### What `inspect` verifies

- OPC structure: `[Content_Types].xml`, `AppxBlockMap.xml` coverage of every payload file, and a signature block.
- Manifest identity, version, `ProcessorArchitecture`, display properties, languages, capabilities and minimum OS.
- Application executable and `AppListEntry`, the out-of-process `com:ExeServer` registration (executable,
  activation arguments and CLSID), the absence of in-process/surrogate COM registration, and that the
  `com.microsoft.commandpalette` app extension's `CreateInstance` class matches the COM class.
- Every manifest asset reference (including scale/targetsize-qualified variants).
- Archive plausibility before anything is hashed: a package that declares more than 1 GiB uncompressed, or a single
  entry above 256 MiB, is refused with `package.payload-size` instead of being read into memory. Inspection is
  normally run on a package you just built, but it also has to be safe on an archive from elsewhere.
- Presence of the application and reviewed dependency assemblies, byte-for-byte comparison of the shipped
  dependency DLLs/WinMD with the restored NuGet package sources, and detection of build-only or test-only content.
- `LICENSE`, `THIRD-PARTY-NOTICES.md` and `Microsoft-PowerToys-LICENSE.txt` against the repository copies, plus
  the RID-specific `dotnet-runtime-THIRD-PARTY-NOTICES.txt` against the reviewed SHA-256.
- Every payload file is attributable to the application, a reviewed dependency package, the .NET runtime, or
  package metadata. Attribution is read from the SDK-generated `*.deps.json` rather than a hand list: each file is
  mapped to the package or runtime pack that ships it, package-shipped assemblies are compared byte-for-byte with
  every copy in the restored NuGet cache (a package may ship the same DLL for several target frameworks), and a
  file from a package that is not in the reviewed inventory is a failure that names the package. Runtime packs are
  recognised by the `runtimepack.`/`runtime.` key prefix, by `"type": "runtimepack"` in the `libraries` section and
  by the library id, because `deps.json` keys them as `runtimepack.Microsoft.NETCore.App.Runtime.win-x64/10.0.14`.
  `AppxMetadata/` (the generated catalog) and the OPC parts are treated as package metadata, and the block map may
  list them.
  `knownExtraPatterns` remains only as the fallback for files the SDK does not describe. `--strict` (used by
  `build`) makes an unreviewed file a failure.
- Language tags are compared case-insensitively, because MakeAppx writes BCP-47 resource languages in upper case.
- Property-supplied packages (`inventoryExemptPackages`, currently `Microsoft.Windows.SDK.NET.Ref`, which comes
  from `WindowsSdkPackageVersion`) are exempt from the inventory listing; their pin is still enforced by preflight.

The command exits `0` only when every check passes. The evidence bundle records the source commit, tool versions,
every command with its exit code, the package SHA-256, per-file payload hashes, the extracted `AppxManifest.xml`,
and a pass/fail table for each release acceptance criterion.

### When signing or verification fails

| Symptom | Cause | Fix |
| --- | --- | --- |
| `Executable not found: signtool.exe` | The Windows SDK bin directory is not on `PATH` | Let `build` discover the SDK copy, or pass `--signtool "C:\Program Files (x86)\Windows Kits\10\bin\<version>\x64\signtool.exe"` |
| `0x800B0109`, "not trusted by the trust provider" | The self-signed test certificate is not trusted by the machine | `Import-Certificate -FilePath <file.cer> -CertStoreLocation Cert:\CurrentUser\Root` (public certificate only) |
| `SignTool Error: The specified PFX password is not correct` | The PFX is password-protected and the variable is unset or wrong | Set `PLAYNITECMDPAL_MSIX_PFX_PASSWORD`, or sign with `--certificate-thumbprint` from a certificate in `Cert:\CurrentUser\My`; if the password is lost, regenerate the test certificate — see [MSIX signing](MSIX-SIGNING.md#6-signing-a-package-when-the-pfx-password-is-unknown) |
| `signing certificate ... does not exist` | The PFX path is wrong or the file is outside the machine | Point `--certificate-pfx` at the real file, or use `--certificate-thumbprint` |
| `--certificate-thumbprint must be the 40 hexadecimal characters ...` | A placeholder or truncated thumbprint was passed | Copy the value from `Get-ChildItem Cert:\CurrentUser\My \| Select-Object Subject, Thumbprint` |
| `the signing certificate subject is CN=..., but the manifest Publisher is ...` | The certificate is a development certificate, not the package identity | Create a test certificate with the Publisher as subject (see [MSIX signing](MSIX-SIGNING.md#6-signing-a-package-when-the-pfx-password-is-unknown)) |

### Current status

The run is complete. On 2026-11-19, from commit `f2c2854`, preflight passed its 33 checks, `dotnet publish` produced
both architecture packages, both were signed with the test certificate and chain-verified by
`signtool verify /pa /all /v`, and both passed strict package inspection. The hashes are in
[the release candidate record](#release-candidate-record), and the full bundle is in `artifacts\release\0.0.8.0` on
the build machine. Package publication stays out of scope: distribution is still gated on refreshing the licensing
audit for the package versions this build uses (see the currentness note in
[Licensing and release readiness](LICENSING-AND-RELEASE.md#dependency-and-redistribution-audit)), on the remaining
go/no-go items above, and on Store certification.

## Official references

- [Microsoft: Package a desktop or UWP app in Visual Studio](https://learn.microsoft.com/en-us/windows/msix/package/packaging-uwp-apps) (including manual `.msixupload` creation and optional symbols)
- [Microsoft: Upload MSIX app packages to Partner Center](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/upload-app-packages)
- [Microsoft: Publish Command Palette extensions](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/publish-extension)
- [Microsoft: Making your extension discoverable](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery)
- [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Gallery extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Gallery sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)


## Windows SDK targeting-pack migration (2026-11-01)

The project previously pinned preview `Microsoft.Windows.SDK.NET.Ref 10.0.26100.68-preview`. That project-level override has been removed. The stable migration selected `10.0.26100.87` centrally through `WindowsSdkPackageVersion` in [Directory.Build.props](../Directory.Build.props); the **release pin is `10.0.26100.84`** because that package's projection assets are the ones the REDIST review cleared (see [Release-pin reconciliation](#release-pin-reconciliation-2026-11-17)). The `.87` validation record below is retained as the stable-migration evidence.

Compatibility rationale:

- NuGet identifies this as the Windows SDK .NET targeting pack and reports compatibility with .NET 9 and later, including .NET 10: https://www.nuget.org/packages/Microsoft.Windows.SDK.NET.Ref/10.0.26100.87
- Version 10.0.26100.87 is a stable servicing release in the 26100 SDK family matching `net10.0-windows10.0.26100.0`; the minimum OS target remains Windows 10 build 19041: https://learn.microsoft.com/en-us/windows/apps/windows-sdk/downloads and https://learn.microsoft.com/en-us/windows/apps/get-started/versioning-overview
- The targeting pack is independent of `Microsoft.CommandPalette.Extensions` and is shared by the project's x64 and ARM64 runtime targets.

The targeting pack is a development-time compile reference. Its use is governed by Microsoft's Windows SDK license terms; the SDK package itself is not to be redistributed as application payload. Review the [Microsoft SDK license](https://github.com/microsoft/win32metadata/blob/main/licenses/sdk_license.txt). This package-selection evidence does not establish redistribution rights for Windows SDK projection assemblies that may be shipped at runtime; that remains a separate licensing gate (see [Licensing and release readiness](LICENSING-AND-RELEASE.md)).

### Migration validation checklist

- [x] Clean Windows restore succeeds; evaluated properties selected the then-current `10.0.26100.87` and no preview targeting pack remains. (The release pin is now `10.0.26100.84`, enforced by the release preflight.)
- [x] Release solution build succeeds.
- [x] Automated tests and the .NET Framework smoke test pass.
- [x] Visual Studio Build > Deploy registers the x64 MSIX and Command Palette activation succeeds.
- [x] x64 Release publish succeeds.
- [x] ARM64 Release publish succeeds.
- [x] Evaluated MSBuild properties confirm the expected target framework, minimum OS, runtime identifiers, and stable targeting-pack version.
- [x] Both publish outputs contain matching runtime-notice files.
- [x] The installed x64 MSIX payload contains the runtime notice.
- [x] The ARM64 packaging recipe references the ARM64 runtime notice source and expected package path.
- [x] Generate the actual ARM64 MSIX/MSIX bundle with the existing ARM64 packaging pipeline on the available x64 Windows machine. Extract/inspect it with MakeAppx or an archive tool and verify that the manifest declares ARM64, `dotnet-runtime-THIRD-PARTY-NOTICES.txt` is in the payload, and the expected `LICENSE`, `THIRD-PARTY-NOTICES.md`, and `Microsoft-PowerToys-LICENSE.txt` files are present. Record the exact package filename, SHA-256, inspection method, and results in the PR.
- [x] Complete the architecture-specific package-content comparison after ARM64 archive generation (`inspect --rid win-arm64 --strict`).

The migration validation above was performed on Windows 11 build 26200 with .NET SDK 10.0.403 and MSBuild 18.9.15. The ARM64 publish and packaging-recipe checks do not establish the contents of the final ARM64 MSIX archive, which is why that archive is inspected separately: the release build inspects the ARM64 package on an x64 Windows machine and it passes, so ARM64 hardware is not required for archive inspection. A separate ARM64 install/launch/runtime-activation test does require ARM64 hardware and has not been performed. The clean-machine installation/update/uninstall/rollback walkthrough and public-release licensing obligations remain independent release gates.

### Release-pin reconciliation (2026-11-17)

The stable migration selected and validated `10.0.26100.87`. The distribution decision requires
`10.0.26100.84` because only that package's `lib/net8.0` projection asset group is enumerated by the Windows SDK
REDIST list, and the release build inherits that constraint. `Directory.Build.props`
therefore pins `10.0.26100.84`, and `scripts/release/release_tool.py preflight` fails if the pin, the trimming settings
or the ReadyToRun settings drift. The validation evidence above remains accurate for the migration itself;
it does not establish redistribution clearance for `.87`. Revisit the pin only after a new REDIST review.

Run `.\scripts\ci.ps1` for the repository's automated baseline, then use `scripts/release/release_tool.py` for the
package build and inspection described in section 10. Windows 11 build 26200 validation for the migration is
recorded above; the independent clean-machine validation remains outstanding as documented in
[Developer Setup](DEVELOPER-SETUP.md).
