# Contributing

For a first contribution, start with the [quick start and repository map](../CONTRIBUTING.md). This document retains detailed engineering and single-branch release policy.

Contributions to PlayniteCmdPal are accepted under the repository's MIT License. By submitting a contribution, you agree that it may be distributed under those MIT terms. You must have the right to submit the contribution and must identify and preserve any third-party code, assets, notices or restrictions included with it. The project license does not relicense third-party material.

## Before starting

- Read [README](../README.md), [PRD](../docs/PRD.md), [technical design](../docs/TECHNICAL-DESIGN.md), [research](../docs/RESEARCH.md), and [decisions](../docs/DECISIONS.md).
- Check open GitHub issues and pull requests for scope, dependencies, and acceptance criteria.
- For CmdPal provider/page/action work, read `.github/copilot-instructions.md`, `.github/instructions/cmdpal-extension.instructions.md`, and the relevant guidance under `.github/skills/`.
- Avoid duplicating work already tracked in GitHub issues and pull requests.

## Workflow

1. Work from an issue with clear acceptance criteria.
2. Fetch the latest `main` and create a focused feature branch from it, named after the GitHub issue number or a short description.
3. Keep each pull request focused on one coherent change and target it at `main`.
4. Add tests for behavior changes and update documentation when decisions or developer workflows change.
5. Run `.\scripts\ci.ps1` on Windows to restore, build, and run the same checks as CI, or run the individual test projects described in [Testing](../docs/TESTING.md).
6. Open a pull request using the repository template and link the related GitHub issue, if one exists.
7. Wait for Windows CI and security checks; address failures before merging.
8. Merge feature pull requests into `main` with **Squash and merge** (preferred) or **Rebase and merge**. Do not use **Create a merge commit** unless a specific change requires preserving merge topology.

### Release process

- `main` is the only long-lived branch. Create short-lived feature, fix, and maintenance branches from the latest `main`.
- Every pull request targets `main`; there is no permanent `dev` branch and no `dev` → `main` promotion pull request.
- Merge only after required CI, security checks, review, and any relevant release-candidate validation have passed.
- Create version tags and GitHub Releases from `main` using the approval-gated release workflow. Release preparation and publication remain explicit maintainer actions.
- Delete short-lived branches after their pull requests are merged. Do not force-push `main`.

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
