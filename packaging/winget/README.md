# WinGet manifest staging

This directory contains the project-side staging copy of the multi-file WinGet community manifest for PlayniteCmdPal v0.0.9.0.

- Package identifier: `Werdscopez7347.PlayniteCmdPal`
- Package version: `0.0.9.0` (MSIX identity version)
- Installer type: `msix`
- Architectures: x64 and ARM64
- Source assets: the standard Microsoft Store-signed MSIX files in GitHub Release [v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9)
- Companion dependency: `PlayniteCmdPalBridge.pext` is not included in the MSIX and must be installed separately in Playnite.

## Validate locally

Run from the repository root with Windows Package Manager installed:

```powershell
winget validate --manifest .\packaging\winget\manifests\w\Werdscopez7347\PlayniteCmdPal\0.0.9.0
```

The current draft was validated with WinGet v1.29.380 and manifest schema 1.28.0. This schema check is not a substitute for clean-environment installation testing or the upstream repository's validation pipeline.

## Upstream submission layout

Copy the three YAML files in the version directory to the matching path in `microsoft/winget-pkgs`:

```text
manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.9.0/
```

The upstream PR must contain only this one package version's three manifest files. Do not include project documentation or application source changes in the upstream PR.

## Updating for a release

For every new release, update the package version and all three manifest files together. Use immutable version-specific MSIX URLs. Recompute `InstallerSha256` from the downloaded MSIX and `SignatureSha256` from its embedded `AppxSignature.p7x`; verify the Windows signature chain before updating the manifest. Never point WinGet at `.msixupload` or `_test-signed.msix` assets.

WinGet installs the Command Palette MSIX only. The companion PEXT remains a separate Playnite installation step and must be explained to users in package metadata and release documentation.
