# Privacy notice — Playnite for Command Palette

**Last updated:** 2026-11-29

Playnite for Command Palette is an open-source extension for Microsoft PowerToys Command Palette. Its companion Playnite plugin exports a local snapshot of the user's Playnite library so the extension can search and display that library.

## Data processed

The extension and companion plugin process the following information from the local Playnite installation:

- Game ID and title.
- Installed status.
- Playnite source and platform names.
- Last-played activity timestamp.
- References to game icons and cover artwork, plus local cached artwork bytes.
- Favorites and the user's installed-status, source, and platform filter selections.

The companion plugin writes a catalog snapshot and artwork cache under:

`%LOCALAPPDATA%\PlayniteCmdPal\`

The Command Palette extension reads that local snapshot and stores favorites and filter preferences in local JSON files in the same data directory. Playnite's own logging system may also record local diagnostic details such as game titles, game IDs, or artwork file paths when an error occurs.

## Collection and sharing

- The extension and companion plugin do not send Playnite library data, favorites, filters, artwork, or diagnostic information to servers operated by the project maintainer.
- The project does not include advertising, analytics, or telemetry collection.
- The extension uses local file access to read the companion plugin's snapshot and uses Playnite's documented local URI mechanism to request that Playnite launch a selected game.
- No Playnite account credentials, game-store credentials, or payment information are requested or collected by this project.

This notice covers Playnite for Command Palette and its companion plugin only. It does not cover Microsoft Windows, Microsoft PowerToys, Playnite itself, Microsoft Store, or third-party game launchers and services. Those products may process data under their own privacy terms.

## Storage and deletion

The catalog snapshot, artwork cache, favorites, and filter preferences are stored locally under the current Windows user's Local AppData directory. They are not synchronized by this project.

The companion Playnite plugin is installed separately from the MSIX app. Uninstalling the MSIX app does not necessarily uninstall the companion plugin or remove its local snapshot and artwork cache. Remove the companion plugin through Playnite's add-on management interface. If you also want to erase this project's remaining local files, close Playnite and PowerToys and delete:

`%LOCALAPPDATA%\PlayniteCmdPal\`

Playnite's own log files are managed by Playnite and may contain local diagnostic details.

## Changes to this notice

This notice will be updated if the project's data handling changes. The version published with each release describes the behavior of that release.

## Contact

For privacy questions or to report a concern, open an issue in the [PlayniteCmdPal GitHub repository](https://github.com/werdscopez7347/PlayniteCmdPal/issues).
