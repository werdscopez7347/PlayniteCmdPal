# Release packaging and Command Palette Gallery readiness

Microsoft Store is the primary installation channel. Use the [live Store listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK) and [published GitHub releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases). The WinGet community manifest was merged in [PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191). The existing Gallery entry uses the Store source; [PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283) adds WinGet as a second source.

Use this guide to build, validate, and approve the exact package artifacts for each release.

## 1. Keep the two artifacts separate

This repository produces two different Windows artifacts:

| Artifact | Project / script | Purpose | Distribution status |
|---|---|---|---|
| Command Palette extension | `PlayniteCmdPal/PlayniteCmdPal.csproj`, `PlayniteCmdPal/Package.appxmanifest` | The MSIX-packaged out-of-process Command Palette extension | Published through Microsoft Store; standard Store-signed x64/ARM64 GitHub Release downloads are available |
| Playnite companion plugin | `PlayniteCmdPal.PlaynitePlugin/`, `scripts/package-playnite-plugin.ps1` | Exports the Playnite catalog snapshot consumed by the CmdPal extension; produces a Playnite `.pext` | Separate companion artifact published in the GitHub Release alongside both architecture-specific MSIX packages; users install it separately in Playnite; **not** a Gallery install source |

Do not upload `PlayniteCmdPalBridge.pext` to the Store or list it as the Command Palette extension's Gallery install source. The Gallery installs the CmdPal extension, not its companion Playnite bridge.

The CmdPal project is an MSIX/packaged extension. Its project targets `net10.0-windows10.0.26100.0`, declares `win-x64` and `win-arm64`, and has self-contained publish profiles for both architectures. The package manifest and project both declare version `0.0.10.0`, Partner Center identity `werdscopez7347.PlayniteforCommandPalette`, and publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`. The publisher display name is `werdscopez7347`. The COM registration is an out-of-process executable server (`com:ExeServer`); it is not an InprocServer32 DLL registration. Release builds use the stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84` targeting pack selected centrally in `Directory.Build.props`; `scripts/release/release_tool.py preflight` fails if any of these declarations drift.

## 2. Distribution decision

Microsoft's current guidance says the Extension Gallery is a curated catalogue, not a hosting service. Each listing must point to an extension already published through one of the supported install sources: Microsoft Store or WinGet. Microsoft currently recommends the Store; WinGet is also supported when its manifest uses the `windows-commandpalette-extension` tag.

The workflows produce two separate `.msix` files, one for x64 and one for ARM64. Upload both files individually to the same Partner Center submission. No `.msixupload` or `.msixbundle` is generated, and the workflows do not upload packages to Partner Center. Microsoft selects the Store package for each device. The standard GitHub Release MSIX files are the Store-signed packages fetched by the promotion workflow. Separate `_test-signed.msix` files are diagnostic alternatives and are not trusted by Windows by default. `SHA256SUMS` covers all published installers and the PEXT. Do not replace packaged out-of-process COM registration with an unpackaged Inno Setup installer or InprocServer32 registration.

Microsoft signs certified Store packages. Verify the signature chain, timestamp, and hash for each exact direct-download package before publishing. The accepted WinGet manifest points to the standard Store-signed x64 and ARM64 MSIX files in the versioned GitHub Release. The community source provides WinGet discovery and package updates; it does not use Store-managed delivery or Store-managed updates. Clean-machine WinGet lifecycle checks remain outstanding.

See the [WinGet assessment](WINGET-DISTRIBUTION-ASSESSMENT.md) for the accepted manifest and remaining lifecycle checks.

## 3. Release version and package identity

- Keep the public version in Semantic Versioning form. `scripts/release/release_expectations.json` is the reviewed source of truth: `package.semverVersion` is mapped by preflight to `package.version` using `major.minor.patch.0` (for example, `0.0.9` → `0.0.9.0`). Pre-release/build metadata remains part of the SemVer release label but does not change the numeric MSIX version.
Preflight rejects invalid SemVer, versions outside MSIX component limits, and mismatches with the manifest or project.
Use stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84`; its `lib/net8.0` projection assets are enumerated by the [Windows SDK REDIST list](https://learn.microsoft.com/en-us/legal/windows-sdk/redist). Revisit the pin only after reviewing redistribution for the new package.
- The Partner Center identity supplied by the maintainer is applied in `PlayniteCmdPal/Package.appxmanifest`: Name `werdscopez7347.PlayniteforCommandPalette`, Publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, and PublisherDisplayName `werdscopez7347`.
- Keep the manifest version, evaluated package version, Store submission version, and release tag aligned.
- Microsoft Store performs production signing for Store-distributed packages. Follow [Microsoft Store package identity and MSIX signing](MSIX-SIGNING.md) for the identity record, Store-managed signing model, package validation, and submission evidence.

## 4. Assets and Gallery metadata

### Existing assets

Use the original 256×256 PNG at `PlayniteCmdPal-Brand-Assets/icons/png/app-icon-256.png`; check the Gallery size limit before submission.

MSIX exports live in `PlayniteCmdPal-Brand-Assets/icons/png/msix/`. Follow [branding](BRANDING.md) and verify the manifest-to-file mapping and packaged visuals.

### Microsoft Store listing

The product name, short/long description, requirements, privacy URL, support URL, and screenshot plan are in [docs/STORE-LISTING.md](STORE-LISTING.md). The Partner Center product ID is `9NJHQ2QW93NK` and the Store listing is live at https://apps.microsoft.com/detail/9NJHQ2QW93NK. The PlayniteCmdPalBridge PEXT remains a separate required Playnite installation; the Store MSIX does not install that plugin.

### Gallery listing submission

The public Gallery metadata is submitted in [microsoft/CmdPal-Extensions PR #247](https://github.com/microsoft/CmdPal-Extensions/pull/247). The project-side [`docs/gallery/extension.json.template`](gallery/extension.json.template) mirrors the submitted entry: ID `werdscopez7347.playnitecmdpal`, display title `Playnite`, confirmed author metadata, package-family detection hint, and Microsoft Store product ID `9NJHQ2QW93NK`. The listing currently uses the live Store source; the optional `listed` property is omitted so it defaults to public. The WinGet source is proposed separately in [Gallery PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283); that follow-up does not change the original Store contribution.

The current official Gallery contribution guide and schema require:

- A folder named `extensions/<author>/<extension-name>/`; both path segments use lowercase letters, digits, and hyphens.
- An `extension.json` with required `id`, `title`, `shortDescription`, `description`, `author`, `icon`, and at least one `installSources` entry.
- An ID of `<author>.<extension-name>` matching the folder path.
- A PNG or JPEG icon (SVG is not supported), no larger than 100 KB; 256×256 is recommended.
- Optional tags (up to five, max 30 characters each), categories (up to three from the official enum), and up to five screenshots (PNG/JPEG, max 1 MB each).
- A pull request to `microsoft/CmdPal-Extensions` targeting that repository's `main` branch. Its CI validates the schema, required fields, path/ID match, and icon presence/size. Gallery contributors may need to complete Microsoft's Contributor License Agreement (CLA). The companion `.pext` must be downloaded and installed separately from the GitHub Release; it is not the Gallery install source.

The Gallery PR is a separate contribution to Microsoft's repository. It is not this repository's own gallery-metadata change, which targets this project's `main` branch.

### Privacy statement

The repository privacy notice is [PRIVACY.md](../PRIVACY.md). It describes the local Playnite catalog snapshot, artwork cache, favorites, filters, and local diagnostic logging. The Microsoft Store listing is live. Keep its Partner Center privacy statement URL pointed at the public repository notice and re-check that the notice remains accessible and matches the released package and dependencies. Do not publish a privacy claim that has not been reviewed against the final package.

## 5. Build and package evidence

The checked-in publish profiles select `win-x64` and `win-arm64`, use self-contained publishing, and disable trimming, ReadyToRun and single-file publishing so the reviewed SDK projection assemblies ship byte-for-byte. The project also has a post-publish target that copies the runtime pack's `THIRD-PARTY-NOTICES.TXT` into the publish output and into the MSIX payload, and fails if the source notice is absent.

The repository's documented automated baseline is:

```powershell
.\scripts\ci.ps1
```

That command runs Python release-tooling self-tests, restores and builds the solution, runs Core, Playnite adapter, and Command tests, and executes the .NET Framework snapshot smoke test. It is not an MSIX packaging test.

A release candidate needs a Windows packaging run for both architectures. That run is automated by the release
tool described in section 10: it builds, signs, inspects and records the evidence bundle. Both architecture-specific
MSIX files remain under `artifacts/release/<version>/appx/` and are included in the exact-commit candidate artifact.
The workflow summary records each filename and SHA-256 hash. Download and extract the candidate artifact, then
upload the x64 `.msix` and ARM64 `.msix` files individually to the same Partner Center submission. No combined
upload container is created. The companion-plugin step also writes `artifacts/playnite-plugin/SHA256SUMS`
containing the PEXT hash for the candidate artifact. The GitHub Release workflow regenerates a release-level `SHA256SUMS` manifest covering all published binary assets. Do not copy a generic `dotnet publish`, MakeAppx or Inno Setup command into release
instructions; use the checked-in pipeline so the commands, tool versions, package hashes, manifest contents and
inspection results are recorded together. The local Visual Studio **Build > Deploy** path in [Developer Setup](DEVELOPER-SETUP.md)
is a development deployment, not proof of a distributable release package.

Do not commit generated packages, certificates, or private keys. The tool writes to `artifacts/release/<version>/`,
which is git-ignored.

## 6. Licensing and release blockers

The current audit in [Licensing and release readiness](LICENSING-AND-RELEASE.md) records the selected Windows SDK package and the remaining public-release obligations.

1. **Windows SDK projection scope.** Verify the selected stable targeting pack and compare both architectures’ SDK projection payloads byte-for-byte against the reviewed package sources. Keep trimming and ReadyToRun disabled. Individual written Microsoft confirmation is not an engineering prerequisite for this selected path; channel-specific legal obligations still apply.

2. **Windows SDK licence conditions — public-release review.** The SDK licence still contains downstream distributor/end-user terms, copyright and indemnification conditions. The Store, GitHub Releases and WinGet terms have been reviewed as context, not legally approved. Do not infer that the package choice alone satisfies every channel-specific obligation. Resolve those conditions as part of public-release approval; no public binary is approved by the package-selection decision alone.

3. **Runtime notices.** Verify that each RID output and final archive contains the matching runtime-pack notice as `dotnet-runtime-THIRD-PARTY-NOTICES.txt`, plus `LICENSE`, `THIRD-PARTY-NOTICES.md`, and `Microsoft-PowerToys-LICENSE.txt`. Keep the current patched runtime rather than pinning an older runtime to preserve a notice hash. If a runtime update changes the notice, review the notice content in the exact x64 and ARM64 candidate MSIX archives and verify that each archive contains the unmodified notice from its resolved runtime pack before updating the expected hashes in [release expectations](../scripts/release/release_expectations.json). Reference the .NET Library License in release notes.

4. **Inventory and payload.** Regenerate the inventory and resolve review flags. Inspect both MSIX archives for required notices and `Microsoft.CommandPalette.Extensions.winmd`, with registration harvesting disabled. Exclude build/test tools. Verify the PEXT contains `LICENSE` and `THIRD-PARTY-NOTICES.md`, and does not bundle `System.Text.Json.dll` or `PlayniteSDK.dll`.

5. **Store identity and signing.** Verify Partner Center identity, production signature and channel-specific trust before publishing. Store signing does not require a publisher-managed production certificate. Do not treat CI test signatures as production trust.

6. **Clean-machine acceptance.** Repeat installation, discovery and host activation, companion installation and refresh, real-library search and launch, upgrade/state retention, uninstall/data preservation, and forward recovery. Record the environment and exact artifact tested. An ARM64 archive check or installation smoke test does not verify ARM64 Command Palette activation.

A successful CI build does not clear the separate release obligations above. The Store Gallery entry was merged in PR #247. Do not claim the WinGet Gallery source is available until its metadata PR is merged, the Gallery catalog is regenerated, and the extension is verified in Command Palette.

## 7. Installation, update, uninstall, and rollback

### Development install (not public distribution)

For contributor testing, follow [Developer Setup](DEVELOPER-SETUP.md): enable Developer Mode, build and deploy the packaged project from Visual Studio, then use Command Palette's **Reload Command Palette extensions** command. This verifies a development deployment only; it is not the end-user installation flow.

### Public install

The public instructions depend on the selected live install source:

- **Microsoft Store:** install from the live [Store product page](https://apps.microsoft.com/detail/9NJHQ2QW93NK) or its Store action in the Gallery. Product ID: `9NJHQ2QW93NK`.
- **WinGet:** install with `winget install --id Werdscopez7347.PlayniteCmdPal --exact`. The community manifest is accepted; clean-environment install, upgrade, uninstall, registration, and installed-host behavior still require testing.

### Update

- **Store:** publish a higher package version through Partner Center; Store handles updates for installed users. Validate an upgrade from the previous released version before submission.
- **WinGet:** publish a new manifest version with verified installer URLs and hashes. The current package is accepted, but validate `winget upgrade` on a clean test machine before claiming lifecycle support.

### Uninstall

- **Store/MSIX:** use Windows **Settings → Apps → Installed apps → PlayniteCmdPal → Uninstall**. Verify the package is removed and that no stale extension entry remains after reloading Command Palette.
- **WinGet:** the candidate package ID is `Werdscopez7347.PlayniteCmdPal`. Verify `winget uninstall --id Werdscopez7347.PlayniteCmdPal --exact` removes only the package files and registration it owns; this lifecycle check has not yet been recorded.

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

Before approving each release, the maintainer must confirm:

- [ ] Verify the reviewed .84 REDIST scope and byte-identical projections in both architectures. Complete downstream terms, copyright, indemnification, and separate distribution-channel review.
- [ ] The dependency inventory has been regenerated against the current tree and every review flag has a verified package-level resolution or explicit hold; resolve any new or stale flags.
- [ ] Runtime notices are present in both architecture outputs.
- [ ] Verify the package identity, Store validation and certification for new Store packages, and the exact signatures and hashes of any direct downloads.
- [ ] Build both architectures from the exact clean release revision, pass strict inspection, and record package and companion hashes in the evidence bundle.
- [ ] Rerun clean-machine lifecycle and integration checks against the final rebuilt artifacts. Capture genuine screenshots where needed. Record unverified environments; do not use packaging or ARM64 install smoke checks as proof of ARM64 host activation.
- [ ] Release notes, the [support matrix](SUPPORT-MATRIX.md), support/troubleshooting instructions, version, hashes, and notices are complete.
- [ ] Verify the Gallery metadata includes the intended Store and WinGet sources, plus the reviewed icon and current Store product ID.
- [ ] Obtain explicit maintainer approval of the exact packages and each publication action. Stop on missing evidence, an unresolved blocker, or any change to an approved artifact; rebuild and repeat the applicable checks.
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
inventory generator targets; substitute `pwsh -File ...` only when PowerShell 7 is installed.

The `build` command runs `dotnet publish` with `-p:GenerateAppxPackageOnBuild=true`,
`-p:UapAppxPackageBuildMode=SideloadOnly` and `-p:AppxBundle=Never` for `win-x64` and `win-arm64`, then signs each
package with `signtool`, verifies it with `signtool verify /pa /all /v`, inspects the archive and records the
evidence. A separate `inspect` command re-inspects an archived package without rebuilding:

```powershell
$version = (Get-Content scripts/release/release_expectations.json -Raw | ConvertFrom-Json).package.version
$package = Get-ChildItem "artifacts/release/$version/appx" -Recurse -Filter *x64*.msix | Select-Object -First 1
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

## Official references

- [Microsoft: Package a desktop or UWP app in Visual Studio](https://learn.microsoft.com/en-us/windows/msix/package/packaging-uwp-apps)
- [Microsoft: Upload MSIX app packages to Partner Center](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/upload-app-packages)
- [Microsoft: Publish Command Palette extensions](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/publish-extension)
- [Microsoft: Making your extension discoverable](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery)
- [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Gallery extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Gallery sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)
