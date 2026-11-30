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

1. Create feature branches from the latest `dev` and target pull requests at `dev`.
2. Merge feature pull requests into `dev` with **Squash and merge** (preferred) or **Rebase and merge**. Avoid merge commits for ordinary feature work.
3. Before release promotion, finish or close all feature pull requests targeting `dev`. Do not promote while unmerged feature work remains.
4. Open the release pull request directly from `dev` to `main`. Review the complete change set, confirm CI, and obtain the maintainer's explicit GO decision.
5. Merge the release pull request with **Create a merge commit**. This intentionally records both branch histories without rewriting the commits already on `dev`.
6. After GitHub reports the promotion merged, fast-forward `dev` to the resulting `main` commit. Because the promotion merge commit has the previous `dev` head as a parent, this does not discard or rewrite development work:

   ```powershell
   git fetch origin
   git switch dev
   git status --short
   git merge --ff-only origin/main
   git push origin dev
   git fetch origin
   git rev-parse origin/main origin/dev
   ```

   The working tree must be clean before switching/merging. The two final SHAs must match. If the fast-forward is rejected, stop and inspect the new remote commits; do not force-push.
7. If a hotfix or other commit lands directly on `main` before the next promotion, merge `origin/main` into `dev` first, resolve conflicts while preserving both sides, and then open the normal `dev` → `main` PR. Never reset or force-push either branch.

This merge-commit promotion strategy keeps both branches synchronized by ancestry and file content. Never force-push `main` or `dev`.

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

## CI coverage

The same `.github/workflows/ci.yml` runs on both branches:

- The Windows build job delegates to `scripts/ci.ps1`, which restores and builds the solution, runs the Core and Playnite test projects, and runs the synthetic .NET Framework snapshot smoke test.
- The cross-platform release-tools job runs `python -m unittest discover -s scripts/release/tests -v`.
- The release-candidate job runs on pushes to `dev` and `main`, manual workflow dispatch, and the `dev` → `main` promotion pull request. It builds and inspects both MSIX architectures, creates the Partner Center upload container, packages the companion PEXT, and uploads an exact-commit artifact.
- The ARM64 install/uninstall smoke-test job validates the ARM64 package on an ARM64 Windows runner after the release-candidate job succeeds.
- The release-candidate and ARM64 jobs do not run on ordinary feature pull requests. Use manual dispatch when a feature branch needs a fresh candidate artifact.

The GitHub ruleset currently has no required status checks. CI results are operational evidence, not an enforced merge gate, unless the ruleset is updated and rechecked.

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
- GitHub Release `v0.0.8` has been published. Future tags and releases are created from `main` only, after the exact-commit candidate and approval gates pass.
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
