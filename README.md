# PlayniteCmdPal

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="PlayniteCmdPal-Brand-Assets/svg/wordmark-horizontal-dark.svg">
  <img alt="PlayniteCmdPal" src="PlayniteCmdPal-Brand-Assets/svg/wordmark-horizontal.svg">
</picture>

[![Windows CI](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/ci.yml)
[![CodeQL](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/werdscopez7347/PlayniteCmdPal/actions/workflows/codeql.yml)

[![Get it from Microsoft](https://get.microsoft.com/images/en-us%20dark.svg)](https://get.microsoft.com/installer/download/9njhq2qw93nk?referrer=appbadge&cid=github_readme)

Search and launch games from a Playnite library through Microsoft PowerToys Command Palette.

> **Status (2026-12-01):** The initial release is published on the [Microsoft Store](https://apps.microsoft.com/detail/9NJHQ2QW93NK) (Product ID: `9NJHQ2QW93NK`). Install the app from the Store; the [Windows Store deep link](ms-windows-store://pdp/?productid=9NJHQ2QW93NK) is also available. The required Playnite companion plugin is distributed separately as [PlayniteCmdPalBridge.pext](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext) through [GitHub Releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases). GitHub Release MSIX attachments are CI test-signed and are not the recommended installation route; use the Microsoft Store package. WinGet remains deferred, and a Command Palette Extension Gallery listing is a separate follow-up. See [release packaging](docs/RELEASE-PACKAGING.md), the [support matrix](docs/SUPPORT-MATRIX.md), the [privacy notice](PRIVACY.md), and the [post-release go/no-go record](docs/RELEASE-GO-NO-GO.md).

## Install

[![Get it from Microsoft](https://get.microsoft.com/images/en-us%20dark.svg)](https://get.microsoft.com/installer/download/9njhq2qw93nk?referrer=appbadge&cid=github_readme)

Install the app from the [Microsoft Store web listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK), or open it in the Microsoft Store app with `ms-windows-store://pdp/?productid=9NJHQ2QW93NK`.

The app requires:
- Windows with Microsoft PowerToys installed and Command Palette enabled.
- Playnite Desktop.
- The separate **PlayniteCmdPalBridge** companion plugin.

Install the companion plugin before using the library:
1. [Download PlayniteCmdPalBridge.pext](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext).
2. Drag the downloaded `.pext` file onto the Playnite Desktop window and confirm the installation prompt.
3. Restart Playnite.
4. Install/open Playnite for Command Palette from the Microsoft Store, open PowerToys Command Palette, and search for **Playnite**.

The companion plugin exports the local Playnite catalog used by the app. It is a separate dependency and is not included in the Store MSIX.

## Goal

Provide a keyboard-first route to a user's unified Playnite library: open Command Palette, type a game name, press Enter, and let Playnite handle launch configuration.

## Installed-game fallback result

Exactly one **Playnite** top-level command opens a unified page with in-page **Search games**, **Recently played**, and **Favorites** views. Search covers the full supported catalog; Recent retains Playnite's authoritative LastActivity ordering and relative-time badges; Favorites retains local pin/unpin behavior. Installed-status, source, and platform filters are shared across all three views, apply immediately, and persist locally across page/Command Palette restarts. One page-level refresh action serves all views. A game is **not** registered as a root command. Instead, an exact, unambiguous title match for an **installed** game appears as one PlayniteCmdPal fallback result. The row shows the game title, the subtitle/action **Open with Playnite**, and the saved Playnite game icon (or a neutral symbol while it loads or when no valid icon is available). It does not show platform/install labels.

Fallbacks are separate from the host's regular **Results** section, so a Windows app/game result may still appear above it. The extension does not control global result ordering. Searching `playnite` no longer floods Results with every game; no game is returned unless its installed title exactly matches the query. Partial, unknown, or ambiguous installed-title queries do not produce a launch row.

Uninstalled or installation-unknown games are excluded from this global direct-launch fallback, but remain available in the existing library pages. Launch revalidates the exact stable Playnite game ID immediately before using Playnite's URI. See [the matching, icon, safety, and desktop-check details](docs/CMDPAL-GLOBAL-SEARCH.md).

## MVP

- Search Playnite game titles with deterministic ranking.
- Show useful metadata to disambiguate games.
- Launch through a documented Playnite-supported mechanism using a stable game ID.
- Handle missing Playnite/integration, empty library, stale data, and launch errors clearly.
- Automated core/adapter tests and reproducible Windows developer setup.
- Windows CI and static security analysis.

## Architecture

- C# extension based on the current official Microsoft CmdPal template in `PlayniteCmdPal/`.
- Playnite remains the source of truth for library data and launch configuration.
- Keep the core game model and ranking logic independent from the CmdPal and Playnite SDKs.
- Catalog transport is decided in [ADR-005](docs/DECISIONS.md#adr-005-companion-plugin-json-snapshot-for-catalog-access): a companion Playnite plugin exports a normalized JSON snapshot that the read-only CmdPal adapter consumes.
- Do not use direct Playnite database writes or UI automation. Do not add IPC unless evidence shows it is needed.

## Current baseline

- Solution: `PlayniteCmdPal.sln`
- Generated project: `PlayniteCmdPal/PlayniteCmdPal.csproj`
- Catalog bridge: `PlayniteCmdPal.Snapshot`, `PlayniteCmdPal.Playnite`, and `PlayniteCmdPal.PlaynitePlugin`; see [Catalog Bridge](docs/CATALOG-BRIDGE.md)
- Central package versions: `Directory.Packages.props`
- Repo-specific CmdPal instructions: `.github/copilot-instructions.md` and `.github/instructions/cmdpal-extension.instructions.md`
- GitHub Actions: Windows build/test workflow and CodeQL workflow; Dependabot is configured for NuGet and Actions.
- Windows CI and CodeQL have successful runs. All three test projects (`PlayniteCmdPal.Core.Tests`, `PlayniteCmdPal.Playnite.Tests`, and `PlayniteCmdPal.Command.Tests`) run in CI through `scripts/ci.ps1` alongside the .NET Framework snapshot smoke test; see [Testing](docs/TESTING.md) for the coverage map. Do not describe the repository as a working end-to-end extension until local deployment and Playnite integration acceptance criteria pass.
- **License:** MIT for PlayniteCmdPal-authored material; see [LICENSE](LICENSE). Third-party components and assets retain their own license and attribution requirements; distribution artifacts carry [third-party notices](third-party/THIRD-PARTY-NOTICES.md). See [licensing and release readiness](docs/LICENSING-AND-RELEASE.md) for the dependency audit and its open review items.

## Development

- [Developer setup](docs/DEVELOPER-SETUP.md): clean Windows setup, Visual Studio/`.NET 10` prerequisites, deploy/reload/debug loop, and troubleshooting.
- [Testing](docs/TESTING.md): what the automated suites cover, which checks run in CI versus requiring a local Playnite/PowerToys install, and how to run one project or one test.
- [Release packaging](docs/RELEASE-PACKAGING.md): project-specific MSIX distribution decision, Gallery metadata draft, installation/update/uninstall guidance, release blockers, and the release MSIX build/inspection pipeline.
- [WinGet distribution assessment](docs/WINGET-DISTRIBUTION-ASSESSMENT.md): first-release defer decision, MSIX compatibility findings, signing/trust gap, and conditions for reconsideration.
- [Release candidate record](docs/RELEASE-PACKAGING.md#release-candidate-record): what the release pipeline verifies, what ran on Windows, and the package hashes to compare a build against.
- [Release notes template](docs/RELEASE-NOTES-TEMPLATE.md): checklist-backed template for a future public release.
- Run the same Windows restore/build/test checks as CI with `.\scripts\ci.ps1` from PowerShell on Windows with the .NET 10 SDK; the script is the single source of truth for the automated steps.
- [Contributing](.github/CONTRIBUTING.md)
- [Security policy](SECURITY.md)
- [Code of Conduct](CODE_OF_CONDUCT.md)

## Project docs

Product and design:

- [PRD](docs/PRD.md)
- [Technical design](docs/TECHNICAL-DESIGN.md)
- [Decisions](docs/DECISIONS.md)
- [Research](docs/RESEARCH.md)
- [Branding and asset integration](docs/BRANDING.md)

Command Palette integration:

- [Command Palette extension metadata](docs/CMDPAL-EXTENSION-METADATA.md)
- [Global search and the installed-game fallback](docs/CMDPAL-GLOBAL-SEARCH.md)
- [Filters](docs/FILTERS.md)
- [Search, launch, and game-details smoke test](docs/CMDPAL-SEARCH-SMOKE-TEST.md)

Catalog bridge and artwork:

- [Catalog Bridge](docs/CATALOG-BRIDGE.md)
- [Artwork transport and trust boundary](docs/ARTWORK-TRANSPORT.md)

Release and operations:

- [Release packaging](docs/RELEASE-PACKAGING.md)
- [MSIX signing](docs/MSIX-SIGNING.md)
- [Licensing and release readiness](docs/LICENSING-AND-RELEASE.md)
- [Release notes template](docs/RELEASE-NOTES-TEMPLATE.md)
- [Testing](docs/TESTING.md)
- [Repository governance](docs/REPO-GOVERNANCE.md)
- [Developer setup](docs/DEVELOPER-SETUP.md)

## References

- [Create a Command Palette extension](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/creating-an-extension)
- [Command Palette extensibility overview](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/extensibility-overview)
- [Playnite command-line arguments and URI commands](https://api.playnite.link/docs/manual/advanced/cmdlineArguments.html)

