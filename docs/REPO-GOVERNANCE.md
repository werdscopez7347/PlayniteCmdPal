# Repository Governance and Release Policy

This policy covers work on `dev`, promotion to `main`, and public releases. Workflows, Dependabot configuration, CODEOWNERS, and SECURITY.md do not enforce GitHub repository settings by themselves. Use the re-audit commands below to confirm hosted settings before relying on them.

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

## Hosted branch protection

Verify hosted rulesets before relying on them. Repository files do not establish whether reviews, CI checks, deletion protection, or force-push protection are enforced. Use the re-audit commands below. Regardless of hosted enforcement, follow the PR, validation, and release-approval policy in this guide.

## CI coverage

- [Windows CI](../.github/workflows/ci.yml) runs Windows build/test and cross-platform release-tooling checks. The Windows job calls `scripts/ci.ps1`, which restores and builds the solution, runs the Core, Command Palette, and Playnite test projects, and runs the synthetic .NET Framework snapshot smoke test. Its packaging jobs run on eligible refs.
- The separate [Release Candidate workflow](../.github/workflows/release-candidate.yml) packages automatically on pushes to `main` and the `dev` → `main` promotion pull request, or by manual dispatch from `main`. It builds and inspects both architecture-specific MSIX packages for individual upload to the same Partner Center submission, packages the PEXT, uploads an exact-commit artifact, and runs the ARM64 install/uninstall smoke test. This smoke test does not validate ARM64 Command Palette activation.
- A GitHub Release can only be prepared from a successful eligible Release Candidate run and its `playnitecmdpal-release-candidate-<commit-sha>` artifact for the exact source commit.
- These runs provide commit-specific release evidence. Check hosted rulesets separately to determine which checks are enforced merge gates.

## Security and Actions permissions

Check repository settings for private vulnerability reporting, Dependabot alerts and updates, CodeQL, secret scanning, push protection, and default Actions token permissions. Do not treat earlier audit results as current configuration. Follow [SECURITY.md](../SECURITY.md) for vulnerability reporting. Workflows declare their own permissions; inspect the checked-in workflow and hosted settings before changing credentials or publication permissions.

## Repository features and licensing

- Visibility: **public**.
- Discussions: **disabled**.
- Wiki: disabled. Issues and Projects: enabled.
- The root `LICENSE` is committed and applies the MIT License to PlayniteCmdPal-authored material. Third-party code, assets, SDKs, trademarks, and dependencies retain their own terms; see [Licensing and release readiness](LICENSING-AND-RELEASE.md) and `third-party/THIRD-PARTY-NOTICES.md`. Public visibility alone does not grant permission to reuse third-party material.
- Use the [GitHub Release workflow](GITHUB-RELEASE-WORKFLOW.md) only after a successful exact-commit Release Candidate run. Do not create version tags manually. The draft contains the PEXT, both explicitly labelled `_test-signed.msix` files, and `SHA256SUMS`. Once the matching Store version is publicly available, Store promotion adds the standard Store-signed x64 and ARM64 downloads and regenerates the checksums for all five binaries. The CI alternatives are untrusted by default. No combined Store upload container is generated. Keep CI evidence, test certificates, and private keys out of GitHub Release assets.
- Automatic deletion of merged head branches is not recorded here as verified.

## CI status badges

The README badges link to Windows CI and CodeQL results for `main`. The badge workflows are `.github/workflows/ci.yml` and `.github/workflows/codeql.yml`; a badge is not evidence for a different commit.

## Release policy

Do not prepare a GitHub Release or version tag until the exact `main` candidate meets the [release packaging gates](RELEASE-PACKAGING.md):

1. Commit the license, review direct and transitive dependencies and the shipped notices, and resolve release-blocking flags.
2. Require successful CI and strict package inspection for the candidate. Document manual smoke checks for deployment, Command Palette discovery, bridge installation and refresh, and real Playnite search and launch. Keep package inspection, automated smoke tests, and desktop integration evidence separate.
3. Review the artifact contents, version, release notes, checksums, and signing decision. The maintainer must explicitly approve the exact artifacts and each external publication action. Do not publish on engineering test evidence alone.

Publish via the approval-gated workflow from `main` only. Never tag or release from `dev`. Microsoft Store remains the primary public install route; WinGet is pending and is not a substitute. Follow the [GitHub Release workflow](GITHUB-RELEASE-WORKFLOW.md) for draft preparation, publication approval, and Store promotion.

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
