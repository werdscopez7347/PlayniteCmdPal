# GitHub Release workflow

**Purpose:** Create the version tag and editable GitHub draft automatically from a validated main commit, then publish only after explicit maintainer approval. This workflow publishes the Playnite companion plugin only; it does not publish the MSIX packages to GitHub Releases or submit anything to Microsoft Store, Gallery, or WinGet.

## What gets released

GitHub Releases contain exactly:
- PlayniteCmdPalBridge.pext
- SHA256SUMS

The Command Palette MSIX packages, Partner Center .msixupload, test-signing certificate, private keys, and CI evidence are not GitHub Release assets.

## Normal release process

1. Merge the intended release into main. Do not create a tag manually.
2. The Release Candidate workflow starts automatically on the main push. It builds and inspects both MSIX architectures, creates the Store upload container, packages the companion PEXT, uploads the exact-commit artifact, and runs the ARM64 install/uninstall smoke test.
3. Wait for the complete Release Candidate workflow to succeed. Its artifact is named playnitecmdpal-release-candidate-<main-commit-sha>.
4. Open Actions → Create GitHub Release → Run workflow. Select branch main and action prepare. There is no tag input.
5. The workflow reads package.semverVersion from scripts/release/release_expectations.json, derives the tag v<semverVersion>, and checks for a successful Release Candidate run and artifact for the exact current main commit.
6. After validating the PEXT and checksum, the workflow creates the Git tag at that exact commit and creates an editable draft GitHub Release with generated notes, the PEXT, and SHA256SUMS. It records the source commit and candidate workflow run URL in the notes.
7. Review the draft title, notes, and two assets. Edit the notes as needed, retaining the source commit and workflow-run provenance.
8. Run Create GitHub Release again from main, this time with action publish. The workflow verifies the existing tag, candidate artifact, draft assets, checksum, and provenance.
9. GitHub pauses the publication job for approval in the protected github-release-publication environment. Once approved, the workflow publishes the draft.

## Important behavior

- No manual tag creation. The prepare action creates the version tag through the GitHub API only after candidate validation succeeds. The tag points to the exact main commit used by the candidate.
- The workflow never moves or force-updates an existing tag. If the expected tag already points elsewhere, preparation fails closed.
- The release version is controlled by the reviewed release_expectations.json; the workflow does not guess or increment versions.
- Both actions must be dispatched from main.
- Publication never occurs during preparation. A human must approve the protected publication environment.
- A rerun of preparation verifies an existing matching draft; it does not replace its assets or overwrite edited notes.
- A rerun after publication verifies the published release and becomes a no-op.
- Missing/expired artifacts, failed candidate builds, wrong-commit tags, unexpected assets, checksum mismatches, or missing provenance block the process.
- The candidate artifact is retained for 14 days. Prepare the release while the artifact is available.

## One-time environment configuration

In repository Settings → Environments, configure the environment named github-release-publication with at least one required reviewer authorized to approve public releases. The workflow checks the environment API and fails closed if a non-empty required-reviewer rule is absent. The environment approval is the actual publication gate; the preparation action does not use this environment.

## Troubleshooting

- Release Candidate does not appear: open Actions → Release Candidate and inspect the run triggered by the main push. The workflow is now a separate Actions workflow rather than a hidden job inside Windows CI.
- Candidate is still running or failed: wait for it to finish or inspect the failing job. Do not start release preparation until the entire workflow, including ARM64 smoke test, succeeds.
- No successful candidate for this commit: run Release Candidate manually from main, wait for success, then retry preparation.
- Tag already exists at another commit: stop. Do not force-move it. Resolve the tag/release state deliberately before another release attempt.
- Draft already exists: preparation validates the exact assets and checksum and preserves the draft. If assets need replacement, correct/delete the draft deliberately before rerunning preparation.
- Publication is blocked: verify the required-reviewer rule on github-release-publication and approve the pending deployment.
