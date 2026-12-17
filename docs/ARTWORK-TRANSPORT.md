# Artwork transport and trust boundary

The companion plugin copies validated, game-owned Playnite images into a local cache and exports only opaque content identifiers. Command Palette resolves those identifiers read-only against the active cache or the producer's matching rollback cache during publication. The bridge does not export original references, file paths, URLs, or SDK objects.

The cache accepts eligible cover and icon references, not background images, arbitrary files, or remote URLs.

## Playnite SDK evidence and input policy

Playnite documents Game.CoverImage and Game.Icon as strings that may represent a local path, HTTP URL, or database file ID. Its library tutorial documents resolving database-managed image references with `IGameDatabaseAPI.GetFullFilePath`. Playnite's stored database reference is a game-owned relative path in the form `<game-guid>\\<file-guid>.<extension>` (for example, the game GUID directory and a generated GUID filename). The bridge accepts only exactly two canonical GUID path segments, requires the first segment to equal the owning game's ID, and permits PNG/JPEG/GIF/WebP and ICO filename extensions. ICO references are accepted only as source inputs; the producer validates the ICO directory and embedded byte ranges, decodes a bounded icon image, and converts it to PNG before it enters the cache. It validates this complete relative reference before calling `IGameDatabaseAPI.GetFullFilePath`; it then verifies that the resolved path is exactly the expected file beneath `<DatabasePath>\\files\\<game-guid>`. Raw paths, URLs, rooted paths, traversal segments, mismatched game directories, and mixed/extra path segments are rejected before the SDK resolver is called. The source file, game directory, and database files directory must not be reparse points.

A missing, unresolvable, malformed, unsupported, or inaccessible reference produces a null artwork identifier. Artwork is optional; it must never make a valid game record or catalog export fail.

## Supported SDK evidence

The bridge targets .NET Framework 4.6.2 and pins `PlayniteSDK` **6.19.0** in `Directory.Packages.props`. The package is the SDK version used for the plugin compile contract; do not infer a different SDK version from the installed Playnite application version.

Evidence for the API surface used by the producer:
- [PlayniteSDK 6.19.0 package](https://www.nuget.org/packages/PlayniteSDK/6.19.0) — exact package version and net462 target.
- [IGameDatabaseAPI reference](https://api.playnite.link/docs/api/Playnite.SDK.IGameDatabaseAPI.html) — documents `DatabasePath` and `GetFullFilePath(string)`.
- [Playnite library extension tutorial: Handling Files](https://api.playnite.link/docs/tutorials/extensions/library.html) — documents that game-related images are database-managed and demonstrates resolving `Game.CoverImage` with `GetFullFilePath`.

The public API documentation does **not** formally guarantee the exact serialized database-reference grammar. The accepted `<game-guid>\\<file-guid>.<extension>` shape is therefore a deliberately narrow, fail-closed producer policy validated against the SDK-backed database layout; it is not presented as a general promise that all possible SDK reference forms are accepted. If a supported Playnite release changes that layout, the bridge omits artwork until the policy and tests are updated. The plugin must continue to use the documented SDK resolver rather than parsing Playnite's private database files.

## Cache layout and ownership

- Root: %LOCALAPPDATA%\PlayniteCmdPal\artwork-v2\
- The plugin is the only writer. The Command Palette adapter is read-only. Before recovery or publication, the exporter holds an exclusive handle on `%LOCALAPPDATA%\\PlayniteCmdPal\\artwork-v2.export.lock` (`FileShare.None`) across the complete export transaction. Windows releases the handle automatically when its process exits, including after a crash; unlike a `Local\\` named synchronization object, the file lock is not scoped to one Windows session. The lock file itself is persistent and harmless; ownership is the open handle, not the file's existence.
- Each asset filename is the lowercase SHA-256 digest of its validated bytes plus the extension inferred from the file signature. The snapshot contains only the 64-character digest; the adapter resolves it by trying the fixed allowlisted extensions beneath the fixed cache root.
- The reader accepts only exactly 64 lowercase hexadecimal characters as an identifier and constructs the candidate path beneath the fixed cache root. It verifies the normalized candidate remains beneath that root.
- No cache root, filename, source path, or original Playnite reference is serialized into the catalog.
- Temporary files are unique, created in the cache directory, and atomically moved into place. Existing content-addressed files are reused.

## Validation and resource limits

- Accepted raster cache formats: PNG, JPEG, GIF, and WebP, based on file signatures rather than filename extensions. ICO is accepted only as a Playnite source format and is converted to bounded PNG by the Windows producer; raw ICO bytes are never published into the cache.
- Maximum source file size: 5 MiB. Empty, larger, or unrecognized-signature files are skipped. Signature checks are transport validation only; they do not prove that a complete image can be decoded.
- Maximum active cache generation size: 256 MiB. If importing another image would exceed the limit, that image is omitted; catalog export continues. During atomic replacement, the previous generation is temporarily retained for rollback, so transient disk use can approach two generations; the backup is removed immediately after commit or recovery.
- Only regular files are accepted; reparse-point source files are rejected.
- Copying uses 16 KiB reads and checks the cumulative byte count after each read. The final read can therefore consume up to one 16 KiB chunk beyond the configured per-file limit before the import is rejected; no oversized asset is retained in staging. The initial file-length check is only an optimization, not the enforcement boundary.
- The snapshot parser validates opaque IDs independently of the filesystem. Traversal strings, rooted paths, separators, alternate data stream syntax, and malformed identifiers are rejected before path construction.

The cache is not an image decoder. The transport validates container signatures and byte limits only; decoding, unsupported-codec handling and the neutral icon fallback belong to the consumer.

## Refresh, invalidation, and cleanup

Every catalog export re-enumerates Playnite's current library and builds a complete staging cache generation. The producer requests a revalidation export every 30 seconds. Every export rereads and hashes current artwork, even when the Playnite reference string is unchanged. Identical bytes keep the same digest; changed bytes produce a new digest. The plugin activates the new generation while retaining the previous cache as a rollback directory, then atomically publishes the v2 snapshot. The transaction marker records the snapshot timestamp token as well as the backup state. On startup, recovery checks the current v2 envelope for that exact timestamp to distinguish a crash before publication from a crash immediately after the atomic replace but before the commit marker was updated. It restores the old cache for an unpublished transaction, or keeps the new cache when the matching snapshot was published. After publication it removes the backup; if publication fails it restores the previous cache. This replaces the complete cache generation rather than accumulating old files.

If an export fails or is canceled, the previous catalog remains in place and cleanup is not run. The accepted threat model excludes a malicious process running as the same Windows user; pathname/reparse-point checks are defense-in-depth and do not claim race-proof containment against a same-user process that can replace path components between validation and open. The bridge opens source files itself and copies bytes immediately, but Windows path-based APIs do not provide a portable handle-relative containment guarantee here. This preserves all assets referenced by the last successfully published snapshot. A successful export with missing artwork removes stale unreferenced cache entries. Temporary files are cleaned on every import attempt and stale temporary files are eligible for cleanup on plugin startup. Cache deletion failures must remain observable and must prevent transaction bookkeeping from being discarded; an unresolved backup/staging directory must be accounted for and block another generation rather than accumulate without bound.

The adapter never deletes cache files. It resolves identifiers only beneath the fixed cache root or a matching bridge-generated backup directory, rejects reparse-point directories/files, and rechecks file size, signature, extension, and SHA-256 before returning a local path. The returned path is a short-lived locator, not a durable lease: after a successful generation replacement, a path held by an older reader may disappear. Consumers must treat a missing/unreadable path as missing artwork and re-resolve against the latest snapshot; bounded reader leases are not provided.

## Concrete v2 snapshot example

The producer writes `%LOCALAPPDATA%\PlayniteCmdPal\catalog-v2.json`. Artwork identifiers are optional lowercase SHA-256 digests; no source paths or Playnite references appear in the file.

```json
{
  "schemaVersion": 2,
  "generatedAtUtc": "2026-11-04T05:34:25.6650676Z",
  "games": [
    {
      "id": "11111111-1111-4111-8111-111111111111",
      "name": "Example",
      "isInstalled": true,
      "source": "Steam",
      "platform": "PC",
      "coverArtworkId": "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
      "iconArtworkId": null
    }
  ]
}
```

## Snapshot schema migration

Schema v1 remains immutable and readable. The reader maps missing v1 artwork fields to null. Schema v2 defines optional `coverArtworkId`, `iconArtworkId`, and `lastActivity`. Each artwork identifier is null, absent, or a lowercase SHA-256 digest. The strict parser dispatches explicitly by schema and rejects unknown versions. See [snapshot selection](CATALOG-BRIDGE.md#snapshot-selection) for adapter behavior.

If artwork identifiers cause a v2 snapshot to exceed 32 MiB, the publisher retries once with the same game metadata and no artwork identifiers. If that also fails, it keeps the previous catalog and cache. If publication without artwork succeeds, the unreferenced active artwork is cleared.

## Producer/consumer compatibility and rollout

| Producer | Consumer | Expected behavior |
| --- | --- | --- |
| v1 | v2-capable | Reads valid v1 without artwork if no equally new or newer valid v2 takes precedence. A v2 read error other than a missing file is not silently masked by v1. |
| v2 | v2-capable | Reads the selected snapshot and resolves opaque artwork IDs when present. |
| v2 | v1-only | Reads a retained v1 file, if present, but cannot see v2 updates or artwork. |

**Upgrade:** Deploy the v2-capable consumer first, then the v2 producer. Keep v1 during the compatibility window if older consumers still need it.

**Producer rollback:** Stop the producer, verify the legacy v1 snapshot, and explicitly retire the obsolete v2 file before relying on v1. Do not leave a malformed v2 file in place or rely only on timestamp selection.

## Failure behavior

| Condition | Result |
| --- | --- |
| No saved per-game icon reference | Null iconArtworkId; game remains in catalog and the UI uses its neutral symbol |
| Non-GUID reference, raw path, or URL | Rejected; no filesystem access |
| Database reference cannot be resolved | Null identifier |
| Missing, unreadable, empty, oversized, or signature-invalid/unsupported image | Null identifier; export continues |
| Valid ICO source | Validate directory entries and embedded byte ranges, decode within the 256×256 icon bound, convert to PNG, then hash/cache the PNG bytes |
| Cache limit reached | Null identifier; export continues |
| Malformed snapshot artwork identifier | Only that optional artwork field is nulled; valid game metadata and the other artwork field are retained |
| Traversal or rooted identifier | Rejected before path resolution |
| Cache file deleted after publication | Adapter reports missing artwork; catalog remains available |
| Export fails before publication | Previous snapshot and its referenced cache assets remain intact |
| Valid v1 snapshot | Read normally with no artwork |

## Required contract tests

- Valid JPEG imports produce deterministic opaque identifiers and files inside the cache root; signature tests cover PNG/JPEG/GIF/WebP raster markers and bounded ICO directory entries. ICO conversion is injected/tested independently of the Windows GDI+ decoder.
- Same bytes produce the same identifier; changed bytes produce a different identifier.
- Missing, malformed, URL, raw-path, and non-GUID references are rejected without opening the supplied path.
- Empty, oversized, and unknown-signature files are rejected. A signature-valid but undecodable image is a consumer-side decode failure, not a transport guarantee.
- Cache byte limits are enforced while reading and before publication.
- Identifier resolution rejects traversal, rooted paths, separators, malformed digests, and reparse-point files or cache roots.
- Cleanup preserves every asset referenced by the currently published snapshot and removes orphaned assets only after successful publication.
- v1 fixtures remain readable with null artwork; v2 valid and invalid artwork fields are covered, including v1/v2 selection.
- Real Playnite reference grammar is covered: game GUID plus file GUID/extension; raw paths, URLs, traversal, mismatched game IDs, and unsupported extensions are rejected before SDK resolution.
- Supported raster signatures and signature-invalid/unknown containers are covered; ICO directory/range validation and conversion-to-PNG are covered; cache path resolution accepts only digest identifiers and fixed extensions. The transport does not guarantee detection of every structurally truncated image when its outer signature markers remain valid; decoder-level validation belongs to the consumer.
- A malformed or unsupported v2 file does not trigger silent v1 fallback.
- Missing artwork never makes a valid catalog unavailable.

## Non-goals

No third-party artwork downloads, storefront scraping, cloud hosting, network listener, IPC, Playnite database writes, or arbitrary file access. The consumer owns UI rendering, asynchronous/cancellable loading, bounded decoded-image caching, image fallback, and DPI verification.

## Consumer contract: saved icon only

The Command Palette consumes this transport without widening its trust boundary.

- The Command Palette uses only the per-game iconArtworkId for result artwork. `coverArtworkId` remains part of the v2 transport contract but is not a fallback candidate for result icons.
- A missing, invalid, unreadable, unsupported, or undecodable icon produces the existing neutral game symbol. It does not trigger a cover/background/launcher-art lookup and does not invalidate the game record, search result, or launch action.
- The producer reads Game.Icon from Playnite metadata. It does not inspect install directories or executable resources; installed and uninstalled entries are eligible under the same rule.
- ICO remains source-only. The producer validates the ICO container, applies the 256×256 icon bound, converts it to PNG, validates the converted PNG signature and size, and only then computes the content digest and publishes the PNG.
- The consumer performs image resolution and decoding asynchronously, with bounded concurrency and successful-result caching. Catalog refresh invalidates stale resolutions; transient failures are not treated as permanent missing-artwork facts.
- The existing 5 MiB source-file limit, 256 MiB active cache-generation limit, opaque digest rules, atomic generation publication, read-only consumer, and path/reparse-point checks remain unchanged.

### Manual artwork verification

On a Windows test installation, verify that a saved ICO icon is converted to PNG and shown in Command Palette. Check additional formats, an uninstalled game, icon replacement and refresh, and normal and high-DPI layouts. Confirm missing artwork keeps the neutral icon and an interrupted export preserves the prior usable catalog and cache. Do not share personal game IDs or paths.
