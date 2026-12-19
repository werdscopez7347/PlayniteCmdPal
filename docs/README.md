# Documentation

Use these guides for the current product, contributor workflow, and release process. Start with the [README](../README.md) to install and try the extension. Published version notes and download provenance live in [GitHub Releases](https://github.com/werdscopez7347/PlayniteCmdPal/releases).

## Using the extension

- [Install and try it](../README.md#try-it)
- [Requirements, validation scope, and known limitations](SUPPORT-MATRIX.md)
- [Search and exact installed-game fallback](CMDPAL-GLOBAL-SEARCH.md)
- [Filters](FILTERS.md)
- [Privacy](../PRIVACY.md) and [security reporting](../SECURITY.md)

## Contributing

- [First contribution, repository map, and PR workflow](../CONTRIBUTING.md)
- [Developer setup and local deployment](DEVELOPER-SETUP.md)
- [Testing and coverage map](TESTING.md)
- [Architecture overview](ARCHITECTURE.md) and [technical design](TECHNICAL-DESIGN.md)
- [Current architecture decisions](DECISIONS.md) and [integration references](RESEARCH.md)
- [Catalog bridge](CATALOG-BRIDGE.md) and [artwork transport](ARTWORK-TRANSPORT.md)
- [Command Palette metadata](CMDPAL-EXTENSION-METADATA.md)
- [Host smoke test](CMDPAL-SEARCH-SMOKE-TEST.md)
- [Product media capture](assets/README.md) and [branding](BRANDING.md)
- [Product requirements](PRD.md)

Use the SDK selected by `global.json` and the automated steps in `scripts/ci.ps1`. Build success is not proof of installed-host integration.

## Maintainer and release operations

- [Release packaging, lifecycle checks, and go/no-go gates](RELEASE-PACKAGING.md)
- [GitHub release workflow](GITHUB-RELEASE-WORKFLOW.md)
- [MSIX signing](MSIX-SIGNING.md)
- [Licensing and redistribution obligations](LICENSING-AND-RELEASE.md)
- [Store listing](STORE-LISTING.md), [Gallery submission](gallery/README.md), and [WinGet assessment](WINGET-DISTRIBUTION-ASSESSMENT.md)
- [Release notes template](RELEASE-NOTES-TEMPLATE.md)
- [Repository governance](REPO-GOVERNANCE.md)

Keep guidance aligned with the current implementation. Record execution results, artifact hashes, and approvals with the relevant PR, release, or CI artifact rather than adding dated run logs to these guides.
