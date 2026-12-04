# Command Palette Gallery submission

**Status (2026-12-02): Submitted.** The public listing is under review in [microsoft/CmdPal-Extensions PR #247](https://github.com/microsoft/CmdPal-Extensions/pull/247).

## Submission details

- Gallery ID: `werdscopez7347.playnitecmdpal`
- Display title: `Playnite`
- Microsoft Store product ID: `9NJHQ2QW93NK`
- Release: [v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9)
- Install source: Microsoft Store only
- Destination: `extensions/werdscopez7347/playnitecmdpal/`
- Fork branch: `werdscopez7347/CmdPal-Extensions:add-werdscopez7347-playnitecmdpal`
- Submitted files: `extension.json` and `icon.png`

The metadata mirrors the submitted Gallery entry in `extension.json.template`. The optional `listed` field is omitted, so the Gallery schema's default makes the listing public after it is accepted and included in the generated catalog.

## Validation evidence

- Re-checked the live [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md), [extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json), and [sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension).
- Required metadata fields are present and the ID matches the folder path.
- Tags and categories comply with the schema limits and allowed values.
- Store product ID `9NJHQ2QW93NK` is the published Microsoft Store source.
- Icon verified as PNG, 256×256, 5,484 bytes (below 100 KB).
- The PR contains only the required metadata and icon files.

## Distribution sequencing

WinGet is deferred as a separate distribution task. Its upstream manifest PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) remains open and is not a prerequisite for Gallery review. This Gallery entry deliberately includes only the Microsoft Store install source. Do not add a WinGet source without separate approval.

## Remaining steps

1. Monitor Gallery PR #247 and resolve CI or maintainer feedback.
2. Complete Microsoft's Contributor License Agreement (CLA) if the repository prompts for it.
3. After merge, verify that maintainers regenerate the Gallery catalog and merge the generated catalog update.
4. Confirm the listing appears in Command Palette and that the Store install action resolves correctly.
5. Keep the companion `PlayniteCmdPalBridge.pext` installation instructions visible: users must install it separately in Playnite and restart Playnite. It is not bundled in the Store MSIX or installed by the Gallery entry.

## Official references

- [Microsoft: Extension Gallery](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery)
- [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Gallery extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Gallery sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)
