# Documentation

Start with the [README](../README.md) to install and try PlayniteCmdPal. This index separates practical guidance from design and release evidence. Dated records describe the version and environment they tested, not an automatic claim about every current build.

## Using the extension

- [Install and try it](../README.md#try-it)
- [Supported environments and limitations](SUPPORT-MATRIX.md)
- [Search and exact installed-game fallback behavior](CMDPAL-GLOBAL-SEARCH.md)
- [Filters](FILTERS.md)
- [Privacy](../PRIVACY.md) and [security reporting](../SECURITY.md)

## Contributing

- [First contribution, repository map, and PR workflow](../CONTRIBUTING.md)
- [Developer setup and local deployment](DEVELOPER-SETUP.md)
- [Testing and coverage map](TESTING.md)
- [Architecture overview](ARCHITECTURE.md)
- [Catalog bridge](CATALOG-BRIDGE.md) and [artwork transport](ARTWORK-TRANSPORT.md)
- [Command Palette metadata](CMDPAL-EXTENSION-METADATA.md)
- [Host smoke test](CMDPAL-SEARCH-SMOKE-TEST.md)
- [Product media capture](assets/README.md) and [branding](BRANDING.md)

Use the SDK selected by `global.json` and automated steps in `scripts/ci.ps1` when older prose differs. Build success is not proof of installed-host integration.

## Maintainer and release operations

Keep using these existing guides rather than duplicating their release process.

- [Release packaging and evidence](RELEASE-PACKAGING.md)
- [GitHub release workflow](GITHUB-RELEASE-WORKFLOW.md)
- [MSIX signing](MSIX-SIGNING.md)
- [Licensing and release readiness](LICENSING-AND-RELEASE.md)
- [Go/no-go review](RELEASE-GO-NO-GO.md)
- [Store listing](STORE-LISTING.md), [Gallery record](gallery/README.md), and [WinGet assessment](WINGET-DISTRIBUTION-ASSESSMENT.md)
- [Release notes template](RELEASE-NOTES-TEMPLATE.md)
- [Repository governance](REPO-GOVERNANCE.md)

Some dated records predate the live Store listing and published v0.0.9. Use the [published releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases) for current binaries and provenance. Historical signing, hashes, GO decisions, and test results apply only to the commits and environments they name.

## Design and historical evidence

- [Product requirements](PRD.md) and [technical design](TECHNICAL-DESIGN.md)
- [Architecture decisions](DECISIONS.md) and [research](RESEARCH.md)
- [0.0.8 release-notes draft](RELEASE-NOTES-0.0.8.md)
- [README before the WERD-95 redesign](history/README-before-WERD-95.md)

The archived README is retained verbatim as historical evidence, not navigation or current installation guidance. Its original relative links resolve from the repository root, not from its archive directory.
