# EvilHop

EvilHop is a C# .NET library for reading, writing, and manipulating **HIP archive files**, the binary asset container format used in several games developed by Heavy Iron Studios.

## Status

EvilHop is alpha software, and breaking changes between versions are expected; [`CHANGELOG.md`](https://github.com/Suprnova/EvilHop/blob/main/CHANGELOG.md) names them. It ships on NuGet as [`EvilHop`](https://www.nuget.org/packages/EvilHop):

```
dotnet add package EvilHop
```

EvilHop works in trimmed and Native AOT apps. A .NET 10 x64 app published with Native AOT should target at least x86-64-v2, any x64 CPU from 2008 on:

```xml
<IlcInstructionSet>x86-64-v2</IlcInstructionSet>
```

EvilHop checksums every asset when it opens and commits an archive, and .NET 10's default AOT instruction set leaves out the vectorized code that computes them. Without the setting, merging one BFBB archive into another is no faster than in EvilHop 0.10.0; with it, those merges take 16–63% less time. JIT apps choose for themselves at run time and need nothing.

The block layer is complete: every serializer round-trips every archive tested byte-for-byte, including unknown fields and padding. The asset layer opens an archive through a session, parsing its blocks into typed `Asset`s and rebuilding them unconditionally on commit.

Asset codec support falls into three states, per type:

- **Typed** - the asset's fields are modeled and read/written individually. Most gameplay-relevant types are here.
- **Payload** - the asset wraps an embedded file (a RenderWare model, a Bink video, audio) that is imported and exported as a whole blob rather than parsed field-by-field. This is the intended shape for these types, not a gap: `BinkVideo`, `BSP`, `JSP`, `Model`, `RawImage`, `Sound`, `StreamingSound`, `StreamingTexture`, `Texture`.
- **Untyped** - no codec exists yet. The asset reads through its shape's generic prefix if available and remains byte-preserved. Every dynamic kind with a known name that ships in a game is typed. Not yet supported: the five dynamic kinds whose names aren't known (`Unknown1` to `Unknown5`).

Every asset says which it is (`asset.Support`), including one that degraded to untyped because its parse failed; `AssetSupport.Of` answers for an asset type or a dynamic kind under a game before anything is read.

A handful of Typed assets are only partially modeled, marked with a `// TODO: Partial implementation` comment at their definition:

- `AnimationAsset` - ROTU and Ratatouille's revised SKB layout isn't modeled.
- `CutsceneAsset` - chunked media data is unmodeled and preserved as unparsed bytes.
- `CutsceneTableAsset` - trailing TimeChunk-offset, visibility, and break tables are unmodeled.
- `NPCAsset` - N100F Prototype-only fields aren't parsed.
- `OneLinerAsset` - a trailing 67-byte trailer isn't modeled.
- `ParticleSystemAsset` - particle commands are undecoded and stored as raw bytes.

## Supported Games

- Scooby-Doo! Night of 100 Frights
- SpongeBob SquarePants: Battle for Bikini Bottom
- The SpongeBob SquarePants Movie
- The Incredibles
- The Incredibles: Rise of the Underminer
- Ratatouille (January 18, 2006 prototype)

## Example

EvilHop exposes a HIP archive's bytes two ways. The block layer is the container exactly as it sits on disk - a tree of tagged blocks - and is complete and permissive. The asset layer sits on top of it and parses those blocks into typed `Asset`s with names, positions, and links. To edit, open a session (`OpenAssets()`): it maintains offsets, sizes, and checksums for you rather than leaving them for you to get wrong, and while it is open it owns the blocks that describe assets. To read, take a view (`ReadAssets()`): it parses the same assets, takes nothing from the archive, commits nothing, and gives each asset's bytes and each layer's image as they sit on disk. Its `Index` finds assets by ID, name or type, and lists which assets name which; `GetLayout` says which asset or gap sits at any offset of a layer's image, and `Describe` says which field sits at any byte of an asset. `FieldPaths` lists the fields each asset class can have, with no archive needed.

Every archive is opened with the game and platform you state. The platform decides the byte order of
every asset field, and nothing in the files names it reliably, so EvilHop never guesses it: opening
assets without one throws. `Serializer.Sniff` can help when you do not know, and says how sure it is.

Reading an archive, listing its pickups, and doubling the Scooby Snack count of every snack gate:

```csharp
using EvilHop;
using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Serialization;

using var file = File.OpenRead("hb01.HIP");
var archive = Archive.Load(file, Serializer.Create(GameVersion.BFBB, Platform.GameCube));

using var session = archive.OpenAssets();

var pickups = session.Layers.SelectMany(layer => layer.Assets).OfType<PickupAsset>();

foreach (var pickup in pickups)
{
    Console.WriteLine($"{pickup.Name} ({pickup.Kind}) at {pickup.Position} - worth {pickup.PickupValue}");

    if (pickup.Kind == PickupAsset.PickupKind.SnackGate)
        pickup.PickupValue *= 2;
}

session.Commit();

using var output = File.Create("hb01.out.HIP");
archive.Save(output);
```

## Documentation

The architecture is documented in living documents that are updated in the same change that moves
the code they describe:

- [`docs/overview.md`](https://github.com/Suprnova/EvilHop/blob/main/docs/overview.md) - the whole library, one level deep.
- [`docs/architecture.md`](https://github.com/Suprnova/EvilHop/blob/main/docs/architecture.md) - the design decisions behind how it is built.
- [`docs/glossary.md`](https://github.com/Suprnova/EvilHop/blob/main/docs/glossary.md) - every block and the asset/serialization jargon.

## Building

Requires the .NET 10 SDK.

```
dotnet build
dotnet test
```

## License

EvilHop's code is licensed under the [MIT License](https://github.com/Suprnova/EvilHop/blob/main/LICENSE). A small number of third-party test
fixtures are licensed separately under more restrictive, project-only terms - see
[`THIRD_PARTY_NOTICES.md`](https://github.com/Suprnova/EvilHop/blob/main/THIRD_PARTY_NOTICES.md) for details.
