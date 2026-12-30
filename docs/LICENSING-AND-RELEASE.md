# Licensing and release readiness

PlayniteCmdPal-authored material is licensed under the MIT License; see the root [LICENSE](../LICENSE). This grant applies to project-authored material, not automatically to third-party code, template files, trademarks, artwork, SDKs or dependencies. Preserve all applicable third-party notices and comply with each component's terms. This inventory is not a legal opinion and does not certify compliance.

## Selected Windows SDK projection package

**Package selection:** use stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84` and preserve its two redistributed projection DLLs byte-for-byte. The application remains targeted at `net10.0-windows10.0.26100.0`; NuGet resolves the package's `lib/net8.0` assets as compatible with .NET 10. The .84 asset group matches the framework path explicitly enumerated by Microsoft's [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist).

Verify the restored package signature with `dotnet nuget verify --all` against the selected `.nupkg`. Keep the result with the release evidence.

### Exact SDK projection files in the MSIX

Release publishing disables trimming and ReadyToRun. Verify the shipped assemblies byte-for-byte against their restored package sources for both x64 and ARM64.

| File | Package source |
| --- | --- |
| `Microsoft.Windows.SDK.NET.dll` | `Microsoft.Windows.SDK.NET.Ref` 10.0.26100.84, `lib/net8.0` |
| `WinRT.Runtime.dll` | supplied by `Microsoft.Windows.CsWinRT` 2.3.1; the release inspection compares it byte-for-byte with the restored package source and records the observed size and SHA-256 in the evidence bundle |

Recompare shipped assemblies against package sources with `scripts/release/release_tool.py inspect`. Include project, PowerToys, runtime, and third-party license notices in each MSIX. Record exact package hashes in the evidence bundle.

### Verify every release build

Regenerate the inventory and run preflight, both architecture builds, and strict inspection. Verify final packages with lifecycle and Command Palette host checks. CI test signing does not establish production trust.

### SDK licence and redistribution conditions

See Microsoft’s [maintained SDK license text](https://github.com/microsoft/win32metadata/blob/main/licenses/sdk_license.txt), EULA ID `WIN10SDK.RTM.AUG_2018_en-US`, and confirm the applicable license for the package being redistributed.

The REDIST entry explicitly lists the relevant `lib/net8.0` projection files and permits listed files to be distributed unmodified as a NuGet package or as part of a WinRT-enabled program. This implementation uses those listed assets and preserves the two SDK DLLs unmodified. **Individual written Microsoft confirmation is not an engineering prerequisite for this selected package path.** This is an engineering interpretation of the published REDIST list, not a legal opinion or a claim that every distribution-channel obligation has been satisfied.

The Windows SDK licence §2.a also includes conditions concerning significant primary functionality, unmodified files, downstream distributor/end-user terms at least as protective as the SDK agreement, copyright notices, and Microsoft indemnification/defence obligations. The following public terms were reviewed as context: [Windows SDK licence](https://learn.microsoft.com/en-us/legal/windows-sdk/license), [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist), [Microsoft Store App Developer Agreement v8.10](https://cdn-dynmedia-1.microsoft.com/is/content/microsoftcorp/microsoft/store/documents/legal/ada/fy26/MS.Store.ADAv8.10.EN.US.pdf), [WinGet manifest schema 1.28.0](https://github.com/microsoft/winget-pkgs/blob/master/doc/manifest/schema/1.28.0/singleton.md), and [GitHub Terms of Service](https://docs.github.com/en/site-policy/github-terms/github-terms-of-service).

- **Microsoft Store:** the publisher remains responsible for third-party licence compliance; the Store agreement's EULA/SALT and indemnity provisions still need to be assessed as part of release readiness.
- **GitHub Releases:** release downloads do not natively enforce a separate SDK end-user agreement. Do not assume the project MIT licence or notices alone satisfy downstream SDK terms.
- **WinGet:** manifest agreements can request acceptance, subject to the community repository's agreement-body restrictions and the publisher's verification status.

Package selection and byte-preserving publishing do not certify legal compliance. Review the applicable terms for each public distribution channel and seek qualified review where needed.

## Selected project license

The maintainer selected **MIT** for PlayniteCmdPal-authored material. The license permits use, modification and redistribution, including proprietary use, provided the copyright and license notices are retained. It does not include an express patent grant. Contributions submitted to this repository are intended to be offered under the same MIT terms; contributors must ensure they have the right to submit their contributions and must preserve third-party notices and restrictions.

The project license does not relicense Microsoft PowerToys template material or any other third-party component. A future companion Playnite plugin and its dependencies must be reviewed for their own licensing and distribution requirements.

## Release policy

- **Versioning:** use Semantic Versioning for public releases. While pre-1.0, use 0.y.z: increment z for backward-compatible fixes and small improvements, and increment y for incompatible changes or meaningful new functionality that changes the public contract. Treat 1.0.0 as the first stable public contract. Keep the MSIX four-part version synchronized with the release version using a documented mapping (for example, 1.2.3 to 1.2.3.0).
- **Release channel:** Microsoft Store is primary. GitHub Releases carry Store-signed x64 and ARM64 MSIX files, separate diagnostic test-signed alternatives, the companion PEXT, `SHA256SUMS`, release notes, and source links from the version tag on `main`. Test-signed packages are not trusted by default. The WinGet community manifest was merged in [PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191) and points to the Store-signed GitHub release MSIX files. The Gallery metadata update is a separate PR; when merged, the Gallery will offer both Store and WinGet sources. Clean-machine WinGet lifecycle validation and channel-specific legal review remain separate obligations.
- **Release notes:** use the GitHub Release description as the authoritative changelog for each release. Include version/date, user-visible changes, fixes, known issues, supported PowerToys/Windows/Playnite versions, the Store install link, PEXT installation/upgrade instructions, breaking changes, checksums and the third-party notices statement described under [Notices and attribution](#notices-attribution-and-redistribution-obligations).
- **Standalone changelog:** defer a checked-in CHANGELOG.md while releases are infrequent; revisit if release history becomes difficult to scan or consumers need an offline changelog.
- **Pre-releases:** label preview builds as GitHub pre-releases and use SemVer prerelease identifiers (for example, 0.3.0-preview.1). Do not present previews as stable releases.

## Dependency and redistribution audit

Regenerate the dependency inventory for each release. Review the actual payload against the obligations below. Direct package versions follow `Directory.Packages.props`; resolve transitive versions and review version-specific license metadata from a fresh inventory. Updating a version in this guide does not establish a new inventory or payload-inspection pass. This audit is not legal advice or certification.

### What a release consists of

| Artifact | Project | Target framework | Publishing | Contents |
| --- | --- | --- | --- | --- |
| Command Palette extension (MSIX) | `PlayniteCmdPal/PlayniteCmdPal.csproj` | `net10.0-windows10.0.26100.0` | `SelfContained=true`, `PublishTrimmed=false`, `PublishReadyToRun=false` for both RIDs, per `Properties/PublishProfiles/win-x64.pubxml` and `win-arm64.pubxml` | Application assemblies, Command Palette SDK, C#/WinRT projection support, `Shmuelie.WinRTServer`, Windows SDK projections, .NET runtime, original artwork |
| Playnite catalog bridge plugin (`.pext`) | `PlayniteCmdPal.PlaynitePlugin/PlayniteCmdPal.PlaynitePlugin.csproj` | `net462`, `AnyCPU` | `dotnet publish` then `.zip` → `.pext` (`scripts/package-playnite-plugin.ps1`) | Plugin module, `PlayniteCmdPal.Snapshot.dll`, `extension.yaml`, notices. The Playnite SDK is compile-only (`ExcludeAssets="runtime"`) and is supplied by Playnite |

`PlayniteCmdPal.Core`, `PlayniteCmdPal.Snapshot` and `PlayniteCmdPal.Playnite` are project-authored (MIT) libraries that are compiled into those artifacts. Test projects and `tools/CatalogVerifier` are development-only and are not distributed.

### Method and evidence

- Package identity, pinned versions and dependency edges: `Directory.Packages.props`, project `PackageReference`/`ExcludeAssets`/`PrivateAssets` items, and NuGet package metadata (`.nuspec` license element, `licenseUrl`, `requireLicenseAcceptance`, dependency groups) from the NuGet catalog and package pages. Licenses were taken from the packages' declared metadata, not from repository names or package titles.
- Redistribution terms for the .NET runtime: [dotnet/core license-information](https://github.com/dotnet/core/blob/main/license-information.md), which states that runtime packs and self-contained deployments are product distributions licensed on Windows under the [.NET Library License](https://dotnet.microsoft.com/dotnet_library_license.htm), and that their bundled components are listed in the runtime pack's `THIRD-PARTY-NOTICES.TXT`.
- Reproducible inventory generator: `scripts/licensing/New-DependencyInventory.ps1`. It restores the solution, reads `obj/project.assets.json` for every target framework and RID of the projects above, enriches each resolved package with its `.nuspec` license metadata, classifies runtime assets as `shipped-runtime`, build-only dependencies of shipped projects as `shipped-build` (not redistributed), and other dependencies as `test-only` or `developer-tool`, then writes `artifacts/dependency-inventory.json` (git-ignored). It flags packages whose license is missing, ambiguous, URL-only, not on the assessed allow-list, or that require license acceptance, and exits with code 3 under `-FailOnReview`.

  ```powershell
  powershell -File scripts\licensing\New-DependencyInventory.ps1 -Configuration Release
  ```

  `powershell.exe` (Windows PowerShell 5.1) is the supported host and is installed on every supported Windows
  build machine; `pwsh -File ...` works too when PowerShell 7 is present, but it is not a prerequisite.

  Keep project references separate from NuGet packages. Determine redistribution from the published payload, not review flag counts. NuGet acceptance metadata does not itself prohibit redistribution. Resolve transitive versions from a fresh inventory. `WinRT.Runtime.dll` is the redistributed CsWinRT runtime asset, not `Microsoft.Windows.CsWinRT.dll`.
- Publish profiles, project properties and `scripts/package-playnite-plugin.ps1` were read to determine what each artifact actually contains. Trimming, single-file settings and `ExcludeAssets` change the shipped set, so the checklist below also requires inspecting an actual publish/MSIX layout.

### Redistributed runtime dependencies — Command Palette extension

| Package | Version | Declared license (source) | Role in the artifact | Assessment |
| --- | --- | --- | --- | --- |
| Microsoft.CommandPalette.Extensions | 0.12.260812002 | MIT (`licenseExpression`; © Microsoft Corporation) | SDK/toolkit assemblies and the native `Microsoft.CommandPalette.Extensions.dll` used at runtime. The inspection verifies the package's `.winmd` against package source and attributes every SDK payload file to this package through `PlayniteCmdPal.deps.json` | Compatible. Ship the MIT notice. |
| Microsoft.Windows.CsWinRT | 2.3.1 | MIT (`LICENSE`; © Microsoft Corporation); `requireLicenseAcceptance=false` | C#/WinRT projection/build support. `Microsoft.Windows.CsWinRT.dll` is not in either inspected publish output; `WinRT.Runtime.dll` is, and the resolved assets identify it as a runtime/compile asset of this package (`lib/net8.0/WinRT.Runtime.dll`). The inspection compares it byte-for-byte with the restored package source | MIT terms identified. Keep the MIT notice where required for distributed material covered by this package. |
| Shmuelie.WinRTServer | 2.2.1 | MIT (`licenseExpression`; © 2022 Shmueli Englard); no dependencies | Out-of-process WinRT/COM server used to host the extension; `Shmuelie.WinRTServer.dll` is present in both inspected publish directories and matches the restored package source byte-for-byte | MIT terms identified. The NuGet acceptance flag is not, by itself, a redistribution prohibition. Include the MIT notice. |
| Microsoft.Windows.SDK.NET.Ref | 10.0.26100.84 | Microsoft Windows SDK license (`licenseUrl` → `https://aka.ms/WinSDKLicenseURL`); not an OSI license | .NET 8 asset group used by the `net10.0-windows10.0.26100.0` application. The release inspection must confirm that the projection DLL is unchanged from package source in each MSIX | **Selected.** The relevant `lib/net8.0` paths are enumerated by Microsoft's REDIST list; trimming and ReadyToRun are disabled to preserve the files. Channel-specific downstream terms remain a public-release review item. |
| .NET runtime (`Microsoft.NETCore.App.Runtime.win-x64` / `win-arm64`, implicit) | resolved by the .NET 10 SDK at publish time | On Windows, the .NET Library License; embedded components listed in the runtime pack's `THIRD-PARTY-NOTICES.TXT` (@ .NET Foundation and Contributors) | Self-contained runtime | **Obligation** — ship the runtime's third-party notices and the license reference; see open item 3. |

The inventory generator reads declared license metadata from each package’s `.nuspec`. Review missing, ambiguous, and URL-only license metadata and changes in acceptance flags. Re-run it when the dependency graph changes.

Project-authored MIT assemblies (`PlayniteCmdPal.dll`/`.exe`, `PlayniteCmdPal.Core.dll`, `PlayniteCmdPal.Playnite.dll`, `PlayniteCmdPal.Snapshot.dll`) require the project `LICENSE` text. Four files in `PlayniteCmdPal/` are derived from the Microsoft PowerToys extension template and carry Microsoft MIT headers; the retained notice is `third-party/Microsoft-PowerToys-LICENSE.txt`.

### Redistributed components — Playnite bridge plugin (`.pext`)

| Component | Version | License (source) | Role | Assessment |
| --- | --- | --- | --- | --- |
| PlayniteCmdPal.PlaynitePlugin, PlayniteCmdPal.Snapshot | repository version | MIT (root `LICENSE`) | Plugin module and snapshot serializer | Ship the project license text. |
| PlayniteSDK | 6.20.0 | MIT (`license` URL; © Josef Nemec) | Compile-only (`ExcludeAssets="runtime"`); Playnite supplies the SDK at run time | Not redistributed. No notice obligation; recorded for completeness. |
| .NET Framework 4.6.2 | OS component | Microsoft .NET Framework terms | Host runtime (Playnite and Windows provide it) | Not redistributed by this project. |

No other third-party runtime assemblies are expected in the `.pext`; `scripts/package-playnite-plugin.ps1` already fails when an unexpected `System.Text.Json.dll` appears, and now also fails when `THIRD-PARTY-NOTICES.md` is missing.

### Build-time and test-only dependencies

None of these are present in either artifact; they are recorded so build and test tooling is not mistaken for redistributed code.

| Package | Version | License | Notes |
| --- | --- | --- | --- |
| Microsoft.Windows.SDK.BuildTools.MSIX | 1.7.261119100 | Microsoft SDK license terms (`sdk_license.txt`) | `PrivateAssets=all`; generates the MSIX. The MSIX tooling itself is not part of the package payload. |
| Microsoft.NETFramework.ReferenceAssemblies (and `.net462` and other TFM variants) | 1.0.3 | Nuspec supplies a Microsoft .NET repository license URL, not a local license expression/file | `PrivateAssets=all`; build-only reference assemblies; no matching files found in either inspected publish directory. |
| Microsoft.NET.Test.Sdk, Microsoft.TestPlatform.TestHost, Microsoft.TestPlatform.ObjectModel, Microsoft.CodeCoverage | SDK pin 18.13.0; resolve transitive versions from the fresh inventory | MIT | Test host and coverage tooling. |
| xunit, xunit.core, xunit.assert, xunit.extensibility.core, xunit.extensibility.execution | 2.9.3 | Apache-2.0 | Test framework. |
| xunit.analyzers | 1.18.0 | Apache-2.0 | Transitive of `xunit`; Roslyn analyzer only, with no runtime asset. |
| xunit.abstractions | 2.0.3 | Nuspec supplies the xUnit license URL, not a local license expression/file | Transitive of `xunit.extensibility.*`; test-only and no matching file found in either inspected publish directory. |
| xunit.runner.visualstudio | 4.0.2 | Apache-2.0 | Runner; `PrivateAssets=all`, not published. |
| Newtonsoft.Json | `>= 13.0.1` (resolved at restore) | MIT | Transitive of the test host on `netcoreapp3.1`+; test-only. |
| System.Reflection.Metadata | `>= 1.6.0` (resolved at restore) | MIT | Transitive of `Microsoft.TestPlatform.ObjectModel`; test-only. |
| NETStandard.Library | 1.6.1 | MIT | Appears only in legacy `netstandard1.1`/`net1.0` dependency groups; not selected for `net10.0` tests, and redistributed with the .NET runtime anyway. |

Verify the CsWinRT 2.3.1 MIT license file SHA-256 `9906940F61B1F0B533FA7D99BAF55178B2808FBE113EA51DFBFAD8572CCD5F2B`. A changed package ID, version, filename or hash requires manual review. Include the MIT grant and copyright in the third-party notices.

Review flags by package and role, not by a fixed count from an earlier inventory. `Microsoft.NETFramework.ReferenceAssemblies` 1.0.3 provides build-only reference assemblies; `Microsoft.Windows.SDK.BuildTools.MSIX` 1.7.261119100 generates MSIX packages; and `xunit.abstractions` is test-only. Verify their resolved metadata and confirm no BuildTools, ReferenceAssemblies, xUnit, or test-platform files appear in the current MSIX and `.pext` payloads. Review the build-only SDK package's `sdk_license.txt` as a build-tool licence assessment, not as a redistributed runtime component. Keep review flags visible with a verified disposition or explicit hold; distinguish redistributed runtime review from build-only and test-only metadata review.

No Apache-2.0 assembly is redistributed, so no Apache-2.0 notice is required in the artifacts. If a test project is ever published, add the Apache-2.0 license text and any upstream `NOTICE`.

### Notices, attribution and redistribution obligations

Verify the following obligations against both MSIX packages and the PEXT.

| Obligation | Where satisfied |
| --- | --- |
| MIT notice and copyright for the Command Palette SDK, C#/WinRT, `Shmuelie.WinRTServer` and PowerToys template material | `third-party/THIRD-PARTY-NOTICES.md` (MIT text plus one copyright line per component) and `third-party/Microsoft-PowerToys-LICENSE.txt`, both copied into the extension build/publish output and `.pext` publish output by the project files |
| Project MIT notice | Root `LICENSE` is copied into both MSIX and PEXT payloads and retained with GitHub Release assets |
| .NET runtime third-party notices | `CopyDotNetRuntimeThirdPartyNotices` copies the exact restored runtime pack's `THIRD-PARTY-NOTICES.TXT` to `dotnet-runtime-THIRD-PARTY-NOTICES.txt` in self-contained publish output; verify the file against its restored source in both final MSIX archives |
| Windows SDK projections | Microsoft's official [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist) has a dedicated `Microsoft.Windows.SDK.NET.Ref` entry and permits the listed package files to be redistributed unmodified as a NuGet package or as part of a program enabling WinRT API calls. The selected stable package is `10.0.26100.84` and contains the explicitly listed `net8.0` asset group. Verify `Microsoft.Windows.SDK.NET.dll` against its package-source hash in both MSIX payloads on every release; release trimming and ReadyToRun are disabled. See the package audit above. Channel-specific downstream terms and indemnification remain public-release review items. |
| Source-availability offers / reciprocal licenses | None identified. No dependency uses GPL, LGPL, AGPL, SSPL, EUPL, MPL or similar terms; the only non-OSI component is the Microsoft Windows SDK license |
| Trademark and artwork permissions | `third-party/THIRD-PARTY-NOTICES.md` records that no trademark rights are granted and that `PlayniteCmdPal/Assets/` holds original artwork only |

### Open items requiring maintainer or qualified legal review

1. **Windows SDK redistribution.** Confirm the selected REDIST paths and unmodified files. For each channel, review significant primary functionality, downstream terms, copyright notices, and Microsoft indemnification and defence conditions. Review build-tool licence terms and escalate uncertainty to the maintainer or qualified counsel. Individual written Microsoft confirmation is not an engineering prerequisite for the selected path.

2. **Runtime acceptance.** Test the exact final artifacts on a clean Windows 11 x64 environment: Command Palette discovery and activation, PEXT install and catalog refresh, search and launch, upgrade and state retention, uninstall and data preservation, and recovery. Record unverified environments. ARM64 install smoke tests do not establish ARM64 host activation.

3. **Runtime notices.** Compare each RID’s published notice with its own restored runtime pack. Inspect both final MSIX archives for `dotnet-runtime-THIRD-PARTY-NOTICES.txt`, `LICENSE`, `THIRD-PARTY-NOTICES.md`, and `Microsoft-PowerToys-LICENSE.txt`. Reference the .NET Library License in release notes.

4. **Dependency inventory and publish-payload verification.** Regenerate the inventory, review flags, inspect both MSIX packages and the PEXT, verify the matching CsWinRT license and notices, and confirm that no build or test tools ship.
5. **Signing and approval.** Test signatures must match the manifest Publisher; keep private keys out of evidence artifacts. Verify the signature and trust of exact public artifacts for each channel. Partner Center validation and Store certification apply to each Store submission; approve the exact artifacts before publishing.
### Audit limitations

- Preserve inventory JSON and its hash in the evidence bundle. CI packaging does not validate host activation, x64 VM lifecycle, Store certification, or production signing.
- Package metadata can change between versions; every dependency upgrade requires re-running the generator and revisiting this section.
- This document is not legal advice. Escalate open items to the maintainer and, where warranted, to qualified counsel before distributing public binaries.

## Assets and artwork

- The seven checked-in `PlayniteCmdPal/Assets/` PNGs are original PlayniteCmdPal artwork (a custom gamepad/command-prompt mark and wordmark) generated for this project. They do not include Playnite or Microsoft logos, nor PowerToys extension template artwork. Do not add third-party logos, trademarks or artwork without permission, and review any future asset individually.
- Third-party icons or media fetched at run time are not redistributed by this repository; if that changes, extend `third-party/THIRD-PARTY-NOTICES.md` and this section.

## Package identity and signing

Keep Publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70` and package identity `werdscopez7347.PlayniteforCommandPalette` synchronized in the project and manifest. Match the release version and `scripts/release/release_expectations.json`. Test signing must match the Publisher but is not a production identity. See [MSIX signing](MSIX-SIGNING.md).

## Before each public release

1. Review Windows SDK downstream terms, copyright, indemnification, and build-tool licensing for each channel. Obtain required permission and do not ship unverified artwork or code. Regenerate the inventory and run preflight and strict inspection.
2. Regenerate and review the dependency inventory, even when only project references change. Record its hash and review dispositions in the evidence bundle for the exact artifacts.
3. Apply the versioning, release-channel, release-notes and changelog policy above.
4. Confirm the Partner Center Product ID/listing and final display metadata. The CI test signer validates that the manifest Publisher is correct, but it is not a production publisher certificate; the Store signing/certification path must be completed. Confirm artifact contents and required third-party notices for each distribution channel, including `THIRD-PARTY-NOTICES.md`, `Microsoft-PowerToys-LICENSE.txt`, the project `LICENSE`, and the .NET runtime notices.
5. Complete Windows build, deployment, integration, lifecycle, and security checks for the final artifacts. Record unverified limits and obtain maintainer approval before publishing.
