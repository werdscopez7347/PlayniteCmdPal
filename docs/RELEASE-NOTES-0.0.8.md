# Playnite for Command Palette 0.0.8

> **Draft — not approved for publication.** Replace the Store URL and package hashes after the final Store submission package is built and certified. Publish only after the maintainer records GO.

Playnite for Command Palette brings a Playnite library into Microsoft PowerToys Command Palette.

## What's included

- One top-level **Playnite** command opens a unified page with **Search games**, **Recently played**, and **Favorites**.
- Search covers the supported Playnite catalog with deterministic ranking.
- Recently played follows Playnite's LastActivity ordering and displays relative-time badges.
- Favorites supports local pin/unpin behavior.
- Installed-status, source, and platform filters are shared across the views, apply immediately, and persist locally.
- One page-level refresh action updates all views.
- An exact, unambiguous title match for an installed game can appear as a separate **Open with Playnite** fallback result. Launch revalidates the stable Playnite game ID and lets Playnite handle launch configuration.

## Requirements

- Windows 10 version 2004, build 19041 or later is the declared package minimum. Windows 10 runtime behavior has not yet been independently tested.
- Microsoft PowerToys with Command Palette enabled.
- Playnite desktop application. Playnite 10.65 is the version exercised in the clean-VM validation.
- The separate PlayniteCmdPalBridge companion plugin. Download PlayniteCmdPalBridge.pext from the GitHub Release, drag it onto the main Playnite window, confirm installation, and restart Playnite.

The MSIX app is self-contained; users do not need to install the .NET SDK. See the [privacy notice](../PRIVACY.md) for local data handling.

## Installation

1. Install Playnite and Microsoft PowerToys.
2. Install the PlayniteCmdPalBridge companion plugin in Playnite and restart Playnite.
3. Install Playnite for Command Palette from the Microsoft Store: **[Store listing URL pending certification]**.
4. Restart PowerToys/Command Palette, then open Command Palette and search for **Playnite**.

## Known limitations

- A transient duplicate Playnite discovery entry has been observed after some fresh installs. Fully exit and reopen PowerToys/Command Palette if it occurs. Its root cause has not been established; it is not claimed as fixed.
- The clean-VM lifecycle validation was performed on x64 Windows 11 with PowerToys 0.102.3101 and Playnite 10.65.
- ARM64 package inspection has historical evidence, but ARM64 runtime installation and Command Palette activation must be confirmed before ARM64 is advertised as supported.
- Windows 10 build 19041 is the declared minimum, but Windows 10 runtime testing is not yet recorded.

## Release artifacts

| Artifact | GitHub Release asset |
|---|---|
| PlayniteCmdPalBridge.pext | Yes |
| PlayniteCmdPal_0.0.8.0_x64.msix | Yes |
| PlayniteCmdPal_0.0.8.0_arm64.msix | Yes |
| SHA256SUMS | Yes — covers all three binaries |
| Partner Center .msixupload | No — separate Store submission artifact |

The GitHub-hosted MSIX files carry the ephemeral CI test signature used by the release pipeline. They are not Store-signed, and Windows does not trust that test signer by default. Use the Microsoft Store listing for the normal end-user installation path once certification is complete. The GitHub MSIX files are provided as versioned package downloads, not as a claim of production publisher trust.

## Checksums

Publish SHA-256 values only from the final approved artifacts. Do not reuse the historical 0.0.8.0 hashes recorded in the release packaging document; PR #43 changed shipped third-party notices after those packages were inspected.
