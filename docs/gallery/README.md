# Command Palette Gallery submission staging

This directory holds the project-side source material for the eventual contribution to [microsoft/CmdPal-Extensions](https://github.com/microsoft/CmdPal-Extensions). It is not itself a Gallery submission.

## Current hold

- Microsoft Store listing is live: [Playnite for Command Palette](https://apps.microsoft.com/detail/9NJHQ2QW93NK).
- Store product ID: `9NJHQ2QW93NK`.
- WinGet community manifest PR [#493772](https://github.com/microsoft/winget-pkgs/pull/493772) is open and unmerged.
- **Do not open a PR against microsoft/CmdPal-Extensions until WinGet PR #493772 is merged.** This is the maintainer's explicit sequencing requirement.
- Keep the Gallery metadata Store-only. WERD-92 says the Gallery Store source remains unchanged unless separately approved; a merged WinGet manifest does not automatically authorize adding a second Gallery install source.
- The JSON template keeps `listed: false` as a staging safeguard. Remove or change that only when preparing the actual Gallery contribution after the hold is lifted.

## Prepared metadata

- `extension.json.template` contains the final Store product ID, confirmed author metadata, package-family detection hint, descriptions, categories, and tags.
- Gallery ID: `werdscopez7347.playnitecmdpal`.
- Destination path in the Microsoft repository: `extensions/werdscopez7347/playnitecmdpal/`.
- Icon source: `PlayniteCmdPal-Brand-Assets/icons/png/app-icon-256.png`. Verified from `main`: PNG, 256×256, 5,484 bytes (below the 100 KB limit); source blob `18dc9b64174c6d83a2ad2e7513096c929ba4dc70`.
- The Playnite companion `PlayniteCmdPalBridge.pext` remains a separate required install; it is not a Gallery install source and is not included in the MSIX.

## Release-time checklist

1. Confirm [WinGet PR #493772](https://github.com/microsoft/winget-pkgs/pull/493772) is merged and the package is discoverable from the official WinGet community source. Record the merged commit and published package version in WERD-92.
2. Re-read the live [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md), [extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json), and sample extension.
3. Validate the staged JSON against the current schema; verify the destination folder matches the Gallery ID and check the icon's actual format, dimensions, and size.
4. Confirm the Store product ID and live listing still resolve. Keep `installSources` Store-only unless the maintainer separately authorizes adding WinGet.
5. Change `listed` to the intended public value, copy only `extension.json` and the approved icon into the Gallery fork, and review the exact diff.
6. Only after the hold is lifted, open the PR against `microsoft/CmdPal-Extensions:main`. Do not open it before step 1.
7. Record Gallery CI, CLA status, maintainer review, merge, catalog regeneration, and actual appearance in Command Palette. A merged contribution alone does not prove the generated gallery feed has been updated.

## Official references

- [Microsoft: Extension Gallery](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extension-gallery)
- [Gallery contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Gallery extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Gallery sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)
