# Support and validation matrix

**Last reviewed:** 2026-11-29  
**Release status:** Not yet approved for public distribution.

This document distinguishes declared package requirements from environments actually exercised. A version appearing in the tested column is evidence of a test environment, not necessarily the minimum supported version.

## Declared requirements

| Component | Declared requirement | Notes |
|---|---|---|
| Windows | Windows 10 version 2004, build 19041 or later | Package target minimum from the project/manifest. Windows 10 runtime behavior has not been independently validated. |
| PowerToys | Microsoft PowerToys with Command Palette enabled | The tested baseline below is not a declared minimum version. |
| Playnite | Playnite desktop application | The PlayniteCmdPalBridge companion plugin must also be installed separately in Playnite. |
| .NET for the MSIX app | No separate .NET installation expected | The Command Palette MSIX is self-contained and carries its .NET runtime. |
| .NET Framework for the companion plugin | .NET Framework 4.6.2-compatible host | Playnite/Windows supplies the framework; the project does not redistribute it. |

## Runtime validation evidence

| Area | Environment | Result | Limitations |
|---|---|---|---|
| Clean MSIX install and first launch | Windows 11 Pro 26H2, build 26300.9974, x64; PowerToys 0.102.3101; Playnite 10.65 | Passed on the disposable WERD-82 VM with the 0.0.8.0 test-signed x64 package | Test certificate only; not Store certification. |
| In-place upgrade and state retention | Same WERD-82 VM and versions | Passed from 0.0.7.0 to 0.0.8.0 | Playnite library and package-local state were checked; the Playnite database was not hashed while held open by Playnite. |
| Uninstall and data preservation | Same WERD-82 VM and versions | Passed | Package registration/package-local data were removed; Playnite library and bridge plugin remained. |
| Forward recovery and local lower-version install | Same WERD-82 VM and versions | Passed using a test-signed 0.0.9.0 recovery package and local PowerShell deployment | Does not establish Microsoft Store rollback or WinGet upgrade/rollback behavior. |
| Real-library integration | Same WERD-82 VM; Playnite library scope corrected to 47 games | Search and retained library/bridge state verified | Does not claim that every individual game was launched. |
| Windows developer setup and CI | Windows 11 environment; Visual Studio 2026 Community 18.12.1; .NET SDK 10.0.404; Python 3.13.17; PowerToys 0.101.2362.0; Playnite 10.65 | Automated restore/build/test evidence recorded in WERD-69 and PR #44 | WERD-69's latest issue comment still lists installed-host deployment/discovery, bridge installation/catalog refresh, and real-library search/launch checks for reconciliation. |
| x64 package inspection | Windows release build machine; 0.0.8.0 | Historical signed package passed strict inspection | Hash is superseded after PR #43 changed shipped third-party notices. Rebuild current source. |
| ARM64 package inspection | Windows release build machine; 0.0.8.0 | Historical ARM64 MSIX passed strict archive inspection | ARM64 installation and runtime activation have not yet been demonstrated. Rebuild current source and perform ARM64 runtime validation before claiming ARM64 support. |

## Architecture support

- **x64:** clean-VM installation, first launch, upgrade, uninstall, recovery, and search integration have been exercised.
- **ARM64:** a package was previously built and passed strict archive inspection. Runtime installation, COM activation, and Command Palette integration remain unverified. Do not describe ARM64 as runtime-validated until those checks pass on an ARM64 Windows environment.

## Known behavior and limitations

- A transient duplicate Playnite discovery entry was observed after some fresh installs. It disappeared after fully exiting and reopening PowerToys/Command Palette; package registration itself was verified as a single registration. Its root cause has not been established. Do not claim it is fixed; track it separately.
- Store certification, Store-managed production signing, and Microsoft Store upgrade behavior have not yet been tested.
- WinGet installation, upgrade, uninstall, and rollback have not been validated. WinGet is not part of the initial Store-first release until the packaged out-of-process COM installation and direct-download trust model are verified.
- The companion Playnite bridge plugin is a separate PEXT artifact. Users must install it in Playnite and restart Playnite; installing the MSIX alone does not install the bridge plugin.

## Release support claims

Until the remaining release gates pass, public-facing material should state only that x64 was exercised on the Windows 11/PowerToys/Playnite versions listed above, that Windows 10 build 19041 is the declared package minimum but is not runtime-tested, and that ARM64 package inspection is not ARM64 runtime validation.
