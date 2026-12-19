# WinGet distribution assessment

[Microsoft Store](https://apps.microsoft.com/detail/9NJHQ2QW93NK) is the primary installation channel. The WinGet community manifest [PR #493772](https://github.com/microsoft/winget-pkgs/pull/493772) is pending upstream review; clean-environment installation and lifecycle testing remains incomplete. Do not describe the package as available from WinGet or fully tested. The [Store-only Gallery submission](gallery/README.md) does not depend on WinGet acceptance.

This assessment covers the WinGet Community Repository route, which downloads and installs the MSIX directly. It does not cover the separate WinGet `msstore` source.

## Installer and trust model

- The extension is a self-contained MSIX with a packaged, out-of-process COM server (`com:ExeServer`). Use the actual MSIX packages. Do not wrap them in Inno Setup or switch to an unpackaged or `InprocServer32` design for WinGet.
- Package identity: `werdscopez7347.PlayniteforCommandPalette`. Publisher: `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`. Published package version: `0.0.9.0`, with x64 and ARM64 assets.
- Use the standard Microsoft Store-signed MSIX filenames from [GitHub Release v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9). Never use the `_test-signed.msix` files, which Windows does not trust by default. Store submissions use the two architecture-specific `.msix` files individually; no combined upload container is generated.
- The release also contains `PlayniteCmdPalBridge.pext` and `SHA256SUMS`. WinGet installs only the MSIX. Users must install the PEXT separately in Playnite and restart it before the extension can use their library.
- The Store promotion workflow checks identity, version, architecture, and the presence of an embedded signature before promoting the standard filenames. It verifies the uploaded installer digests against the local files. See the [GitHub Release workflow](GITHUB-RELEASE-WORKFLOW.md).

## Verify each release asset

Download the exact architecture-specific Store-signed assets from the intended [published release](https://github.com/werdscopez7347/PlayniteCmdPal/releases). Compare installer hashes with that release's `SHA256SUMS` and remote asset digests. On Windows, verify signatures without importing the CI test certificate.

```powershell
signtool verify /pa /all /v <package.msix>
winget hash --msix <package.msix>
```

Check the production certificate chain, timestamp, package identity, publisher, version, and architecture. Use the newly computed installer and embedded signature hashes in the manifest; never copy values from an older release. Record results with the manifest PR. Signature and digest checks do not establish WinGet installation, registration, or lifecycle behavior.


## Manifest requirements

1. Use the multi-file manifest format (version, default locale, and installer) with `InstallerType: msix`, a unique package identifier, and exact, versioned HTTPS installer URLs per architecture.
2. Use signed MSIX packages. Record `InstallerSha256` for each installer and the recommended `SignatureSha256` for its embedded `AppxSignature.p7x`. Recompute both for new release assets rather than reusing earlier digests.
3. Include the `windows-commandpalette-extension` tag and state that the companion PEXT is a separate installation.
4. The installation must not require user interaction. Schema validation is not proof of this. Do not submit an unvalidated manifest.
5. Run `winget validate` and obtain upstream automated installer and policy validation. A local pass does not establish upstream acceptance.

The [staged project manifest](../packaging/winget/README.md) is under `packaging/winget/manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.9.0/`. Its candidate ID is `Werdscopez7347.PlayniteCmdPal`; confirm upstream uniqueness and revalidate after every change.

```powershell
winget validate --manifest <manifest-directory> --disable-interactivity
```

## Remaining gates

- On clean Windows x64 and ARM64 environments, confirm noninteractive install, upgrade from the previous release, uninstall, reinstall/recovery, and Command Palette discovery and activation. Record exact OS, WinGet, PowerToys, architecture, commands, and outcomes. Do not claim ARM64 coverage unless the test runs on ARM64.
- Verify that uninstall removes only what the MSIX owns and leaves the separate Playnite plugin and library intact. Do not promise rollback by manually installing a lower version; follow the [release packaging gates](RELEASE-PACKAGING.md) for forward recovery.
- Address upstream validation/review in [PR #493772](https://github.com/microsoft/winget-pkgs/pull/493772). Do not advertise community-source availability until the manifest is merged and the package is discoverable from that source. Upstream review does not replace clean-environment lifecycle testing.

## References

- [WinGet community repository policies](https://github.com/microsoft/winget-pkgs/blob/master/doc/Policies.md)
- [WinGet MSIX installer schema](https://github.com/microsoft/winget-pkgs/blob/master/doc/manifest/schema/1.28.0/installer.md)
- [WinGet community repository validation](https://github.com/microsoft/winget-pkgs/blob/master/doc/Validation.md)
- [Create your package manifest](https://learn.microsoft.com/en-us/windows/package-manager/package/manifest)
- [Submit your manifest to the repository](https://learn.microsoft.com/en-us/windows/package-manager/package/repository)
