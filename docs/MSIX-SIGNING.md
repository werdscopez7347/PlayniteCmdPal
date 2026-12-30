# Microsoft Store package identity and MSIX signing

The [Microsoft Store listing](https://apps.microsoft.com/detail/9NJHQ2QW93NK) is live and is the primary installation channel. Install the separate companion plugin from the [latest PEXT download](https://github.com/werdscopez7347/PlayniteCmdPal/releases/latest/download/PlayniteCmdPalBridge.pext).

## 1. Distribution decision and authoritative identity

The primary distribution channel is **Microsoft Store using two separate MSIX files**, one for x64 and one for ARM64. The WinGet community manifest for the same Store-signed GitHub Release packages was merged in [PR #522191](https://github.com/microsoft/winget-pkgs/pull/522191). GitHub Releases also publish the architecture-specific MSIX files alongside the separate Playnite companion `.pext` plugin, release notes and checksums. Published Store-signed MSIX packages and separate test-signed diagnostic packages are not interchangeable. Verify the signature and checksums for the exact artifact. Windows does not trust the CI test signer by default. WinGet installs the GitHub-hosted MSIX directly; it does not use Store-managed delivery or Store-managed updates. Clean-machine WinGet lifecycle checks remain outstanding. The existing Command Palette Gallery entry uses the Store source; [PR #283](https://github.com/microsoft/CmdPal-Extensions/pull/283) adds WinGet as a second source.

The maintainer supplied the following Partner Center product identity values:

| Partner Center field | Value |
| --- | --- |
| Package/Identity/Name | `werdscopez7347.PlayniteforCommandPalette` |
| Package/Identity/Publisher | `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70` |
| Package/Properties/PublisherDisplayName | `werdscopez7347` |

The identity and publisher values are applied to `PlayniteCmdPal/Package.appxmanifest` and to the project properties `AppxPackageIdentityName` and `AppxPackagePublisher` in `PlayniteCmdPal/PlayniteCmdPal.csproj`. The project also sets `AppxPackageVersion` to `0.0.10.0`, matching the manifest. The package-level `Properties/DisplayName` must match the reserved Store product name, `Playnite for Command Palette`. The separate `uap:VisualElements` `DisplayName` remains the internal app label `PlayniteCmdPal`; `AppListEntry="none"` keeps that host out of the Start app list. `PublisherDisplayName` remains `werdscopez7347`.

Do not replace these identity values with the repository name, a display name, or a development certificate subject. Preserve the package identity across updates. If Partner Center later shows different identity values, stop and reconcile the discrepancy before building or submitting a package.

The Partner Center Store ID / Product ID supplied by the maintainer is `9NJHQ2QW93NK`. The public Store listing is live.

## 2. Store-managed signing

For packages distributed through Microsoft Store, the publisher does not need to purchase, provision, or manage a production code-signing certificate. Upload the x64 `.msix` and ARM64 `.msix` files individually to the same Partner Center submission, following the established process for this project. Do not combine them into a `.msixupload` or `.msixbundle`. Microsoft performs certification and signs the Store-distributed packages.

Consequences:

- Do not create a publisher-controlled certificate requirement for the Store submission path.
- Do not add a PFX, private key, certificate password, or signing token to this repository, an issue tracker, or release artifacts.
- Do not run a local self-signed certificate workflow as a substitute for Store signing.
- The GitHub-hosted MSIX files used by the WinGet manifest are already Store-signed. Downloading them directly or through WinGet is still a separate distribution path: it does not use Store-managed delivery, updates, or Store installation reputation.
- For direct downloads, verify the Microsoft signature chain, timestamp, and hash of the exact file. Do not imply that the Store manages installation or updates for a GitHub-hosted copy.

Microsoft references:
- [Code-signing options for MSIX](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options)
- [Publish Command Palette extensions in Microsoft Store](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/publish-extension-store)

## 3. Package build and Store submission

Follow Microsoft's current Command Palette Store publishing guide for the exact Partner Center workflow and packaging commands. The release candidate must:

1. Use the Partner Center identity values above. `python scripts/release/release_tool.py preflight` fails when the manifest, project, or reviewed expectations disagree.
2. Upload the x64 `.msix` and ARM64 `.msix` files individually to the same Partner Center submission. The workflows retain both packages separately and do not create a `.msixupload` or `.msixbundle`.
3. Use the same package identity and release version across both architecture builds.
4. Pass the Store packaging and validation checks before upload.
5. Be uploaded to the reserved Partner Center product and pass certification before being described as available in the Store.

Keep the package manifest version, evaluated package version, SemVer release tag, and release metadata synchronized. The current manifest and project version is `0.0.10.0`; SemVer `0.0.10` maps to MSIX `0.0.10.0`. Do not increment the version merely for applying the identity.

Record the following evidence when the actual build/submission is performed:

- Git commit and SemVer tag.
- .NET SDK, Windows SDK / MSIX tooling, and build environment versions.
- x64 and ARM64 package filenames, evaluated package versions, and SHA-256 hashes.
- Package validation command, exit code, and output.
- Partner Center submission identifier, certification result, and Store product URL when available.

`python scripts/release/release_tool.py build` produces these values as an evidence bundle
(`artifacts/release/<version>/evidence.json` and `evidence.md`): the source commit, Windows/.NET/MSBuild/signtool
versions, both package filenames and SHA-256 hashes, the extracted `AppxManifest.xml`, and every inspection result.
See [Release packaging](RELEASE-PACKAGING.md#10-release-msix-build-and-inspection) and the
[release packaging](RELEASE-PACKAGING.md).

Do not commit generated packages or private signing material.

## 4. Local candidate signing vs Store-managed signing

Submit the two architecture-specific `.msix` files individually; this process does not require a separate unsigned build or a combined upload container. Microsoft signs the certified Store-distributed packages. The existing local release-candidate signing remains unchanged so the packages can be validated with `signtool`. Use a test
certificate whose subject equals the manifest Publisher (`CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70`), keep the
PFX and password outside the repository (for example `C:\secure\`), and let `scripts/release/release_tool.py build` sign
(`signtool sign /fd SHA256`), timestamp and verify (`signtool verify /pa /all /v`) the package. The tool records
the signer subject, compares it with the Publisher, and fails on a mismatch. A self-signed test certificate must
be imported into the current user's root store before `signtool verify /pa` can succeed
(`Import-Certificate -FilePath <file.cer> -CertStoreLocation Cert:\CurrentUser\Root`); import only the public
`.cer`. Repository ignore rules cover
`*.pfx`, `*.p12`, `*.cer` and `*.pvk` so a stray key is never staged, and `build` prints a warning and records
`environment.signing.certificateInsideRepository` when the certificate path is inside the checkout. This is a local engineering
validation, not a production certificate, Store certification, or a trust claim for direct downloads.

## 5. Evidence for each release

Record package versions, signer thumbprint, both architecture inspections, and Partner Center validation and certification in the evidence bundle for the exact artifacts.

## 6. Signing a package when the PFX password is unknown

The local test certificate is disposable: the release gate checks that the signer subject equals the manifest
Publisher, not that a particular key survives. **Only a certificate whose subject is exactly
`CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70` can sign a release candidate.** Development certificates named
`CN=PlayniteCmdPal` sign fine but fail the identity gate, so they are not an option here.

`--certificate-thumbprint` takes the 40 hexadecimal characters of a SHA-1 thumbprint; the spacing that
`Get-ChildItem` or `certutil` prints is tolerated. A placeholder or a truncated value is rejected before anything
is built.

Two paths, in order of preference:

1. **Use the certificate copy in the user store.** If the certificate used to create the PFX is still installed,
   signing needs no password at all:

   ```powershell
   Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Format-List Subject, Thumbprint, HasPrivateKey
   python scripts/release/release_tool.py build `
       --inventory artifacts/dependency-inventory.json `
       --certificate-thumbprint <thumbprint>
   ```

   The subject must be `CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70` and `HasPrivateKey` must be `True`.

2. **Recreate the test certificate with a known password.** Acceptable because it is a local engineering
   validation, not a distribution identity. Keep the subject identical to the manifest Publisher:

   ```powershell
   $cert = New-SelfSignedCertificate -Type Custom `
       -Subject 'CN=B5EE8A57-B227-4726-A4E9-AF40E9D47E70' `
       -KeyUsage DigitalSignature -FriendlyName 'PlayniteCmdPal test signing' `
       -CertStoreLocation 'Cert:\CurrentUser\My' `
       -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}')
   $password = ConvertTo-SecureString -String '<new password>' -Force -AsPlainText
   Export-PfxCertificate -Cert $cert -FilePath C:\secure\PlayniteCmdPal-Test.pfx -Password $password
   Export-Certificate -Cert $cert -FilePath C:\secure\PlayniteCmdPal-Test.cer
   Import-Certificate -FilePath C:\secure\PlayniteCmdPal-Test.cer -CertStoreLocation Cert:\CurrentUser\Root
   ```

   Then set `PLAYNITECMDPAL_MSIX_PFX_PASSWORD` for the run. Record the new thumbprint in the candidate evidence bundle, and never commit the PFX or the password.

`build` prints both remedies when signtool reports `The specified PFX password is not correct`.

## 7. Release gates and dependencies

This document establishes the Store identity and the Store-managed signing model. It does not complete package
production or Store certification.

- Windows SDK projection redistribution clearance: see [Licensing and release readiness](LICENSING-AND-RELEASE.md#selected-windows-sdk-projection-package).
- Targeting-pack requirements and Windows validation: see [Release packaging](RELEASE-PACKAGING.md). 
- Dependency inventory and per-RID runtime notices: see [Licensing and release readiness](LICENSING-AND-RELEASE.md#dependency-and-redistribution-audit).
- Package build and inspection evidence: see the [release packaging](RELEASE-PACKAGING.md).
- Final go/no-go: see the [ownership and go/no-go checklist](RELEASE-PACKAGING.md#9-ownership-and-gono-go-checklist).

The Partner Center package identity and Store Product ID are confirmed. Package build, Partner Center package validation, and certification remain separate release gates.
