# WERD-95 documentation validation

## Base and scope

The user synchronized `dev` to `main` before this change. Both were verified at `85cc983f5c8f94d2795d121995d516a510250541`. The edit changes documentation only. The pre-edit README is preserved verbatim in [the history copy](README-before-WERD-95.md); its original root-relative navigation is historical, not intended for use from the archive directory.

## Checks performed

- Read the current README, contribution policy, developer setup, SDK pin, CI script and workflow, release workflow, and PR template.
- Confirmed published v0.0.9 release metadata describes Store-signed standard MSIX downloads, separately test-signed alternatives, the PEXT, and checksums. The Store product URL is carried forward from the current main README and release documentation; live Store page availability was not independently tested here.
- Compared the architecture overview with plugin publication, snapshot adapter, fallback, and launch-revalidation implementation at the base commit. No architecture change is proposed.
- Checked 83 relative Markdown link occurrences in the proposed non-archived guides against base repository paths or proposed files. Fragment navigation and external HTTP availability were not exhaustively tested.
- Compared onboarding commands with `scripts/ci.ps1`, `global.json`, and the existing deployment guide. This is source verification, not an executed fresh-checkout run.

## Unexecuted and outstanding

This edit was made through GitHub repository operations, without a local Windows runtime. No local restore, build, automated tests, host deployment, or Playnite/PowerToys smoke test was executed here. The PR's Windows CI and CodeQL runs provide separate commit-specific results; do not treat this file as a passing test report.

The issue is not complete. Genuine current screenshots, an optimized animated demo, a playable short video, and a verified fresh-checkout Windows onboarding run remain outstanding. No mockups or invented recordings were added. Follow [the media capture guide](../assets/README.md) and record actual versions, provenance, and playback checks before completing those acceptance criteria.
