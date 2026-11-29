# Approval-gated GitHub Release workflow

**Status:** Implementation specification for WERD-89. This workflow prepares a draft and publishes only after explicit maintainer approval. It does not approve Store submission, Gallery publication, WinGet distribution, or any other external channel.

## Release boundary

The repository produces two distinct products. GitHub Releases carry the Playnite companion plugin, `PlayniteCmdPalBridge.pext`, and its `SHA256SUMS` file. They do **not** carry the Command Palette MSIX packages, the Partner Center `.msixupload` container, test-signing certificates, private keys, or CI evidence bundles. The Store submission and Gallery listing remain separate release activities. The Store remains the primary Command Palette install channel; WinGet is deferred.

## Prerequisites

Before creating a version tag:

1. Complete the release-readiness work and record the maintainer's explicit GO decision for the intended release commit.
2. Merge the release-promotion PR into `main` using the repository's documented Rebase and merge process, then synchronize `dev` as described in [Repository Governance](REPO-GOVERNANCE.md).
3. Confirm the post-promotion `main` CI run has completed successfully. The `release-candidate` and ARM64 smoke-test jobs must pass and produce the exact-commit artifact `playnitecmdpal-release-candidate-<commit-sha>`.
4. Confirm `scripts/release/release_expectations.json` contains the intended SemVer release version. The workflow accepts only the exact tag `v<semverVersion>`; it does not infer or increment versions.
5. Create and push that version tag at a commit already contained in `main`. The workflow never creates or moves tags.

A tag on `dev`, a tag whose commit is not reachable from `main`, a tag with a version different from the reviewed expectation, or a tag without a successful exact-commit main CI artifact is rejected.

## Prepare an editable draft

Run **Approval-gated GitHub Release** manually from the Actions tab with:

- `action=prepare`
- `tag=v<semverVersion>`

The workflow verifies the tag and its main ancestry, finds the successful `ci.yml` run for that exact commit, and downloads its release-candidate artifact. It validates the PEXT checksum and requires the release asset directory to contain exactly `PlayniteCmdPalBridge.pext` and `SHA256SUMS`. The workflow then creates a GitHub draft release with generated release notes and appends the exact source commit and CI run URL as build provenance. Draft creation is not publication; the maintainer can edit the notes before publishing but must retain those provenance lines.

If a draft already exists, the workflow verifies its exact asset set and checksums. It does not overwrite assets or regenerate edited notes. A published release is never modified by the prepare action.

## Publish after review

1. Open the draft release on GitHub and review/edit the generated title and notes. Include the relevant source links and required companion-plugin installation guidance.
2. Confirm that the assets are exactly the PEXT and its checksum and that the checksum matches.
3. Dispatch the workflow again with `action=publish` and the same tag.
4. The validation job rechecks the tag, main ancestry, exact-commit successful CI artifact, draft assets and checksums.
5. The publication job targets the protected GitHub Environment named `github-release-publication`. GitHub must be configured to require maintainer approval for this environment. Before entering the protected publication job, the workflow also queries the environment settings and fails closed unless a non-empty required-reviewer rule is present. The job cannot publish until that environment approval is granted.

The workflow checks that the draft still exists, has non-empty notes, and retains the source-commit and CI-run provenance immediately before changing it from draft to published. A rerun after successful publication verifies the published release and becomes a no-op. Existing releases with unexpected assets or mismatched checksums fail closed.

## One-time GitHub environment configuration

In repository **Settings → Environments**, create `github-release-publication` and configure:

- Required reviewers: the maintainer(s) authorized to approve public releases.
- Prevent self-review where a second authorized reviewer is available; if the repository is solo-maintained, document the accepted self-approval policy and retain the GitHub approval record.
- Deployment branches/tags: restrict to the default branch (`main`) where supported by the repository's environment settings.

The workflow's `environment:` declaration alone does not create required reviewers. The workflow checks the environment API and refuses publication when the required-reviewer rule is absent. Configure and verify the environment's protection rules in GitHub Settings before relying on this gate. Keep workflow permissions limited to `contents: write`, `actions: read`, and `administration: read`. The administration permission is read-only and is used solely to verify that the publication environment has a required-reviewer rule; do not add repository or organization secrets for publication.

## Reruns and recovery

- Preparation is safe to rerun: an existing draft is accepted only when its exact two assets and checksum match the validated artifact. It is never silently replaced.
- Publication is safe to rerun: an already-published release is verified and treated as a no-op.
- Missing/expired artifacts, failed CI, unexpected assets, invalid tags, empty notes, and checksum mismatches block the workflow.
- To replace a draft asset intentionally, delete or correct the draft through the GitHub UI, then rerun preparation. Do not use this workflow to mutate a published release.
- The 14-day CI artifact retention window applies. Prepare the draft after the exact-commit CI artifact is available and before it expires.

## Maintainer commands

The workflow is intentionally manual. No tag-push trigger, automatic tag creation, or automatic publication is configured. The workflow does not create a GitHub Release merely because CI passes.
