# WinGet distribution

The WinGet community manifest for **Werdscopez7347.PlayniteCmdPal** was merged in [microsoft/winget-pkgs PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191). The accepted manifest is version **0.0.10.0** and installs the Microsoft Store-signed x64 or ARM64 MSIX from [GitHub Release v0.0.10](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.10).

Microsoft Store remains the primary installation channel. WinGet is an additional community-repository source.

Install with:

```powershell
winget install --id Werdscopez7347.PlayniteCmdPal --exact
```

The MSIX installs the Command Palette extension only. Users must separately install [PlayniteCmdPalBridge.pext](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext) in Playnite and restart Playnite before the extension can access their library.

The upstream PR passed Microsoft’s manifest validation and was merged. The maintainer has also confirmed that a local WinGet installation works. The local test environment's OS build and architecture were not recorded here, and this does **not** establish clean-machine installation, upgrade, uninstall, or installed-host lifecycle coverage on x64 and ARM64. Those checks remain outstanding.

## Installer and trust model

- Package identifier: `Werdscopez7347.PlayniteCmdPal`.
- Package identity: `werdscopez7347.PlayniteforCommandPalette`.
- Publisher: `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`.
- Package family name: `werdscopez7347.PlayniteforCommandPalette_h6xahvfhevryj`.
- Manifest version: `0.0.10.0`, with x64 and ARM64 installers.
- Installer type: `msix`; minimum OS version: `10.0.19041.0`.
- The manifest points to the standard Microsoft Store-signed MSIX files in GitHub Release v0.0.10. It does not use the `_test-signed.msix` files.
- WinGet installs only the MSIX. The PEXT is a separate Playnite installation.
- The GitHub-hosted package does not use Store-managed delivery or Store-managed updates. WinGet handles discovery and package updates through the community source.

## Verify release assets

Download the exact architecture-specific assets from the intended [published release](https://github.com/werdscopez7347/PlayniteCmdPal/releases). Compare installer hashes with that release's `SHA256SUMS` and remote asset digests. Verify signatures without importing the CI test certificate.

```powershell
signtool verify /pa /all /v <package.msix>
winget hash --msix <package.msix>
```

Check the production certificate chain, timestamp, package identity, publisher, version, and architecture. Recompute installer and embedded signature hashes for every new release; never copy values from an older release. Signature and digest checks do not establish WinGet installation, registration, or lifecycle behavior.

## Manifest requirements

The upstream manifest uses the multi-file format (version, default locale, and installer), `InstallerType: msix`, exact versioned HTTPS URLs, `InstallerSha256` for each package, and `SignatureSha256` for each embedded `AppxSignature.p7x`. The locale manifest includes the `windows-commandpalette-extension` tag and explains that the companion PEXT is installed separately.

The project-side staging copy is under:

```text
packaging/winget/manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.10.0/
```

Validate the staged manifests from the repository root:

```powershell
winget validate --manifest .\packaging\winget\manifests\w\Werdscopez7347\PlayniteCmdPal\0.0.10.0 --disable-interactivity
```

The local validation command checks the manifest format. It does not replace upstream validation or clean-machine install tests.

## Installation and lifecycle checks still required

- Confirm the package is indexed by the local WinGet source: `winget search --id Werdscopez7347.PlayniteCmdPal --exact`.
- On clean Windows x64 and ARM64 environments, test noninteractive install, upgrade from the previous release, uninstall, reinstall/recovery, and Command Palette discovery and activation. Record exact OS, WinGet, PowerToys, architecture, commands, and outcomes. Do not claim ARM64 coverage unless the test runs on ARM64.
- Verify uninstall removes only what the MSIX owns and leaves the separate Playnite plugin and library intact.
- Do not promise rollback by manually installing a lower version; use a corrected higher-version package and validate forward recovery.
- Verify the Command Palette Gallery catalog and installed host after the WinGet install-source update is merged upstream.

## References

- [Merged WinGet manifest PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191)
- [WinGet community repository policies](https://github.com/microsoft/winget-pkgs/blob/master/doc/Policies.md)
- [WinGet MSIX installer schema](https://github.com/microsoft/winget-pkgs/blob/master/doc/manifest/schema/1.28.0/installer.md)
- [WinGet community repository validation](https://github.com/microsoft/winget-pkgs/blob/master/doc/Validation.md)
- [Create your package manifest](https://learn.microsoft.com/en-us/windows/package-manager/package/manifest)
- [Submit your manifest to the repository](https://learn.microsoft.com/en-us/windows/package-manager/package/repository)