# Command Palette Gallery submission

The Gallery entry was merged in [microsoft/CmdPal-Extensions PR #247](https://github.com/microsoft/CmdPal-Extensions/pull/247) with the Microsoft Store source. The WinGet source was merged in [PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283). The Gallery entry now declares both Microsoft Store and WinGet install sources. Generated-catalog and installed-host availability should still be verified. The [Microsoft Store listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK) is live. Upstream merge and Store availability do not by themselves establish that the generated Gallery catalog has been updated or that the entry is available in the installed Command Palette host.

## Entry details

- Gallery ID: `werdscopez7347.playnitecmdpal`
- Display title: `Playnite`
- Microsoft Store product ID: `9NJHQ2QW93NK`
- Companion download: [v0.0.10 release](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.10)
- Upstream directory: `extensions/werdscopez7347/playnitecmdpal/`
- Submission branch: `werdscopez7347/CmdPal-Extensions:add-werdscopez7347-playnitecmdpal`

[`extension.json.template`](extension.json.template) mirrors the submitted metadata. The optional `listed` field is omitted, so the entry defaults to public when included in the generated catalog. The merged submission contains `extension.json`, `icon.png` (256 × 256 PNG, below 100 KB), and four screenshots. When changing the entry, keep the ID aligned with its folder and validate required fields, tags, categories, and icon limits against the upstream schema.

The [WinGet community manifest](https://github.com/microsoft/winget-pkgs/pull/522191) is merged as package `Werdscopez7347.PlayniteCmdPal` version `0.0.10.0`. The Gallery schema supports a `winget` install source alongside `msstore`. The metadata change in [PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283) retains both sources. Either source installs only the MSIX; users must still install `PlayniteCmdPalBridge.pext` in Playnite and restart Playnite.

## Remaining checks

1. Verify that the generated Gallery catalog includes the merged entry.
2. Confirm the entry appears in Command Palette, its install action opens the live Store product, and users can find the separate companion installation instructions.
3. For future listing changes, validate the metadata and media, address CI and maintainer feedback, and complete Microsoft's Contributor License Agreement if prompted.

## References

- [Microsoft: Extension Gallery](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery)
- [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Gallery extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Gallery sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)
