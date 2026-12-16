# Contributing

For a first contribution, start with the [quick start and repository map](../CONTRIBUTING.md). This document retains detailed engineering and maintainer release-promotion policy.

Contributions to PlayniteCmdPal are accepted under the repository's MIT License. By submitting a contribution, you agree that it may be distributed under those MIT terms. You must have the right to submit the contribution and must identify and preserve any third-party code, assets, notices or restrictions included with it. The project license does not relicense third-party material.

## Before starting

- Read [README](../README.md), [PRD](../docs/PRD.md), [technical design](../docs/TECHNICAL-DESIGN.md), [research](../docs/RESEARCH.md), and [decisions](../docs/DECISIONS.md).
- Check open GitHub issues and pull requests for scope, dependencies, and acceptance criteria.
- For CmdPal provider/page/action work, read `.github/copilot-instructions.md`, `.github/instructions/cmdpal-extension.instructions.md`, and the relevant guidance under `.github/skills/`.
- Avoid duplicating work already tracked in GitHub issues and pull requests.

## Workflow

1. Work from an issue with clear acceptance criteria.
2. Fetch the latest `dev` and create a focused feature branch from it, named after the GitHub issue number or a short description.
3. Keep each pull request focused on one coherent change and target it at `dev`.
4. Add tests for behavior changes and update documentation when decisions or developer workflows change.
5. Run `.\scripts\ci.ps1` on Windows to restore, build, and run the same checks as CI, or run the individual test projects described in [Testing](../docs/TESTING.md).
6. Open a pull request using the repository template and link the related GitHub issue, if one exists.
7. Wait for Windows CI and security checks; address failures before merging.
8. Merge feature pull requests into `dev` with **Squash and merge** (preferred) or **Rebase and merge**. Do not use **Create a merge commit**; the release promotion from `dev` to `main` must remain eligible for Rebase and merge.

### Release promotion and branch synchronization

- The maintainer opens a separate `dev` → `main` pull request only when the release candidate is ready and an explicit GO decision has been recorded. Review and merge that PR with **Rebase and merge**.
- After the promotion, wait until all feature PRs targeting `dev` are merged or closed. Rebase any still-needed feature branches onto the new `dev` before merging them.
- GitHub Rebase and merge creates new commit IDs on `main`. Therefore, after confirming there is no unmerged or unpromoted work on `dev`, reset `dev` to the promoted `origin/main` and update the remote with a lease:

  ```powershell
  git fetch origin
  git switch dev
  git status --short
  git log --oneline origin/main..origin/dev
  git log --oneline origin/dev..origin/main
  # Review both logs; do not discard commits that are not included in the promotion.
  git reset --hard origin/main
  git push --force-with-lease origin dev
  git fetch origin
  git rev-parse origin/main origin/dev
  ```

  The final two SHAs must match. Use `origin/main`, not a potentially stale local `main`, as the reset target. Never force-push `main`.
- This reset is required after each Rebase-and-merge promotion. It synchronizes history, not just files, and provides a clean base for the next development cycle.
- See [Repository Governance](../docs/REPO-GOVERNANCE.md#development-and-release-cycle) for the full branch policy and rationale.

## Engineering rules

- Playnite remains the source of truth for library data and launch behavior.
- Use the checked-in generated CmdPal template and current official Microsoft documentation.
- Keep core search logic independent of CmdPal and Playnite SDK types.
- Do not write to Playnite's database or use UI automation.
- Never commit credentials, real library exports, private game metadata, machine-specific paths, or build output.
- Record architecture decisions in `docs/DECISIONS.md` and new evidence in `docs/RESEARCH.md`.
- Do not include clock/timer features; they belong to a separate project.

## Local build

Use the SDK and commands documented in [Developer Setup](../docs/DEVELOPER-SETUP.md). The checked-in solution is `PlayniteCmdPal.sln`; `.\scripts\ci.ps1` is the single entry point for the automated checks. If the generated template fails to build, report the exact command, SDK version, and sanitized error output rather than silently changing package versions.

Tests must stay synthetic and deterministic: no real library data, no environment-gated or skipped tests, and no dependence on a locally installed Playnite or PowerToys. See [Testing](../docs/TESTING.md).

## Security

Do not report exploitable vulnerabilities in public issues. Follow [SECURITY.md](../SECURITY.md).
