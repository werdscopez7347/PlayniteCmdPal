> **Current status (2026-12-01):** This document preserves the historical 2026-11-29 NO-GO review; that decision is superseded for the initial Microsoft Store launch. The Store submission for Product ID `9NJHQ2QW93NK` has since been certified and published at https://apps.microsoft.com/detail/9NJHQ2QW93NK. The companion PEXT and release artifacts are published in [GitHub Release v0.0.9](https://github.com/werdscopez7347/PlayniteCmdPal/releases/tag/v0.0.9). This addendum does not rewrite the evidence or decisions recorded below. Post-publication installation/integration checks remain, and WinGet plus the Command Palette Extension Gallery are separate follow-up work.

# Public release go/no-go review

**Review date:** 2026-11-29  
**Decision:** **NO-GO — do not publish binaries or submit the Command Palette Gallery listing.**  
**Scope:** Evidence review for WERD-83. This document does not authorize Store submission, GitHub Release publication, WinGet publication, or a Gallery pull request.

## Decision summary

The M6 engineering work is substantially complete, and clean-Windows package lifecycle evidence exists. The project is not yet release-ready because the reviewed MSIX hashes predate the latest shipped-notice correction, the package-level disposition of the five inventory review flags has not been rechecked against a fresh current-tree inventory, Windows SDK downstream licence obligations have not been explicitly approved for the intended distribution channels, and no live Store/WinGet install source or Gallery listing is available. WERD-69's remaining developer-setup/integration acceptance, release notes, the supported-version matrix, and explicit maintainer approval also need reconciliation.

A passing historical package inspection is not evidence for a package rebuilt from the current `dev` tree.

## M6 dependency evidence

| Gate | Recorded state | Evidence and qualification |
|---|---|---|
| WERD-69 — clean Windows 11 setup/integration | Done in Linear; acceptance evidence incomplete | [PR #44](https://github.com/werdscopez7347/PlayniteCmdPal/pull/44) changes only `docs/DEVELOPER-SETUP.md`. The latest WERD-69 comment records Windows 11 CI/build/test results and lists the Visual Studio workload verification, Command Palette deployment/discovery, bridge install/catalog refresh, real-library search and game-launch checks as remaining. WERD-82 later provides overlapping package lifecycle evidence, but does not by itself close every WERD-69 developer-setup acceptance criterion. The issue description's acceptance boxes are still unchecked. |
| WERD-76 — REDIST-listed SDK projection assets | Done | [PR #23](https://github.com/werdscopez7347/PlayniteCmdPal/pull/23) selected the .84 package path and records byte-preservation evidence. This is an engineering/package-selection result, not a waiver of downstream SDK licence conditions. |
| WERD-77 — stable SDK targeting pack | Done | [PR #24](https://github.com/werdscopez7347/PlayniteCmdPal/pull/24) and [PR #40](https://github.com/werdscopez7347/PlayniteCmdPal/pull/40) record the stable targeting-pack migration and runtime-notice work. ARM64 installation and activation on ARM64 hardware remain untested. |
| WERD-78 — dependency inventory/runtime notices | Done | [PR #26](https://github.com/werdscopez7347/PlayniteCmdPal/pull/26) records the Windows inventory, both-RID runtime notices, and payload review. Its Linear acceptance criteria state that every flagged item has a documented resolution or explicit release hold. The 0.0.8.0 release inventory later reported five review flags (four in shipped classifications), with the JSON/evidence retained only on the Windows build machine. Do not label these five flags unresolved without inspecting their package-level dispositions; regenerate the inventory on the current tree and verify the dispositions still apply. |
| WERD-79 — Store identity/signing path | Done | [PR #25](https://github.com/werdscopez7347/PlayniteCmdPal/pull/25) applies the supplied Partner Center identity and documents Store-managed signing. The current Partner Center dashboard/product ID and certification are not evidenced as complete. |
| WERD-81 — x64/ARM64 MSIX candidates | Done | [PR #42](https://github.com/werdscopez7347/PlayniteCmdPal/pull/42) records strict inspection of both architectures. Its recorded hashes are for the earlier candidate and must not be reused as hashes for the current tree. |
| WERD-82 — package lifecycle validation | Done in Linear; evidence recorded | The issue discussion records clean install/first launch, in-place upgrade and state retention, uninstall/preservation, forward recovery, and a local 0.0.9.0-to-0.0.8.0 downgrade on a disposable Windows 11 VM. The environment is Windows 11 Pro 26H2 build 26300.9974, PowerToys 0.102.3101, Playnite 10.65. A later scope correction supersedes the earlier three-game references and records a 47-game Playnite library. The evidence confirms search/access and retained library/bridge state; it does not claim that every individual game was launched. The test packages were locally test-signed; this does not validate Store certification, WinGet rollback, or ARM64 runtime activation. The Linear acceptance checkboxes remain unchecked despite the Done status and detailed evidence. The recorded lifecycle tests apply to the earlier test-signed candidate; PR #43 changed shipped notices and the current manifest hardening removes an unused package capability, so the final package bytes differ. Re-run the required lifecycle checks against the final rebuilt package, then reconcile the checklist; do not treat the earlier hashes as evidence for the new candidate. |

## Release blockers

### 1. Rebuild and re-inspect the current release candidate

The previous WERD-81 candidate was version 0.0.8.0:

| Architecture | Previous SHA-256 |
|---|---|
| x64 | `C2F101A0D2F9943C4B5318D78FC2DEDCD5F0F570180C47F532379CA25BFDE8C4` |
| ARM64 | `45CEA6BEC5B4B2E2C4E0897C359AB89FA5A3F50E63B877F154D207935BF823D9` |

[PR #43](https://github.com/werdscopez7347/PlayniteCmdPal/pull/43) corrected the versions and attribution in `third-party/THIRD-PARTY-NOTICES.md`, which is included in the MSIX payload. The PR explicitly notes that this changes package bytes. Therefore:

- Regenerate the dependency inventory from a clean restore of the current `dev` tree.
- Regenerate the inventory against the current `dev` commit and verify that the five historical review flags still have documented package-level resolutions or explicit holds under the WERD-78 acceptance criteria. Resolve any new or stale flags; do not assume the historical count or dispositions remain current.
- Run release preflight, build, signing, and strict inspection for x64 and ARM64 from one clean, recorded commit.
- Record the new package filenames, versions, source commit, signer subject, tool versions, inspection results, and SHA-256 hashes.
- Replace the historical hashes in the release record only after the new evidence bundle passes.

PR #50 adds CI packaging for both architecture-specific MSIX files and the Partner Center `.msixupload`. The GitHub Release asset set is the PEXT, x64 MSIX, ARM64 MSIX, and a `SHA256SUMS` manifest covering all three binaries. The `.msixupload` remains a separate Partner Center submission artifact. Validate the exact candidate files and all three recorded hashes before publication.

### 2. Repeat lifecycle validation on the final rebuilt package

The WERD-82 VM evidence is valuable, but it predates the current final-candidate package bytes. PR #43 changed the shipped third-party notices, and the current release hardening removes the unused internetClient capability. Once the fresh x64 candidate is built, use the disposable Windows 11 VM to verify clean install/first launch, upgrade and state retention, uninstall/data preservation, and the documented recovery path on that exact package. Record its SHA-256 and environment versions, then reconcile the WERD-82 acceptance checklist. The ARM64 runner smoke test supplements this evidence; it does not replace x64 lifecycle validation.

### 3. Resolve distribution and licensing obligations

The REDIST-listed SDK asset selection is documented, and individual written Microsoft confirmation is not an engineering prerequisite for that selected path. However, the Windows SDK licence's downstream distributor/end-user terms, copyright conditions, and indemnification conditions remain subject to channel-specific review. The repository explicitly states that this is not a legal opinion or a completed legal clearance.

The refreshed dependency audit reports five review flags, but WERD-78's checked acceptance criterion says each flagged item had a documented resolution or explicit release hold. The git-ignored inventory/evidence bundle is not in the repository, so the current review cannot independently verify those exact dispositions. Regenerate the report on the current tree and inspect the five records; do not automatically treat them as five unresolved redistribution violations.

### 4. Complete the actual distribution sources

- **Microsoft Store:** Reconfirm the package identity in the Partner Center product dashboard, produce the Store submission bundle from the final version, complete package validation and certification, and record the real product ID and Store URL. Store-managed production signing occurs after certification; the local test certificate is not a production signing identity.
- **GitHub Releases:** Publish the inspected x64 and ARM64 MSIX packages, companion PEXT, and three-file checksum manifest after approval. The CI test signature is not a production trust identity; the Store remains the recommended installation route.
- **WinGet:** Select and verify the actual package identifier, installer URL, architecture declarations, hashes, upgrade/uninstall behavior, and the `windows-commandpalette-extension` discovery tag. No guessed package ID or URL is acceptable.
- **Command Palette Gallery:** Replace the unlisted template placeholders only after at least one supported install source is live. Validate the final metadata and icon against the current official schema, ensure the source identifier resolves to the actual package, then prepare the separate PR to `microsoft/CmdPal-Extensions`. The Gallery is a catalogue, not a binary host.

### 5. Finalize user-facing release material

- Finalize the draft [0.0.8 release notes](RELEASE-NOTES-0.0.8.md) with the certified Store URL, verified architecture support, companion-plugin install steps, final package filenames, and new hashes.
- Finalize the [Microsoft Store listing draft](STORE-LISTING.md), confirm the Partner Center product ID, and prepare genuine screenshots from the final release candidate.
- Finalize a support matrix with only versions actually tested and intended to be supported. Distinguish the Windows/PowerToys/Playnite combinations used in WERD-69 and WERD-82; do not infer ARM64 runtime support from archive inspection.
- Review the [privacy notice](../PRIVACY.md) against the final package and set the matching public privacy statement URL in Partner Center.
- Ensure third-party notices and the .NET Library License reference match the exact rebuilt payload.
- Reconcile the release packaging guide's historical status text with the completed WERD-69/WERD-82 evidence and the newer PR #43 notice/inventory state.

## Required approval sequence

1. Regenerate the current dependency inventory, verify each flagged package's recorded disposition, and complete the channel-specific licensing/distribution review.
2. Rebuild and strictly inspect both architectures from the final clean `dev` commit; record new hashes.
3. Confirm the Store product identity and complete the intended live install-source workflow(s).
4. Validate the final Gallery metadata against a real supported install source and the official schema.
5. Finalize release notes and the tested support matrix.
6. Reconcile the WERD-69/WERD-82 Linear acceptance checklists with their evidence; complete the remaining WERD-69 integration checks if they are still outstanding; then have the maintainer explicitly record **GO** or **NO-GO** for publication and separately approve the Gallery contribution.

Until those steps are evidenced and the maintainer explicitly records **GO**, the release decision remains **NO-GO**. WERD-83 is an approval review only: it must not publish binaries or submit the Gallery PR. Once GO is recorded, track the Store submission, GitHub Release publication, and Gallery contribution in a separate release-execution issue. WinGet remains deferred until its installer and trust model are validated.
