# Microsoft Store listing draft

**Status:** Draft only. Do not submit until the release package passes the GO gates and the Partner Center product identity is confirmed.

## Product identity

| Field | Draft value |
|---|---|
| Product name | Playnite for Command Palette |
| Package identity name | werdscopez7347.PlayniteforCommandPalette |
| Publisher | werdscopez7347 |
| Publisher certificate subject | CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70 |
| Website | https://github.com/werdscopez7347/PlayniteCmdPal |
| Support URL | https://github.com/werdscopez7347/PlayniteCmdPal/issues |
| Privacy statement | https://github.com/werdscopez7347/PlayniteCmdPal/blob/main/PRIVACY.md (valid after PRIVACY.md is merged to main) |
| Product ID | **Pending Partner Center confirmation** |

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

Use genuine screenshots from the final release candidate. Do not use mockups or screenshots from an older build.

1. The unified Playnite page showing Search games, Recently played, and Favorites.
2. Search results with a game title and its metadata.
3. Recently played view with relative activity labels.
4. Favorites view with a pinned game.
5. Exact installed-game fallback result showing the Open with Playnite action.

Before upload, ensure no personal usernames, local paths, private game metadata, or unrelated desktop content are visible.

## Listing checklist

- [ ] Confirm the Partner Center product ID and Store URL.
- [ ] Upload the final unsigned Store MSIX upload package after the current-tree build and strict inspection pass.
- [ ] Confirm x64 and ARM64 architecture support claims match the actual runtime evidence.
- [ ] Complete package validation and certification.
- [ ] Set the public privacy statement URL to the reviewed PRIVACY.md.
- [ ] Upload the final 256×256 app icon and genuine screenshots in the accepted formats and size limits.
- [ ] Verify the long description explains that the companion PEXT plugin is a separate required install.
- [ ] Review pricing, availability, age rating, support contact, and all Partner Center listing fields.
- [ ] Obtain explicit maintainer approval before submitting the listing.
