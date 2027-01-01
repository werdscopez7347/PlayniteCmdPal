# Support and validation matrix

[Microsoft Store](https://apps.microsoft.com/detail/9NJHQ2QW93NK) is the primary installation channel. The published [v0.0.10 GitHub release](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.10) provides the Store-signed x64 and ARM64 MSIX downloads and the separate Playnite companion PEXT. The WinGet community manifest was accepted in [PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191), and the Gallery WinGet source merged in [PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283). A maintainer-reported local WinGet installation smoke test succeeded; clean-machine, upgrade, uninstall, and installed-host lifecycle coverage remain unverified. See [WinGet distribution](WINGET-DISTRIBUTION-ASSESSMENT.md).

Declared requirements, package checks, and desktop runtime validation are separate. The test environment below is not a list of minimum versions.

## Declared requirements

| Component | Requirement | Notes |
|---|---|---|
| Windows | Windows 10 version 2004, build 19041 or later in the MSIX manifest | This is the package minimum, not a Windows 10 runtime support claim. Microsoft documents Windows 11 for Command Palette; Windows 10 desktop runtime behavior has not been independently validated. |
| PowerToys | Microsoft PowerToys with Command Palette enabled | The versions used for testing do not establish a minimum version. |
| Playnite | Playnite desktop application with the companion bridge enabled | Install `PlayniteCmdPalBridge.pext` separately in Playnite and restart it. The MSIX does not install the PEXT. |
| .NET for the MSIX | No separate .NET installation expected | The MSIX carries its .NET runtime. |
| .NET Framework for the PEXT | .NET Framework 4.6.2-compatible host | Playnite/Windows supplies the framework. The project does not redistribute it. |

## Validation scope

| Scope | Evidence | Limits |
|---|---|---|
| x64 desktop lifecycle | Clean installation, first launch, in-place upgrade/state retention, uninstall/data preservation, and recovery were exercised on a disposable Windows 11 Pro 26H2 x64 VM (build 26300.9974, PowerToys 0.102.3101, Playnite 10.65) using test-signed MSIX packages. | This is local package behavior, not validation of Store-managed updates, Store rollback, or WinGet lifecycle behavior. |
| x64 Playnite integration | Real-library search and retention of the Playnite library and bridge were observed on the same VM. | Not every game was launched. Repeat bridge installation, refresh, search, and actual launch against the exact release candidate. |
| ARM64 packaging | ARM64 packages have passed archive inspection; the release-candidate workflow includes test-signed ARM64 installation, architecture verification, and uninstall. | A workflow step or archived package is not proof of desktop COM activation, extension discovery, or Command Palette/Playnite integration on ARM64. Those installed-host checks remain unverified. |
| Windows developer setup | Windows build/test automation has been exercised independently; the suites use synthetic data. | Does not establish completion of clean contributor deployment, installed-host discovery, bridge refresh, or real-library launch. See [Testing](TESTING.md). |
| Production distribution | The Store listing is live. The standard published v0.0.10 MSIX assets use verified Microsoft Marketplace signatures. | Store update behavior and WinGet lifecycle/registration are not established by package signing or availability. The separate CI test-signed files are not trusted by Windows by default. |

## Known limitations and release claims

- A transient duplicate Playnite discovery entry has appeared even with a single MSIX registration. Fully exiting and reopening PowerToys cleared it in the observed case; the root cause is unknown. Use the [duplicate-entry diagnostic](CMDPAL-SEARCH-SMOKE-TEST.md#6-diagnose-duplicate-extension-entries) rather than treating the symptom as fixed.
- Do not claim Windows 10 desktop runtime support or ARM64 desktop integration validation without exercising those environments. Report the tested OS, architecture, package, and application versions.
- Inspect and hash current builds, and repeat the required lifecycle and integration checks for the exact candidate before making new support claims. See the [release packaging gates](RELEASE-PACKAGING.md).
