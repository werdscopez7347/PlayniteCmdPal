# Microsoft Store listing draft

**Status (2026-11-29): Prepared for Partner Center submission; not submitted.** WERD-83 records the maintainer's GO for M8 execution, the Partner Center package identity is confirmed in WERD-79, and the previous `main` release-candidate workflow produced an x64/ARM64 Store upload package, but Partner Center rejected it because its package-level display name was not reserved. The Partner Center Product ID is confirmed as `9NJHQ2QW93NK`; the public Store URL is unavailable until publication. Genuine final-candidate listing screenshots and a corrected package build remain outstanding. Do not submit until the maintainer explicitly approves the completed Partner Center submission.

## Product identity

| Field | Confirmed / current value |
|---|---|
| Product name | Playnite for Command Palette |
| Package identity name | werdscopez7347.PlayniteforCommandPalette |
| Publisher | werdscopez7347 |
| Publisher certificate subject | CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70 |
| Website | https://github.com/werdscopez7347/PlayniteCmdPal |
| Support URL | https://github.com/werdscopez7347/PlayniteCmdPal/issues |
| Privacy statement | https://github.com/werdscopez7347/PlayniteCmdPal/blob/main/PRIVACY.md (valid after PRIVACY.md is merged to main) |
| Product ID / Store ID | `9NJHQ2QW93NK` |
| Public Store URL | Not available until the product is live |

The package identity values above were supplied and cross-checked by the maintainer in WERD-79. The Store ID `9NJHQ2QW93NK` was subsequently confirmed directly from Partner Center. Do not substitute the package identity name for the Store Product ID; they are different identifiers.

The package manifest's `Package/Properties/DisplayName` must be `Playnite for Command Palette`, matching the reserved Store product name. The separate `uap:VisualElements` display name is an internal app label and is not the field rejected by Partner Center.

## Short description

Search and launch your Playnite game library from PowerToys Command Palette.

## Full description

Bring your Playnite game library into Microsoft PowerToys Command Palette.

Open one Playnite command to:
- Search your Playnite library.
- Browse recently played games.
- Manage your favorites.
- Filter games by installation status, source, and platform.
- Launch an exact match for an installed game through Playnite.

Playnite remains the source of truth for your library and launch configuration. The extension does not include games or game files.

**Requirements**
- Microsoft PowerToys with Command Palette enabled.
- Playnite desktop application.
- The separate PlayniteCmdPalBridge companion plugin. Install the PEXT companion plugin from the project's GitHub Releases, then restart Playnite.
- Windows 10 version 2004, build 19041 or later is the declared package minimum. The currently recorded clean-VM runtime validation is Windows 11 x64.

The app is self-contained and does not require a separate .NET SDK installation.

## Search keywords

Playnite; PowerToys; Command Palette; game library; game launcher

## Screenshots to capture

Use genuine screenshots from the final release candidate. Do not use mockups or screenshots from an older build. The repository does not contain a reviewed Store listing screenshot set. Existing VM-validation screenshots are not automatically accepted as Store listing assets. Capture and review the images against the exact release candidate before upload.

1. The unified Playnite page showing Search games, Recently played, and Favorites.
2. Search results with a game title and its metadata.
3. Recently played view with relative activity labels.
4. Favorites view with a pinned game.
5. Exact installed-game fallback result showing the Open with Playnite action.

Before upload, ensure no personal usernames, local paths, private game metadata, or unrelated desktop content are visible.

## Current release-package evidence

The previous `main` release candidate was built from immutable commit `4bb0934aee1f8e8a87c3e4d4af4fa0da516f631b` by [Windows CI run 46270734017](https://github.com/werdscopez7347/PlayniteCmdPal/actions/runs/46270734017) on 2026-11-29. All four jobs passed: release-tool self-tests, Windows restore/build/test, x64/ARM64 release build and strict inspection plus Store upload-container creation, and ARM64 install/verify/uninstall smoke testing.

The run produced artifact `playnitecmdpal-release-candidate-4bb0934aee1f8e8a87c3e4d4af4fa0da516f631b` (artifact ID `15313239256`; ZIP SHA-256 `dabdca2b818445651acfeef783bb018ea6fac4c3350d11acc9dbce329c2265ba`). It contains the x64 and ARM64 MSIX packages, the `.msixupload` container, package inspection/evidence files, dependency inventory, companion PEXT, and public test-signing certificate. GitHub retains it until **2026-12-13 14:06:57 UTC**. Download it from the workflow run above before expiry.

The workflow signs the candidate packages with an ephemeral test certificate whose subject matches the confirmed package Publisher. This is a validation signature, not a production signing credential. Microsoft Store re-signs MSIX packages after certification; do not distribute these test-signed packages directly. The `.msixupload` is for Partner Center submission only. Its SHA-256 was verified locally against `release/0.0.8.0/store-upload/SHA256SUMS` and matched exactly. Partner Center rejected this upload because `Package/Properties/DisplayName` was `PlayniteCmdPal`, not the reserved Store product name `Playnite for Command Palette`. The artifact remains useful as evidence but is not the corrected submission package; rebuild after the manifest correction.

## Listing checklist

- [x] Confirm package identity name, Publisher, and PublisherDisplayName against WERD-79.
- [x] Record maintainer GO for M8 execution from WERD-83; this is not approval to publish without the WERD-90 submission review.
- [x] Build x64 and ARM64 packages from the current `main` commit; strict package inspection passed.
- [x] Create the previous `.msixupload` container containing exactly the x64 and ARM64 MSIX files.
- [ ] Correct `Package/Properties/DisplayName` to the reserved Store name and pass Partner Center package validation with the rebuilt artifact.
- [x] Download and retain the previous workflow artifact; verify the `.msixupload` file against its `SHA256SUMS` entry locally.
- [ ] Rebuild the corrected package and verify its new `.msixupload` hash.
- [x] Confirm the Partner Center Store Product ID: `9NJHQ2QW93NK`.
- [ ] Record the public Store URL after publication.
- [ ] Capture and review genuine screenshots from the final release candidate; remove personal usernames, local paths, private game metadata, and unrelated desktop content.
- [ ] Verify the final 256×256 PNG icon and all listing media meet Partner Center's current format, dimensions, and size limits.
- [ ] Review pricing, availability, age rating, support contact, privacy URL, and every Partner Center listing field.
- [ ] Confirm the long description states that the companion PEXT plugin is a separate required install.
- [ ] Obtain explicit maintainer approval before submitting the package for certification.
- [ ] Record Partner Center validation and certification results; remediate any failures.
- [ ] After publication, record the public Store listing URL and verify a fresh Store install.
