# WinGet distribution assessment

**Decision (2026-11-29): Defer WinGet as a first-release distribution channel.** Keep Microsoft Store as the primary Command Palette extension install source. Do not create or submit a WinGet community manifest for the first public release. Reassess WinGet after a publisher-controlled, independently installable MSIX distribution path has been established and validated.

This is a distribution decision, not a finding that WinGet or MSIX is inherently incompatible with PlayniteCmdPal.

## Scope

This assessment concerns a separate WinGet Community Repository manifest that downloads and installs PlayniteCmdPal. It does not assess using the WinGet `msstore` source to discover/install an application already published in Microsoft Store; that is a different distribution route and does not require this project's own community manifest.

## Current package facts

- The Command Palette extension is an MSIX-packaged, out-of-process COM server declared with `com:ExeServer`; it is not an unpackaged Win32 app and does not use `InprocServer32`.
- The package declares x64 and ARM64 architectures and currently has development package version `0.0.9.0`.
- The release workflow's `.msixupload` is a Partner Center submission container assembled from the architecture-specific MSIX packages. It is not an installable MSIX package and must not be used as a WinGet `InstallerUrl`.
- Microsoft Store production-signs the Store-distributed package after certification. That Store signature and Store installation reputation do not transfer to a separate copy hosted on GitHub or another direct-download endpoint.
- The CI/release candidate's ephemeral or local test signature is engineering evidence only. It is not a production publisher trust solution for public direct downloads.
- The Playnite companion `.pext` is a separate Playnite plugin. It is not the Command Palette extension installer and must not be submitted as the WinGet package.

See [Release packaging](RELEASE-PACKAGING.md), [MSIX signing](MSIX-SIGNING.md), and [Licensing and release readiness](LICENSING-AND-RELEASE.md).

## WinGet requirements checked

The current Microsoft documentation and community repository guidance establish that:

1. WinGet community manifests support MSIX as an installer type. Therefore, the package format alone does not disqualify this project.
2. A community submission needs a manifest describing the package, including a unique package identifier, version, publisher/name/locale/license/description, installer type, architecture, HTTPS installer URL, and SHA-256 for each installer.
3. Current community submissions use the multi-file manifest layout (version, default-locale, and installer manifests) and are validated with `winget validate`.
4. Community repository policy expects installers to install without requiring user interaction. The installer must also be obtainable from a publisher-controlled source and must install/uninstall correctly for administrator and non-administrator users.
5. A submitted PR is subject to automated manifest and installer validation and subsequent repository review. A syntactically valid manifest is not proof that the package's trust, registration, upgrade, or uninstall behavior is correct.

References:
- [Create your package manifest](https://learn.microsoft.com/en-us/windows/package-manager/package/manifest)
- [Submit your manifest to the repository](https://learn.microsoft.com/en-us/windows/package-manager/package/repository)
- [WinGet community repository policies](https://github.com/microsoft/winget-pkgs/blob/master/doc/Policies.md)
- [WinGet community repository authoring guide](https://github.com/microsoft/winget-pkgs/blob/master/doc/Authoring.md)

## Compatibility assessment

| Requirement | Current evidence | Result |
|---|---|---|
| MSIX installer type supported by WinGet | Official manifest documentation lists `msix` as a supported installer type | Compatible in principle |
| Actual installable artifact | The current release pipeline produces architecture-specific MSIX files plus a Partner Center `.msixupload`; the upload container is not installable | Not ready |
| Public installer URL | GitHub Releases are the selected public host for the versioned x64 and ARM64 MSIX assets; their ephemeral CI test signature is not a production trust model | Hosting selected; trust not ready |
| Production signing/trust | Store signing applies only to Store distribution; current test signatures are not a public trust model | Not ready |
| Architecture declarations and hashes | x64/ARM64 are known package architectures, but current-tree release artifacts and their hashes must be rebuilt and inspected before any manifest can reference them | Not ready |
| Silent install and registration | No WinGet-specific install/upgrade/uninstall validation exists for the packaged out-of-process COM extension | Not validated |
| Package identity/version | Existing MSIX identity is known, but a WinGet package identifier and final public version have not been approved | Not ready |

## Decision and rationale

**Defer WinGet for the first release.**

A WinGet manifest could describe an MSIX installer, but creating one now would require pointing users to a direct-download package whose signing/trust model has not been approved or validated. The available `.msixupload` cannot be installed by WinGet, and Store signing cannot be assumed for a GitHub-hosted copy. Guessing an installer URL, package identifier, or hashes would create a misleading manifest and an unreliable installation path.

Do not work around this by wrapping the app in Inno Setup or another generic EXE installer. That would change the current packaged extension architecture and COM registration model; it is not a manifest-only distribution change.

This deferral does not block the Microsoft Store first-release route and does not change the Store-first decision or the Store-only initial Command Palette Gallery source.

## Reconsideration gate

Reopen WinGet distribution only when all of the following are true:

- A publisher-controlled HTTPS location serves the exact, versioned, installable x64 and ARM64 MSIX packages (not the `.msixupload` container).
- A production signing and Windows trust approach for those direct-download packages is documented and verified independently of Store signing.
- The package identifier, publisher metadata, version, installer URLs, architecture declarations, and SHA-256 hashes are derived from the actual approved release artifacts.
- Install, upgrade, uninstall, and recovery behavior are tested on clean Windows environments for both architectures where supported, including the packaged out-of-process COM registration and Command Palette discovery.
- The manifest passes the current `winget validate` command and a reviewable manifest PR is prepared.
- A maintainer explicitly approves submitting that PR. No submission is authorized by this assessment.

Until these gates are met, keep WinGet deferred and keep the initial Gallery listing Store-only.
