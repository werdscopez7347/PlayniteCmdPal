# WinGet manifest staging

This directory contains the project-side staging copy of the WinGet community manifest for PlayniteCmdPal.

- Package identifier: `Werdscopez7347.PlayniteCmdPal`
- Accepted package version: `0.0.10.0` (MSIX identity version)
- Published manifest: [Werdscopez7347.PlayniteCmdPal 0.0.10.0](https://github.com/microsoft/winget-pkgs/tree/master/manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.10.0)
- Installer type: `msix`
- Architectures: x64 and ARM64
- Source assets: the standard Microsoft Store-signed MSIX files in GitHub Release [v0.0.10](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.10)
- Companion dependency: `PlayniteCmdPalBridge.pext` is not included in the MSIX and must be installed separately in Playnite.

## Install

```powershell
winget install --id Werdscopez7347.PlayniteCmdPal --exact
```

## Validate locally

Run from the repository root with Windows Package Manager installed:

```powershell
winget validate --manifest .\packaging\winget\manifests\w\Werdscopez7347\PlayniteCmdPal\0.0.10.0 --disable-interactivity
```

The published manifest passed Microsoft's validation pipeline. Local schema validation is not a substitute for clean-environment installation, upgrade, uninstall, or installed-host lifecycle testing.

## Upstream manifest layout

The accepted manifest is stored in `microsoft/winget-pkgs` under:

```text
manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.10.0/
```

The project-side directory mirrors the three upstream YAML files. Do not include project documentation or application source changes in the upstream WinGet manifest PR.

## Updating for a release

For every new release, add a new version directory and update all three manifest files together. Use immutable version-specific MSIX URLs. Recompute `InstallerSha256` from each downloaded MSIX and `SignatureSha256` from its embedded `AppxSignature.p7x`; verify the Windows signature chain before submitting. Never point WinGet at `.msixupload` or `_test-signed.msix` assets.

WinGet installs the Command Palette MSIX only. The companion PEXT remains a separate Playnite installation step and must be explained in package metadata and release documentation.