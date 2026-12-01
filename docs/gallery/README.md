# Command Palette Gallery preparation

This folder contains the submission-ready metadata for Microsoft's [CmdPal-Extensions](https://github.com/microsoft/CmdPal-Extensions) repository, alongside a non-public template.

## Current state

- `extension.json` is the submission-ready public listing and sets `listed: true`.
- `extension.json.template` remains the non-public template and sets `listed: false`.
- The live Microsoft Store product ID is `9NJHQ2QW93NK`; the install source is verified and public.
- The maintainer authorized the Store-only Gallery submission on 2026-12-02.
- WinGet is deferred in WERD-92 and is not a dependency for this Gallery submission.

The Gallery is a catalogue, not a binary host. This submission points only to the already-published Microsoft Store source. The companion Playnite `.pext` remains a separate required install.

1. Use the confirmed author slug `werdscopez7347` and metadata ID `werdscopez7347.playnitecmdpal`; the destination folder is `extensions/werdscopez7347/playnitecmdpal/`.
2. Copy `docs/gallery/extension.json` to the Gallery folder as `extension.json`.
3. Copy `PlayniteCmdPal-Brand-Assets/icons/png/app-icon-256.png` to the Gallery folder as `icon.png`; verified source asset is PNG, 256×256, 5,484 bytes (under 100 KB).
4. Fork `microsoft/CmdPal-Extensions`, create a submission branch, and open a PR against `main`.
5. Complete Microsoft's CLA process if prompted and address Gallery CI/maintainer feedback.

The Gallery schema is strict: it rejects unknown properties and requires an `installSources` array with at least one valid source. Do not use a fake ID to make a submission appear complete.

## Official references

- [Contribution guide](https://github.com/microsoft/CmdPal-Extensions/blob/main/docs/CONTRIBUTING.md)
- [Extension schema](https://github.com/microsoft/CmdPal-Extensions/blob/main/.github/schemas/extension.schema.json)
- [Sample extension](https://github.com/microsoft/CmdPal-Extensions/tree/main/extensions/microsoft/sample-extension)
