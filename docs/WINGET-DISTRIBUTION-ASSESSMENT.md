# WinGet distribution assessment (deferred)

**Current decision (2026-12-02): Defer further WinGet work for now.** Microsoft Store remains the primary installation channel. The community manifest PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) is already open and remains under upstream review; its review timeline does not block the independently submitted Store-only Gallery contribution [#247](https://github.com/microsoft/CmdPal-Extensions/pull/247).

This is a scheduling decision, not a finding that WinGet or MSIX is incompatible with PlayniteCmdPal. The manifest and signature-verification evidence below remains valid, but clean-environment lifecycle/registration validation is still outstanding. Do not describe WinGet as published or fully validated. Resume WERD-92 when the maintainer chooses to continue that distribution channel.

## Scope

This assessment concerns a WinGet Community Repository manifest that downloads and installs the Command Palette MSIX. It does not assess using the WinGet `msstore` source to discover/install an application already published in Microsoft Store; that is a different distribution route.

## Current release evidence

- Microsoft Store product ID `9NJHQ2QW93NK` is live: [Playnite for Command Palette](https://apps.microsoft.com/detail/9NJHQ2QW93NK).
- GitHub Release [v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9) publishes the x64 and ARM64 MSIX packages under the standard architecture filenames, separate `_test-signed.msix` CI alternatives, the Playnite companion `.pext`, and `SHA256SUMS`.
- The release notes identify the standard x64 and ARM64 assets as Microsoft Store-signed and recommend them for direct downloads. The `_test-signed.msix` alternatives are explicitly not trusted by Windows by default and must not be used in a WinGet manifest.
- The Store promotion workflow downloads packages for Store product ID `9NJHQ2QW93NK`, checks package identity/version/architecture and the presence of the embedded signature, promotes them to the standard filenames, and verifies uploaded asset digests against the local files.
- Release API SHA-256 digests currently recorded for the standard installers:

| Architecture | Installer SHA-256 | Embedded `AppxSignature.p7x` SHA-256 | Windows signature verification |
|---|---|---|---|
| x64 | `f28ac2ce9a7fe05d4bdc76d62d8403bf0dfeacb5aea56aa37325d5eecf6a1478` | `17bab54e8d2d58557c642052d540382bce819b6036327a41ae596c9edcfbc76b` | Passed with Windows SDK `signtool verify /pa /all /v` |
| ARM64 | `4753284b7c43432519b5c26c88dc3897d9b1680c6b470acb86e8676c8a812ac4` | `dc004e2021e84c332f4ead5be4cb8e0183c84ab8b73b267573d7a7161a828571` | Passed with Windows SDK `signtool verify /pa /all /v` |

**Verification record (2026-12-01):** Both standard release assets were downloaded to the maintainer's Windows 11 x64 laptop. Locally recomputed installer hashes exactly match the GitHub Release API digests above. Both MSIX files passed `signtool verify /pa /all /v` with zero warnings and zero errors, without importing the CI test certificate. Both signature chains terminate at Microsoft Root Certificate Authority 2011 through Microsoft Marketplace CA; both signatures carry verified timestamps. Package inspection confirmed identity `werdscopez7347.PlayniteforCommandPalette`, publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, version `0.0.9.0`, and the expected x64/arm64 architecture.

The hashes above are now independently verified and are the values used by the draft WinGet installer manifest. WinGet v1.29.380 `winget hash --msix` independently reproduced both `InstallerSha256` and `SignatureSha256` values exactly. This host-level verification does not substitute for clean-VM WinGet lifecycle testing.

## Package and installation model

- The Command Palette extension is an MSIX-packaged, out-of-process COM server declared with `com:ExeServer`; it is not an unpackaged Win32 app and does not use `InprocServer32`.
- The package identity is `werdscopez7347.PlayniteforCommandPalette`, publisher `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, package version `0.0.9.0`, and supported architectures x64 and ARM64.
- The release `.msixupload` is a Partner Center submission container, not an installable package. Never use it as a WinGet `InstallerUrl`.
- The Playnite companion `.pext` is a separate Playnite plugin and is not part of the MSIX. WinGet installation of the MSIX alone will not install the companion; documentation must state that users still need to install the PEXT separately.
- The app registers a packaged out-of-process COM server and Command Palette app extension. WinGet's ability to install MSIX does not by itself prove that installation, upgrade, uninstall, and extension discovery behave correctly.

## WinGet requirements

Current Microsoft community repository policy and schema guidance establish that:

1. MSIX is a supported community installer type.
2. Community MSIX submissions must be signed. `SignatureSha256` is recommended for MSIX and represents the SHA-256 of the embedded `AppxSignature.p7x`; the installer itself also requires its own `InstallerSha256`.
3. Community submissions use the multi-file manifest format: version, default-locale, and installer manifests. The manifest must use a unique package identifier and exact versioned HTTPS installer URLs.
4. Community installers must complete without requiring user interaction. A syntactically valid manifest does not prove the real install behavior meets this policy.
5. The manifest must pass the current `winget validate` tooling and the upstream repository's automated installer and policy validation.

References:
- [WinGet community repository policies](https://github.com/microsoft/winget-pkgs/blob/master/doc/Policies.md)
- [WinGet MSIX installer schema](https://github.com/microsoft/winget-pkgs/blob/master/doc/manifest/schema/1.28.0/installer.md)
- [WinGet community repository validation](https://github.com/microsoft/winget-pkgs/blob/master/doc/Validation.md)
- [Create your package manifest](https://learn.microsoft.com/en-us/windows/package-manager/package/manifest)
- [Submit your manifest to the repository](https://learn.microsoft.com/en-us/windows/package-manager/package/repository)

## Compatibility assessment

| Requirement | Current evidence | Result |
|---|---|---|
| MSIX installer type | Official community policy lists MSIX as supported | Compatible |
| Versioned public URLs | GitHub Release v0.0.9 provides separate x64 and ARM64 MSIX assets | Available |
| Installer hashes | Both files were downloaded and their hashes independently recomputed on Windows; values match GitHub Release API digests | Verified |
| Production signature | Both standard assets passed `signtool verify /pa /all /v` with Microsoft Marketplace chains and verified timestamps, without importing the CI test certificate | Verified |
| Embedded signature hash | SHA-256 of each embedded `AppxSignature.p7x` extracted and recorded in the staged installer manifest | Verified |
| Architecture metadata | Package supports x64 and ARM64 | Known |
| Silent/noninteractive install | No WinGet lifecycle test has yet established this for the packaged COM extension | Outstanding |
| Upgrade/uninstall/registration | No WinGet-specific clean-environment evidence yet | Outstanding |
| Companion PEXT | Separate required Playnite plugin | Must be documented as a separate install |
| Package identifier | Candidate `Werdscopez7347.PlayniteCmdPal`; no existing entry found in local WinGet source search or GitHub code search | Selected; upstream uniqueness check remains authoritative |

## Draft manifest

A project-side multi-file manifest is staged at [packaging/winget](../packaging/winget/README.md):

`packaging/winget/manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.9.0/`

The candidate identifier is `Werdscopez7347.PlayniteCmdPal`. A GitHub code search and local `winget search` against the default community source found no existing entry for this package; the upstream repository's package/identifier checks remain authoritative.

The three manifests use schema 1.28.0 and include:
- version `0.0.9.0`, matching the MSIX identity version;
- en-US publisher and package metadata, including the `windows-commandpalette-extension` tag;
- architecture-specific x64 and ARM64 MSIX URLs;
- independently verified `InstallerSha256` and embedded `SignatureSha256` values;
- explicit disclosure that the Playnite companion PEXT is a separate installation.

**Local validation:** Windows Package Manager v1.29.380 ran `winget validate --manifest <manifest-directory> --disable-interactivity` against the three-file draft. Result: `Manifest validation succeeded.` No warnings were reported after adding the required schema headers. This validates schema and local manifest structure only; it does not prove installation behavior or upstream acceptance.

## Implementation plan and validation gates

WERD-92 now owns the complete implementation and validation work:

1. [x] Select candidate package identifier and finalize publisher, package name, license, descriptions, homepage, support URL, and release notes metadata. The identifier search is preliminary until upstream validation.
2. [x] Download the standard Store-signed x64 and ARM64 MSIX files from v0.0.9. Recompute both installer hashes, verify signatures with Windows SDK `signtool` without importing the CI test certificate, and calculate each embedded signature hash.
3. [x] Author the multi-file manifest with `InstallerType: msix`, architecture-specific URLs and hashes, and the `windows-commandpalette-extension` tag.
4. [x] Run `winget validate` with WinGet v1.29.380 and schema 1.28.0; local validation succeeded without warnings.
5. [ ] (Deferred) On clean Windows x64 and ARM64 environments where available, test install, upgrade from the prior release, uninstall, reinstall/recovery, and Command Palette extension discovery. Record exact OS, WinGet, PowerToys, architecture, commands, and outcomes. Do not claim ARM64 coverage without an ARM64 environment.
6. [x] Document that the companion PEXT remains a separate prerequisite and that WinGet installs only the MSIX extension.
7. [x] Submit the locally validated manifest to `microsoft/winget-pkgs` in [PR #493772](https://github.com/microsoft/winget-pkgs/pull/493772). Upstream validation/review is pending; this does not replace the deferred clean-environment lifecycle tests.

Do not submit an unvalidated manifest or describe the extension as fully installed when the companion PEXT is absent.

## Distribution decision

**Defer further WinGet implementation and lifecycle work under WERD-92; keep Microsoft Store as the primary installation channel.** The v0.0.9 standard x64 and ARM64 packages have verified Microsoft Marketplace signatures and hashes, and the three-file manifest passes local validation. Upstream PR #493772 remains open. Clean-environment WinGet lifecycle/registration tests and upstream repository review remain outstanding; resume this work separately when scheduled.

Do not work around the packaged out-of-process COM architecture by wrapping it in Inno Setup or another unrelated EXE installer. The community manifest should target the actual MSIX packages.
