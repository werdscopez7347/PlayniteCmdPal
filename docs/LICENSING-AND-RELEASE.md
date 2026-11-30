# Licensing and release readiness

PlayniteCmdPal-authored material is licensed under the MIT License; see the root [LICENSE](../LICENSE). This grant applies to project-authored material, not automatically to third-party code, template files, trademarks, artwork, SDKs or dependencies. Preserve all applicable third-party notices and comply with each component's terms. This inventory is not a legal opinion and does not certify compliance.


## Selected Windows SDK projection package

**Package decision (2026-11-08):** use stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84` and preserve its two redistributed projection DLLs byte-for-byte. The application remains targeted at `net10.0-windows10.0.26100.0`; NuGet resolves the package's `lib/net8.0` assets as compatible with .NET 10. The .84 asset group matches the framework path explicitly enumerated by Microsoft's [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist). The .87 package was not selected because its `lib/net9.0` asset group is not expressly enumerated in that list.

Package SHA-256: `2EFF36ACCB9D76466D36E27E7199D375C662818D2C1376E65125D48BA4BD1C96`. The archive contains five `lib/net8.0` files, 91 WinMD files, one analyzer and two data files. Its NuGet signature verification succeeded on Windows with `dotnet nuget verify --all` (exit code 0).

### Exact SDK projection files in the MSIX

Release publishing disables both trimming and ReadyToRun. The following package-source files are present unchanged in both x64 and ARM64 MSIX payloads:

| File | Package source / x64 / ARM64 |
| --- | --- |
| `Microsoft.Windows.SDK.NET.dll` | 27,196,448 bytes; file version 10.0.26100.82; SHA-256 `CFF6F50D9E25D5C8148EE47C0860B1E13D5826448C52C6FE677577D051C5A48F` |
| `WinRT.Runtime.dll` | supplied by `Microsoft.Windows.CsWinRT` 2.3.1; the release inspection compares it byte-for-byte with the restored package source and records the observed size and SHA-256 in the evidence bundle |

**Refreshed 2026-11-19** for the `0.0.8.0` release candidates. The package graph moved to
`Microsoft.Windows.CsWinRT` 2.3.1 (which supplies `WinRT.Runtime.dll`), `Shmuelie.WinRTServer` 2.2.1,
`Microsoft.CommandPalette.Extensions` 0.12.260812002 and `Microsoft.Windows.SDK.BuildTools.MSIX` 1.7.261102100.
The recorded `Microsoft.Windows.SDK.NET.dll` values remain current because the SDK package is still
`10.0.26100.84`. `scripts/release/release_tool.py inspect` re-compares every shipped dependency assembly
byte-for-byte with its restored package source on each release run and records the observed SHA-256 in
`artifacts/release/<version>/`, so assembly hashes live in that evidence bundle rather than in this table.
The dependency inventory regenerated for the same run has SHA-256
`037F3AD90E51D062C4C50BEB6310862542AA6FB1722440CC11EEB4FFA13CC853`.

The `Microsoft.Windows.SDK.NET.dll` hash above matches the package-source file exactly in both architectures.
Earlier unsigned .84 candidate MSIX hashes, superseded by the signed `0.0.8.0` packages: x64 `66DBDD4B3BE147331E29809FE94D553625611B3C5B4C3F84B6F1B61DFA4A99B8` (43,857,942 bytes); ARM64 `DC53C85E3FE166703D3C445796C6098BBD03DE0683DB50CBB3F050005D97883C` (42,470,759 bytes). Both packages contain the project `LICENSE`, `THIRD-PARTY-NOTICES.md`, `dotnet-runtime-THIRD-PARTY-NOTICES.txt`, and `Microsoft-PowerToys-LICENSE.txt`.

The package's other SDK files (including the XAML projection, WinMD files, analyzer and data files) are not included in the MSIX. The Command Palette SDK WinMD is from its separate dependency.

### Build and test evidence

The earlier isolated .84 build and 341-test run are historical (2026-11-08) and are superseded by the current PR #50 release-candidate pipeline. The selected candidate run [46244048482](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46244048482) used .NET SDK 10.0.404, built and signed x64 and ARM64 MSIX packages with an ephemeral test certificate matching the manifest Publisher, and passed 29 strict inspection checks per architecture with zero warnings or failures. It also created the Partner Center upload container and companion PEXT; the ARM64 Windows runner installed, verified and uninstalled the ARM64 package. The current evidence and hashes are in [RELEASE-PACKAGING.md](RELEASE-PACKAGING.md). This does not replace the x64 VM lifecycle and Command Palette host-activation retest, and the CI certificate is not a production publisher identity.

### SDK licence and redistribution conditions

The downloaded SDK licence RTF SHA-256 is `DD07EB178E00C6BBA4148457FC00FF77CD4887EB521D504186FE59C9EC8BBE62`. Its extracted text and Microsoft's maintained plain-text copy at [microsoft/win32metadata](https://github.com/microsoft/win32metadata/blob/main/licenses/sdk_license.txt) both identify EULA ID `WIN10SDK.RTM.AUG_2018_en-US`. A normalized token comparison produced 4,307 tokens on each side with an exact sequence match after normalizing whitespace, bullets and hyperlink markup.

The REDIST entry explicitly lists the relevant `lib/net8.0` projection files and permits listed files to be distributed unmodified as a NuGet package or as part of a WinRT-enabled program. This implementation uses those listed assets and preserves the two SDK DLLs unmodified. **Individual written Microsoft confirmation is not an engineering prerequisite for this selected package path.** This is an engineering interpretation of the published REDIST list, not a legal opinion or a claim that every distribution-channel obligation has been satisfied.

The Windows SDK licence §2.a also includes conditions concerning significant primary functionality, unmodified files, downstream distributor/end-user terms at least as protective as the SDK agreement, copyright notices, and Microsoft indemnification/defence obligations. The following public terms were reviewed as context: [Windows SDK licence](https://learn.microsoft.com/en-us/legal/windows-sdk/license), [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist), [Microsoft Store App Developer Agreement v8.10](https://cdn-dynmedia-1.microsoft.com/is/content/microsoftcorp/microsoft/store/documents/legal/ada/fy26/MS.Store.ADAv8.10.EN.US.pdf), [WinGet manifest schema 1.28.0](https://github.com/microsoft/winget-pkgs/blob/master/doc/manifest/schema/1.28.0/singleton.md), and [GitHub Terms of Service](https://docs.github.com/en/site-policy/github-terms/github-terms-of-service).

- **Microsoft Store:** the publisher remains responsible for third-party licence compliance; the Store agreement's EULA/SALT and indemnity provisions still need to be assessed as part of release readiness.
- **GitHub Releases:** release downloads do not natively enforce a separate SDK end-user agreement. Do not assume the project MIT licence or notices alone satisfy downstream SDK terms.
- **WinGet:** manifest agreements can request acceptance, subject to the community repository's agreement-body restrictions and the publisher's verification status.

No independent legal opinion has been obtained. This engineering decision removes the unlisted `net9.0` asset-path ambiguity and the transformed-file issue from the selected package configuration; it does not certify legal compliance for Store, GitHub Releases or WinGet. Keep those channel-specific obligations in the public-release checklist. No public binary is approved by this change alone.

## Selected project license

The maintainer selected **MIT** for PlayniteCmdPal-authored material. The license permits use, modification and redistribution, including proprietary use, provided the copyright and license notices are retained. It does not include an express patent grant. Contributions submitted to this repository are intended to be offered under the same MIT terms; contributors must ensure they have the right to submit their contributions and must preserve third-party notices and restrictions.

The project license does not relicense Microsoft PowerToys template material or any other third-party component. A future companion Playnite plugin and its dependencies must be reviewed for their own licensing and distribution requirements.

## Initial release policy

- **Versioning:** use Semantic Versioning for public releases. While pre-1.0, use 0.y.z: increment z for backward-compatible fixes and small improvements, and increment y for incompatible changes or meaningful new functionality that changes the public contract. Treat 1.0.0 as the first stable public contract. Keep the MSIX four-part version synchronized with the release version using a documented mapping (for example, 1.2.3 to 1.2.3.0).
- **Release channel:** Microsoft Store is the primary MSIX install source. GitHub Releases carry the x64 and ARM64 MSIX packages, companion PEXT, a SHA256SUMS manifest covering all three binaries, release notes and source links from a version tag on `main`. The GitHub MSIX files retain the ephemeral CI test signature and are not trusted by Windows by default; this is not a production signing identity. The Command Palette Gallery initially lists the verified Store source only. WinGet is deferred until its direct-download trust and packaged COM installation requirements are separately validated. Do not publish until the release checklist below is satisfied.
- **Release notes:** use the GitHub Release description as the authoritative changelog for each release. Include version/date, user-visible changes, fixes, known issues, supported PowerToys/Windows/Playnite versions, the Store install link, PEXT installation/upgrade instructions, breaking changes, checksums and the third-party notices statement described under [Notices and attribution](#notices-attribution-and-redistribution-obligations).
- **Standalone changelog:** defer a checked-in CHANGELOG.md while releases are infrequent; revisit if release history becomes difficult to scan or consumers need an offline changelog.
- **Pre-releases:** label preview builds as GitHub pre-releases and use SemVer prerelease identifiers (for example, 0.3.0-preview.1). Do not present previews as stable releases.

## Dependency and redistribution audit

Audit date: 2026-11-29, package graph refreshed 2026-11-29 for the `0.0.8.0` release candidate. This section records an evidence-based inventory of every direct and transitive NuGet dependency in the solution, what each one contributes to a release artifact, and the resulting obligations. Items that could not be settled from package metadata are listed as open review items; nothing here is legal advice or certification.

### What a release consists of

| Artifact | Project | Target framework | Publishing | Contents |
| --- | --- | --- | --- | --- |
| Command Palette extension (MSIX) | `PlayniteCmdPal/PlayniteCmdPal.csproj` | `net10.0-windows10.0.26100.0` | `SelfContained=true`, `PublishTrimmed=false`, `PublishReadyToRun=false` for both RIDs, per `Properties/PublishProfiles/win-x64.pubxml` and `win-arm64.pubxml` | Application assemblies, Command Palette SDK, C#/WinRT projection support, `Shmuelie.WinRTServer`, Windows SDK projections, .NET runtime, original artwork |
| Playnite catalog bridge plugin (`.pext`) | `PlayniteCmdPal.PlaynitePlugin/PlayniteCmdPal.PlaynitePlugin.csproj` | `net462`, `AnyCPU` | `dotnet publish` then `.zip` → `.pext` (`scripts/package-playnite-plugin.ps1`) | Plugin module, `PlayniteCmdPal.Snapshot.dll`, `extension.yaml`, notices. The Playnite SDK is compile-only (`ExcludeAssets="runtime"`) and is supplied by Playnite |

`PlayniteCmdPal.Core`, `PlayniteCmdPal.Snapshot` and `PlayniteCmdPal.Playnite` are project-authored (MIT) libraries that are compiled into those artifacts. Test projects and `tools/CatalogVerifier` are development-only and are not distributed.

### Method and evidence

- Package identity, pinned versions and dependency edges: `Directory.Packages.props`, project `PackageReference`/`ExcludeAssets`/`PrivateAssets` items, and NuGet package metadata (`.nuspec` license element, `licenseUrl`, `requireLicenseAcceptance`, dependency groups) read through the NuGet catalog and package pages on 2026-10-31. Licenses were taken from the packages' declared metadata, not from repository names or package titles.
- Redistribution terms for the .NET runtime: [dotnet/core license-information](https://github.com/dotnet/core/blob/main/license-information.md), which states that runtime packs and self-contained deployments are product distributions licensed on Windows under the [.NET Library License](https://dotnet.microsoft.com/dotnet_library_license.htm), and that their bundled components are listed in the runtime pack's `THIRD-PARTY-NOTICES.TXT`.
- Reproducible inventory generator: `scripts/licensing/New-DependencyInventory.ps1`. It restores the solution, reads `obj/project.assets.json` for every target framework and RID of the projects above, enriches each resolved package with its `.nuspec` license metadata, classifies runtime assets as `shipped-runtime`, build-only dependencies of shipped projects as `shipped-build` (not redistributed), and other dependencies as `test-only` or `developer-tool`, then writes `artifacts/dependency-inventory.json` (git-ignored). It flags packages whose license is missing, ambiguous, URL-only, not on the assessed allow-list, or that require license acceptance, and exits with code 3 under `-FailOnReview`.

  ```powershell
  powershell -File scripts\licensing\New-DependencyInventory.ps1 -Configuration Release
  ```

  `powershell.exe` (Windows PowerShell 5.1) is the supported host and is installed on every supported Windows
  build machine; `pwsh -File ...` works too when PowerShell 7 is present, but it is not a prerequisite.

  The initial generator run was executed on the supported Windows build machine with Windows PowerShell 5.1 after a successful Release restore on 2026-11-01. Its baseline output was `artifacts/dependency-inventory.json` (git-ignored), SHA-256: `C90B5B2E1E286D1967BEF3740208D2571CD7565E0E296EAF5B524B60EA2C48E2`; it classified 7 packages as shipped-runtime, 4 as shipped-build, 13 as test-only, and reported 13 review flags. That baseline incorrectly treated three project references as NuGet packages and treated NuGet's `requireLicenseAcceptance` metadata as an automatic redistribution review. The generator has now been corrected to record project references separately and to report the acceptance flag without automatically treating it as a redistribution restriction. Re-run it on Windows before relying on updated counts or a new hash. Package-level evidence collected on 2026-11-01: CsWinRT 2.2.0 declares MIT in its package license file and has `requireLicenseAcceptance=false`; WinRTServer 2.1.1 includes its MIT license (copyright 2022 Shmueli Englard) and declares `requireLicenseAcceptance=true`; the MSIX BuildTools package contains Microsoft Windows SDK license terms; the ReferenceAssemblies and xunit.abstractions packages expose license URLs rather than local license files. A corrected Windows PowerShell 5.1 inventory run on 2026-11-05 classified 4 packages as shipped-runtime, 4 as shipped-build, 13 as test-only, 0 as developer-tool and 0 as unclassified; it reported 5 review flags, 4 in the shipped classifications. The generated inventory JSON SHA-256 for this run is `A32B318636DC6AC98974524DBD014F5C915C80E967281FC50C5A5C86F51F174C`. The `0.0.8.0` release run regenerated the inventory after the package upgrades; that run's JSON SHA-256 is `037F3AD90E51D062C4C50BEB6310862542AA6FB1722440CC11EEB4FFA13CC853`, and its classification summary and review flags are recorded with the evidence bundle rather than restated here. The review flag count is an audit queue, not a count of binaries redistributed: the actual publish scan found no BuildTools, ReferenceAssemblies or xUnit/test-platform files in either RID output. It found `Shmuelie.WinRTServer.dll` and the three project-owned assemblies in both RIDs. A subsequent explicit scan found `WinRT.Runtime.dll` and `Microsoft.Windows.SDK.NET.dll` in both RIDs. The resolved `PlayniteCmdPal/obj/project.assets.json` confirms `WinRT.Runtime.dll` is a runtime and compile asset of `Microsoft.Windows.CsWinRT` (`lib/net8.0/WinRT.Runtime.dll`), now at 2.3.1; the package's own `Microsoft.Windows.CsWinRT.dll` is not the redistributed runtime assembly. The Windows SDK projection package selected by the distribution decision is stable `Microsoft.Windows.SDK.NET.Ref` 10.0.26100.84. Its `lib/net8.0` assets are listed by Microsoft's REDIST entry, and the SDK-derived projection DLL is preserved byte-for-byte in x64 and ARM64 MSIX builds with trimming and ReadyToRun disabled. Exact package, DLL and MSIX hashes are recorded under **Selected Windows SDK projection package** above. This is an engineering implementation decision, not a legal opinion; channel-specific downstream terms remain part of release readiness. Transitive dependencies reached only through version ranges (for example `System.Reflection.Metadata >= 1.6.0`, `Newtonsoft.Json >= 13.0.1`) resolve to whatever NuGet selects at restore time; those resolved versions must come from the regenerated inventory.
- Publish profiles, project properties and `scripts/package-playnite-plugin.ps1` were read to determine what each artifact actually contains. Trimming, single-file settings and `ExcludeAssets` change the shipped set, so the checklist below also requires inspecting an actual publish/MSIX layout.

### Redistributed runtime dependencies — Command Palette extension

| Package | Version | Declared license (source) | Role in the artifact | Assessment |
| --- | --- | --- | --- | --- |
| Microsoft.CommandPalette.Extensions | 0.12.260812002 | MIT (`licenseExpression`; © Microsoft Corporation) | SDK/toolkit assemblies and the native `Microsoft.CommandPalette.Extensions.dll` used at runtime. The inspection verifies the package's `.winmd` against package source and attributes every SDK payload file to this package through `PlayniteCmdPal.deps.json` | Compatible. Ship the MIT notice. |
| Microsoft.Windows.CsWinRT | 2.3.1 | MIT (`LICENSE`; © Microsoft Corporation); `requireLicenseAcceptance=false` | C#/WinRT projection/build support. `Microsoft.Windows.CsWinRT.dll` is not in either inspected publish output; `WinRT.Runtime.dll` is, and the resolved assets identify it as a runtime/compile asset of this package (`lib/net8.0/WinRT.Runtime.dll`). The inspection compares it byte-for-byte with the restored package source | MIT terms identified. Keep the MIT notice where required for distributed material covered by this package. |
| Shmuelie.WinRTServer | 2.2.1 | MIT (`licenseExpression`; © 2022 Shmueli Englard); no dependencies | Out-of-process WinRT/COM server used to host the extension; `Shmuelie.WinRTServer.dll` is present in both inspected publish directories and matches the restored package source byte-for-byte | MIT terms identified. The NuGet acceptance flag is not, by itself, a redistribution prohibition. Include the MIT notice. |
| Microsoft.Windows.SDK.NET.Ref | 10.0.26100.84 | Microsoft Windows SDK license (`licenseUrl` → `https://aka.ms/WinSDKLicenseURL`); not an OSI license | .NET 8 asset group used by the `net10.0-windows10.0.26100.0` application. The inspected stable `.nupkg` contains 104 entries, including `lib/net8.0` assets and 91 WinMD files. The redistributed SDK projection DLL is byte-identical to package source in x64 and ARM64 MSIX payloads | **Selected.** The relevant `lib/net8.0` paths are enumerated by Microsoft's REDIST list; trimming and ReadyToRun are disabled to preserve the files. Channel-specific downstream terms remain a public-release review item. |
| .NET runtime (`Microsoft.NETCore.App.Runtime.win-x64` / `win-arm64`, implicit) | resolved by the .NET 10 SDK at publish time | On Windows, the .NET Library License; embedded components listed in the runtime pack's `THIRD-PARTY-NOTICES.TXT` (@ .NET Foundation and Contributors) | Self-contained runtime | **Obligation** — ship the runtime's third-party notices and the license reference; see open item 3. |

Declared-license values in both tables were read from package metadata on 2026-10-31 and carried forward through the
2026-11-19 version refresh. The inventory generator re-reads each package's `.nuspec` license metadata on every run and
flags anything missing, ambiguous, URL-only or newly gated by an acceptance flag, so re-run it and revisit these rows
when a package version changes.

Project-authored MIT assemblies (`PlayniteCmdPal.dll`/`.exe`, `PlayniteCmdPal.Core.dll`, `PlayniteCmdPal.Playnite.dll`, `PlayniteCmdPal.Snapshot.dll`) require the project `LICENSE` text. Four files in `PlayniteCmdPal/` are derived from the Microsoft PowerToys extension template and carry Microsoft MIT headers; the retained notice is `third-party/Microsoft-PowerToys-LICENSE.txt`.

### Redistributed components — Playnite bridge plugin (`.pext`)

| Component | Version | License (source) | Role | Assessment |
| --- | --- | --- | --- | --- |
| PlayniteCmdPal.PlaynitePlugin, PlayniteCmdPal.Snapshot | repository version | MIT (root `LICENSE`) | Plugin module and snapshot serializer | Ship the project license text. |
| PlayniteSDK | 6.18.0 | MIT (`license` URL; © Josef Nemec) | Compile-only (`ExcludeAssets="runtime"`); Playnite supplies the SDK at run time | Not redistributed. No notice obligation; recorded for completeness. |
| .NET Framework 4.6.2 | OS component | Microsoft .NET Framework terms | Host runtime (Playnite and Windows provide it) | Not redistributed by this project. |

No other third-party runtime assemblies are expected in the `.pext`; `scripts/package-playnite-plugin.ps1` already fails when an unexpected `System.Text.Json.dll` appears, and now also fails when `THIRD-PARTY-NOTICES.md` is missing.

### Build-time and test-only dependencies

None of these are present in either artifact; they are recorded so build and test tooling is not mistaken for redistributed code.

| Package | Version | License | Notes |
| --- | --- | --- | --- |
| Microsoft.Windows.SDK.BuildTools.MSIX | 1.7.261102100 | Microsoft SDK license terms (`sdk_license.txt`) | `PrivateAssets=all`; generates the MSIX. The MSIX tooling itself is not part of the package payload. |
| Microsoft.NETFramework.ReferenceAssemblies (and `.net462` and other TFM variants) | 1.0.3 | Nuspec supplies a Microsoft .NET repository license URL, not a local license expression/file | `PrivateAssets=all`; build-only reference assemblies; no matching files found in either inspected publish directory. |
| Microsoft.NET.Test.Sdk, Microsoft.TestPlatform.TestHost, Microsoft.TestPlatform.ObjectModel, Microsoft.CodeCoverage | 18.12.0 | MIT | Test host and coverage tooling. |
| xunit, xunit.core, xunit.assert, xunit.extensibility.core, xunit.extensibility.execution | 2.9.3 | Apache-2.0 | Test framework. |
| xunit.analyzers | 1.18.0 | Apache-2.0 | Transitive of `xunit`; Roslyn analyzer only, with no runtime asset. |
| xunit.abstractions | 2.0.3 | Nuspec supplies the xUnit license URL, not a local license expression/file | Transitive of `xunit.extensibility.*`; test-only and no matching file found in either inspected publish directory. |
| xunit.runner.visualstudio | 4.0.1 | Apache-2.0 | Runner; `PrivateAssets=all`, not published. |
| Newtonsoft.Json | `>= 13.0.1` (resolved at restore) | MIT | Transitive of the test host on `netcoreapp3.1`+; test-only. |
| System.Reflection.Metadata | `>= 1.6.0` (resolved at restore) | MIT | Transitive of `Microsoft.TestPlatform.ObjectModel`; test-only. |
| NETStandard.Library | 1.6.1 | MIT | Appears only in legacy `netstandard1.1`/`net1.0` dependency groups; not selected for `net10.0` tests, and redistributed with the .NET runtime anyway. |

**Fresh release-candidate inventory (2026-11-29):** candidate run 46244048482 generated inventory JSON SHA-256 `472FEE0B357DD78C8DAD1E6619F7401E88F8CA07CCC57ADB2E40C256035FBBDD`; the clean Windows restore on the build machine resolved 4 `shipped-runtime`, 4 `shipped-build`, 12 `test-only`, 0 `developer-tool`, and 0 `unclassified` packages. Four metadata flags remain, but **zero are on redistributed runtime dependencies**. The exact `Microsoft.Windows.CsWinRT` 2.3.1 package `LICENSE` file was inspected as MIT and SHA-256 verified as `9906940F61B1F0B533FA7D99BAF55178B2808FBE113EA51DFBFAD8572CCD5F2B`; the same MIT grant and Microsoft copyright are reproduced in `third-party/THIRD-PARTY-NOTICES.md`. The inventory generator clears this one package only when its package ID, version, license filename, and file hash all match; a changed file returns it to manual review.

The four remaining flags are scoped as follows: the two `Microsoft.NETFramework.ReferenceAssemblies` 1.0.3 entries are build-only reference assemblies; `Microsoft.Windows.SDK.BuildTools.MSIX` 1.7.261102100 is the build tool used to generate MSIX packages; and `xunit.abstractions` 2.0.3 is test-only. The MSIX and `.pext` artifact inspections found no matching BuildTools, ReferenceAssemblies, xUnit, or test-platform files. The build-only SDK package's `sdk_license.txt` remains in the review queue as a build-tool licence assessment, not as a redistributed runtime component. These flags remain visible rather than being silently waived; the release gate now distinguishes redistributed runtime review from build-only and test-only metadata review.

No Apache-2.0 assembly is redistributed, so no Apache-2.0 notice is required in the artifacts. If a test project is ever published, add the Apache-2.0 license text and any upstream `NOTICE`.

### Declared central versions with no package reference

Six previously declared but unreferenced central package versions were removed from `Directory.Packages.props`; the remaining central entries correspond to package references in the project files.

### Notices, attribution and redistribution obligations

The obligations identified above are handled as follows. The current PR #50 candidate run 46244048482 inspected the x64/ARM64 MSIX and PEXT payloads; see open items 3 and 4 and the current [release candidate record](RELEASE-PACKAGING.md#latest-release-candidate--2026-11-29-pr-50).

| Obligation | Where satisfied |
| --- | --- |
| MIT notice and copyright for the Command Palette SDK, C#/WinRT, `Shmuelie.WinRTServer` and PowerToys template material | `third-party/THIRD-PARTY-NOTICES.md` (MIT text plus one copyright line per component) and `third-party/Microsoft-PowerToys-LICENSE.txt`, both copied into the extension build/publish output and `.pext` publish output by the project files |
| Project MIT notice | Root `LICENSE` is copied into both MSIX and PEXT payloads and retained with GitHub Release assets |
| .NET runtime third-party notices | `CopyDotNetRuntimeThirdPartyNotices` copies the exact restored runtime pack's `THIRD-PARTY-NOTICES.TXT` to `dotnet-runtime-THIRD-PARTY-NOTICES.txt` in self-contained publish output; both RIDs and their MSIX archives were verified on Windows |
| Windows SDK projections | Microsoft's official [Windows SDK REDIST.TXT](https://learn.microsoft.com/en-us/legal/windows-sdk/redist) has a dedicated `Microsoft.Windows.SDK.NET.Ref` entry and permits the listed package files to be redistributed unmodified as a NuGet package or as part of a program enabling WinRT API calls. The selected stable package is `10.0.26100.84` and contains the explicitly listed `net8.0` asset group. The SDK-derived projection DLL (`Microsoft.Windows.SDK.NET.dll`) present in both x64 and ARM64 MSIX payloads matches its package-source hash exactly, and the release inspection re-checks it on every run; release trimming and ReadyToRun are disabled. See the package audit above. Channel-specific downstream terms and indemnification remain public-release review items. |
| Source-availability offers / reciprocal licenses | None identified. No dependency uses GPL, LGPL, AGPL, SSPL, EUPL, MPL or similar terms; the only non-OSI component is the Microsoft Windows SDK license |
| Trademark and artwork permissions | `third-party/THIRD-PARTY-NOTICES.md` records that no trademark rights are granted and that `PlayniteCmdPal/Assets/` holds original artwork only |

### Open items requiring maintainer or qualified legal review

1. **Windows SDK projection package.** The project pins stable `Microsoft.Windows.SDK.NET.Ref 10.0.26100.84`, keeps the application on `.NET 10`, and sets `PublishTrimmed=false` and `PublishReadyToRun=false` for x64 and ARM64. The package uses `lib/net8.0`, a framework path explicitly enumerated in Microsoft's [Windows SDK REDIST list](https://learn.microsoft.com/en-us/legal/windows-sdk/redist). The SDK-derived projection DLL in the tested MSIX payloads matches its package-source SHA-256 exactly; `WinRT.Runtime.dll` ships from `Microsoft.Windows.CsWinRT` 2.3.1 and is likewise compared against its package source by the release inspection. See **Selected Windows SDK projection package** above for package, DLL and MSIX hashes, signature verification, build and test evidence. Individual written Microsoft confirmation is not required for this selected engineering path. This does not claim a legal opinion or waive the Windows SDK licence's downstream-terms, copyright and indemnification conditions; review those conditions for each public distribution channel before release.

2. **Branch validation and runtime acceptance.** PR #50's Windows CI and release-candidate run 46244048482 passed; both signed test packages passed strict inspection, and the ARM64 Windows runner installed/verified/uninstalled the ARM64 package. The x64 package still requires exact-candidate testing in the existing Windows 11 VM: Command Palette discovery, PEXT/catalog integration, search/launch, upgrade/state retention, uninstall/data preservation and recovery. ARM64 Command Palette host activation is not covered by the runner smoke test.

3. **.NET runtime notices — x64 and ARM64 MSIX payloads verified.** The filesystem-publish notice files for both RIDs match their respective restored runtime-pack notice files (SHA-256 `6D15E10A101C6BFFF2AB4429ED061BF76C456FC4B23AD6B03E0D0F8377148A21`). The maintainer rebuilt both architecture MSIX packages after adding the exact runtime-pack notice directly to `AppxPackagePayload`. Direct archive inspection confirmed `dotnet-runtime-THIRD-PARTY-NOTICES.txt` is present in both packages, alongside the project `LICENSE`, `THIRD-PARTY-NOTICES.md` and `Microsoft-PowerToys-LICENSE.txt`. The runtime-notice packaging defect is resolved for the inspected builds. Release notes must still reference the .NET Library License.

4. **Dependency inventory and publish-payload verification — current candidate evidence recorded.** The selected run 46244048482 regenerated the inventory with SHA-256 `472FEE0B357DD78C8DAD1E6619F7401E88F8CA07CCC57ADB2E40C256035FBBDD`: 4 shipped-runtime, 4 shipped-build, 12 test-only, 0 developer-tool and 0 unclassified packages. Four metadata review flags remain (3 build-only, 1 test-only); **zero redistributed runtime dependencies have an open review flag**. The exact CsWinRT 2.3.1 MIT license file is verified by package ID/version/file hash and included in the third-party notices. Both MSIX and the PEXT were inspected; no BuildTools, ReferenceAssemblies, xUnit or test-platform files are present in the payload. Historical 2026-11-05 and 2026-11-19 counts/hashes are retained as history, not current release evidence.



5. **Package signing, installation and activation — current CI signer validated; x64 VM retest pending.** The manifest Publisher is `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`. Candidate run 46244048482 creates an ephemeral test certificate with that exact subject, signs both architectures and verifies their signature chains; only the public certificate is included in the artifact, and the private key is not uploaded. The ARM64 Windows runner installed, verified and uninstalled the ARM64 package. This is not production signing: the Store applies production signing after certification. The exact x64 candidate still requires installation and Command Palette/lifecycle validation in the Windows 11 VM. The historical local test certificate with subject `CN=PlayniteCmdPal` does not validate the current publisher identity.

**Release-gate summary:** the project selects the stable .84 package whose relevant `net8.0` assets are enumerated by REDIST and preserves the two shipped projection DLLs unmodified. Individual Microsoft confirmation is not an engineering prerequisite for this path. The current CI candidate has zero redistributed-runtime inventory flags, verified runtime notices, and matching-publisher test signatures for both architectures. This is not a legal opinion: downstream terms, copyright and indemnification conditions still require channel-specific review before public distribution. x64 VM lifecycle/Command Palette activation, Partner Center product/listing confirmation, Store certification and explicit maintainer GO remain separate release gates.

The Windows SDK package choice and the byte-preserving publish configuration are implemented on the branch that made the decision; the targeting-pack migration was not modified. These changes do not authorize public binary distribution.
### Audit limitations

- The inventory JSON remains git-ignored in the repository, but the current CI candidate artifact includes the generated JSON and its SHA-256. PR #50 CI now runs release preflight, x64/ARM64 publish and MSIX packaging, signature verification, strict inspection, Store upload packaging and PEXT packaging; the ARM64 Windows runner also installs/verifies/uninstalls the ARM64 package. CI does not validate PowerToys Command Palette activation, x64 VM lifecycle, Store certification or production signing. Historical .84/2026-11-05 package hashes are superseded by the current candidate record in [RELEASE-PACKAGING.md](RELEASE-PACKAGING.md).
- Package metadata can change between versions; every dependency upgrade requires re-running the generator and revisiting this section.
- This document is not legal advice. Escalate open items to the maintainer and, where warranted, to qualified counsel before the first public binary release.

## Assets and artwork

- The seven checked-in `PlayniteCmdPal/Assets/` PNGs are original PlayniteCmdPal artwork (a custom gamepad/command-prompt mark and wordmark) generated for this project. They do not include Playnite or Microsoft logos, nor PowerToys extension template artwork. Do not add third-party logos, trademarks or artwork without permission, and review any future asset individually.
- Third-party icons or media fetched at run time are not redistributed by this repository; if that changes, extend `third-party/THIRD-PARTY-NOTICES.md` and this section.

## Package identity and signing

`PlayniteCmdPal/PlayniteCmdPal.csproj` and `PlayniteCmdPal/Package.appxmanifest` both configure the package Publisher as `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, with package identity `werdscopez7347.PlayniteforCommandPalette`. The previously documented local test certificate used subject `CN=PlayniteCmdPal`; that test does not validate the current publisher identity. PR #50 candidate run 46244048482 creates an ephemeral test certificate whose subject matches the configured Publisher, signs both architectures and verifies their signature chains; the ARM64 runner install/verify/uninstall smoke test passed. The exact x64 candidate still requires installation and Command Palette/lifecycle validation in the Windows 11 VM. This CI certificate is not a production publisher identity; the Store applies production signing after certification. The production signing path is documented in [MSIX signing](MSIX-SIGNING.md). Public distribution must use a publisher identity the distributor controls. The package version is `0.0.8.0` and must stay synchronized with the selected release version and `scripts/release/release_expectations.json`.

## Before the first public release

1. Complete the Windows SDK downstream-terms, copyright and indemnification review for each distribution channel, and the remaining build-tool licence assessment. The .84 REDIST asset path and runtime notices are technically verified; no redistributed-runtime inventory flags are currently open. Obtain permission where needed; do not ship unverified third-party artwork or code. CI regenerates the inventory and runs release preflight/build/strict inspection on every candidate; see the [release candidate record](RELEASE-PACKAGING.md#latest-release-candidate--2026-11-29-pr-50).
2. Re-run and review the dependency inventory whenever package versions or project references change. The current candidate inventory and hash are recorded above and in `RELEASE-PACKAGING.md`.
3. Apply the versioning, release-channel, release-notes and changelog policy above.
4. Confirm the Partner Center Product ID/listing and final display metadata. The CI test signer validates that the manifest Publisher is correct, but it is not a production publisher certificate; the Store signing/certification path must be completed. Confirm artifact contents and required third-party notices for each distribution channel, including `THIRD-PARTY-NOTICES.md`, `Microsoft-PowerToys-LICENSE.txt`, the project `LICENSE`, and the .NET runtime notices.
5. Complete the Windows build, deployment, integration and security checks tracked by the project; do not describe the template as a verified release.
