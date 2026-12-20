# GitHub Release workflow

**Purpose:** Create the version tag and editable GitHub draft automatically from a validated `main` commit, then publish only after explicit maintainer approval. GitHub Releases use Microsoft Store-signed MSIX packages as the standard x64/ARM64 downloads when the matching Store version is publicly available. The CI test-signed packages remain available as explicitly labelled alternatives. The companion Playnite plugin remains a separate `.pext` download.

## Public release assets

After the Store-package promotion workflow succeeds, every GitHub Release contains exactly these six assets:

- `PlayniteCmdPalBridge.pext` ΓÇö companion plugin installed separately in Playnite.
- `PlayniteCmdPal_0.0.9.0_x64.msix` ΓÇö **default x64 download; Microsoft Store-signed**.
- `PlayniteCmdPal_0.0.9.0_arm64.msix` ΓÇö **default ARM64 download; Microsoft Store-signed**.
- `PlayniteCmdPal_0.0.9.0_x64_test-signed.msix` ΓÇö optional CI test-signed x64 package.
- `PlayniteCmdPal_0.0.9.0_arm64_test-signed.msix` ΓÇö optional CI test-signed ARM64 package.
- `SHA256SUMS` ΓÇö SHA-256 checksums for the PEXT and all four MSIX packages.

The filenames are derived from `scripts/release/release_expectations.json`; the examples above reflect version 0.0.9. The test-signed packages are signed with an ephemeral CI certificate and are not trusted by a normal Windows installation by default. They are retained for diagnostics and fallback testing, not presented as the recommended install.

Before Store promotion completes, a newly prepared draft contains the PEXT, both `_test-signed.msix` files, and a `SHA256SUMS` covering those three binaries. The standard MSIX filenames are reserved for the Store-signed packages. No combined Store upload container is generated. CI evidence, test certificates and private keys are never GitHub Release assets.

## Normal release process

1. Merge the intended release into `main`. Do not create a tag manually.
2. The Release Candidate workflow starts automatically on the main push. It builds and inspects separate x64 and ARM64 MSIX packages for individual upload to the same Partner Center submission, packages the companion PEXT, uploads the exact-commit artifact, and runs the ARM64 install/uninstall smoke test.
3. Wait for the complete Release Candidate workflow to succeed. Its artifact is named `playnitecmdpal-release-candidate-<main-commit-sha>`.
4. Open Actions ΓåÆ Create GitHub Release ΓåÆ Run workflow. Select branch `main` and action `prepare`. There is no tag input.
5. The workflow reads `package.semverVersion` and both architecture filenames from `scripts/release/release_expectations.json`, then finds a successful Release Candidate run and artifact for the exact tagged source commit.
6. The workflow stages the PEXT and both CI test-signed MSIX packages under the explicit `_test-signed` filenames, generates `SHA256SUMS`, and validates the exact four-file draft asset set.
7. The workflow creates the version tag when needed and creates an editable draft with generated notes and those four assets. It records the source commit and candidate workflow run URL in the notes.
8. Review the draft title, notes, and four initial assets. The two MSIX files are explicitly labelled CI test-signed alternatives. Retain the source commit and CI workflow-run provenance in the release description.
9. Run Create GitHub Release again from `main`, this time with action `publish`. The workflow verifies the tag, exact-commit candidate artifact, allowed asset set, checksums/provenance and remote asset digests.
10. GitHub pauses the publication job for approval in the protected `github-release-publication` environment. Once approved, the workflow publishes the draft.
11. Once the matching package version is publicly available from Microsoft Store, run Actions ΓåÆ Upload Microsoft Store-signed MSIX packages ΓåÆ Run workflow on `main`, with the matching release tag (for example, `v0.0.10`). If repository variable `STORE_RELEASES_ENABLED=true` is configured for that exact release, the publish workflow dispatches this step automatically. The Store workflow uses Product ID `9NJHQ2QW93NK` and the pinned Marketplace action revision. It downloads the Store packages, checks package identity/version/architecture and the presence of embedded MSIX signatures, promotes them to the standard filenames, preserves the CI packages with `_test-signed` suffixes, and regenerates `SHA256SUMS` for all five binaries.

## Store upload automation

The Store upload workflow is deliberately gated because the Marketplace action downloads the latest publicly available Store package. The package version must match the GitHub release tag. Do not enable automatic dispatch until the Store listing is live and the Store's latest package is the version being released.

- The workflow is `.github/workflows/store-msix-release.yml` and uses the confirmed Store Product ID `9NJHQ2QW93NK`.
- The Marketplace action is pinned to commit `80b980b3065f16557b6c450e9efe2144344b589f`, rather than a mutable version tag.
- To enable automatic dispatch after a GitHub Release is published, set repository variable `STORE_RELEASES_ENABLED=true` only when the Store's latest public package is exactly the version being released. Set it back to `false`/unset before publishing a GitHub version that is not yet public in Store; otherwise the Marketplace action may target the older Store version. Leave it unset/false while the Store listing is unpublished.
- The dispatch is a separate workflow run. Check that run succeeds before treating the standard MSIX filenames as Store-signed downloads. A successful promotion also prepends the official **Get it from Microsoft** badge to the GitHub Release description; reruns do not duplicate it.
- For the already-published release, manually run the Store upload workflow after the Store package is public and its latest version matches the release tag. The workflow first uploads temporary `_store-signed` assets; it does not rename or delete existing release assets unless both architectures and all package checks pass.
- If the latest Store version does not match the requested tag, the promotion workflow fails without replacing the release's existing assets. Confirm the Store version before retrying.
- The action can upload the latest Store package only; it does not select an arbitrary historical Store package.

## Important behavior

- No manual tag creation. The prepare action creates the version tag through the GitHub API only after candidate validation succeeds. The tag points to the exact main commit used by the candidate.
- An existing tag is never moved or force-updated. When preparing an existing draft, the workflow uses the existing tag's commit if it is an ancestor of current `main`, then validates the candidate artifact for that exact commit.
- The release version and architecture package filenames are controlled by the reviewed `release_expectations.json`; the workflow does not guess or increment versions.
- Both release workflows must be dispatched from `main`.
- Publication never occurs during preparation. A human must approve the protected publication environment.
- Rerunning `prepare` reconciles the draft to the CI candidate and removes any Store-signed assets; rerun Store promotion afterward before publication.
- Rerunning Store promotion is safe: temporary Store assets are reused, and the workflow verifies the complete final asset set and SHA-256 digests.
- A rerun of `publish` after publication verifies the published release and becomes a no-op; it accepts either the pre-Store four-file set or the final six-file set.
- Missing/expired artifacts, failed candidate builds, wrong-commit tags, unexpected assets, missing architecture packages, checksum mismatches, or missing provenance block the process.
- The candidate artifact is retained for 14 days. Prepare or reconcile the release while the artifact is available.

## One-time environment configuration

In repository Settings ΓåÆ Environments, configure the environment named `github-release-publication` with at least one required reviewer authorized to approve public releases. The workflow checks the environment API and fails closed if a non-empty required-reviewer rule is absent. The environment approval is the actual publication gate; the preparation action does not use this environment.

## Troubleshooting

- Release Candidate does not appear: open Actions ΓåÆ Release Candidate and inspect the run triggered by the main push. The workflow is a separate, visible Actions workflow.
- Candidate is still running or failed: wait for it to finish or inspect the failing job. Do not start release preparation until the entire workflow, including ARM64 smoke test, succeeds.
- Store upload workflow cannot find a matching release: confirm that the latest publicly available Store package version matches the release tag's first three version components.
- Store package validation fails: do not replace the existing release assets. Inspect the Store package version, identity, architecture and embedded signature before retrying.
- Draft already exists: run `prepare` to reconcile the CI test-signed assets in place. The tag and manually edited description are preserved; run Store promotion again afterward if Store downloads are ready.
- Publication is blocked: verify the required-reviewer rule on `github-release-publication` and approve the pending deployment.
