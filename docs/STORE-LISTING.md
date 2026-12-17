# Microsoft Store listing and publication record

The [Microsoft Store listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK) is live and is the primary installation channel. Install the separate companion plugin from the [latest PEXT download](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext).

## Product identity

| Field | Confirmed / current value |
|---|---|
| Product name | Playnite for Command Palette |
| Package identity name | werdscopez7347.PlayniteforCommandPalette |
| Publisher | werdscopez7347 |
| Publisher certificate subject | CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70 |
| Website | https://github.com/werdscopez7347/PlayniteCmdPal |
| Support URL | https://github.com/werdscopez7347/PlayniteCmdPal/issues |
| Privacy statement | https://github.com/werdscopez7347/PlayniteCmdPal/blob/main/PRIVACY.md |
| Product ID / Store ID | `9NJHQ2QW93NK` |
| Public Store URL | https://apps.microsoft.com/detail/9NJHQ2QW93NK |
| Windows Store deep link | `ms-windows-store://pdp/?productid=9NJHQ2QW93NK` |
| Companion PEXT | https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext |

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



## Submission checklist

- [ ] Confirm package identity name, Publisher, and PublisherDisplayName against WERD-79.
- [ ] Confirm the Partner Center Store Product ID: `9NJHQ2QW93NK`.
- [ ] Build and submit the x64 and ARM64 Store packages.
- [ ] Complete the Store listing, screenshots, icons, pricing, availability, age rating, support details, and privacy URL.
- [ ] State clearly that the companion PEXT is a separate required dependency.
- [ ] Pass Partner Center validation and certification.
- [ ] Publish the certified Store submission.
- [ ] Record the public Store URL and Windows deep link.

## Post-publication validation

- [ ] Verify the public listing and Store installation on a clean Windows environment.
- [ ] Verify the Store-delivered package on x64 and ARM64 devices.
- [ ] Install the PEXT from GitHub Releases and verify catalog export, refresh, and game launching.
- [ ] Confirm the README and user-facing documentation point to the Store listing and stable PEXT download.
- [ ] Monitor Partner Center crash reports, acquisition data, and customer reviews.
