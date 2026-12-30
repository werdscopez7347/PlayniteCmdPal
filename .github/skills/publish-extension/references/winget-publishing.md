# WinGet distribution

**Status: community manifest accepted.** The WinGet community manifest for `Werdscopez7347.PlayniteCmdPal` version `0.0.10.0` was merged in [microsoft/winget-pkgs PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191).

The package uses the project's existing MSIX and packaged out-of-process COM server (`com:ExeServer`). Do not use the former generic Inno Setup recipe: it changed the project to unpackaged mode and registered an `InprocServer32` DLL, which does not match this extension.

## Current install

```powershell
winget install --id Werdscopez7347.PlayniteCmdPal --exact
```

The manifest installs the standard Microsoft Store-signed x64 or ARM64 MSIX from the versioned GitHub Release. It does not install the separate `PlayniteCmdPalBridge.pext` companion plugin. Users must install that plugin in Playnite and restart Playnite.

## Updating the manifest

For each release:

1. Use the exact standard Store-signed MSIX files from the published GitHub Release. Never use `_test-signed.msix` or `.msixupload` files.
2. Create a new version directory under `packaging/winget/manifests/w/Werdscopez7347/PlayniteCmdPal/`.
3. Update the version, URLs, installer hashes, embedded signature hashes, and release notes in all three manifests.
4. Verify package identity, publisher, package family name, architecture, minimum OS, and signature against both MSIX files.
5. Run `winget validate --manifest <manifest-directory> --disable-interactivity`.
6. Submit only the three manifest files to `microsoft/winget-pkgs`. Wait for upstream validation and merge before describing the new version as accepted.
7. Keep clean x64 and ARM64 install, upgrade, uninstall, recovery, and Command Palette activation checks separate from manifest validation. Do not claim an environment was tested unless it was.

## References

- [Merged WinGet manifest PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191)
- [WinGet documentation](https://learn.microsoft.com/en-us/windows/package-manager/winget/)
- [Project release checklist](../../../../docs/RELEASE-PACKAGING.md)