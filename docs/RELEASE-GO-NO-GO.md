# Public release go/no-go review

**Review date:** 2026-11-29  
**Decision:** **NO-GO — do not publish binaries or submit the Command Palette Gallery listing.**  
**Scope:** Evidence review for WERD-83. This document does not authorize Store submission, GitHub Release publication, WinGet publication, or a Gallery pull request.

## Decision summary

The M6 engineering work is substantially complete, and clean-Windows validation evidence now exists. The project is not yet release-ready because the reviewed MSIX hashes predate the latest shipped-notice correction, the dependency inventory still contains unresolved review flags, Windows SDK downstream licence obligations have not been cleared for the intended distribution channels, and no live Store/WinGet install source or Gallery listing is available. Release notes, the supported-version matrix, and explicit maintainer approval are also not finalized.

A passing historical package inspection is not evidence for a package rebuilt from the current `dev` tree.

## M6 dependency evidence

| Gate | Recorded state | Evidence and qualification |
|---|---|---|
| WERD-69 — clean Windows 11 setup/integration | Done | [PR #44](https://github.com/werdscopez7347/PlayniteCmdPal/pull/44) records the independent Windows 11 setup and integration walkthrough, including Visual Studio 2026 Community 18.12.1, PowerToys 0.101.2362.0, Playnite 10.65, .NET SDK 10.0.404, and Python 3.13.17. The Linear issue's acceptance checkboxes remain unchecked despite its Done status and merged evidence; reconcile the checklist when closing the release review. |
| WERD-76 — REDIST-listed SDK projection assets | Done | [PR #23](https://github.com/werdscopez7347/PlayniteCmdPal/pull/23) selected the .84 package path and records byte-preservation evidence. This is an engineering/package-selection result, not a waiver of downstream SDK licence conditions. |
| WERD-77 — stable SDK targeting pack | Done | [PR #24](https://github.com/werdscopez7347/PlayniteCmdPal/pull/24) and [PR #40](https://github.com/werdscopez7347/PlayniteCmdPal/pull/40) record the stable targeting-pack migration and runtime-notice work. ARM64 installation and activation on ARM64 hardware remain untested. |
| WERD-78 — dependency inventory/runtime notices | Done | [PR #26](https://github.com/werdscopez7347/PlayniteCmdPal/pull/26) records the Windows audit. [PR #43](https://github.com/werdscopez7347/PlayniteCmdPal/pull/43) refreshes the audit and shipped notices for the newer package graph. Five inventory review flags remain in that refreshed record, four within shipped classifications; each needs a documented disposition before release approval. |
| WERD-79 — Store identity/signing path | Done | [PR #25](https://github.com/werdscopez7347/PlayniteCmdPal/pull/25) applies the supplied Partner Center identity and documents Store-managed signing. The current Partner Center dashboard/product ID and certification are not evidenced as complete. |
| WERD-81 — x64/ARM64 MSIX candidates | Done | [PR #42](https://github.com/werdscopez7347/PlayniteCmdPal/pull/42) records strict inspection of both architectures. Its recorded hashes are for the earlier candidate and must not be reused as hashes for the current tree. |
| WERD-82 — package lifecycle validation | Done in Linear | The issue discussion records clean install/first launch, in-place upgrade and state retention, uninstall/preservation, forward recovery, and a local 0.0.9.0-to-0.0.8.0 downgrade on a disposable Windows 11 VM. The VM evidence identifies Windows 11 Pro 26H2 build 26300.9974, PowerToys 0.102.3101, Playnite 10.65, and a 47-game Playnite library. The test packages were locally test-signed; this does not validate Store certification, WinGet rollback, or ARM64 runtime activation. As with WERD-69, the Linear acceptance checkboxes remain unchecked despite the Done status and discussion evidence; reconcile them against the recorded results. |

## Release blockers

### 1. Rebuild and re-inspect the current release candidate

The previous WERD-81 candidate was version 0.0.8.0:

| Architecture | Previous SHA-256 |
|---|---|
| x64 | `C2F101A0D2F9943C4B5318D78FC2DEDCD5F0F570180C47F532379CA25BFDE8C4` |
| ARM64 | `45CEA6BEC5B4B2E2C4E0897C359AB89FA5A3F50E63B877F154D207935BF823D9` |

[PR #43](https://github.com/werdscopez7347/PlayniteCmdPal/pull/43) corrected the versions and attribution in `third-party/THIRD-PARTY-NOTICES.md`, which is included in the MSIX payload. The PR explicitly notes that this changes package bytes. Therefore:

- Regenerate the dependency inventory from a clean restore of the current `dev` tree.
- Resolve or explicitly approve all five remaining inventory review flags.
- Run release preflight, build, signing, and strict inspection for x64 and ARM64 from one clean, recorded commit.
- Record the new package filenames, versions, source commit, signer subject, tool versions, inspection results, and SHA-256 hashes.
- Replace the historical hashes in the release record only after the new evidence bundle passes.

### 2. Resolve distribution and licensing obligations

The REDIST-listed SDK asset selection is documented, and individual written Microsoft confirmation is not an engineering prerequisite for that selected path. However, the Windows SDK licence's downstream distributor/end-user terms, copyright conditions, and indemnification conditions remain subject to channel-specific review. The repository explicitly states that this is not a legal opinion or a completed legal clearance.

The refreshed dependency audit also has five review flags. Their exact package-level dispositions must be recorded and reflected in the release approval evidence. Do not treat the WERD-78 Done status as proof that the later audit flags were all cleared.

### 3. Complete the actual distribution sources

- **Microsoft Store:** Reconfirm the package identity in the Partner Center product dashboard, produce the Store submission bundle from the final version, complete package validation and certification, and record the real product ID and Store URL. Store-managed production signing occurs after certification; the local test certificate is not a production signing identity.
- **GitHub Releases:** Define and validate the direct-download trust/signing approach separately from Store signing. Publish only the newly inspected artifacts after approval.
- **WinGet:** Select and verify the actual package identifier, installer URL, architecture declarations, hashes, upgrade/uninstall behavior, and the `windows-commandpalette-extension` discovery tag. No guessed package ID or URL is acceptable.
- **Command Palette Gallery:** Replace the unlisted template placeholders only after at least one supported install source is live. Validate the final metadata and icon against the current official schema, ensure the source identifier resolves to the actual package, then prepare the separate PR to `microsoft/CmdPal-Extensions`. The Gallery is a catalogue, not a binary host.

### 4. Finalize user-facing release material

- Create release notes for the actual release version and date, with verified requirements, install source, upgrade/uninstall instructions, known issues, package filenames and new hashes.
- Finalize a support matrix with only versions actually tested and intended to be supported. Distinguish the Windows/PowerToys/Playnite combinations used in WERD-69 and WERD-82; do not infer ARM64 runtime support from archive inspection.
- Ensure third-party notices and the .NET Library License reference match the exact rebuilt payload.
- Reconcile the release packaging guide's historical status text with the completed WERD-69/WERD-82 evidence and the newer PR #43 notice/inventory state.

## Required approval sequence

1. Resolve the inventory flags and channel-specific licensing/distribution review.
2. Rebuild and strictly inspect both architectures from the final clean `dev` commit; record new hashes.
3. Confirm the Store product identity and complete the intended live install-source workflow(s).
4. Validate the final Gallery metadata against a real supported install source and the official schema.
5. Finalize release notes and the tested support matrix.
6. Reconcile the WERD-69/WERD-82 Linear acceptance checklists with their evidence, then have the maintainer explicitly record **GO** or **NO-GO** for publication and separately approve the Gallery contribution.

Until those steps are evidenced, the release decision remains **NO-GO**. WERD-83 must not publish packages or submit the Gallery PR itself.
