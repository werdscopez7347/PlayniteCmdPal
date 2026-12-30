# PlayniteCmdPal

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="PlayniteCmdPal-Brand-Assets/svg/wordmark-horizontal-dark.svg">
  <img alt="PlayniteCmdPal" src="PlayniteCmdPal-Brand-Assets/svg/wordmark-horizontal.svg">
</picture>

Search your Playnite library and launch games without leaving Microsoft PowerToys Command Palette. Playnite keeps control of game configuration and launch behavior.

[![Windows CI](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/ci.yml)
[![CodeQL](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/codeql.yml)

[Microsoft Store](https://apps.microsoft.com/detail/9NJHQ2QW93NK) · [WinGet](https://github.com/microsoft/winget-pkgs/tree/master/manifests/w/Werdscopez7347/PlayniteCmdPal/0.0.10.0) · [Downloads](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest) · [Contribute](CONTRIBUTING.md) · [Documentation](docs/README.md)

## Try it

[![Get it from Microsoft](https://get.microsoft.com/images/en-us%20dark.svg)](https://get.microsoft.com/installer/download/9njhq2qw93nk?referrer=appbadge&cid=github_readme)

You need Windows, PowerToys with Command Palette enabled, and Playnite Desktop. See the [support matrix](docs/SUPPORT-MATRIX.md) for tested environments and limitations.

1. Install the Command Palette extension using either source:
   - [Microsoft Store](https://apps.microsoft.com/detail/9NJHQ2QW93NK)
   - WinGet: `winget install --id Werdscopez7347.PlayniteCmdPal --exact`
2. Download the separate [PlayniteCmdPalBridge.pext companion plugin](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext).
3. Drag the PEXT onto Playnite Desktop, confirm installation, and restart Playnite.
4. Open Command Palette, search for **Playnite**, and open it. Search for a game and press Enter to let Playnite launch it.

**Both installations are required.** The Store and WinGet packages install the Command Palette extension only; neither installs the Playnite plugin. The plugin exports your local library for the extension to read.

The [v0.0.10 release](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.10) provides Store-signed x64 and ARM64 MSIX downloads, the PEXT, and checksums. The WinGet community package installs those MSIX packages. Separate test-signed packages are diagnostic alternatives and are not trusted by Windows by default. Start from the published release for current downloads and provenance; see the [release workflow](docs/GITHUB-RELEASE-WORKFLOW.md) for signing and packaging details.

## What you can do

- Search games in one Playnite page, or switch to **Recently played** and locally pinned **Favorites**.
- Filter by installed status, source, and platform. Filters persist across page and Command Palette restarts.
- Launch through Playnite using a stable game ID rather than duplicating launch configuration.
- Use an exact, unambiguous installed-game title as a global fallback result. Partial or ambiguous titles do not create direct-launch rows. The extension does not control the host's result ordering.

See [search behavior](docs/CMDPAL-GLOBAL-SEARCH.md) and [filters](docs/FILTERS.md) for details.

## Screenshots

PlayniteCmdPal screenshots reused from the project's public Command Palette Gallery contribution.

![PlayniteCmdPal main view in Command Palette](https://raw.githubusercontent.com/microsoft/CmdPal-Extensions/e06f6e802f954426a478bbf111216a964203e412/extensions/werdscopez7347/playnitecmdpal/screenshots/01-main-view.png)

![PlayniteCmdPal search results](https://raw.githubusercontent.com/microsoft/CmdPal-Extensions/e06f6e802f954426a478bbf111216a964203e412/extensions/werdscopez7347/playnitecmdpal/screenshots/02-search-results.png)

![PlayniteCmdPal extension results](https://raw.githubusercontent.com/microsoft/CmdPal-Extensions/e06f6e802f954426a478bbf111216a964203e412/extensions/werdscopez7347/playnitecmdpal/screenshots/03-extension-results.png)

![Playnite search in Command Palette](https://raw.githubusercontent.com/microsoft/CmdPal-Extensions/e06f6e802f954426a478bbf111216a964203e412/extensions/werdscopez7347/playnitecmdpal/screenshots/04-playnite-search.png)

## How it works

The companion plugin exports a JSON snapshot and artwork cache. A read-only adapter feeds the Command Palette extension; Playnite remains the source of truth. See the [architecture overview and diagram](docs/ARCHITECTURE.md).

## Contribute

Start with [Contributing](CONTRIBUTING.md) for prerequisites, a fresh-checkout workflow, repository structure, and the PR checklist. Feature branches start from and target `main`. Run `.\scripts\ci.ps1` on Windows for the shared automated checks.

## Documentation and license

The [documentation index](docs/README.md) organizes current user help, contributor guides, and release operations. Published release notes are available in [GitHub Releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases).

PlayniteCmdPal-authored material is [MIT licensed](LICENSE). Third-party material retains its own terms; see [third-party notices](third-party/THIRD-PARTY-NOTICES.md). Read the [privacy notice](PRIVACY.md), [security policy](SECURITY.md), and [code of conduct](CODE_OF_CONDUCT.md).
