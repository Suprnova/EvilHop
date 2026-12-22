# Glossary

Terms used throughout EvilHop's code and documentation, for maintainers and contributors. Each
entry links to a source file that backs it.

## Blocks

Every block is a 4-character tag followed by a size and then its content - see
[`Block`](../src/EvilHop/Blocks/Block.cs) and [`Serializer`](../src/EvilHop/Serialization/Serializer.cs).
These are the twenty registered by every game.

| Tag | Type | What it holds |
|---|---|---|
| `HIPA` | [`HIPA`](../src/EvilHop/Blocks/HIPA.cs) | Marker at the very start of every archive. No data, no children. |
| `PACK` | [`Package`](../src/EvilHop/Blocks/Package/Package.cs) | Root of the archive's metadata blocks (version, flags, counts, timestamps, platform). |
| `PVER` | [`PackageVersion`](../src/EvilHop/Blocks/Package/PackageVersion.cs) | The archive format version and client version. |
| `PFLG` | [`PackageFlags`](../src/EvilHop/Blocks/Package/PackageFlags.cs) | A bitmask of platform, region, and language flags. |
| `PCNT` | [`PackageCount`](../src/EvilHop/Blocks/Package/PackageCount.cs) | Asset and layer counts, plus the largest asset/layer sizes. |
| `PCRT` | [`PackageCreated`](../src/EvilHop/Blocks/Package/PackageCreated.cs) | The archive's creation timestamp. |
| `PMOD` | [`PackageModified`](../src/EvilHop/Blocks/Package/PackageModified.cs) | The archive's last-modified timestamp. |
| `PLAT` | [`PackagePlatform`](../src/EvilHop/Blocks/Package/PackagePlatform.cs) | Platform, region, and language strings. Introduced in Battle for Bikini Bottom; absent from N100F. |
| `DICT` | [`Dictionary`](../src/EvilHop/Blocks/Dictionary/Dictionary.cs) | Root of the asset table and layer table. |
| `ATOC` | [`AssetTable`](../src/EvilHop/Blocks/Dictionary/AssetTable.cs) | The list of every asset's `AHDR` entry. |
| `AINF` | [`AssetInf`](../src/EvilHop/Blocks/Dictionary/AssetInf.cs) | A single unknown scalar on `ATOC`. |
| `AHDR` | [`AssetHeader`](../src/EvilHop/Blocks/Dictionary/AssetHeader.cs) | One asset's ID, type, offset, size, and flags. |
| `ADBG` | [`AssetDebug`](../src/EvilHop/Blocks/Dictionary/AssetDebug.cs) | One asset's alignment, name, source filename, and checksum. |
| `LTOC` | [`LayerTable`](../src/EvilHop/Blocks/Dictionary/LayerTable.cs) | The list of every layer's `LHDR` entry. |
| `LINF` | [`LayerInf`](../src/EvilHop/Blocks/Dictionary/LayerInf.cs) | A single unknown scalar on `LTOC`. |
| `LHDR` | [`LayerHeader`](../src/EvilHop/Blocks/Dictionary/LayerHeader.cs) | One layer's type and the asset IDs it lists. |
| `LDBG` | [`LayerDebug`](../src/EvilHop/Blocks/Dictionary/LayerDebug.cs) | A single unknown scalar on `LHDR`. |
| `STRM` | [`AssetStream`](../src/EvilHop/Blocks/AssetStream/AssetStream.cs) | Root of the asset data blocks. |
| `DHDR` | [`StreamHeader`](../src/EvilHop/Blocks/AssetStream/StreamHeader.cs) | A single unknown scalar on `STRM`. |
| `DPAK` | [`StreamData`](../src/EvilHop/Blocks/AssetStream/StreamData.cs) | The raw bytes of every asset back to back, plus the padding that aligns them. |

Every game's `Serializer` also registers [`HIPB`](../src/EvilHop/Blocks/HIPB.cs) - a twenty-first,
unofficial root block appended after every other root block by HipHopFile, one of the community's
first HIP-parsing libraries. No official archive carries one, and EvilHop never writes one on its
own initiative; it's supported purely so archives that were edited by a HipHopFile-based tool
round-trip byte-exactly. Nothing else in an archive depends on it, so a malformed one degrades
instead of failing the whole archive to load.

## Concepts

- **Archive** - a single HIP file, represented as an ordered list of root blocks (typically `HIPA`,
  `PACK`, `DICT`, `STRM`). See [`Archive`](../src/EvilHop/Archive.cs).
- **Block** - one node of the archive's tree: a tag, a size, optional fields, and children. See
  [`Block`](../src/EvilHop/Blocks/Block.cs).
- **Tag** - a block's 4-character identifier (`PACK`, `AHDR`, ...), read and written literally.
  See [`Block.Tag`](../src/EvilHop/Blocks/Block.cs).
- **Managed / locked fields** - fields of `AHDR`, `ADBG`, `LHDR`, and `DPAK` that an
  [`AssetSession`](../src/EvilHop/Assets/Session/AssetSession.cs) locks while it owns those blocks, so an
  Asset Mode consumer can't edit a block that a session is about to rebuild. See
  [`Block.EnsureFieldsUnlocked`](../src/EvilHop/Blocks/Block.cs).
- **Asset** - a logical game object assembled from an `AHDR`/`ADBG` pair and its slice of `DPAK`.
  Every asset has an `Id`, a `Type`, and a `Name`. See [`Asset`](../src/EvilHop/Assets/Asset.cs).
- **Layer** - a named grouping of assets, mirroring one `LHDR`. See
  [`Layer`](../src/EvilHop/Assets/Layer.cs).
- **AssetId** - a 32-bit reference to an asset, normally the BKDR hash of its name. See
  [`AssetId`](../src/EvilHop/Common/AssetId.cs).
- **AssetType** - the closed set of known asset kinds (`Model`, `Trigger`, `Sound`, ...), read from
  `AHDR.Type`. See [`AssetType`](../src/EvilHop/Common/AssetType.cs).
- **Event** - a number naming something that happens to or is sent to an asset, such as `Enable` or
  `Reset`. The engine keeps one list that each game extends, and some games rename or reuse a slot, so a
  number's meaning depends on the game. See [`GameEvents`](../src/EvilHop/Assets/Events/GameEvents.cs).
- **Link** - a `BaseAsset`'s connection to another asset: a source event, a destination event, a
  destination `AssetId`, and four `Parameter` slots. See [`Link`](../src/EvilHop/Assets/Link.cs).
- **Parameter** - one 4-byte slot of a `Link`, whose real meaning (float, int, or asset reference)
  depends on which event it's paired with. See [`Parameter`](../src/EvilHop/Assets/Parameter.cs).
- **Session** - the scoped [`AssetSession`](../src/EvilHop/Assets/Session/AssetSession.cs) that owns an
  archive's asset-describing blocks while Asset Mode is active, opened by `Archive.OpenAssets()`.
- **View** - the read-only [`AssetView`](../src/EvilHop/Assets/Session/AssetView.cs) returned by
  `Archive.ReadAssets()`: the archive's assets parsed as a session parses them, with the blocks left
  attached and nothing committed, and each asset's bytes and each layer's image as read.
- **Index** - the [`AssetIndex`](../src/EvilHop/Assets/Session/AssetIndex.cs) on `AssetView.Index`:
  lookups by ID, by name and by type, and the references between assets.
- **Reference** - an [`AssetReference`](../src/EvilHop/Assets/Session/AssetIndex.cs): one asset ID an
  asset names, with the member path that holds it (`Links[2].DestinationAssetId`, `Items[5]`,
  `Physical.ModelId`). Any `AssetId` member is one, unless it is `AssetId.None` or marked
  `[OwnAssetId]`.
- **Layer image** - a layer's bytes from its first asset's start to its last asset's end, gaps
  included: what the game loads into the layer's heap block. `AssetView.GetLayerImage` gives it.
- **Support state** - how much of an asset EvilHop models: `Typed`, `Payload` or `Untyped`
  ([`SupportState`](../src/EvilHop/Assets/SupportState.cs)). `Asset.Support` gives an asset's own;
  [`AssetSupport.Of`](../src/EvilHop/Assets/AssetSupport.cs) gives a type's or a dynamic kind's.
- **Layout** - a [`LayerLayout`](../src/EvilHop/Assets/Session/LayerLayout.cs) from
  `AssetView.GetLayout`: a layer image's assets and gaps in offset order, as read, and `Locate`, which
  says what sits at an offset.
- **Gap** - the bytes between two consecutive assets of a layer image, padding to the next asset's
  alignment; a `GapEntry` of a layout, with its fill byte when every byte is the same.
- **Field map** - a [`FieldMap`](../src/EvilHop/Assets/Session/FieldMap.cs) from `AssetView.Describe`:
  every byte of one asset as a `FieldEntry` with its member path (`Physical.BaseFlags`,
  `Links[2].Params[1]`), offset, size, surface (`Logical`, `Physical`, `Unmodeled`, or `Runtime` for a
  slot the game fills at load), kind, byte
  order (the platform's, or a fixed one a codec reads part of an asset in) and the enum it stores, if any, and
  `Locate`, which says which field sits at an offset. Bytes no read names are `Unnamed`, `Unread` or
  the `UnparsedTail`.
- **Field path** - a [`FieldPath`](../src/EvilHop/Assets/Session/FieldPaths.cs) from `FieldPaths.Of`: a member
  path the field maps of an asset class can hold, whichever asset it is, with every index written `[]`
  (`Links[].Params[]`), and the field's surface, kind and enum.
- **Base type** - the number the game knows an object's class by at runtime, stored in every `BaseAsset`'s header
  (`Physical.BaseType`). No enum names them; a field that stores one has `IsBaseType` set.
- **Field input** - a [`FieldInput`](../src/EvilHop/Assets/Serialization/FieldInput.cs): made-up bytes for a
  codec, given as the values of a few fields, which take it down one branch so that `FieldPaths` lists the
  fields it reads there.
- **Named read** - a codec's read through
  [`FieldReads`](../src/EvilHop/Assets/Serialization/FieldReads.cs) that names the field it reads for
  the field map: by the member its static setter assigns
  (`reader.ReadSingle(asset, static (o, v) => o.Seconds = v)`), or
  by a name built with `nameof` where there is no member to assign. A stored number no member holds is named for
  what it is (`Physical.FooterOffset`).
- **Diagnostic** - a non-fatal problem recorded on `AssetSession.Diagnostics` or
  `AssetView.Diagnostics` when an asset fails to parse and is degraded to its generic form instead of
  throwing. See
  [`AssetDiagnostic`](../src/EvilHop/Assets/Session/AssetDiagnostic.cs).
- **Codec** - the reader/writer pair for one `AssetType`, registered with
  [`AssetCodecs`](../src/EvilHop/Assets/Serialization/AssetCodecs.cs). A codec can declare which
  `GameVersion`s its reader applies to; reading under an unlisted game degrades to the type's
  shape-generic handler instead.
- **Shape** - which level of the asset hierarchy (`BaseAsset`, `EntityAsset`, `DynamicAsset`, or
  `Payload`) a type's bytes are known to follow before a real codec is written for it. See
  `AssetShape` in [`AssetCodecs`](../src/EvilHop/Assets/Serialization/AssetCodecs.cs).
- **Dynamic / DYNA kind** - a `DYNA` asset is a container for many unrelated object types; its
  `DynamicKind` (the BKDR hash of a name like `game_object:talk_box`) says which, and together with
  the game and its version selects the layout of its fields. See
  [`DynamicAsset`](../src/EvilHop/Assets/DynamicAsset.cs).
- **Motion** - how an entity moves or reacts. An `EntityMotion` lives in the Motion block shared by
  `PLAT` and `BUTN`; a `PlatformMotion` lives in a platform's own type-specific block. A
  `PlatformAsset` models both as its one `Motion`, from which its type byte and subtype follow. See
  [`Motion`](../src/EvilHop/Assets/Motions/Motion.cs).
- **Trait** - an interface (`IHasModel`, `IGrabbable`, ...) a concrete asset type implements to
  expose a field its whole family reserves but only some types use. See
  [`Traits.cs`](../src/EvilHop/Assets/Traits.cs).
- **Logical surface** - an asset's ordinary public properties, one per fact, named for what it means
  to the game. See [`Asset`](../src/EvilHop/Assets/Asset.cs).
- **Physical surface** - an asset's `IPhysical*` interface, reached through `asset.Physical`,
  carrying every on-disk value including ones the logical surface derives or omits. See
  [`IPhysicalAsset`](../src/EvilHop/Assets/Asset.cs).
- **Serializer** - the abstract reader/writer for the shared block envelope; one subclass per game
  (`BFBBSerializer`, `TSSMSerializer`, ...). See
  [`Serializer`](../src/EvilHop/Serialization/Serializer.cs).
- **Profile** - a [`FormatProfile`](../src/EvilHop/Serialization/FormatProfile.cs), the per-game
  (sometimes per-build) quirks - platform, endianness, field order, padding - a serializer reads
  with.
- **Sniff** - `Serializer.Sniff`, the best-effort identification of an archive's game and platform
  from its bytes. A [`SniffResult`](../src/EvilHop/Serialization/Sniffing/SniffResult.cs) reports the
  platform's source (`PlatStamp`, `PackFlags` or `None`) and is strong only when the caller stated the
  game and the stream named the platform. See [architecture](architecture.md).
- **GameVersion** - the enum identifying which Heavy Iron Studios game an archive or profile
  targets. See [`GameVersion`](../src/EvilHop/Common/GameVersion.cs).
- **Platform** - the enum identifying which console a build targets, which also determines its byte
  order. A [`FormatProfile`](../src/EvilHop/Serialization/FormatProfile.cs) states it or leaves it
  null; the block layer never reads it. See [`Platform`](../src/EvilHop/Common/Platform.cs).
- **BKDR hash** - the hashing algorithm EvilEngine uses to turn an asset's name into its `AssetId`.
  See [`BKDRHash`](../src/EvilHop/Common/BKDRHash.cs).
- **EvilString** - the format's null-terminated, even-padded string encoding used throughout block
  fields. See [`EvilString`](../src/EvilHop/Primitives/EvilString.cs).
- **Fill byte / gap** - the byte value (sampled from the archive's own padding, or a default) used
  to fill the space `DPAK` leaves between two assets for alignment. See
  [`AssetSession.GapBytesFor`](../src/EvilHop/Assets/Session/AssetSession.cs).
