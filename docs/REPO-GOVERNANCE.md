# Repository Governance and Release Policy

This policy covers development on `main` and public releases. Workflows, Dependabot configuration, CODEOWNERS, and SECURITY.md do not enforce GitHub repository settings by themselves. Use the re-audit commands below to confirm hosted settings before relying on them.

## Branch model

- Repository visibility: **public**.
- Default and release branch: `main`. It is the only long-lived branch.
- Create short-lived feature, fix, and maintenance branches from the latest `main`; every pull request targets `main`.
- Merge pull requests after the required CI, security checks, review, and relevant validation pass. Squash and merge is preferred for focused changes.
- GitHub Releases and version tags are created from `main`, never from an unmerged feature branch.
- The active `Protect main` ruleset targets the default branch.
- There is no permanent `dev` branch, release-promotion pull request, or post-promotion branch synchronization procedure.

### Development and release cycle

1. Fetch the latest `main` and create a short-lived branch for one focused change.
2. Open a pull request targeting `main`; include tests, documentation, and the repository PR checklist.
3. Wait for required Windows CI, security checks, review, and relevant Release Candidate validation.
4. Merge the pull request into `main`. Squash and merge is preferred for ordinary feature work.
5. Prepare and publish releases from `main` using the approval-gated GitHub Release workflow. Release tagging, preparation, publication, and Store asset promotion remain explicit maintainer actions.
6. Delete the short-lived feature branch after merge. Never force-push `main`.

## Hosted branch protection

Verify hosted rulesets before relying on them. Repository files do not establish whether reviews, CI checks, deletion protection, or force-push protection are enforced. Use the re-audit commands below. Regardless of hosted enforcement, follow the PR, validation, and release-approval policy in this guide.

## CI coverage

- [Windows CI](../.github/workflows/ci.yml) runs Windows build/test and cross-platform release-tooling checks. The Windows job calls `scripts/ci.ps1`, which restores and builds the solution, runs the Core, Command Palette, and Playnite test projects, and runs the synthetic .NET Framework snapshot smoke test. Its packaging jobs run on eligible refs.
- The separate [Release Candidate workflow](../.github/workflows/release-candidate.yml) validates pull requests targeting `main`, packages pushes to `main`, and can also be run manually from `main`. It builds and inspects both architecture-specific MSIX packages for individual upload to the same Partner Center submission, packages the PEXT, uploads an exact-commit artifact, and runs the ARM64 install/uninstall smoke test. This smoke test does not validate ARM64 Command Palette activation.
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

Publish via the approval-gated workflow from `main` only. Never tag or release from an unmerged feature branch. Microsoft Store remains the primary public install route. The WinGet community manifest is accepted for the Store-signed MSIX package; keep its separate lifecycle checks and the Gallery metadata update aligned with the release process. Follow the [GitHub Release workflow](GITHUB-RELEASE-WORKFLOW.md) for draft preparation, publication approval, and Store promotion.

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
```
