# Repository Governance and Release Policy

Last audited **2026-11-29** for the branch model, ruleset, and CI workflow state. The security-settings and Actions-permissions details below retain their previous **2026-10-30** verification date. This document records the repository settings confirmed after the maintainer completed the GitHub UI configuration.

Committed files (workflows, Dependabot config, CODEOWNERS, SECURITY.md) do not enforce repository-level settings by themselves; the GitHub-hosted controls below are configured separately.

## Branch model

- Repository visibility: **public**.
- Default and release branch: `main`. Integration branch: `dev`.
- Feature branches target `dev`; `dev` is promoted to `main` through a separate release pull request after the maintainer records GO.
- GitHub Releases and version tags are created from `main`, never from `dev`.
- The active `Protect main` ruleset targets the default branch.

### Development and release cycle

Keep the `dev` history linear so the next `dev` → `main` release pull request can use GitHub **Rebase and merge**:

1. Create feature branches from the latest `dev` and target pull requests at `dev`.
2. Merge feature pull requests into `dev` with **Squash and merge** (preferred) or **Rebase and merge**. Do not use **Create a merge commit** for feature pull requests; merge commits make the later release promotion ineligible for GitHub Rebase and merge.
3. Before a release promotion, finish or close all feature pull requests targeting `dev`. Rebase any still-needed feature branches onto the newly synchronized `dev` afterward.
4. Open one release pull request from `dev` to `main`. Review the release candidate and obtain the maintainer's explicit GO decision. Merge it with **Rebase and merge**; do not squash the entire release PR or create a merge commit.
5. GitHub Rebase and merge rewrites commit IDs on `main`, so after promotion the old `dev` history diverges even when both branches contain identical files. Once the promotion is complete and no unmerged work remains on `dev`, synchronize `dev` to the new `main` head:

   ```powershell
   git fetch origin
   git switch dev
   git status --short
   # Confirm the working tree is clean and all dev-only commits are included in the completed promotion.
   git log --oneline origin/main..origin/dev
   git log --oneline origin/dev..origin/main
   git reset --hard origin/main
   git push --force-with-lease origin dev
   ```

   The two `git log` commands are inspection steps, not commands to skip. Review their output before resetting. Do not reset if there are unmerged feature PRs, unpromoted commits, or other work that must be retained. `--force-with-lease` protects against overwriting a newer remote `dev` update.
6. Verify that `origin/dev` and `origin/main` point to the same commit before starting the next development cycle:

   ```powershell
   git fetch origin
   git rev-parse origin/main origin/dev
   ```

   The two SHAs must match. The local `main` branch may be stale; use `origin/main` as the synchronization source.

This synchronization is expected after every Rebase-and-merge release promotion. It is a deliberate branch-history reset, not a code rollback: it makes the next development cycle start from the exact promoted commit. Never force-push `main`.

## Default-branch ruleset: Protect main

Rechecked through the GitHub rulesets API on 2026-11-29:

- Target: **Include default branch** (`~DEFAULT_BRANCH`).
- **Restrict deletions:** enabled.
- **Block force pushes:** enabled.
- **Require a pull request before merging:** enabled.
- Required approving reviews: **0**. This is intentional for a solo-maintained repository; GitHub does not count self-approval.
- **Require status checks to pass:** disabled; the ruleset's `required_status_checks` array is empty. CI runs are therefore not a merge gate on `main` at this audit date.
- **Require branches to be up to date:** disabled.
- Bypass actors: none.
- Allowed merge methods in the ruleset: merge, squash and rebase.

The ruleset requires a pull request but does not currently require CI checks or an approving review. Do not describe successful CI as a branch-protection requirement unless the ruleset is updated and rechecked.

## CI coverage by branch

The Windows CI workflow currently differs between `main` and `dev`:

- On `main`, `.github/workflows/ci.yml` defines the job `Restore and build (Windows)`. It runs `dotnet restore .\testExtension.sln` and `dotnet build .\testExtension.sln --configuration Release --no-restore`. It does **not** run `dotnet test`. The current main-branch Windows job therefore verifies restore/build only.
- On `dev`, the workflow defines `Restore, build, and test (Windows)` and delegates to `scripts/ci.ps1`. That script restores and builds the solution, then runs `dotnet test` against both `PlayniteCmdPal.Core.Tests/PlayniteCmdPal.Core.Tests.csproj` and `PlayniteCmdPal.Playnite.Tests/PlayniteCmdPal.Playnite.Tests.csproj` in Release configuration, and finally runs the synthetic .NET Framework snapshot smoke test.

The integration branch already has automated test execution. PR #50 adds a release-candidate job that builds and inspects both MSIX architectures, creates the Partner Center upload container, and packages the companion PEXT; it does not publish anything. The release-candidate and ARM64 install/uninstall smoke-test jobs run on pushes to `dev` and `main`, manual workflow dispatch, and the final `dev` → `main` promotion PR. They do not run on ordinary feature PRs; use manual dispatch when a feature branch needs a fresh release-candidate artifact. The current `main` workflow remains the older restore/build-only job until the final promotion PR is approved. That PR runs the candidate job against the promotion merge ref; after merge, the `main` push runs it again against the actual release-branch commit. Use the post-merge `main` artifact for the version tag/GitHub Release. The ruleset currently has no required status checks, so these runs are operational evidence rather than an enforced merge gate.

## Security settings

| Setting | Confirmed state on 2026-10-30 | Notes |
| --- | --- | --- |
| Private vulnerability reporting | **Enabled** | Confirmed by GitHub API: `enabled: true`. |
| Dependabot alerts | **Enabled** | GitHub API returned HTTP 204 for the vulnerability-alerts endpoint. |
| Dependabot security updates | **Enabled** | Confirmed by the maintainer in repository settings. |
| CodeQL code scanning | **Working** | Successful scheduled, push-triggered, and pull-request runs have been observed. |
| Secret scanning / push protection | **Not verified** | Re-check under Settings → Advanced Security if needed. |

Dependabot version updates are configured in `.github/dependabot.yml`.

## Actions permissions

Confirmed through the GitHub Actions workflow-permissions API on 2026-10-30:

- Default workflow permissions: **Read repository contents and packages** (`read`).
- **Allow GitHub Actions to create and approve pull requests:** disabled.

The workflows also declare minimal top-level permissions, use `persist-credentials: false` for checkout, and configure timeouts/concurrency cancellation where applicable.

## Repository features and licensing

- Visibility: **public**.
- Discussions: **disabled**.
- Wiki: disabled. Issues and Projects: enabled.
- The root `LICENSE` is committed and applies the MIT License to PlayniteCmdPal-authored material. Third-party code, assets, SDKs, trademarks, and dependencies retain their own terms; see [Licensing and release readiness](LICENSING-AND-RELEASE.md) and `third-party/THIRD-PARTY-NOTICES.md`. Public visibility alone does not grant permission to reuse third-party material.
- No GitHub Release or release tag has been created.
- Automatic deletion of merged head branches is not recorded here as verified.

## CI status badges

The README contains Windows CI and CodeQL badges. Successful runs on `main` were verified before adding them. The badge workflows are `.github/workflows/ci.yml` and `.github/workflows/codeql.yml`.

## Release policy

Do not create a GitHub Release or version tag until all of the following are complete:

1. A license file is committed and licensing of direct and transitive dependencies is reviewed.
2. A tagged build artifact passes CI and a documented manual smoke test covering local deployment and Playnite integration.
3. A release checklist exists, covering artifact contents, versioning, changelog, and signing decision.

Until then, the project remains pre-release: `dev` is the integration branch, while `main` remains the default and release branch. Do not create a version tag or GitHub Release from `dev`.

## Re-audit commands

Run these commands with an authenticated GitHub CLI session:

```powershell
gh api repos/werdscopez7347/PlayniteCmdPal/rulesets
gh api repos/werdscopez7347/PlayniteCmdPal/rulesets/26190984
gh api repos/werdscopez7347/PlayniteCmdPal/private-vulnerability-reporting
gh api repos/werdscopez7347/PlayniteCmdPal/vulnerability-alerts -i
gh api repos/werdscopez7347/PlayniteCmdPal/actions/permissions/workflow
gh workflow list --repo werdscopez7347/PlayniteCmdPal
gh run list --repo werdscopez7347/PlayniteCmdPal --branch main --limit 20
gh run list --repo werdscopez7347/PlayniteCmdPal --branch dev --limit 20
```
