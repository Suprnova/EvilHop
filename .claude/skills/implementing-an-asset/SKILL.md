---
name: implementing-an-asset
description: Use this skill when implementing a single concrete HIP asset type in EvilHop — turning a Heavy Iron Modding wiki page (or any provided layout doc) into the asset class, its two surfaces (logical + Physical.I*), its codec registration, and its tests. Self-contained: every shared pattern (prefixes, traits, links, generic shapes, per-game profiles) is inlined below, and a script locates and dumps an asset type's real bytes across every game in one command.
---

# Implementing a single Asset

You are turning one asset type's layout into a typed EvilHop asset. This skill is the standardized
procedure for doing that once, for one type, from a wiki page or layout doc supplied with the request
(pasted text, an attachment, or a link).

The goal is a byte-exact round trip for the type **and** a clean, discoverable public API. Everything
below is either restated from [`docs/architecture.md`](../../../docs/architecture.md) (short; worth a
real read once) or new information specific to this workflow, and §
[Reference](#reference-everything-a-codec-needs) inlines what you'd otherwise need to open several
source files to find. Anything this skill doesn't cover is answered faster by reading the two or three
source files §[Where things live](#where-things-live) points at.

**Workflow at a glance:** get the layout → run `locate-asset.cs` to see the type's real bytes across
every game → write the asset class + codec using the patterns in §Reference → wire up traits and
its `Physical.IFooAsset` interface → build + test → (later) run the EvilHop.Corpus invariants. The middle piece — validating
against bytes before writing code — is the step almost everyone skips, and it is where the wiki's
mistakes come out.

## When to use / not use this

- **Use** for a type that has a wiki page or provided layout describing its fields (e.g. an
  `EntityAsset`-shaped type like `BOUL`/`BUTN`, a `BaseAsset`-shaped type like `CAM`/`CNTR`, a
  `DynamicAsset` subtype, or a plain `Asset`-shaped type with no header at all like `MRKR`/`LODT`).
- **Don't** use for the RenderWare/payload types (`MODL`, `RWTX`, `JSP`, `BINK`, `SND`, ...). Those
  are `PayloadAsset`s whose body is an embedded file, already served by `SaveTo()`/`LoadFrom()` unless
  a native field model is specifically being scoped. Adding a *payload* type is: seed its `AssetType`
  in `ShapesByType` (see below) and stop — there's no field model to write.
- **Don't** use to implement a whole layer/session or the codec registry plumbing — that exists.

## Where things live

| Thing | Path |
|---|---|
| Asset base classes | `src/EvilHop/Assets/Asset.cs`, `BaseAsset.cs`, `EntityAsset.cs`, `DynamicAsset.cs` |
| Trait interfaces (`IHasModel`, `IGrabbable`, ...) | `src/EvilHop/Assets/Traits.cs` |
| Shared header readers/writers | `src/EvilHop/Assets/Serialization/AssetPrefixes.cs` |
| Header-sourced field copy | `src/EvilHop/Assets/Serialization/AssetFields.cs` |
| Link read/write | `src/EvilHop/Assets/Link.cs`, `src/EvilHop/Assets/Parameter.cs` |
| Generic shape fallbacks | `src/EvilHop/Assets/Fallbacks/GenericAssets.cs` |
| Codec registry | `src/EvilHop/Assets/Serialization/AssetCodecs.cs` (incl. `ShapesByType` table) |
| Per-game quirks | `src/EvilHop/Serialization/FormatProfile.cs`, `src/EvilHop/Serialization/Games/*Serializer.cs` (one per game) |
| Raw read/write primitives | `src/EvilHop/Primitives/EndianReader.cs`, `EndianWriter.cs` |
| Id / type primitives | `src/EvilHop/Common/AssetId.cs`, `src/EvilHop/Common/AssetType.cs` |
| Tests | `tests/EvilHop.Tests/Assets/<Family>/`, the family-folder mirror of the asset |
| Byte-locating script (this skill) | `.claude/skills/implementing-an-asset/scripts/locate-asset.cs` |

§[Reference](#reference-everything-a-codec-needs) below inlines everything a normal implementation
needs from these files. Open them directly only when you need something that section doesn't cover,
or to see a fuller example than the condensed one given here.

## The three-part decision that precedes any code

Before you write a single property, settle three things.

### 1. Which parent does it derive from?

This is not a guess. The wiki's type classifier (`Binary`/`Base`/`Entity`/`RenderWare`) says, and the
archive's `baseType` verifies it (see §[Validate the layout](#validate-the-layout-before-writing-the-class)):

- **`Asset`** — no shared header at all; the payload starts directly with the type's own fields. Not
  just a "not modelled yet" fallback — genuinely correct for some types, e.g. `MRKR` (just a
  `Vector3`) and `LODT` (a leading count + an array of records). The wiki's `Binary` classifier with an
  empty `basetype` is the tell.
- **`BaseAsset`** — has the 8-byte header (`BaseId`, `BaseType`, `LinkCount`, `BaseFlags`). E.g. `CAM`,
  `CNTR`.
- **`EntityAsset : BaseAsset`** — `BaseAsset` header + the entity prefix (flags, `Angle`, `Position`,
  `Scale`, color multiplier, `ModelId`, `AnimListId`, ...). E.g. `BOUL`, `BUTN`.
- **`DynamicAsset : BaseAsset`** — `BaseAsset` header + `DynamicKind Kind, short Version, short
  Handle`, then the kind's own fields, then links. A `DYNA` subtype is one `DynamicKind`, not an
  `AssetType`, and follows §[`DynamicAsset`](#dynamicasset--baseasset-the-dyna-dispatch-prefix)
  rather than the folder and registration rules below.

Concrete types live in family folders grouped by domain under `src/EvilHop/Assets/` (`Animation/`,
`Audio/`, `Cameras/`, `Characters/`, `Cinematics/`, `Environment/`, `Logic/`, `Models/`, `Motion/`,
`Navigation/`, `Particles/`, `Pickups/`, `Props/`, `Surfaces/`, `UI/`), not in the root — tests
mirror the same families under `tests/EvilHop.Tests/Assets/`. Every asset type is in the
`EvilHop.Assets` namespace regardless of folder. Match the naming: an asset that is a `BaseAsset`
gets a `FooAsset : BaseAsset` class; one that is an `EntityAsset` gets `FooAsset : EntityAsset`; a
plain `Asset` gets `FooAsset : Asset`. The class name mirrors the `AssetType` enum member exactly
(`AssetType.LODTable` → `LODTableAsset`, `AssetType.Hangable` → `HangableAsset`).

An asset type is normally one `sealed` class, even when a discriminator field changes how some of its
fields behave: `ButtonAsset` keeps its latching/pressure-plate split as a `Kind` enum property, with
the fields only one kind reads documented as such. An `abstract` base with a concrete subclass per
discriminator value (`CameraAsset` → `FollowCameraAsset`, `StaticCameraAsset`, ...) is reserved for a
discriminator that selects a genuinely different on-disk region per value, where each subclass has
its own fields and its own `Read`/`Write` for that region.

### 2. Which fields are logical, which are physical, which are traits?

Applied in order:

1. **Is the value already determined by something else on the object?** → physical, and *must not*
   also be logical. Known members: `BaseId` (a second copy of `Id`), `Type` (implied by the class),
   `LinkCount` (implied by `Links`), `DynamicAsset`'s `Kind` (implied by a concrete dynamic class)
   and — for a plain-`Asset` type holding a collection with its own on-disk leading count
   (`LODT`'s `numextra`) — that count, implied by the collection's length the same way `LinkCount` is.
2. **Otherwise, is it of real interest to someone editing the game object?** → logical if yes;
   physical as a plain stored field if no. `Alignment`, `PFlags`, `Subtype`, `SeeThroughSpeed` sit here
   today — real, independent, rarely touched.

Fields the shared entity layout reserves for a whole family but only some types use (`SurfaceId`,
`ModelId`, `AnimListId`, and the `CollisionFlags` bits) are **physical**, and a type that genuinely
uses one opts in through a trait interface (`IHasSurface`, `IHasModel`, `IHasAnimList`, `IGrabbable`)
that projects onto the physical storage — it never stores a copy. See §Reference for the full trait
list.

A physical field is always an explicit `Physical.IFooAsset` member backed by a private field — never
a plain public property directly on the asset class, even when nothing else determines its value and
there's no derived-value dance to do. The interface is declared inside the shared
`public static partial class Physical` (in the same file as the asset, after it), inherits the
parent's interface (`Physical.IEntityAsset`, `Physical.IBaseAsset`, `Physical.IAsset`), and the
asset narrows its `Physical` property to it:

```csharp
public sealed class FooAsset() : BaseAsset(AssetType.Foo, baseType: 0x2A), Physical.IFooAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IFooAsset Physical => this;

    private uint _magic = 0x31424B53; // "SKB1"
    uint Physical.IFooAsset.Magic { get => _magic; set => _magic = value; }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="FooAsset"/>'s underlying values.
    /// </summary>
    public interface IFooAsset : IBaseAsset
    {
        /// <summary>A four-character magic number.</summary>
        uint Magic { get; set; }
    }
}
```

A type with no physical fields of its own adds no interface and doesn't override `Physical`.

A raw four-character tag read back verbatim (not assumed — not every game agrees) is named `Magic` on
the interface and documented as "A four-character magic number.", regardless of what the bytes spell
reversed; put the type's own FourCC trivia in an inline comment on the default value (`// "TIKL"`), not
in the public doc.

**Do not trust the wiki's "Used by" lists** for deciding which traits a type gets. Those lists are
plausible but unverified — EvilHop.Corpus doesn't extract asset fields yet, so nothing has actually
checked them against real archives (see §[EvilHop.Corpus validation](#evilhopcorpus-validation--deferred)).
In the meantime, see §[etiquette for physical fields and unknowns](#etiquette-what-to-expose-vs-ask).

A field with a substructure of its own (an array of records, like `LODT`'s entries) is *not* itself an
`Asset` and gets no `Physical` split — `Physical` only exists on `Asset` and its subclasses, plus the
rare asset-like type that embeds another asset's layout wholesale (`DuplicatorAsset.Villain`,
`CutsceneTableEntry`; see §Worked precedents), and a nested type whose stored count or offsets into the
asset are worked out on write from its own lists but must be kept for data laid out another way
(`AnimationTableAsset.State` and `File`). Every other nested type exposes everything as ordinary
public properties, including values that would be physical on an asset: raw tool leftovers
(`NavigationMeshAsset.SubMesh.Pointers`), unknowns, and precomputed tables. A count that follows a
nested type's own collection isn't stored at all — its writer derives it from the collection. Choose
the substructure's type representation according to these criteria:

- **`sealed class` for mutable entities, child collections, and polymorphic hierarchies**: Any type with mutable
  properties intended to be modified in-place within a collection (`Collection<T>`) must be a class to avoid
  the C# indexer trap (`CS1612`: `asset.Links[i].Field = val` is illegal for value types because the indexer
  returns a copy). Composite objects holding child collections of their own (such as `CreditsAsset.Section`) or
  polymorphic hierarchies (such as `EntityMotion` or `PlatformMotion`) are also always classes.
  *Precedents:* `Link`, `ScriptAsset.ScriptEvent`, `ProgressScriptAsset.ProgressEvent`, `LODTableAsset.Entry`,
  `FlyAsset.Key`, `CreditsAsset.Section`.
- **`record struct` / `readonly record struct` for flat value tuples and table entries**: Small, flat records
  representing table rows or data pairs with value equality and no internal collections. Use `readonly record struct`
  when immutable; use `record struct` when property init/mutation syntax (`{ get; set; }`) is preferred.
  *Precedents:* `CollisionTableAsset.Entry`, `SimpleShadowTableAsset.Entry`, `CutsceneAsset.Entry`,
  `CutsceneAsset.AudioTrack`, `AssetDiagnostic`.
- **`record struct` for high-density numerical geometry**: Mesh vertices, triangle faces, and topology
  buffers (`GrassMeshAsset.Vertex`, `GrassMeshAsset.Face`, `DashTrackAsset.Triangle`, `DashTrackAsset.Portal`)
  can number in the thousands per asset. They are value types to eliminate heap allocation overhead and GC pressure.

**Nesting.** A satellite type or enum used by one asset type is nested inside that asset class, named
for what it is *within* the asset rather than repeating the asset's name: `LODTableAsset.Entry`, not
`LODTableEntry`; `PlatformAsset.Behavior`, not `PlatformBehavior`. A nested enum that would collide
with a property of the same name takes a suffixed name instead (`PickupAsset.PickupKind` backing
`PickupAsset.Kind`, `ButtonAsset.ButtonKind` backing `ButtonAsset.Kind`). A type or enum is only ever
top-level when it's shared across more than one asset type — `UIFlags` (declared in `UIAsset.cs`,
also used by `UIFontAsset`), `PlatformType`, `EntityFlags`/`CollisionFlags`, `EntityMotion`.

**Files.** A nested type moves to its own `FooAsset.Bar.cs` partial beside `FooAsset.cs` (the asset
class becomes `partial` to host it) only once it's 40 lines or more; below that, it stays inline in
`FooAsset.cs`. `LODTableAsset.Entry.cs`, `SurfaceAsset.UVEffect.cs`, and `ButtonAsset.Activators.cs`
are split out; `CollisionTableAsset.Entry` and `PlatformAsset.Behavior` stay inline. The exception is
a polymorphic hierarchy: every subclass always gets its own file however short it is
(`PlatformMotion.FullyManipulable.cs`, `ParticleEmitterShape.Point.cs`, `UIMotionCommand.Move.cs`).

**Serialization.** Satellite types follow an `internal static` codec convention directly on the type
(`Foo.Read(reader, profile)` and `Foo.Write(value, writer, profile)`) with no interface contracts — a
nested type's reading and writing always lives inside the nested type itself, never inline in the
enclosing asset's `Read`/`Write`, and never in the asset's `FooAsset.Serialization.cs` if it has one.
The enclosing asset manages collection counts, loops, and container framing, and calls the nested
type's `Read`/`Write` per element.

### 3. Which games does it diverge across? (and which is "the" game to write first)

The wiki pages are inconsistent here: some are a single struct (`ATBL`, `CNTR`, `CAM`), some are a
`<tabber>` with a different struct per game group (`BOUL`), and one (`BUTN`) mixes per-game inline
notes into a single table. An asset type is **one class across all games** — per-game differences are
one class with nullable/conditional fields or `FormatProfile.Game` switches, never a per-game
subclass. But you do not implement all games at once.

**Write the first codec for exactly one game** (prefer BFBB, or the game the wiki page's primary
struct targets), match that game's `FormatProfile` exactly, and get its byte-exact round trip green.
Then, if the wiki shows other games differing, add the conditional fields/switches and validate each.
A round-trip across every game the class claims to support is what actually proves the divergence
handling — a codec that over-claims games will silently misread on disk. If a game is missing source
or corpus evidence for a field (e.g. `LODT`'s `flags`, present from TSSM onward with no known
meaning), model it as an opaque stored value rather than guessing at semantics — see
§[Etiquette](#etiquette-what-to-expose-vs-ask).

## Reference: everything a codec needs

This section exists so you do not need to open `Asset.cs`, `BaseAsset.cs`, `EntityAsset.cs`,
`DynamicAsset.cs`, `Traits.cs`, `AssetPrefixes.cs`, `AssetFields.cs`, `Link.cs`/`Parameter.cs`,
`GenericAssets.cs`, `FormatProfile.cs`, `EndianReader.cs`/`EndianWriter.cs`, or `AssetId.cs` just to
learn their shape. It is a condensed index, not a replacement for reading the one or two files your
specific type actually touches.

### `Asset` (every type has this)

`Id` (`AssetId`), `Type` (`AssetType`, `internal set`), `Name`/`FileName` (`string`), `Layer`
(`internal set`), `Physical` (`Physical.IAsset`, overridden per subclass), `GetUnparsedTail()`/
`SetUnparsedTail(byte[])`, `CalculateId()`. `Physical.IAsset` adds `Type`, `Alignment` (`int`), `Flags`
(`AssetFlags`) — all header-sourced, never touched by a codec directly (see `AssetFields.Populate`).

### `BaseAsset : Asset` (has the 8-byte header)

Logical: `IsEnabled`, `IsPersistent`, `VisibleDuringCutscenes`, `ReceivesShadows` (`bool`s
projecting bits of `BaseFlags`), `Links` (`Collection<Link>`).
Physical (`Physical.IBaseAsset : IAsset`): `BaseId` (`AssetId`), `BaseType` (`byte`),
`LinkCount` (`byte`), `BaseFlags` (`BaseAssetFlags`). Codecs read and write `Physical.BaseFlags`;
a derived asset must not declare its own member with one of the logical bools' names (SURF's
`on` byte is `StartsOn` for that reason).

`BaseId`/`LinkCount` follow the same **override-clears-on-match** shape everywhere a physical field
derives from a logical one — this is the pattern to copy for any new derived field (e.g. `LODT`'s
count):

```csharp
private byte? _overriddenLinkCount;
byte Physical.IBaseAsset.LinkCount
{
    get => _overriddenLinkCount ?? (byte)Links.Count;
    // prevents equivalent count assignments from being interpretted as an "override"
    set => _overriddenLinkCount = value == (byte)Links.Count ? null : value;
}
```

A codec that parses the real collection sets the physical field back to the derived value once done
(`asset.Physical.LinkCount = (byte)asset.Links.Count;`) so it reads as "agrees, therefore derives" —
copy this exact line shape, substituting your own collection/count pair.

### `EntityAsset : BaseAsset` (the 0x54-ish entity prefix)

Logical: `EntityFlags` (`EntityFlags`), `Angle`/`Position`/`Scale` (`Vector3`), `ColorMultiplier`
(`Rgba`, R/G/B/A floats).
Physical (`Physical.IEntityAsset : IBaseAsset, IEntity`, the members declared on
`Physical.IEntity`): `Subtype` (`byte`), `PFlags` (`byte`, "always 0" per every sample checked so
far), `CollisionFlags` (`CollisionFlags`), `SurfaceId`/`ModelId`/`AnimListId` (`AssetId`),
`SeeThroughSpeed` (`float`, "always 255" per every sample checked so far). Backing fields are
`private protected`, so a derived class can project a `CollisionFlags` bit or an `AssetId` straight
into a trait without going through `Physical`. `Subtype` is backed by a
`private protected virtual byte Subtype` a derived type overrides when its subtype follows from its
own data (`PlatformAsset`, `PickupAsset`). The logical side is mirrored by the internal `IEntity`
interface, which `EntityAsset` implements and `EntityAssetPrefix` reads and writes through — see
§[Worked precedents](#worked-precedents-condensed) for an entity embedded inside another asset.

### `DynamicAsset : BaseAsset` (the `DYNA` dispatch prefix)

Logical: `Kind` (`DynamicKind`, abstract, fixed by each subclass). Physical
(`Physical.IDynamicAsset : IBaseAsset`): `Kind` (defaults to the logical one,
override-clears-on-match), `Version` (`short`), `Handle` (`short`, zero in every shipped archive).
`DynamicKind`'s values are the BKDR hash of the game's name for the kind (`game_object:talk_box`),
named by that string in PascalCase with `game_object:` dropped.

`DynamicAsset.Read` already reads the prefix, sizes the kind's region as everything before the
final `LinkCount × Link.SizeOf(profile)` bytes (links always end a `DYNA`), reads the links, and
keeps whatever the kind's codec leaves unread as the unparsed tail, written *before* the links.
Kinds with no typed model read as the public `GenericDynamicAsset`. A typed subtype therefore only
reads and writes its own fields:

- **Class:** `public sealed class FooDynamicAsset() : DynamicAsset(DynamicKind.Foo, version: N),
  Physical.IFooDynamicAsset` in `src/EvilHop/Assets/Dynamics/<Category>/FooDynamicAsset.cs`, where
  `Foo` is the `DynamicKind` member, `N` is the version a new instance is written with, and
  `<Category>` is the game's name prefix in PascalCase (`Effect/`, `GameObject/`, `HUD/`, `UI/`,
  `Enemy/`, `Logic/`, `NPC/`, `Interaction/`, `Camera/`; a name with no prefix goes in `Dynamics/`
  itself). Namespace `EvilHop.Assets`.
  `TalkBoxDynamicAsset` is the reference implementation.
- **Codec:** `internal static void Read(FooDynamicAsset asset, EndianReader reader, FormatProfile
  profile)` and `internal static void Write(FooDynamicAsset asset, EndianWriter writer, FormatProfile
  profile)`, populating the instance the dispatcher created (its prefix, including `Version`, is
  already read). The reader is scoped to exactly the kind's region — don't touch the prefix or links.
- **Registration:** `DynamicCodecs.Register<FooDynamicAsset>(DynamicKind.Foo, FooDynamicAsset.Read,
  FooDynamicAsset.Write, FooDynamicAsset.SupportedLayouts)` in `DynamicCodecs.RegisterConcreteCodecs()`, alphabetical, where
  `SupportedLayouts` is an `internal static IReadOnlySet<(GameVersion Game, short Version)>` on the
  class. A layout is a **(game, version) pair, not a version**: the same version is laid out
  differently across games (`game_object:Teleport` v2 is 20 bytes in BFBB, 16 in TSSM), and one game
  can ship more than one version (BFBB's Teleport v1 and v2). Branch on `profile.Game` and
  `asset.Physical.Version` as the layout requires, symmetrically in `Read` and `Write`. Any pair not
  listed reads as `GenericDynamicAsset`, so list only what you validated.
- **Validation:** `locate-asset.cs` can't pick one kind out of `DYNA`, so sweep (§[Sweeping every
  occurrence](#sweeping-every-occurrence)) every `DYNA` whose `GenericDynamicAsset.Kind` matches and
  tabulate its unparsed tail's length per (game, version). A length that varies within one pair
  means a variable-length region (an array, or a count-driven tail) to model.
- **Tests:** `tests/EvilHop.Tests/Assets/Dynamics/<Category>/FooDynamicAssetTests.cs`; reading a
  registered layout produces the subclass, an unregistered version degrades to
  `GenericDynamicAsset`, and the region round-trips with links after it.

TODO: A fresh `FooDynamicAsset` doesn't know which game it will be written to, so which `Version` it
writes is unsettled while the kind's version differs per game (`game_object:text_box` is v1 in BFBB,
v3 in TSSM/Incredibles, v4 in ROTU/Rat). Settle it with the first such subtype.

### Traits (`Traits.cs`) — opt-in projections onto reserved `EntityAsset` fields

| Trait | Property | Projects onto |
|---|---|---|
| `IGrabbable` | `bool IsGrabbable` | a `CollisionFlags` bit (`Grabbable`) |
| `IHasSurface` | `AssetId SurfaceId` | `Physical.IEntity.SurfaceId` |
| `IHasModel` | `AssetId ModelId` | `Physical.IEntity.ModelId` |
| `IHasAnimList` | `AssetId AnimListId` | `Physical.IEntity.AnimListId` |

Each trait member is implemented explicitly and one line long: `AssetId IHasModel.ModelId { get =>
Physical.ModelId; set => Physical.ModelId = value; }`. The XML doc "Used by" lists on these interfaces
are wiki-sourced guesses — do not use them to decide whether *your* type gets a trait; decide from
what the bytes actually show (see §[Validate the layout](#validate-the-layout-before-writing-the-class)) or from a clear wiki
field name.

### `AssetPrefixes.cs` — shared byte layout, in exact field order

- `BaseAssetPrefix.Read/Write`: `BaseId` (`AssetId`, 4B) → `BaseType` (`byte`) → `LinkCount` (`byte`)
  → `BaseFlags` (`short`, 2B). 8 bytes total.
- `EntityAssetPrefix.Read/Write(entity, reader/writer, profile)`, on any `IEntity`: `EntityFlags` (`byte`) →
  `Subtype` (`byte`) → `PFlags` (`byte`) → `CollisionFlags` (`byte`) → *(4 bytes of zero padding, only
  when `profile.EntityHasPadding`)* → `SurfaceId` (`AssetId`, 4B)† → `Angle` (`Vector3`, 12B) →
  `Position` (`Vector3`, 12B) → `Scale` (`Vector3`, 12B) → `ColorMultiplier` (4 floats R/G/B/A, 16B)†
  → `SeeThroughSpeed` (`float`, 4B)† → `ModelId` (`AssetId`, 4B) → `AnimListId` (`AssetId`, 4B)†.
  72 bytes total, 76 with padding. † Only when `profile.EntityHasExtendedFields` — false only for
  N100F's 2001-06-11 prototype, whose entities are 44 bytes.
- `DynamicAssetPrefix.Read/Write`: `Kind` (`DynamicKind`, 4B) → `Version` (`short`) → `Handle` (`short`).
  8 bytes total.

Call these; do not re-read their bytes field-by-field yourself.

### `AssetFields.Populate(asset, header, debug)` — every codec's first line

Copies `Id`, `Type`, `Name`, `FileName` (from `header`/`debug`) and `Physical.Type`, `Physical.Flags`,
`Physical.Alignment` (header-sourced physical fields). Nothing about a type's own payload — that
starts immediately after this call.

### Links — `Link.cs`, `Parameter.cs`

One `Link` is a `public sealed class` that is exactly 32 bytes on disk: `SourceEvent` (`short`) → `DestinationEvent` (`short`) →
`DestinationAssetId` (`AssetId`, 4B) → `Params` (exactly 4 × `Parameter`, 4B each — `RawParameter`
for unknown bytes, `FloatParameter`/`IntParameter`/`AssetIdParameter` where the meaning is known) →
`ParamWidgetAssetId` (`AssetId`, 4B) → `CheckAssetId` (`AssetId`, 4B).
Read and write links using `Link.Read(reader, profile, index)`, which names the link's fields under
`Links[index]`, and `Link.Write(link, writer, profile)`. The caller
loops over the count (from `BaseAssetPrefix`'s `LinkCount` or the physical field) and adds them to `asset.Links`.

### Serialization method signatures

Every serialization method takes a `FormatProfile`, even when nothing in it varies per game, and the
parameters always come in the same order:

```csharp
// an asset
internal static FooAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
internal static void Write(FooAsset asset, EndianWriter writer, FormatProfile profile)

// anything else - a nested type, a motion, a shape
internal static Entry Read(EndianReader reader, FormatProfile profile)
internal static void Write(Entry value, EndianWriter writer, FormatProfile profile)
```

Any extra inputs a non-asset `Read`/`Write` needs (a discriminator, a count, a size) come *after*
the `FormatProfile`: `Read(EndianReader reader, FormatProfile profile, uint tileCount)`,
`Write(State value, EndianWriter writer, FormatProfile profile, uint tileCount)`.

Name the `FormatProfile` `_` **only at a leaf** — a method whose body genuinely never touches it. A
method that passes its profile on to anything else (a nested type's `Read`, `Link.Read`,
`EntityMotion.Read`) keeps it named `profile`, even when the callee is itself known to discard it; the
callee's needs can change without its callers having to.

Nested objects (table entries, keyframes, mesh geometry, etc.) do not use interface contracts. They
implement these `internal static` methods directly on the type. The enclosing asset owns the
collection container (`Collection<T>`), leading count fields, and looping over items.

### Generic shape fallbacks & `ShapesByType` (`src/EvilHop/Assets/Fallbacks/GenericAssets.cs`, `src/EvilHop/Assets/Serialization/AssetCodecs.cs`)

Every `AssetType` without a concrete codec (or whose concrete codec declares a game unsupported) falls
back to a generic reader for its **shape**: `GenericAsset` (plain `Asset`, whole slice unparsed),
`GenericBaseAsset`, `GenericEntityAsset`, `GenericDynamicAsset`, `GenericPayloadAsset`. `ShapesByType`
is the table that says which shape a not-yet-typed member should degrade to; it only needs an entry
for `BaseAsset`/`EntityAsset`/`DynamicAsset`/`Payload`-shaped types. **A plain-`Asset`-shaped type needs
no `ShapesByType` entry at all** — the ungated `Fallback` handler (`ReadPlain`/`WritePlain`, which is
exactly what `GenericAsset` does anyway) already produces the right degraded behavior. `MarkerAsset`
and `LODTableAsset` are both examples of this: neither appears in `ShapesByType`.

### `FormatProfile` — per-game quirks (`FormatProfile.cs`, `*Serializer.cs`)

| Game | `PlatformFieldOrder` | `EntityHasPadding` | Notes |
|---|---|---|---|
| `BFBB` | `PlatformNameRegionLanguage` | **true** | the one game with entity padding |
| `N100F` | `PlatformNameRegionLanguage` | false | |
| `TSSM` | `LanguageRegion` | false | |
| `Incredibles` | `LanguageRegion` | false | |
| `ROTU` | `LanguageRegion` | false | |
| `Ratatouille` | `LanguageRegion` | false | |

Every `DefaultProfile` states no platform and has `StreamDataHasPaddingField: true`. Access a
profile in a test via `{Game}Serializer.DefaultProfile.OnGameCube()` (e.g.
`BFBBSerializer.DefaultProfile.OnGameCube()`); `OnGameCube()` is a test-project extension that states
`Platform.GameCube`, and `.OnGameCube() with { Platform = ... }` covers the other platforms.
`profile.Endianness` is `Big` on GameCube and `Little` otherwise — `EndianReader`/`EndianWriter` read
this from the profile automatically, you never branch on it yourself. Branch on `profile.Game` (an
equality check, same shape in `Read` and `Write` — see `DestructibleObjectAsset`) for genuine per-game
field presence differences; branch on `profile.EntityHasPadding`/`EntityHasExtendedFields` only via
`EntityAssetPrefix`, which already does it for you.

**Per-build quirks.** A layout that differs only in one *build* rather than a whole game — a
prototype, or BFBB's leftover `gl/Working`/`gl/New Folder`/`db05` archives — gets a `bool` quirk
parameter on `FormatProfile` instead of a `Game` branch, defaulting to the value every normal build
uses and overridden per build in `tools/EvilHop.Corpus/BuildProfiles.json` by path pattern. Existing
quirks follow the naming `<Type>Has<Fields>`: `EntityHasExtendedFields`, `LinkHasExtendedFields`,
`PickupTypesHasPulseFields`, `TriggerHasDirectionAndFlags`, `CameraHasExtendedFields`,
`AnimationTableHasStateSpeed`,
`EnvironmentHasExtendedFields`,
`NPCHasExtendedFields`, `SurfaceHasDamageFields`, `VillainHasTaskWidgetSecondId`, `TimerHasRandomRange`,
`DestructibleObjectHasSwapEffects`, `BoulderHasSoundFalloff`, `ShrapnelHasExtendedFragFields`,
`ShrapnelSoundHasExtendedFields`, `ShrapnelProjectileHasIntermediateFields`, `UIHasForceAlphaWrite`, `FlameEmitterHasSound`. Adding one means a new
`FormatProfile` parameter with a `<param>` doc naming the builds it's false for, the branch in the
type's `Read`/`Write`, and the `BuildProfiles.json` entry.

### Raw I/O — `EndianReader`/`EndianWriter`, `AssetId`

Reader: `ReadInt16`/`ReadInt32`/`ReadUInt32`/`ReadSingle`/`ReadVector3`/`ReadAssetId`/`ReadBytes(n)`/
`ReadRemainingBytes()`. Writer: `Write(short/int/uint/float/Vector3/AssetId value)`. All big-endian on
every GameCube profile (`.OnGameCube()`). `AssetId` is a `readonly record struct` wrapping a
`uint Value`; `AssetId.None` is the zero value; `AssetId.FromName(name)`/`FromName(name, type)`
compute one from a name (only relevant to `Asset.CalculateId()`, not to a codec).

**Every read is named**, through the overloads in `FieldReads.cs`, so `AssetView.Describe` can say
which field sits at each byte. A read that assigns a member takes the object and a `static` setter and
is named for that member: `reader.ReadSingle(asset, static (o, v) => o.Gravity = v)`,
`reader.ReadByte(asset, static (o, v) => o.Enabled = v != 0)`. An enum's setter takes the enum, with both types
written, and never a cast: `reader.ReadByte(asset, static (FooAsset o, Mode v) => o.Physical.Mode = v)`, or
`reader.ReadByte<Mode>(nameof(Mode))` into a local; the read is the stored number's width, whatever the enum's,
and the field's `EnumType` comes from it. Cast only when the stored number isn't the enum's own, as
`ParticleSystemAsset`'s blend functions, and add the field to `FieldPathsTests.StoredInAnotherForm`. A runtime
base type is `reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v)`. A struct goes by `ref`:
`reader.ReadUInt16(ref value, static (ref o, v) => o.VertexA = v)`. The setter must be `static`, or naming
throws: one that captures allocates a delegate at every read. Build nested types with a bare constructor and
setter reads, not an object initializer.
A `Field`/`Element` read that needs the profile passes it, `reader.Field(nameof(Red), profile, static
(r, p) => ParticleInterpolation.Read(r, p))`. Where there is no member to assign,
name the read with `nameof`: a count read into a local (`reader.ReadUInt16(PhysicalPrefix +
nameof(asset.Physical.ItemCount))`), an element of a fixed-length array (`reader.ReadBytes(4,
$"{nameof(Params)}[0]")`), or an element of a list read in a loop (`reader.Element(nameof(asset.Items),
i).ReadAssetId()`). A number no member holds, because the codec works it out again on write (a size, an offset,
a magic that never varies), is named for what it is under `Physical`, `reader.ReadUInt32(PhysicalPrefix +
"FooterOffset")`: first check the name isn't a member's, then add it to `FieldMapTests.Memberless`. A nested
type's reads go inside a scope, `using (reader.Field(nameof(asset.Events), i))` or
`reader.Field(nameof(asset.Motion))`. Discarded padding is `reader.SkipPadding(n)`, and padding kept to write back
is `reader.ReadPadding(n)`; a pointer, handle or cache the game fills at load is `reader.SkipRuntime(n, "<the game's field name>")`, never
padding; and the tail is `reader.ReadUnparsedTail()`. A part stored encoded, such as Credits' encrypted body, is
decoded into a copy and read through `reader.Decoded(copy, start)`, which maps its fields where they are stored;
bytes decoded some other way take their name from `reader.SkipDecoded(n, name)`. A read with no name maps as `Unnamed`;
`FieldMapTests.Describe_EveryNamedField*` checks every named field resolves to its member and holds
its value.

**Every branch has an input.** `FieldPaths` lists the fields an asset class can have by running its codec
over the made-up inputs of `FieldInputs.cs`. Every codec already gets all zeros and one link, so a codec with
no list and no branch needs nothing. Add one for each list (a count of 1), each kind with a layout of its own,
and each read behind a condition, under the type in `ByType` or the dynamic kind in `ByKind`:

```csharp
[AssetType.Foo] = Inputs("Physical.ItemCount=1", "Kind=2", "Physical.StateCount=1 States[0].Kind=3"),
```

An input is the values of the fields that matter, by the names the codec reads them under with each index in
place, in decimal; the rest is zero. A read with no name is `Unnamed`, then `Unnamed#2` for the next in the same
scope, and `End=136` cuts the bytes off for an optional tail. No version or kind is needed for a dynamic: its
inputs run under each of its `SupportedLayouts`. `FieldPathsTests.Listings_*` fails naming each read no input
reaches, or `Inputs_*` each field an input gives that nothing reads. They can't see a `SkipPadding` in a branch of its own, so hold
the maps of real archives' assets to the listing too: every path of `view.Describe(asset)`, its indices written
`[]`, is in `FieldPaths.Of(asset.GetType(), view.Profile)`, unless it is or holds `Unnamed`, `Unread` or
`UnparsedTail`, or is a payload's `Data`. A new abstract class between `BaseAsset` and the concrete ones goes in
`FieldPaths.Families` with its `Physical` interface.

Type a field `AssetId` when the decompiled code treats it as a reference to another asset, nested
types and collections included: `AssetIndex` finds references from the member types, with no list per
asset. A field that never names an asset on any disc, or does nothing in the engine, keeps its
`AssetId` type; that is grounds to move it to the physical surface, not to change its type. A member
that stores the asset's own ID again (`Physical.BaseId`, `SelfId`) carries `[OwnAssetId]` on its
`Physical` interface declaration.

### Worked precedents, condensed

Each of these is the *entire* pattern for its case — you should not need to open the source file to
use it, only to see more context if something here doesn't match your case.

- **Plain `Asset`, no header at all** (`MarkerAsset`): `AssetFields.Populate`, then the type's own
  fields directly, then `SetUnparsedTail(reader.ReadUnparsedTail())`. No `ShapesByType` entry.
- **Kinds of one family that share a leading layout** (`EnemySBDynamicAsset`, which embeds an entity
  through `IEntity`): share an abstract base between `DynamicAsset` and the sealed kinds, with a
  shared `ReadEntity`/`WriteEntity` each kind's codec calls first; the base is never registered.
- **A stored count deriving from a collection, physical only** (`BaseAsset.LinkCount`, and the same
  shape for `LODTableAsset`'s leading `int32`): override-clears-on-match property (shown above under
  `BaseAsset`), codec reads the count, builds the collection, then sets `Physical.Count` back to the
  collection's length so it re-derives.
- **Another asset's layout embedded inside this one** (`CutsceneTableEntry` embedding a
  `CutsceneAsset` header; `DuplicatorAsset.Villain` embedding a `VillainAsset`'s entity and NPC
  fields): the embedded part is a plain nested class, never an `Asset` subclass, since it has no
  `AssetHeader`/`AssetDebug` of its own. The fields it shares with the standalone asset live on an
  internal interface (`ICutsceneHeader`, `IEntity`, `IVillain`) that both implement, with the shared
  read/write as static methods on it (or on the prefix helper), so neither type pretends to be the
  other. Each interface covers only the fields actually present everywhere it's implemented —
  `DuplicatorAsset.Avatar` carries only the NPC fields, so it implements `IVillain` but not
  `IEntity`. An embedded copy of the base header that always agrees with the outer one is physical
  and derives from it (`Physical.IDuplicatorAsset.TemplateBaseId`/`TemplateLinkCount`/`TemplateBaseFlags`).
- **Tables the export tool precomputed from other fields, which EvilHop can't regenerate**
  (`NavigationMeshAsset.SubMesh`'s `PortalLookup`/`Portal`/`EdgeShift`/`LevelTwoRouteExits`): raw
  arrays, read and written verbatim. Each one's `<remarks>` states the length the game expects and
  what edit corrupts it, and the fields they're computed from say so too, since that's where someone
  about to edit will look.
- **A format that's a memory image of the tool's structs** (`NavigationMeshAsset`): stored pointers
  are the tool's own heap addresses, which the game never reads — it walks the blocks in order,
  sized by the stored counts. Keep each pointer as an opaque `uint` (physical on an asset, a plain
  property on a nested type) so it round-trips, and never derive anything from its value.
- **Proven-always-zero padding, discarded rather than modelled** (`CounterAsset`, 2 bytes after
  `InitialValue`): `reader.SkipPadding(2); // always zero` on read, `writer.Write(
  (short)0); // padding` on write. No property at all — there is nothing here worth exposing.
  Reach for this only once you've confirmed the bytes are genuinely constant (see
  §[Validate the layout](#validate-the-layout-before-writing-the-class)); until then, keep the field and mark it unknown
  instead (next bullet).
- **A runtime-only handle, proven always zero on disk** (`AttackTableAsset`'s `xAnimState`/
  `zAnimCacheEntry`/`zShrapnelAsset` pointers, `xVec3*` position cache): same treatment as
  proven-always-zero padding, and the same corpus-verification requirement - a source comment
  calling a field a resolved pointer or cache slot is a reason to *suspect* it is discardable, not
  proof. `reader.SkipRuntime(4, "AnimState"); // xAnimState*` on read, named for the game's field,
  `writer.Write(0u); // runtime-resolved` on write. No property at all once confirmed. `CreditsAsset.Texture`'s
  own `RwTexture* texture` field looked identical to this pattern and was discarded on that
  assumption alone, unchecked - two independent real archives (TSSM, Incredibles) then turned up
  non-zero, non-matching garbage in it, and in the struct's trailing `pad` field beside it. Both are
  modelled as plain `Unknown.` `uint` properties instead (next bullet), preserving whatever the
  source tool happened to leave there. Uninitialized-looking bytes next to a genuinely dead field are
  not a coincidence to write off - check them too before deciding either is discardable.
- **An always-present field with no known meaning, kept physical** (`HangableAsset.HangFlags`,
  `LODTableAsset.Entry.Flags`): a plain `uint`/similar property doc-commented `Unknown.`, with no attempt at
  semantics. On an `Asset` subclass this goes through a dedicated `Physical.IFooAsset` interface,
  exactly like `HangFlags`; on a plain nested record with no `Physical` split of its own (an
  `LODTableAsset.Entry`), it is simply a public property — see §2 above.
- **Per-game field presence** (`DestructibleObjectAsset`'s six BFBB-only trailing `AssetId`s): the
  exact same `if (profile.Game == GameVersion.BFBB) { ... }` block, field-for-field symmetric, in both
  `Read` and `Write`. Never branch on `profile.EntityHasPadding` or another type's quirk for this —
  branch on `Game` directly so the intent reads as "this game's layout has different fields," not
  "this incidental flag happens to correlate." (A difference confined to particular builds rather than
  a whole game gets its own quirk instead — see §Reference's per-build quirks.) Document the field the same way every time: "<summary>.
  Only present in <see cref="GameVersion.BFBB"/>." (join more than one game with "and") — not "BFBB
  only." or "Populated for BFBB only." An enum's own summary stays game-agnostic, describing what a
  value means everywhere it's read; a game-specific reading quirk belongs as a comment in that game's
  branch of `Read`/`Write`, not folded into the enum member's doc.

## Validate the layout (before writing the class)

The wiki is allowed to be wrong. Any layout claim you can **prove from the file** — offsets, field
sizes, constant values, `baseType` — must be checked against real bytes before you commit to a model.

### Run `locate-asset.cs` first

```
dotnet run --file .claude/skills/implementing-an-asset/scripts/locate-asset.cs -- LODT --entry-size 32
```

For every game whose committed `corpus/{game}.json` records the tag, this prints in one shot: how many
archives/builds carry it, an exemplar archive path, that archive's real `AHDR` fields (`id`/`offset`/
`size`/`plus`/`flags`) read directly from the bytes, and a hex dump of the payload at that offset. Pass
`--entry-size <n>` once you have a guess for a fixed record size — it also decodes the payload's
leading 4 bytes as a big-endian count and checks `4 + count × n` against the declared size, which is
exactly the arithmetic you'd otherwise do by hand to confirm a stride. This one command replaces
manually chaining `reading-corpus-inventory`'s `exemplar` and `reading-hip-bytes`' `findall`/`seek`/
`bytes` per game — run `--help` for every option (restricting to specific games, picking a later
occurrence, dumping more bytes, pointing at a non-default `corpus/`/`artifacts/`).

It finds `artifacts/` for you, including from a **worktree** — `artifacts/` is gitignored, so a linked
worktree checkout never has its own copy the way the main checkout does. The script tries `<repo>/
artifacts` first, then asks git for the shared `.git` common directory (`git rev-parse
--git-common-dir`, which resolves to the main checkout regardless of which worktree you run it from)
and tries `artifacts/` next to that. If neither exists, it says so plainly rather than guessing — pass
`--artifacts-dir` at your real copy, or tell the user it's missing.

Reach for `reading-hip-bytes`/`reading-corpus-inventory` directly only when you need something this
script doesn't give you: a specific build's archive rather than the recorded exemplar, more than one
occurrence in the same file (`--index` gets you *which* occurrence, not a full list with context),
free-form offset walking once you already know roughly where you're going, or a field the
leading-count guess doesn't fit (e.g. no leading count at all).

### Sweeping every occurrence

One exemplar per game proves a layout exists, not that it holds everywhere. Before relying on "always
zero" or "always the same size", sweep every occurrence: a throwaway `dotnet run --file` script in
`dump/` (gitignored) with `#:project ../src/EvilHop/EvilHop.csproj` can `Archive.Load` each archive,
`ReadAssets()`, and read every asset of the type. A type without a codec yet parses as its generic
shape, so `GetUnparsedTail()` on the `EntityAsset`/`BaseAsset` is exactly the bytes after the shared
prefix - tabulate sizes, discriminator bytes, and which regions are ever nonzero from that.

Keep a sweep's memory bounded: restrict it to the games that carry the type, and when it reads an
`AssetView` per archive, cap `Parallel.ForEach` with `MaxDegreeOfParallelism` (2 is plenty).
Unbounded parallelism over thousands of archives, each holding a full view, runs to gigabytes.

Build a sweep's profiles the way EvilHop.Corpus does, or it will misread archives that the library
reads fine: the game's sniffed profile, then every matching override from
`tools/EvilHop.Corpus/BuildProfiles.json` applied on top. Two corpus quirks that manifest covers, and
that a sweep skipping it gets wrong:

- **N100F's platform isn't sniffable.** Every N100F build's `PACK` flags carry no platform bits and it
  has no `PLAT` block, so `Serializer.Sniff` reports its platform as unknown (null, source `None`). The
  Corpus tool then falls back to GameCube, and Xbox/PS2 archives would read their asset fields with the
  wrong byte order. Round trips stay byte-exact, but field values don't. The manifest's `platform`
  overrides fix this; failing that, derive the platform from the archive's `artifacts/` path
  (`GC`/`PS2`/`XBOX`) and state it - `Serializer.Create(game, platform)` - before interpreting any N100F
  field value.
- **Leftover developer archives.** BFBB's `gl/Working/` and `gl/New Folder/` directories, and some of
  its `db05` archives, are developer leftovers the game never loads, and may predate format changes
  (e.g. BFBB's entity padding). Their per-build quirks live in `BuildProfiles.json`; a sweep that reads
  them with the plain BFBB profile misaligns every entity by four bytes and reports false misfits.

A leftover archive is also evidence. When a type's older layout (a prototype's, or N100F's) is shorter
than the release one, it's usually the same struct with a field or two missing and the rest
unchanged. Leftover archives often carry that older layout too, and the same asset id usually exists
in both the leftover and the release level: pair them by id and diff their bytes to see exactly which
fields were added or moved. Model a whole-game difference with a `profile.Game` branch, and a
leftover-build difference with a `FormatProfile` quirk (see §Reference). When no such pairing
explains a shorter layout, leave that game out of `SupportedGames` so it falls back to its generic
shape, and flag it for a `probing-field-behavior` probe rather than guessing its fields.

### Proven-from-file facts vs. gameplay-only facts

Treat these differently:

- **Check on disk.** Offsets, sizes, field order, padding, `baseType` bytes, whether a region is
  constant (usually zero), whether a field is genuinely present in a given build. These are layout
  facts; the bytes decide them.
- **Do not check on disk, and do not build a model on.** What a flag *does* in-game ("Can Hit Walls"),
  which event a link "really" maps to, which types a given flag "is used by". These are behavior, only
  clear through gameplay, and the wiki is the only (unverified) source. Keep them as XML doc remarks on
  the property, not as facts your model depends on.

### What the validation usually turns up

- **Offsets that don't line up.** E.g. a wiki `struct` that lists a field without counting padding a
  preceding tab could. Where a `<tabber>` shows per-game structs with *different* offsets for the same
  field (see `BOUL` — gravity is `0x54` in BFBB but `0x50` elsewhere, because the 4-byte entity
  padding differs), confirm which offset the game you're writing for actually uses.
- **"Always" values that aren't.** `EntityAsset`'s entity padding is BFBB-release only; the profile
  carries the `EntityHasPadding` switch for exactly this. Treat a wiki "usually X" as a hypothesis,
  not a fact, until `locate-asset.cs`'s dump confirms it across more than one game.
- **A real layout the wiki models with a guess.** `ATBL` marks its `Effects` count `unknown`; look at
  actual files (`--entry-size` on the guessed record size) before modelling the count. A discriminated
  union — `CAM`'s per-`Cam-Type` region is a real example — can only be decoded once you've located and
  read the discriminator byte; a wiki that lists every possibility without saying which is active is
  telling you to find that byte first.
- **A field the wiki records that only shows up in some games** (`LODT`'s `flags`, absent pre-TSSM):
  run `locate-asset.cs` against every game the wiki claims and let the declared-size-vs-stride check
  tell you which games actually carry the extra bytes, rather than trusting the wiki's game list at
  face value.

## Write the asset class

Concrete example for an `EntityAsset`-shaped type (adapt for `BaseAsset`/plain `Asset` per
§[Reference](#reference-everything-a-codec-needs) — drop the entity bits if base, drop the base bits
too if a plain `Asset`; a `DYNA` subtype follows §[`DynamicAsset`](#dynamicasset--baseasset-the-dyna-dispatch-prefix) instead):

```csharp
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>XML docs pulling in any wiki-provided behavioral description.</summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/FOO">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class FooAsset() : EntityAsset(AssetType.Foo, baseType: 0x2A), IHasModel
{
    /// <summary>The logical meaning of the first type-specific field.</summary>
    public float Gravity { get; set; }

    // Determined values stay physical only (on the EntityAsset/BaseAsset interfaces), not here.

    // A trait the type genuinely uses:
    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    // SupportedGames, Read and Write - see §Wire up the codec.
}
```

The asset declares its `AssetType` and `baseType` byte through its parent's primary constructor, and
has a parameterless primary constructor of its own (`FooAsset()`).

Rules to follow:

- **Derive from the right base.** Do not reach for traits or `Physical.I*` members unless the type
  genuinely is entity/base-shaped (validated above).
- **Determined fields stay physical.** Do not re-expose `BaseId`, `Type`, `LinkCount` as logical
  properties. They live on the `Physical.I*` interfaces already.
- **A trait projects, never stores.** `IHasModel.ModelId` reads/writes `Physical.ModelId`; it does not
  hold its own `AssetId`. (The `EntityAsset` backing fields are `private protected` so a derived type
  can project them directly.)
- **Negative flags are inverted at the trait boundary** if you ever add one (physical keeps the stored
  polarity; the trait exposes the positive sense).
- **Unknown / unparsed bytes are a preserved region, not a class family.** Your new class automatically
  inherits `GetUnparsedTail()`/`SetUnparsedTail()` from `Asset`. If your codec stops reading partway
  (e.g. an `unknown` tail you can't model yet), the remainder goes in the unparsed tail — byte-exact
  round trip is preserved, and you can model more later without breaking fidelity.
- **`Validate()`-able facts are `Validate()` findings, not exceptions.** The library has no
  `Validate()` on assets yet — the `EvilHop.Validation` namespace (and its `src/EvilHop/Validation/`
  folder) is reserved for it but does not exist yet. If you find a rule worth recording
  (a field the wiki says should always be 0), note it as a TODO for the
  validation layer / `Validate()` rather than throwing at read or write time. Do not add a
  `Validate()` override unless one already exists to extend.

## Wire up the codec

`AssetCodecs.cs` registers a codec per `AssetType` (a reader + a writer), seeded at static init with a
generic per-shape handler. Your concrete codec **overwrites the seed** for your type. The `Read`/`Write`
logic itself lives as `internal static` methods on the asset class, not inline in `AssetCodecs`:

```csharp
// FooAsset.cs
/// <summary>
/// The <see cref="GameVersion"/>s <see cref="AssetType.Foo"/> is known to be read by.
/// </summary>
internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
{
    GameVersion.BFBB,
    GameVersion.TSSM,
};

internal static FooAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
{
    var asset = new FooAsset();
    AssetFields.Populate(asset, header, debug);    // header-sourced Id/Type/Name/...
    BaseAssetPrefix.Read(asset, reader);           // shared 8-byte header
    EntityAssetPrefix.Read(asset, reader, profile); // if entity

    reader.ReadSingle(asset, static (o, v) => o.Gravity = v); // named for the member it assigns

    for (var i = 0; i < asset.Physical.LinkCount; i++)
        asset.Links.Add(Link.Read(reader, profile, i));
    asset.Physical.LinkCount = (byte)asset.Links.Count;
    asset.SetUnparsedTail(reader.ReadUnparsedTail()); // anything left over
    return asset;
}

internal static void Write(FooAsset asset, EndianWriter writer, FormatProfile profile)
{
    BaseAssetPrefix.Write(asset, writer);
    EntityAssetPrefix.Write(asset, writer, profile);

    writer.Write(asset.Gravity);

    foreach (var link in asset.Links)
        Link.Write(link, writer, profile);
    writer.Write(asset.GetUnparsedTail()); // byte-exact for unparsed remainder
}
```

```csharp
// AssetCodecs.cs, in RegisterConcreteCodecs()
Register(AssetType.Foo, FooAsset.Read, FooAsset.Write, FooAsset.SupportedGames);
```

Key points:

- **`AssetFields.Populate` first, always.**
- **The prefix helpers are there for you** (§Reference) — do not re-read those bytes by hand.
- **Every read is named** (§Reference, Raw I/O): a setter read wherever it assigns a member.
- **Every list and branch has an input in `FieldInputs.cs`** (§Reference, Raw I/O), so `FieldPaths` lists its fields.
- **Links are placed by the codec, not peeled off the end.** Links sit *near* the end, not at it —
  `PLYR` has a field after them — so your codec reads its own fields and calls the link reader where
  your layout puts the links. If your type's wiki page shows an `Event[]`/`links[linkCount]` trailer at
  a specific offset, that is where to read them. If you can't locate them, leave `Links` empty and set
  `Physical.LinkCount` (the "cannot locate them" half of its contract); if you do parse them, leave
  `LinkCount` alone and let it derive.
- **Register in the static constructor**, alongside (or just after) `RegisterGenericShapes()`. The
  `ShapesByType` table still seeds every type; your `Register` call overwrites your type's entry. You
  do **not** remove it from `ShapesByType` — the table is the default, the codec is the override. A
  plain-`Asset`-shaped type needs no `ShapesByType` entry at all (§Reference).
- **`Register` takes an optional `IReadOnlySet<GameVersion> games`.** Pass it whenever the type is only
  known to be read by some games — reading under any other game then falls back to the shape handler
  (or `Fallback` for a plain `Asset`), degrading gracefully instead of misreading. Expose it as
  `internal static IReadOnlySet<GameVersion> SupportedGames { get; }` on the asset class itself (every
  precedent does this), not as a literal at the call site.
- **Big codecs split into a `.Serialization.cs` partial.** As a guideline, once `FooAsset.cs` reaches
  around 240 lines (counting what's still in it after any nested types have moved to their own files),
  move just the asset's own `Read`/`Write` methods — and any private helpers only they use — into a
  `FooAsset.Serialization.cs` partial beside `FooAsset.cs` in the same family folder; well below that,
  everything stays in `FooAsset.cs`. The number is a suggestion, not a hard rule: near it, split or
  don't by whether the result reads better. A nested type's `Read`/`Write` never moves there; it stays on the
  nested type (§2). `SupportedGames` stays on `FooAsset.cs` with the type's other declarations; it's
  part of the class's public shape, not its serialization mechanics — see `SurfaceAsset`/`SoundInfoAsset`
  for `SupportedGames` living in the main file even though `Read`/`Write` don't, and
  `CameraAsset.Serialization.cs`/`SurfaceAsset.Serialization.cs` for the split's shape otherwise.
- **Signatures and the `FormatProfile` discard** follow §[Serialization method
  signatures](#serialization-method-signatures): every method takes the profile, and it's named `_`
  only in a leaf that never touches it — never in a method that passes it on.
- **Write what you read, and nothing else.** A codec that reads a field it doesn't write (or writes one
  it doesn't read) breaks the round trip. The round-trip test below is what catches this.

## Tests

Follow the pattern in `tests/EvilHop.Tests/Assets/<Family>/{Foo}AssetTests.cs`, mirroring the asset's
family folder (e.g. `tests/EvilHop.Tests/Assets/Props/HangableAssetTests.cs`,
`Props/DestructibleObjectAssetTests.cs`, `Navigation/MarkerAssetTests.cs`). Every asset test class
is in the `EvilHop.Tests.Serialization` namespace regardless of its folder, and reads/writes through
`AssetCodecs.Read`/`AssetCodecs.Write` with small `Read`/`Write` helpers at the top of the class (copy
them from a neighbouring test). Where a test file refers to a type's nested types often enough that
the qualification hurts readability, `using static EvilHop.Assets.FooAsset;` is allowed to bring them
into scope (`AnimationAssetTests`, `JawDataTableAssetTests`); use your discretion, and keep the
qualified form when there are only a handful of references. The minimum:

1. **Read produces your concrete type.** `Assert.IsType<FooAsset>(Read(AssetType.Foo, bytes))`.
2. **Read populates your fields** from a hand-built byte array (decode the bytes you put in).
3. **Read-then-write reproduces the input bytes.** `Assert.Equal(data, Write(Read(type, data)))` for a
   representative payload, and for one with an unparsed tail. This is your byte-exact round trip.
4. **Profile variation** where the wiki shows per-game differences (e.g. run the same bytes under a
   BFBB `EntityHasPadding=true` profile and a non-BFBB one, asserting the shift is real; or, for a
   `SupportedGames`-gated type, assert an unsupported game degrades to its generic shape).
5. If you add a trait, assert it round-trips into the physical storage (and, for negative/bit-mapped
   ones, that setting the trait toggles exactly the stored bit).

Build a test's asset/motion instances with an object initializer (`new FooAsset { Prop = value }`)
rather than assigning properties after a bare constructor call.

Also look at `tests/EvilHop.Tests/Assets/` for unit tests of a concrete asset's properties. Run:
`dotnet build` and `dotnet test` from the repo root. Fix every analyzer message — the project is
turned up and treats them as findings.

## Etiquette: what to expose vs. ask

Deciding which fields are meaningful and deserve helper properties is genuinely hard from a wiki
alone, and **it is cheap to change a Physical-only field to a full tier later** — so err on the side
of *not* promoting a field to logical until you have reason to.

Concretely, when a field's purpose is unclear from the wiki:

- **Default: physical, with a clear XML doc.** Put an independent-but-obscure field (padding, an
  `unknown`, a rarely-touched value) on the physical surface as a plain stored field with a doc comment
  that says what the wiki claims and that it's unverified. This keeps the round trip honest and the
  public surface small.
- **Ambiguous-but-plausibly-meaningful: promote to logical, and say why.** If the wiki names a field
  with a real meaning a modder would want (e.g. `Gravity`, `FOV`, `count`), make it logical. A doc
  comment noting the uncertainty is better than hiding it.
- **Genuinely stuck** (can't tell a real field from padding, or two mutually exclusive wiki layouts
  with no winner the bytes resolve): expose your best guess per the above defaults, and flag it to the
  user for confirmation. When in doubt, ask *before* promoting an ambiguous field to logical, or note
  after implementing that it's a candidate — both are acceptable; the cost of reversing is small either
  way. Prefer asking when the field would change the public API surface; prefer "physical + doc note"
  when it wouldn't.

The decision rule that keeps this moving: **promote when you have evidence (bytes or a clear wiki
meaning); keep physical when you only have a name.** Don't block on perfection — physical↔logical
promotion is meant to be cheap.

A few sharper corollaries, each corrected from a real slip in earlier asset implementations:

- **"Unknown" in your own doc comment means Physical, full stop — regardless of whether the value is
  constant or varies.** Constancy and understanding are different axes: a field can be "Unknown" and
  vary across samples (`SurfaceAsset.DamageTimer`/`DamageBounce`), or be well-understood and always the
  same value (`SeeThroughSpeed`, always 255, still logical). If you catch yourself writing "Unknown."
  on a property and leaving it logical anyway, that's the bug — move it to `Physical.IFooAsset` instead.
  Don't be afraid to park a field there uncertain; promoting back to logical once it's understood is
  cheap, and a clean, understood domain surface matters more than a complete one.
- **"Always X in most samples" is self-contradictory — fix the claim, don't just soften the wording.**
  Either the corpus sweep shows it's genuinely constant (say so plainly, and it's a physical-field
  candidate per the point above if also unexplained) or it shows real variance (say what the variance
  actually is; it stays logical). A hedge like "usually" or "in most samples" attached to the word
  "always" means the physical/logical call was never actually checked against the sweep - go check it.
- **A specific-value claim ("always 0", "observed values are X and Y") needs the sweep behind it, or
  it's `Unknown.` instead.** Field-level corpus verification doesn't exist yet (see
  §[EvilHop.Corpus validation](#evilhopcorpus-validation--deferred)), so a claim sourced from a handful
  of hand-checked archives reads as more settled than it is, and is exactly the kind of thing that turns
  out wrong once more archives get checked. Prefer a plain `Unknown.` over reporting specific observed
  values unless you've actually run §[Sweeping every occurrence](#sweeping-every-occurrence) yourself.
- **Flag a suspected inference with a `TODO`, not a hedge word.** If you're guessing a field's purpose
  from its name, unsure whether a wiki claim is real, or suspect an earlier pass invented something
  outright, don't bury the doubt in the doc comment ("probably", "likely", "judging by its name") and
  don't quietly drop it either — write the doc as if the read were settled, then follow it with a line
  naming the specific doubt: `/// TODO: validate against decompiled
  source` for something public, `// TODO: ...` for an internal-only question. This keeps speculative
  content visible and searchable instead of either asserted as fact or invisibly hedged.
- **State facts plainly; drop the provenance narration once a fact is settled.** "Per decompiled
  source", "confirmed in X", and similar qualifiers describe how you arrived at a fact, not the fact
  itself — cut them once the doc comment states something true. Reserve a provenance callout for a
  conflict the reader genuinely still needs to know about (the wiki and decompiled source disagree and
  neither has won yet), and record that as a `TODO` (previous bullet) rather than permanent prose.
- **A `<summary>` is one brief sentence; detail goes in `<remarks>`.** That includes which games
  ignore the member, projection notes, and setter semantics. When games behave differently, the
  summary states what most games do and the remarks name the exceptions; an even split goes to the
  earlier game in BFBB, TSSM, N100F, Incredibles, Rat proto, ROTU. Observed corpus values ("always 1
  in shipped archives") never go in the docs.
- **A flags enum's zero value is only `None` when it truly means "nothing is set."** If the all-clear
  state has its own real behavior (a mechanism that idles by repeating forever, not "doing nothing"),
  name it for that behavior instead (`Repeat = 0`), the same as any other member.
- **A byte/int holding a small, closed set of real values is an enum, even with no confirmed name
  for most of them.** Don't leave it as a raw numeric type just because you can't name every value —
  name what's confirmed and leave the rest undefined. Never add placeholder members (`Unknown1`,
  `Unknown3`, ...): an undefined value or bit still round-trips through the enum, and a placeholder
  name reads as knowledge nobody has. This is different from a wide-or-unbounded numeric field (a
  hash, a timer) — those stay plain numeric types.
- **A flags field is physical; the bits a modder cares about are logical `bool`s projecting onto
  it.** Type the physical field as a `[Flags]` enum holding every understood bit, and expose each
  commonly-edited bit as a logical `bool` whose getter is `Physical.Foo.HasFlag(Bit)` and whose setter
  is `Physical.Foo = Physical.Foo.WithFlag(Bit, value)` (`FlagsExtensions.WithFlag`, in
  `EvilHop.Common`). Niche bits (a load-time optimisation, a one-game override) stay enum-only.
  `SoundFXAsset.Positional` and `SimpleObjectAsset.FaceCamera` are the pattern. The same applies to a
  small enum whose values collapse to one meaningful choice: `SimpleObjectAsset.HasCollision` projects
  the physical `CollisionKind` onto `None`/`Static`.
- **"Is this sub-object active" belongs on the sub-object, not as a separate index-matched flags
  property.** When a flags word's bits each gate one element of a same-sized array/tuple the type also
  exposes (a two-slot texture animation, a two-slot UV effect), decompose it at read time into an
  `IsEnabled` (or similarly-named) property on each element instead of leaving callers to cross-reference
  bit position against array index by hand. The physical layer still owns the raw flags word — derive
  it from the elements' `IsEnabled` values with the same override-clears-on-match shape as `LinkCount`,
  so an unexplained extra bit still round-trips.

## EvilHop.Corpus validation — deferred

The strongest verification — "which types actually use which traits," "is this field always zero for
this type," "does the minimum observed size match the shared prefix," and the per-type "which
`CollisionFlags` bits are ever set" — needs **asset-field extraction in EvilHop.Corpus, which does not
exist yet.** Today's `corpus/*.json` only records block-layer facts (`AssetHeader.Type` occurrences,
which is what `locate-asset.cs` and `reading-corpus-inventory` query) — it has no notion of a typed
asset's individual fields.

Until then, and for the type you just implemented, `locate-asset.cs`'s dump against a real archive
(see §[Validate the layout](#validate-the-layout-before-writing-the-class)) is your validation. At minimum confirm:

- The `baseType` byte and shape are what you modeled.
- Each "usually constant" field you relied on (`pflags` = 0, padding, `SeeThroughSpeed` = 255, ...) is
  in fact constant in the archives you checked.
- Which `SurfaceId`/`ModelId`/`AnimListId` are non-zero for your type — this is the evidence that
  decides whether it earns the corresponding trait, in the absence of the corpus query.

Once asset extraction exists, run these as invariants instead (leave this section as the checklist):

- **`entityFieldIsUnusedForType`** — per `EntityAsset`-shaped type, whether `SurfaceId`/`ModelId`/
  `AnimListId` are always zero and which `CollisionFlags` bits ever appear. This is what *replaces*
  the wiki-sourced "Used by" trait lists — the lists you read today are unverified guesses.
- **Size-floor check** — every `EntityAsset`-shaped type's minimum observed `AHDR.Size` ≥ shared prefix
  (72 bytes, 76 in BFBB) + `LinkCount × 32` for its smallest `LinkCount`. A violation means a wrong
  `ShapesByType` entry or a real per-game divergence.
- **Per-type constant-field check** — the "always 0 / always 255" claims you relied on, asserted as
  invariants across the whole corpus rather than the handful of archives you hand-checked.

Do not treat the hand-check as a substitute for these; the corpus query is the actual proof and it is
out of scope until extraction lands.

## Checklist

- [ ] Got the wiki page or layout doc from the request (pasted, attached, or linked) — there is
  nothing to look up locally.
- [ ] Determined which base class (`Asset`/`BaseAsset`/`EntityAsset`/`DynamicAsset`) from the wiki +
  validated `baseType` byte.
- [ ] Ran `locate-asset.cs` for every game the wiki claims, and reconciled any discrepancy against its
  output (off-by-padding offsets, per-game field presence, a stride that doesn't match the declared
  size).
- [ ] Wrote the asset class deriving from the correct base, with logical + physical + traits correct
  (§[Reference](#reference-everything-a-codec-needs) patterns applied, not re-derived from scratch).
- [ ] Registered the codec in `AssetCodecs` (read + write, `SupportedGames` if not every game), calling
  the prefix helpers, placing links correctly, preserving the unparsed tail.
- [ ] Added an input to `FieldInputs.cs` for each list and branch, and checked real assets' maps against
  `FieldPaths.Of`.
- [ ] Built and passed `dotnet build` / `dotnet test`; fixed analyzers; added the round-trip + field
  tests.
- [ ] Ran an `EvilHop.Corpus` sweep across every claimed game/platform confirming the type actually
  parses (not just round-trips) with zero diagnostics; checked off or deferred the invariants above.
- [ ] Made the physical↔logical / ambiguity calls per §[Etiquette](#etiquette-what-to-expose-vs-ask).
