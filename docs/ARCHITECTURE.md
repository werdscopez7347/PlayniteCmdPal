# Architecture overview

Playnite owns library identity, metadata, and launch configuration. The extension reads an exported catalog rather than opening or modifying Playnite's database.

```mermaid
flowchart LR
    DB[Playnite SDK library] --> Plugin[PlayniteCmdPal.PlaynitePlugin]
    Plugin --> Snapshot[PlayniteCmdPal.Snapshot publication]
    Snapshot --> Files[Local JSON snapshot and artwork cache]
    Files --> Adapter[PlayniteCmdPal.Playnite read-only adapter]
    Adapter --> Core[PlayniteCmdPal.Core game model and search]
    Core --> UI[PlayniteCmdPal pages and commands]
    UI --> Launch[Stable-ID Playnite URI launch]
    Launch --> Playnite[Playnite configured launch behavior]
```

## Catalog and artwork flow

The companion plugin projects library data on the Playnite UI dispatcher, then publishes debounced updates and periodic activity refreshes. Shared snapshot code serializes an allowlisted catalog and publishes atomically. The v2 catalog is stored at `%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json`; artwork is stored in a bridge-owned cache and referenced through content digests rather than arbitrary source paths.

The adapter reads and validates snapshots, retains last-known-good data, and supports refresh. Legacy v1 compatibility includes rollback-selection behavior; use the implementation and [catalog bridge details](CATALOG-BRIDGE.md) rather than assuming v1 is read only when v2 is absent. Core game and ranking logic stays independent of Playnite and Command Palette SDK types.

The extension exposes one Playnite command with Search games, Recently played, and Favorites views. A separate exact-title fallback only offers an unambiguous installed game. Artwork is resolved asynchronously with a neutral symbol when no valid icon is available.

## Launch and trust boundaries

Launch uses Playnite's URI mechanism and stable game ID; the fallback refreshes and revalidates that ID immediately before launch. Playnite remains responsible for the configured action. There is no catalog network listener or named-pipe transport in this flow, and Command Palette does not directly access Playnite's database.

See [artwork transport](ARTWORK-TRANSPORT.md) for validation and cache boundaries, [global search](CMDPAL-GLOBAL-SEARCH.md) for exact-match safeguards, and [ADR-005](DECISIONS.md#adr-005-companion-plugin-json-snapshot-for-catalog-access) for the transport decision. The [repository map](../CONTRIBUTING.md#repository-map) connects these components to source directories.
