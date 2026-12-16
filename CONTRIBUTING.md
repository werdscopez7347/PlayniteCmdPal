# Contributing

Start here for a first contribution. The [detailed contribution policy](.github/CONTRIBUTING.md) retains licensing terms, engineering constraints, and maintainer release-promotion instructions.

## Fresh-checkout build and tests

Use Windows 11 and Git. Install the SDK selected by [global.json](global.json), currently **10.0.403** with latest-patch roll-forward, and Python 3.9 or later on PATH. A different .NET 10 feature band is not sufficient just because its version starts with 10.0. Windows PowerShell 5.1 is required for the .NET Framework bridge smoke test.

Run these commands in PowerShell.

```powershell
git clone https://github.com/werdscopez7347/PlayniteCmdPal.git
cd PlayniteCmdPal
git switch dev
git pull --ff-only
git switch -c docs/short-description
dotnet --version
python --version
.\scripts\ci.ps1
```

The [CI script](scripts/ci.ps1) runs Python release-tooling self-tests, restores and builds the solution in Release, runs Core, Playnite adapter, and Command tests, and invokes the synthetic .NET Framework snapshot smoke test. Restore needs network access. Success ends with `All local CI checks passed.` See [Testing](docs/TESTING.md) for individual commands. Playnite and PowerToys are not needed for automated tests.

## Deploy and debug

Install Visual Studio with the **WinUI application development** workload, enable Windows Developer Mode, and install PowerToys with Command Palette enabled. Open `PlayniteCmdPal.sln`, select Debug and the matching x64 or ARM64 platform, deploy PlayniteCmdPal, and use the package launch profile. Reload Command Palette extensions after each deployment. A build alone does not register the extension.

For real-library tests, install Playnite and run `.\scripts\package-playnite-plugin.ps1`. Drag `artifacts\playnite-plugin\PlayniteCmdPalBridge.pext` onto Playnite, confirm installation, and restart Playnite. Follow [Developer setup](docs/DEVELOPER-SETUP.md) for the complete deploy/reload/debug loop and troubleshooting, and the [host smoke test](docs/CMDPAL-SEARCH-SMOKE-TEST.md) for integration checks. Automated tests do not establish that these manual checks passed.

## Repository map

| Path | Responsibility |
| --- | --- |
| PlayniteCmdPal/ | Packaged Windows Command Palette provider, pages, and actions |
| PlayniteCmdPal.Core/ | SDK-independent game model and search logic |
| PlayniteCmdPal.Playnite/ | Read-only snapshot adapter and Playnite integration |
| PlayniteCmdPal.Snapshot/ | Shared snapshot contracts and publication support |
| PlayniteCmdPal.PlaynitePlugin/ | Companion plugin exporting the Playnite library |
| PlayniteCmdPal.Core.Tests/ | Core tests |
| PlayniteCmdPal.Playnite.Tests/ | Adapter tests |
| PlayniteCmdPal.Command.Tests/ | Command tests |
| scripts/ | CI, packaging, and release tooling |
| docs/ | User, contributor, and maintainer documentation |

Read the [architecture overview](docs/ARCHITECTURE.md) before changing boundaries. AI-assisted contributors should also read [AGENTS.md](AGENTS.md) and relevant repository instructions.

## Branch and pull-request workflow

1. Check existing issues and PRs to avoid duplication and agree on scope.
2. Branch from the latest `dev` and target the PR at `dev`, not `main`.
3. Use the [PR template](.github/PULL_REQUEST_TEMPLATE.md), link the issue, and describe the outcome.
4. Add synthetic, deterministic tests for behavior changes. Never commit real library exports, personal paths, secrets, or build output.
5. Record exactly which checks ran and which could not run. Address Windows CI and security failures before merging.

### PR checklist

- [ ] Change stays within the issue's scope.
- [ ] Relevant tests and documentation are updated.
- [ ] Restore/build and relevant tests ran, or limitations are explained.
- [ ] Host smoke tests are recorded when integration behavior changes.
- [ ] No private library data, secrets, or generated output is committed.
- [ ] Third-party licenses and attributions are preserved.
- [ ] PR targets `dev` and follows the repository template.

Feature PRs use Squash and merge (preferred) or Rebase and merge, never a merge commit. Release promotion and branch synchronization are maintainer operations; use the existing [detailed policy](.github/CONTRIBUTING.md) and [governance guide](docs/REPO-GOVERNANCE.md), not a new parallel release process.

Contributions follow the [MIT terms and engineering rules](.github/CONTRIBUTING.md). Report vulnerabilities through the [security policy](SECURITY.md), not in a public issue.
