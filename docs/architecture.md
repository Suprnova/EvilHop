# Architecture

The design decisions that shape EvilHop, for maintainers and contributors. See
[`../AGENTS.md`](../AGENTS.md) for the repo-wide rules these decisions reduce to, and
[`overview.md`](overview.md) for a source map of the code. Terms used here are defined in
[`glossary.md`](glossary.md).

## Two Layers, Two Tiers Of Consumers

We support two layers of access to the HIP format:

- **Block Layer**: Direct access to the raw HIP format. Provides low-level manipulation of blocks and data.
- **Asset Layer**: Higher-level API for working with game assets. Provides logical objects composed of multiple blocks.

This means we support two tiers of consumers, and we treat both of them as first-class citizens in
their respective domains. The two layers are mutually exclusive - you cannot mix them in the same
operation - because a session owns the blocks that describe assets while it is open.
[`Archive.OpenAssets()`](../src/EvilHop/Archive.cs) returns an
[`AssetSession`](../src/EvilHop/Assets/Session/AssetSession.cs), which detaches `ATOC`/`LTOC`/`DPAK` from
the block tree and locks their fields; `Commit()` - explicit, or on `Dispose()` - rebuilds them from
the assets and reattaches.

Reading needs none of that. [`Archive.ReadAssets()`](../src/EvilHop/Archive.cs) returns an
[`AssetView`](../src/EvilHop/Assets/Session/AssetView.cs): the same parse, with the blocks left
attached and unlocked and nothing committed, so a sweep over hundreds of archives pays no
re-serialization. A view is a snapshot, not a third layer: it copies the asset data, so neither a
later session nor an edit through the block layer changes what it reports, and its assets write
back nowhere. It keeps each asset's bytes and each layer's image exactly as read, because a reader
asking what sits at an offset needs the file's own layout, never the one EvilHop would rebuild.

A view's [`AssetIndex`](../src/EvilHop/Assets/Session/AssetIndex.cs) finds an asset's references by
walking its members ([`AssetReferenceWalker`](../src/EvilHop/Assets/Session/AssetReferenceWalker.cs)),
not from a list kept per asset type: a member's type is the one statement that it holds an asset ID,
so every typed asset is covered the day it lands, and a hand-kept list could only drift from the
model. A member is typed `AssetId` when the decompiled code treats it as a reference to another
asset, whether or not it names an asset on any disc, so a reference can lead nowhere; a member that
stores the asset's own ID again is marked `[OwnAssetId]`. The walk reads the public members and the `Physical` members a type implements
explicitly (an entity's `ModelId` lives only there); the trait interfaces alias those and are
skipped.

Committing from `Dispose()` is only safe because **commit is total**: every asset serializes
unconditionally, typed assets writing their fields and untyped ones writing the bytes they were
given. Nothing a consumer can set makes serialization impossible. If that ever stops being true,
commit-on-dispose has to go with it.

Failure to parse an asset degrades it to its untyped form and records a diagnostic. It never throws -
one malformed asset must not make an entire archive unopenable.

## Dumb Data Holders

Blocks and Assets are dumb by default. They do not self-serialize, self-validate, derive one fact
from another, or maintain direct references to each other.

"Derive one fact from another" is the precise form of the rule, and it matters: an asset's `Id` must
never be recomputed from its `Name`, because roughly 2% of real assets have an ID that is not the
hash of the name stored alongside it. Two on-disk copies of *the same* fact are a different case -
see "Two Surfaces" below.

Two exceptions:

- The children of a [`Block`](../src/EvilHop/Blocks/Block.cs). Blocks maintain a list of children,
  and that collection enforces a single-parent, no-cycles architecture.
- An asset's physical surface defaults to its logical counterpart where the format stores one value
  twice, so the two cannot silently disagree unless the file itself did.

## Write Anything, Validate Optionally

We do not prevent the user from creating an invalid state, so long as it can still be serialized to
a HIP file. We still maintain information about what states are invalid and expose them to the user
via an optional `Validate()` method, but we do not prohibit the user from serializing it.

Examples of permitted invalid states:

- A block missing a required child.
- A block's field containing invalid (not null) data.

Examples of prohibited invalid states:

- A block's field being absent (enforced by not-null, would cause the game to serialize the wrong
  fields).
- A multi-parent relationship (enforced by single-parent rule in children collection, physically
  unrepresentable on disk).
- A cycle in the block tree (enforced by no-cycles rule in children collection, physically
  unrepresentable on disk).

## The Physical Surface Is Where You Write Anything

The asset layer is where consistency is maintained for you; the physical surface (`asset.Physical`)
is where you write anything that consistency would otherwise correct. A consumer who genuinely needs
a corrupt offset or a wrong checksum - to reproduce a shipped bug, or to test a loader - sets it on
the physical surface and it serializes byte-exactly. The logical surface offers no override for
those, because an override would reintroduce the ambiguity the split removes.

`Physical.Checksum` works the way `Physical.Type` does: derived from the asset's own data until you
assign something the data doesn't hash to, at which point the assignment is an override and is what
serializes. Reading an archive whose `ADBG` disagrees with its asset data records that disagreement
as an override too, so a load and save that edited nothing reproduces it - shipped archives with a
wrong checksum exist, and correcting one silently would cost byte fidelity. Assign the derived value
back to drop the override and let the checksum track the data again.

`Physical.Flags` takes a default too, but not from the object: a new asset's flags depend on the game and
platform it is written for, which an asset doesn't know. They stay unset until you assign some, and a
commit writes [`AssetDefaults.FlagsOf`](../src/EvilHop/Assets/AssetDefaults.cs), what official archives
have for the type, in place of flags nobody set. Assigned or read flags are never replaced, even by `None`.

What the asset model cannot express at all - structure, tags, children - is what the block layer is
for.

## Two Surfaces: Logical And Physical

An asset's fields do not all serve the same reader, so every asset class has two surfaces:

- **Logical** - ordinary public properties, one per fact, named for what it means to the game.
- **Physical** - an `IPhysical*` interface implemented explicitly and reached through `asset.Physical`,
  carrying every value the format stores, including ones the logical surface derives or omits. For
  byte-exact reproduction, deliberately malformed data, and the codecs themselves.

Deciding where a field goes, in order:

1. **Is it already determined by something else on the object?** Then it is physical and must not
   also be logical. It defaults to whatever determines it, and its setter clears that override when
   assigned a matching value, so a codec can assign from disk unconditionally.
2. **Otherwise, is it of real interest to someone editing the game object?** Yes means logical, no
   means physical as a plain stored field. This half is ergonomics and cheap to reverse.

Fields the layout reserves for every type but only *some* types use are physical, and concrete types
opt into them through trait interfaces (`IHasModel`, `IGrabbable`, ...) in
[`Traits.cs`](../src/EvilHop/Assets/Traits.cs). A trait projects onto the physical storage; it never
stores a copy.

## Nested And Satellite Types

Asset fields frequently hold substructures: table rows, animation keyframes, mesh geometry, or event
links. These helper types are not `Asset` subclasses and do not have a `Physical` surface split. We choose
their type shape based on three distinct criteria:

- **`sealed class` for mutable entities, child collections, and polymorphic hierarchies**: Any type with
  mutable properties intended to be modified in-place within a collection must be a class to avoid the C#
  indexer trap (`CS1612`: `asset.Collection[i].Field = val` is illegal for value types). Composite objects
  holding child collections of their own (such as `CreditsSection`) or polymorphic hierarchies (such as
  `EntityMotion` or `PlatformMotion`) are always classes.
- **`record struct` / `readonly record struct` for flat value tuples and table entries**: Small, flat
  records representing table rows or data pairs (`CollisionTableEntry`, `CutsceneDataEntry`,
  `AssetDiagnostic`) use record structs for built-in value equality and concise syntax.
- **`record struct` for high-density numerical geometry**: Mesh vertices, triangle faces, and topology
  links (`GrassMeshVertex`, `GrassMeshFace`, `DashTrackTriangle`, `DashTrackPortal`) can number in the
  thousands per asset. They are value types to eliminate heap allocation overhead and GC pressure.

Satellite types follow an `internal static` codec convention directly on the type (`Foo.Read(reader, profile)`
and `Foo.Write(value, writer, profile)`) with no interface contracts. The enclosing asset manages collection
counts, loops, and container framing.

## An Asset In Memory Is Game-Agnostic

An asset carries every field EvilHop models for its type, regardless of which game it is destined
for. Nothing about a game reaches the object itself: assets have no
[`FormatProfile`](../src/EvilHop/Serialization/FormatProfile.cs), and their constructors take no
game. The profile is applied at write time and nowhere else.

Per-game variance is about which fields exist on disk, not what they should hold. A codec gates a
field's presence on `profile.Game` - `EnvironmentAsset` skips `LoldHeight` under N100F,
`BoulderAsset` reads `StaticFriction` only under BFBB - so a field that is meaningful in one game is
simply dropped for the others. Its value elsewhere is unobservable, which is what lets a single
all-games default be correct everywhere.

Where a *value* genuinely differs per game, it is translated at the boundary rather than stored
per-game: N100F and BFBB shift their on-disk `LHDR` numbering, and
[`Serializer.Dictionary.cs`](../src/EvilHop/Serialization/Blocks/Serializer.Dictionary.cs) maps it
to and from [`LayerType`](../src/EvilHop/Common/LayerType.cs) on the way through. `Layer.Type` never
knows which game it belongs to. Likewise N100F stores a text's length with its terminator counted, and
[`TextAsset`](../src/EvilHop/Assets/UI/TextAsset.cs)'s codec adjusts for it, so `Physical.Length`
means the same in every game and still follows `Text` when it is edited.

Concrete asset classes fix their own [`AssetType`](../src/EvilHop/Common/AssetType.cs) through a
primary constructor, so `new SurfaceAsset()` is written by the surface codec with nothing further
supplied. The shape-generic classes serve many types and take theirs as an argument instead.

## Game And Platform Are Stated, Not Guessed

An archive's bytes do not reliably say which game or console built it. Every TSSM archive's `PFLG`
carries no platform bit, its `PLAT` block names the game "Incredibles", and a wrong platform does not
fail: it byte-swaps every asset field and reads without an error. So the game and the platform are
supplied by the caller, and nothing defaults.

- A [`FormatProfile`](../src/EvilHop/Serialization/FormatProfile.cs) states a game and a platform,
  or leaves the platform null. The block layer never reads the platform, so a block-only
  [`Serializer`](../src/EvilHop/Serialization/Serializer.cs) (`Serializer.Create(game)`) is complete
  for work such as diffing two archives' blocks.
- Opening or reading assets needs a platform. [`AssetSession`](../src/EvilHop/Assets/Session/AssetSession.cs)
  and [`AssetView`](../src/EvilHop/Assets/Session/AssetView.cs) refuse a serializer that states none,
  unless `Archive.OpenAssets(Platform)` or `Archive.ReadAssets(Platform)` supplies one; neither
  overrides a platform the serializer already states.
- [`Serializer.Sniff`](../src/EvilHop/Serialization/Serializer.cs) is for callers who do not know.
  No load path consults it; a caller who builds a serializer from a sniffed profile does so
  explicitly. Its result says how sure it is. With the game stated, a platform named by the `PLAT` stamp (which
  wins) or a `PFLG` bit is strong; a scored game, or a platform no byte named (null), is weak.
- [`Archive.Create`](../src/EvilHop/Archive.cs) is the only place EvilHop stamps `PLAT`, so what it
  writes sniffs as the platform it was created for, except for N100F, whose archives have no `PLAT`.
  [`ArchiveTemplate`](../src/EvilHop/Serialization/ArchiveTemplate.cs) holds each game's values. Archives read from disk are never restamped:
  their stamps are data, and rewriting them would break byte-exact round trips.

## Support Is Three States, Not Two

An asset type's codec support is one of three states, not a binary "done or not":

- **Typed**: Fields are modelled. Read and write fields.
- **Payload**: A file embedded in the archive, native fields not modelled yet. Import/export as a
  file today; fields may follow.
- **Untyped**: Structured, but not modelled yet. Fields may appear in a future version.

The states are in the API as [`SupportState`](../src/EvilHop/Assets/SupportState.cs). Every asset
carries its own (`Asset.Support`), answered by the class it was read into rather than derived from its
data: concrete codec classes are typed, `PayloadAsset` is a payload, and the fallbacks,
`GenericDynamicAsset` and `EmptyAsset` are untyped. So an asset that degraded - a failed parse, or a
typed type read under a game its codec doesn't cover - says so, though the fallback classes are
internal. [`AssetSupport.Of`](../src/EvilHop/Assets/AssetSupport.cs) answers for a type or a dynamic
kind before any read, from the same codec resolution a read uses, so the two can't disagree. A partial
model is still typed; what it doesn't cover is the asset's unparsed tail.

## A Field Map Comes From The Reads

[`AssetView.Describe`](../src/EvilHop/Assets/Session/AssetView.cs) says which field sits at each byte
of an asset: its member path, offset, size, surface, kind and byte order. A profile switch, a count or a motion's
type moves fields, so the map is of the instance, not of its type, and it is not kept beside the
codecs: a second description of every layout would drift from the first. `Describe` re-runs the
codec the asset was read with over its bytes as read, with a
[`FieldRecorder`](../src/EvilHop/Assets/Serialization/FieldRecorder.cs) on the reader, and records
each outermost read, so the map is what the codec consumes by construction. It runs only on request
and caches per asset; with no recorder, a read pays one null check.

One codec reads differently when no map is being built.
[`AnimationAsset`](../src/EvilHop/Assets/Animation/AnimationAsset.cs) holds most of an archive's elements, and
reading each key, time and offset through its own read made animations about half the time of reading every
official archive's assets, so with no recorder it reads them a chunk of bytes at a time and decodes them
itself. With a recorder it reads each one named, as every other codec does, and a test reads the same bytes
both ways and requires the same asset. Another codec should do this only when measured reads of real archives
call for it.

Each read names its field, through [`FieldReads`](../src/EvilHop/Assets/Serialization/FieldReads.cs).
A read that assigns a member takes the object and the assignment as a static setter,
`reader.ReadSingle(asset, static (o, v) => o.Seconds = v)`, and is named for that member from the
setter's own source text, which `[CallerArgumentExpression]` passes along: the member is written once,
the compiler checks it, and a physical member needs no prefix. The setter is static so it captures
nothing and the compiler makes its delegate once; a setter capturing `asset` allocated a delegate at
every read, whether or not a map was being built, and naming refuses one that isn't static. A struct is
passed by `ref`. A read with no member to assign (a count, an element of a list, a type byte read before its
object exists) names itself with `nameof`. A number the codec works out again on write, such as a size or an
offset, has no member at all: it is named for what it is under `Physical`,
`reader.ReadUInt32(PhysicalPrefix + "FooterOffset")`, and a test holds the list of them. Another
test resolves every other named field of its fixtures to a member, by the same paths the index's references
use, and checks that its bytes decode to the member's value.

A field that stores an enum gives it as its `EnumType`, so its number can be shown by name. The setter
takes the enum instead of casting to it, `static (LightAsset o, Shape v) => o.Kind = v`, and the read
converts the stored number: the enum is written once, no reflection finds it, and it can only be given when
the number stored is the enum's own. A codec that changes the number on its way in, as a particle system's
does its blend functions, has to cast, and its field gives none. A test compares every field's `EnumType` with
its member's type. A runtime base type has no enum to name it, so its field is marked `IsBaseType`.

Every byte is mapped whether or not a read names it. A read with no name is `Unnamed`, padding a codec
discards is named for the field before it, bytes a codec seeks past are `Unread`, and bytes after the
last read are the `UnparsedTail`, so every map covers its asset exactly and names arrive type by type.
A pointer, handle or cache the game fills in at load time is stored as zero and modeled by no member;
it is named for the game's field on the `Runtime` surface (`reader.SkipRuntime`), because in memory it
holds a live value that padding never does.
A payload is one unmodeled field, and an asset whose parse fails maps as one `UnparsedTail`.
A field the codec translates on its way through (N100F's text length, a particle system's blend
functions, a portal's scene ID, a disco floor's tiles) is named for its member and holds the member's stored
form, so its bytes decode to the value on disk, not to the member's value. Credits read their body from a
decrypted copy, which the recorder follows, so its fields are mapped where they are stored, their bytes still
encrypted.

[`FieldPaths`](../src/EvilHop/Assets/Session/FieldPaths.cs) lists the paths every map of a class can hold
under a profile, with no asset at hand, and gets them the same way: the codecs run over made-up bytes with
a recorder. A codec branches on what it reads, so one input lists one branch.
[`FieldInputs`](../src/EvilHop/Assets/Serialization/FieldInputs.cs) holds the inputs that take each codec
down the others, each a few field values and zero for the rest: `Physical.PlatformType=12 Motion.Type=6`.
An input names fields, not offsets, and the recorder puts each value in place as the codec comes to read it,
so one input serves every profile, whatever fields the profile moves.

The inputs are kept by hand, so tests fail when a read has none. One lists every class under every profile
and finds the setter reads that never ran, by the delegate the compiler caches for each. Another looks for
each name the codecs' source gives a read in the listing of its class. Neither sees padding a new branch
skips, which only the maps of real assets show.

An abstract class lists the fields its own members can have, even those some of its classes never read:
every `BaseAsset` has `Links`, though a `SplineAsset` stores none.

## Put The Developer First

Every aspect of the library puts the developer first. We prioritize rich documentation, clear error
messages, and a simple API. We never sacrifice developer experience for performance or code
complexity.

All architectural and design decisions should be approached from the perspective of developers using
both layers of the library.
