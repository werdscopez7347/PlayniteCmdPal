

**Release-gate summary:** the project selects the stable .84 package whose relevant `net8.0` assets are enumerated by REDIST and preserves the two shipped projection DLLs unmodified. Individual Microsoft confirmation is not an engineering prerequisite for this path. The current CI candidate has zero redistributed-runtime inventory flags, verified runtime notices, and matching-publisher test signatures for both architectures. This is not a legal opinion: downstream terms, copyright and indemnification conditions still require channel-specific review before public distribution. x64 VM lifecycle/Command Palette activation, Partner Center product/listing confirmation, Store certification and explicit maintainer GO remain separate release gates.

The Windows SDK package choice and the byte-preserving publish configuration are implemented on the branch that made the decision; the targeting-pack migration was not modified. These changes do not authorize public binary distribution.
### Audit limitations

- The inventory JSON remains git-ignored in the repository, but the current CI candidate artifact includes the generated JSON and its SHA-256. PR #50 CI now runs release preflight, x64/ARM64 publish and MSIX packaging, signature verification, strict inspection, Store upload packaging and PEXT packaging; the ARM64 Windows runner also installs/verifies/uninstalls the ARM64 package. CI does not validate PowerToys Command Palette activation, x64 VM lifecycle, Store certification or production signing. Historical .84/2026-11-05 package hashes are superseded by the current candidate record in [RELEASE-PACKAGING.md](RELEASE-PACKAGING.md).
- Package metadata can change between versions; every dependency upgrade requires re-running the generator and revisiting this section.
- This document is not legal advice. Escalate open items to the maintainer and, where warranted, to qualified counsel before the first public binary release.

## Assets and artwork

- The seven checked-in `PlayniteCmdPal/Assets/` PNGs are original PlayniteCmdPal artwork (a custom gamepad/command-prompt mark and wordmark) generated for this project. They do not include Playnite or Microsoft logos, nor PowerToys extension template artwork. Do not add third-party logos, trademarks or artwork without permission, and review any future asset individually.
- Third-party icons or media fetched at run time are not redistributed by this repository; if that changes, extend `third-party/THIRD-PARTY-NOTICES.md` and this section.

## Package identity and signing

`PlayniteCmdPal/PlayniteCmdPal.csproj` and `PlayniteCmdPal/Package.appxmanifest` both configure the package Publisher as `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`, with package identity `werdscopez7347.PlayniteforCommandPalette`. The previously documented local test certificate used subject `CN=PlayniteCmdPal`; that test does not validate the current publisher identity. PR #50 candidate run 46244048482 now creates an ephemeral test certificate whose subject matches the configured Publisher, signs both architectures and verifies their signature chains; the ARM64 runner install/verify/uninstall smoke test passed. The exact x64 candidate still requires installation and Command Palette/lifecycle validation in the Windows 11 VM. This CI certificate is not a production publisher identity; the Store applies production signing after certification. The production signing path is documented in [MSIX signing](MSIX-SIGNING.md). Public distribution must use a publisher identity the distributor controls. The package version is `0.0.8.0` and must stay synchronized with the selected release version and `scripts/release/release_expectations.json`.

## Before the first public release

1. Complete the Windows SDK downstream-terms, copyright and indemnification review for each distribution channel, and the remaining build-tool licence assessment. The .84 REDIST asset path and runtime notices are technically verified; no redistributed-runtime inventory flags are currently open. Obtain permission where needed; do not ship unverified third-party artwork or code. CI regenerates the inventory and runs release preflight/build/strict inspection on every candidate; see the [release candidate record](RELEASE-PACKAGING.md#latest-release-candidate--2026-11-29-pr-50).
2. Re-run and review the dependency inventory whenever package versions or project references change. The current candidate inventory and hash are recorded above and in `RELEASE-PACKAGING.md`.
3. Apply the versioning, release-channel, release-notes and changelog policy above.
4. Confirm the Partner Center Product ID/listing and final display metadata. The CI test signer validates that the manifest Publisher is correct, but it is not a production publisher certificate; the Store signing/certification path must be completed. Confirm artifact contents and required third-party notices for each distribution channel, including `THIRD-PARTY-NOTICES.md`, `Microsoft-PowerToys-LICENSE.txt`, the project `LICENSE`, and the .NET runtime notices.
5. Complete the Windows build, deployment, integration and security checks tracked by the project; do not describe the template as a verified release.
