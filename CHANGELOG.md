# Changelog

Each version lists what it adds and, under **Breaking**, every public member it removes or changes.
`src/EvilHop/PublicAPI.Shipped.txt` holds the full public API as released.

## Unreleased

### Added

- `FieldPaths`, which lists the fields an asset class can have with no archive at hand: `FieldPaths.Of(typeof(PlatformAsset),
  profile)` gives every path `AssetView.Describe` can give for one, each index written `[]`, with its surface and kind.
  An abstract class lists the fields its own members can have: `Links[].CheckAssetId` for `BaseAsset`.
  `FieldPaths.ClassesOf(profile)` gives the classes there are.
- `FieldEntry.EnumType` and `FieldPath.EnumType`, the enum whose value a field stores: `BaseAssetFlags` for
  `Physical.BaseFlags`. They are `null` where none is stored, or where the number stored isn't the enum's own.
- `FieldEntry.IsBaseType` and `FieldPath.IsBaseType`, set for a field that stores a runtime base type, as
  `Physical.BaseType` does. Both are part of a `FieldEntry`'s equality.
- `EntityMotion.Kind`, the enum a map's `Motion.Type` stores.
- `AnimationTableAsset.State.Effects`, the sounds and sound groups a state plays with their times, flags and chance, and
  `AnimationTableAsset.File.RawIndices`, the `Raw` animations each file plays. They were left in the asset's unparsed
  tail. Writing works out where they go, so either can be added to, and `State.Physical.EffectCount` follows `Effects`. A table
  whose bytes aren't laid out as the games' are still keeps them in the tail.
- `CutsceneTableEntry.TimeChunkOffsets`, `Visibility` and `Breaks`: where each of a cutscene's TimeChunks is, when parts
  of its models are drawn, and when its camera and animations jump. They were left in the entry's unparsed tail. The
  counts and sizes of `CutsceneTableEntry.Physical` follow them, and `HeaderSize` changes with them and with `Data`.

### Changed

- `AssetView.Describe` names the fields of a `CreditsAsset`'s body, and a `PortalAsset`'s `SceneId`. The fields of an
  encrypted body are where they are stored, with their bytes still encrypted.
- `AssetView.Describe` names stored numbers that no member holds, which were `Unnamed`: sizes, offsets, counts and magics
  EvilHop works out again on write. Each is named for what it is under `Physical`, as
  `Entries[3].Physical.DataStart` of a `JawDataTableAsset`. It also names a `DiscoFloorAsset`'s tiles, a cutscene's
  `SoundLeft` and `SoundRight`, and three numbers of a sound's VAG header. Any bytes left at the end of a
  `CutsceneTableAsset`'s entry are its `Cutscenes[3].UnparsedTail`.
- `Layer.Replace` no longer searches the whole layer for the asset it replaces, so replacing every asset of a layer
  takes linear time instead of quadratic.

### Fixed

- A TSSM, ROTU or Ratatouille `ParticleSystemAsset`'s `Flags` were always `None`. They are read from where those games
  store them, `Physical.CommandData` is exactly the commands, where it began with the flags and lacked the last
  command's last four bytes, and links are read from where they start.
- A TSSM `ShrapnelAsset`'s particle fragments were read four bytes short, so the fragment after one read as
  `FragmentKind.Inactive` with its kind as its `Id`. Every fragment has its own kind, `Id` and `Data` now, and an
  `Inactive` one, which no game's assets hold, isn't read.
- The padding after an `AnimationAsset`'s offsets, and after a `DestructibleAsset`'s last state, is no longer in the
  asset's unparsed tail. It is written back as it was read, and a new asset gets the padding every shipped one has.
- N100F's morph sequences, which have the type `Animation` but another format, are no longer read as an
  `AnimationAsset` of meaningless values. They are untyped, with their bytes in the unparsed tail.

### Breaking

- `ParticleSystemAsset.Behavior` is a `uint`, not a `byte`: TSSM and later store the flags in four bytes. Writing a flag
  past the first eight for N100F or BFBB, which store one byte, throws an `OverflowException`.
- `AnimationTableAsset.State.EffectCount` and `EffectOffset`, and `AnimationTableAsset.File.RawDataOffset`, are under
  `Physical`: `state.Physical.EffectCount`. Their field map paths change the same way, to
  `States[3].Physical.EffectCount`.

## 0.11.0

### Added

- EvilHop works in trimmed and Native AOT apps, and says so (`IsAotCompatible`). Blocks are created from registered
  factories instead of by reflection, which a trimmed app's loads failed on with `MissingMethodException`.
  `AssetView.Index` still finds references by reflection, so it is marked `[RequiresUnreferencedCode]`: a trimmed or
  AOT app that reads it gets a build warning.
- `JawDataTableAsset.Entry.FrameCount`, how many of an entry's `JawData` frames the game plays: their number, unless
  set to another. It is stored, and written, when the two disagree.
- `Layer.Replace(existing, replacement)`, which puts an asset in another's place in its layer. `Remove` then `Add`
  moves the replacement to the end, and a commit lays assets out in layer order, so an archive with an asset
  replaced by an identical one now commits to its own bytes. Replacing an asset with itself does nothing.

### Changed

- `Crc32Mpeg2.Compute` uses `System.IO.Hashing`, about eight times as fast on large inputs: hashing an 81 MB
  archive's assets takes about 4 ms instead of 35. EvilHop now depends on the `System.IO.Hashing` package, 11.0.1 or
  later, its first runtime dependency. Its results are unchanged, checked against every asset of every archive in
  the test corpus. Under Native AOT, that speed needs the app to target x86-64-v2 or later
  (`<IlcInstructionSet>x86-64-v2</IlcInstructionSet>`): with the default instruction set, checksums take about a
  quarter longer than before.
- An `AssetSession`'s payloads share the archive's asset data instead of each copying its bytes out of it, as an
  `AssetView`'s share the view's copy. Opening the 132 BFBB GameCube NTSC-U archives allocates 55% less (483 MB
  instead of 1,073) and takes a quarter less time. Writing to a `StreamData.Data` array taken before `OpenAssets()`
  now changes the session's payloads with it. A payload kept after its session is committed keeps the whole
  archive's original data alive while it lives, not just its own bytes.
- `AssetSession.Commit` writes each typed asset into an array sized to what it last read or serialized to, and keeps
  it, instead of writing into one shared buffer and copying each asset out. Across the test corpus's 2,179 NTSC-U
  archives, committing allocates 21% less (19.5 GB instead of 24.8), and none allocates more. A commit no longer allocates
  twice an asset's size for its largest one: BFBB's `b303.HOP`, with a 35 MB cutscene, allocated 68 MB for it.

### Fixed

- A `JawDataTableAsset` whose entries store a different number of frames than they play now reads, and round-trips,
  instead of degrading to raw bytes. An entry's `JawData` is the bytes its table says it stores, and its own count
  is `FrameCount`. That covers BFBB's leftover `gl/New Folder` and `gl/Working` archives, whose entries store up to
  five frames past the ones they play, and every ROTU `boot.HIP`, whose entries store half the frames they claim.
- Reading a `JawDataTableAsset` checks that each entry starts where the one before it ends, which is where its
  writer puts it, and throws `InvalidDataException` (degrading the asset to raw bytes in a session) if one doesn't,
  instead of reading the wrong bytes.
- A `SoundGroupAsset` that declares links it doesn't store now reads, and round-trips, instead of degrading to raw
  bytes: it has no `Links` and keeps `LinkCount` as read. One `SoundGroup` in every ROTU `bb01.HIP` and `rf01.HIP`
  declares a link and stores none, as does one in Incredibles.

### Breaking

- `Serializer.RegisterBlock<T>` takes the factory that creates the block as its first parameter, `create`.
- `Serializer.CreateBlock<T>` throws `InvalidOperationException` for a block type that isn't registered.

## 0.10.0

### Added

- Typed dynamics for the six UI kinds, over an abstract `UIDynamicAsset` holding the fields every UI element has (its
  motions, its auto-menu neighbours and its custom widget logical, the rest on `Physical`): `UITextDynamicAsset`,
  `UIImageDynamicAsset`, `UIBoxDynamicAsset` (its nine `Part`s) and `UIControllerDynamicAsset` (TSSM, Incredibles,
  ROTU and Ratatouille), `UIModelDynamicAsset` (TSSM and ROTU) and `UITextUserStringDynamicAsset` (Incredibles, ROTU
  and Ratatouille), which extends `UITextDynamicAsset`.
- `FormatProfile.UIHasForceAlphaWrite`, false for the Incredibles' 2004-07-19 prototype, whose UI boxes and images
  end before `forceAlphaWrite`.
- Typed dynamics for three more kinds: `LaserBeamDynamicAsset` (Incredibles version 2, ROTU version 4), its color
  animation a class hierarchy chosen by its type byte (`ColorAnimationData`: none, pulse, flicker);
  `FlameEmitterDynamicAsset` (TSSM and Incredibles version 4, ROTU and Ratatouille version 5); and
  `AudioConversationDynamicAsset` (ROTU). Both version pairs lay the kind out by the version written, so a new laser
  beam or flame emitter for ROTU or Ratatouille sets `Physical.Version` to that game's.
- `FormatProfile.FlameEmitterHasSound`, false for the Incredibles' 2004-07-19 prototype, whose flame emitters end
  before `SoundId`.
- Typed dynamics for four more kinds: `EffectRumbleDynamicAsset` (TSSM, Incredibles, ROTU and Ratatouille),
  `CameraTransitionTimeDynamicAsset` (ROTU and Ratatouille), `BoulderGeneratorDynamicAsset` (BFBB, TSSM, Incredibles
  and ROTU; BFBB's last four words are an initial axis and angular velocity, the others' a rotation and flags) and
  `TextBoxDynamicAsset` (BFBB version 1, TSSM and Incredibles version 3, ROTU and Ratatouille version 4), laid out by
  the version written; a new text box is version 1. A text box whose body is another version's size is read and
  written in that version's layout, recorded in `Physical.LayoutVersion`: a community-made TSSM archive stores
  version 1's 84 bytes under version 3.
- Typed dynamics for five more kinds: `EffectSpotlightDynamicAsset` (TSSM, Incredibles and ROTU) with its `FlareData`,
  `HangableDynamicAsset` (Incredibles and ROTU), `EffectScreenFadeDynamicAsset` (TSSM, ROTU and Ratatouille),
  `EffectSparkEmitterDynamicAsset` (ROTU and Ratatouille) with its `GlintData` and `LightData`, and
  `JSPExtraDataDynamicAsset` (TSSM and ROTU).
- Typed dynamics for five more kinds: `InteractionLiftDynamicAsset` (Incredibles version 1 and ROTU version 2, laid
  out by the version written; ROTU's adds a trigger and whether it starts active, and drops the slipping fields),
  `IncrediblesIconDynamicAsset` (Incredibles), `CheckpointDynamicAsset` (ROTU and Ratatouille),
  `LogicReferenceDynamicAsset` (TSSM, Incredibles, ROTU and Ratatouille) and `NPCGroupDynamicAsset` (Incredibles).
- Typed dynamics for five more kinds: `GrappleDynamicAsset`, `CameraParamAssetDynamicAsset` and
  `TrainCarDynamicAsset` (Incredibles; a train car embeds an entity, so it is an `IHasModel` with its own position,
  angle and scale), `NPCSettingsDynamicAsset` (BFBB) and `NPCNPCCustomAVDynamicAsset` (ROTU).
- Typed dynamics for five more kinds: `EffectGrassDynamicAsset` and `InteractionTurnDynamicAsset` (Incredibles),
  `HUDImageDynamicAsset` (Incredibles and Ratatouille), and `NPCCoverPointDynamicAsset` and
  `CameraBinaryPOIDynamicAsset` (ROTU).
- Typed dynamics for five more kinds: `EffectWaterBodyDynamicAsset` (TSSM, Incredibles and ROTU),
  `CameraTweakDynamicAsset` (BFBB, TSSM and Incredibles version 1; Ratatouille's version 2),
  `RubbleGeneratorDynamicAsset` (Incredibles version 5 and ROTU version 8, with its list of `Models`),
  `DashCameraSplineDynamicAsset` (Incredibles) and `HUDTextDynamicAsset` (BFBB, TSSM, Incredibles and Ratatouille).
  `HUDTextDynamicAsset` and `HUDImageDynamicAsset` share a `HUDDynamicAsset` base for the location and size every HUD
  element has.
- Typed dynamics for five more kinds: `InteractionLaunchDynamicAsset` and `LogicFunctionGeneratorDynamicAsset`
  (Incredibles), `VentTypeDynamicAsset` (TSSM, ROTU and Ratatouille), `HUDModelDynamicAsset` (BFBB and TSSM) and
  `EffectLightEffectFlickerDynamicAsset` (ROTU and Ratatouille).
- Typed dynamics for five more kinds: `EffectSplashDynamicAsset` and `EffectLensFlareElementDynamicAsset`
  (Incredibles), and `BungeeDropDynamicAsset`, `BungeeHookDynamicAsset` and `HUDMeterFontDynamicAsset` (BFBB and
  TSSM). The font meter's meter fields sit on a new `HUDMeterDynamicAsset` base, and its font on
  `HUDMeterFontDynamicAsset.FontContext`.
- Typed dynamics for five more Incredibles kinds: `TurretDynamicAsset`, `EffectUberLaserDynamicAsset`,
  `TrainJunctionDynamicAsset`, `RbandCameraAssetDynamicAsset` and `EffectLensFlareSourceDynamicAsset`.
- Typed dynamics for five more kinds: `BulletTimeDynamicAsset` and `BulletMarkDynamicAsset` (Incredibles and ROTU),
  `LogicTaskDynamicAsset` (Ratatouille), `HUDMeterUnitDynamicAsset` (BFBB and TSSM, on `HUDMeterDynamicAsset`) and
  `EffectLightEffectStrobeDynamicAsset` (ROTU).
- Typed dynamics for eight more Ratatouille kinds: `LogicMissionDynamicAsset`, `HUDCompassObjectDynamicAsset`,
  `HUDCompassSystemDynamicAsset`, `CarryingCarryableObjectDynamicAsset` (an embedded simple object), and four carryable
  property kinds on a new `CarryingCarryablePropertyDynamicAsset` base.
- Typed dynamics for the last six named Ratatouille kinds: `ContextObjectTightropeDynamicAsset`,
  `ContextObjectPoleSwingDynamicAsset`, `TwiddlerDynamicAsset`, `PourWidgetDynamicAsset`,
  `AnalogDirectionDynamicAsset` and `AnalogDeflectionDynamicAsset`.
- `TaxiDynamicAsset` (BFBB), a taxi stop that rides SpongeBob through a portal.

### Breaking

- `FormatProfile`'s constructor and `Deconstruct` gain `UIHasForceAlphaWrite` and `FlameEmitterHasSound`.

### Changed

- Writing a ROTU or Ratatouille `AnimationAsset` writes its translations 4 KiB at a time, as it already did its keys,
  frames and offsets, rather than each coordinate through its own stream call. Writing ROTU's GameCube release
  animations takes about 4% less time; an animation of thousands of translations writes 2 to 3 times as fast. The
  bytes are the same.
- `GameEvents.TryGetId` looks a name up in a table built the first time it's called for each game, rather than
  searching every name of the game's enum, and no longer allocates. A lookup takes about 10 ns, where the names last in
  a table took up to 1.2 µs. It finds and rejects the same names.

### Fixed

- Reading a ROTU or Ratatouille `AnimationAsset` whose times are out of order no longer searches every time for each
  key whose frame a binary search misses; it builds a table of each frame's first time once. An animation of 65535
  keys and times, all out of order, read about 10 times as slowly as one in order and now reads as fast. Each key
  finds the same time as before.

## 0.9.0

### Added

- Link events have names: one enum per game (`N100FEvent`, `BFBBEvent`, `TSSMEvent`, `IncrediblesEvent`, `ROTUEvent`,
  `RatatouilleEvent`) by the engine's own identifiers, and `GameEvents` to name an event or find one by name for a game
  known at runtime. The same number can mean different things in different games, and TSSM (803 events) and the
  Incredibles (818) don't share a table. BFBB, TSSM and Ratatouille's names come from their debug information; N100F,
  the Incredibles and ROTU keep none, so theirs are taken from the game their events come from.
- `AnimationAsset` reads ROTU and Ratatouille animations, which read as untyped before. Their keys are 10 bytes and
  refer to times by frame: `Times` is still in seconds (frames at `AnimationAsset.FramesPerSecond`, 30), and
  `Key.TimeIndex` is still an index into it. Rotations keep only X, Y and Z, with `Key.NegateW` for the sign of the W
  the game rebuilds, and translations are shared in `AnimationAsset.Translations`, which a key picks by
  `Key.TranslationIndex`; `Physical.TranslationCount` stores its count. Writing to those games rounds each time to the
  nearest frame, and throws if one is outside frames 0 to 65535, a key's time is past frame 32767, or there are more
  than 65535 keys.
- Typed dynamics for ROTU's and Ratatouille's enemies, which read as `GenericDynamicAsset` before. ROTU's ten
  `Enemy:IN2` kinds share `EnemyIN2DynamicAsset`: an embedded entity, then the enemy's navigation mesh, respawn
  counter, NPC settings, interest pointer group and light kit. Ratatouille's six `Enemy:RATS` kinds share
  `EnemyRATSDynamicAsset`, with its light kit and NPC walls, and the two swarms `EnemyRATSSwarmDynamicAsset`.
  Ratatouille's `Enemy:NPC Gate` and `Enemy:NPC Walls` are `EnemyNPCGateDynamicAsset` and `EnemyNPCWallsDynamicAsset`.
- Typed dynamics for seven more kinds: `VentDynamicAsset` (TSSM, ROTU and Ratatouille), `INPickupDynamicAsset`
  (Incredibles, ROTU and Ratatouille), `CameraPresetDynamicAsset` (Incredibles), `FreezableObjectDynamicAsset`,
  `InteractionSwitchLeverDynamicAsset` and `InterestPointerDynamicAsset` (ROTU), and
  `ContextObjectSpringboardDynamicAsset` (Ratatouille).
- Typed dynamics for six effect kinds: `EffectLightningDynamicAsset` and `EffectSmokeEmitterDynamicAsset` (TSSM,
  Incredibles, ROTU and Ratatouille), `EffectRumbleSphericalEmitterDynamicAsset` (TSSM, Incredibles and ROTU),
  `EffectFlamethrowerDynamicAsset` (Incredibles), `EffectLightDynamicAsset` (ROTU and Ratatouille) and
  `EffectScreenWarpDynamicAsset` (ROTU).
- `EffectParticleGeneratorDynamicAsset` types `effect:particle_generator` in TSSM, Incredibles, ROTU and Ratatouille.
  Its four unions are class hierarchies chosen by their type bytes: `Attach` (`AttachData`: fixed, entity, entity
  tag), `Motion` (`MotionData`: none, spiral), `Volume` (`VolumeData`: point, sphere, circle, line, model, box) and
  `Settings` (`SystemSettings`: one class per particle system, from the dummy to the puffer).

### Changed

- `Serializer.Sniff` reads each block's tag and size at once and compares tags as numbers, with the same results:
  about 2.4 times as fast for `tssm.hip` in memory, and a fifth faster for archives on disk.
- `Serializer.Sniff` no longer asks a stream for its length at every block it skips, a system call each time for a
  `FileStream` on Linux, or on Windows when the file is shared for writing. Sniffing `tssm.hip` from one is about 7
  times as fast.
- Archives are read and written in fewer, larger pieces: a block's tag and size, an asset header's fields and a
  layer's asset IDs are each one read or write rather than one for every number. The bytes are the same. An archive
  of 5,000 assets loads about 16% faster and saves 9% faster in memory, more to a file. The `EndOfStreamException`
  for an archive cut short now says how many bytes were expected.
- `AssetCodec.Write` copies a payload's bytes once, as a session's commit does, rather than writing them through a
  stream: a 1 MiB payload allocated twice its size and now allocates its size.
- `ReadEvilString` accepts any value in the padding byte after an even-length string, as every game does: it threw
  `InvalidDataException` unless the byte was 0, so an archive the games would load failed to open. The byte is still
  written as 0, so an archive with another value there isn't written back byte for byte.

### Fixed

- `Serializer.Sniff` counts asset-type markers only for an archive that holds one of some game's. An archive with none
  and a date outside every game's range, such as one a tool saved without `HIPB`, resolved to Ratatouille, the only
  four-string-`PLAT` game without markers. It's now ambiguous among Incredibles, TSSM, ROTU and Ratatouille. Every
  archive in the local corpus of 8,865 sniffs as before.

- `FormatProfile.ToString` no longer throws for a profile that states no platform, nor does `SniffResult.ToString` for
  an archive that doesn't name one, as no N100F release archive does.
- EvilHop works when .NET runs in invariant-globalization mode, as it does in some container images. Creating any
  `Serializer` threw a `CultureNotFoundException`.
- A malformed `HIPB` block no longer reads layer names from the blocks after it. An archive of many such blocks took
  time and memory that grew with the square of its size: one of 96 KB allocated 1.2 GB.

## 0.8.0

### Added

- `AssetSession.InsertLayer`, `RemoveLayer` and `MoveLayer`, for a caller choosing where layers go. Nothing is
  regrouped around them: keeping same-type layers together, or a `JSPInfo` after its `BSP` layers, is up to the caller.
- `AssetDefaults.FlagsOf` gives the header flags official archives have for an asset type, by game and platform.
- `Archive.Create` creates archives for every game, not only TSSM, each with the package version, flags, date format
  and platform stamp that game's NTSC-U US archives have.

### Changed

- A new `Layer`'s `DebugValue` is `0xFFFFFFFF`, as it is in every released archive, rather than 0.
- A session re-indexes `HIPB.LayerNames` as layers are created, inserted, moved and removed, so each name stays with
  its layer. `AssetSession.CreateLayer` could place a layer before others and leave their names one position behind.
- Committing a session writes `AssetDefaults.FlagsOf` for a new asset whose `Physical.Flags` were never set, rather
  than `None`, which no official asset has. Flags read from an archive or assigned, `None` included, are still written
  as they are.
- Names, dates and every other string are read and written as Latin-1 rather than ASCII, so a byte above 0x7F,
  such as an accented letter in a name, survives a load and save instead of becoming `?`. No official archive has one
  in an asset name, file name, date or platform string. This covers `EvilString`, `EndianReader`, `EndianWriter`,
  cutscene sound names and sound bank sample names. A character past U+00FF, which has no byte, is still replaced.
- `BKDRHash.Calculate` and `AssetId.FromName` hash the bytes a name is written as, as the games do. A name with a
  character past U+007F gets a different hash than before, when the character was hashed as `?`.

## 0.7.0

### Added

- Typed `DynamicAsset` models for the ten TSSM `Enemy:SB` kinds (`EnemySBBucketOTronDynamicAsset`,
  `EnemySBCastNCrewDynamicAsset`, `EnemySBCritterDynamicAsset`, `EnemySBDennisDynamicAsset`,
  `EnemySBFrogFishDynamicAsset`, `EnemySBMindyDynamicAsset`, `EnemySBNeptuneDynamicAsset`,
  `EnemySBStandardDynamicAsset`, `EnemySBSupplyCrateDynamicAsset`, and `EnemySBTurretDynamicAsset`)
  and their shared `EnemySBDynamicAsset` base class.
- `AssetCodec.Read` and `Write` read and write one asset at a time, for a caller working with an archive's blocks. A
  read that fails to parse returns the untyped asset, as a session does, with an `AssetDiagnostic` saying why.
- `Archive.MeasureAssetData` gives an archive's asset data and where it sits, and `AssetData.TryGetBytes` cuts an
  asset's bytes out by its header, with the range rules reading the assets uses.

### Changed

- Writing an N100F PlayStation 2 sound info asset writes each header's big-endian fields reversed in place, rather
  than through a new big-endian writer for each header, which also flushed the stream to make it.
- `AnimationAsset` reads and writes its keys, times and offsets 4 KiB at a time rather than each through its own
  stream call, except while `AssetView.Describe` maps its fields. Reading one is about 3 times as fast and writing
  one about 5 times, and reading BFBB's release archives' assets takes 38% less time on GameCube and 52% less on
  PlayStation 2. The bytes and values are the same.

## 0.6.0

### Added

- Typed `DynamicAsset` models for Bus Stop, Flythrough, Pointer, Race Timer, Ring, Ring Control, Task Box, and Teleport.
- `FieldSurface.Runtime`: a pointer, handle or cache the game fills in at load time, stored as zero on disc, named for
  the game's field (`Entries[3].SoundGroupHandle`, `LightList`) instead of mapping as padding.
- `FieldEntry.Endianness`: the byte order each field is read in. A field a codec reads in a fixed order, such as a
  spline's header or an environment's `LoldHeight` on every platform, decodes by it rather than by the platform's.
- `EndianReader.ReadBytes(long)`, for a length a 32-bit field declares without casting it to `int`, and
  `EndianReader.SkipBytes(long)`, which passes over bytes without allocating them.
- `AssetSession.MaxAlignment`, the largest alignment a session lays an asset out to: 64 KiB.
- `Serializer.MaxBlockDepth`, the deepest blocks may nest when read: 32. Official archives nest 4 deep.

### Changed

- `AssetIndex.FindByName` hashes a name once, plus once for each name-transforming type in the view, rather than
  once per type, and allocates about 30 times less: 0.6 µs a call instead of 2.8.
- `BKDRHash.Calculate` hashes an ASCII name without allocating, in about half the time.
- Building `AssetView.Index` allocates about half as much for assets with many links. A reference's member path is
  only built for an ID it reports, rather than for every value walked.
- Reading and writing an archive allocates no block tags or temporary string buffers: loading one allocates about
  a sixth less, and saving one about a third as much.
- `Crc32Mpeg2.Compute` folds in eight bytes at a time (slicing-by-8), about 4 times as fast, with the same results.
  Reading an archive's assets checksums each one, and committing a session checksums each one again.
- Saving an archive, and measuring where its asset data starts, as each `ReadAssets`, `OpenAssets` and `Commit`
  does, allocates the same few hundred bytes whatever the archive holds: a block's children are written by index,
  not through a boxed enumerator.
- `Serializer.Sniff` stops 8 bytes into the asset data, as its documentation said it did, rather than reading on
  through the whole payload: sniffing `tssm.hip` reads 50 KB of its 942 KB, and a 50 MB archive no more. A
  non-seekable stream is left there rather than at its end; the result is the same.
- `AssetSession.Commit` writes every asset through one stream, takes a payload's bytes as they are rather
  than copying them, and lays the data out into one array allocated at its full length, filling gaps in
  place. A commit allocates about as much as the data it writes, where it allocated six to seven times
  that, and is about 1.5 times as fast.
- `EndianReader` reads each number (`ReadInt16` through `ReadUInt64`, `ReadSingle`, `ReadDouble`) into a stack
  buffer rather than a new array, and so do the reads built from them (`ReadVector3`, `ReadRgba`, `ReadAssetId`
  and the like): reading numbers allocates nothing, and is about 1.5 to 2 times as fast. Loading and reading an
  archive's assets allocates about a sixth less.
- `EndianWriter` writes a span straight to its stream. `BinaryWriter` copied each one, every number included,
  through a pooled array first; saving an archive takes about half the time.
- `ReadEvilString` throws `EndOfStreamException` when the stream ends where an even-length string's second null
  byte should be. A plain `BinaryReader` returned the string; an `EndianReader` already threw.
- `Block.GetChild` and the typed properties built on it, such as `AssetHeader.Debug` and `AssetTable.Inf`, allocate
  nothing: they looked children up through LINQ, 88 bytes a call. `BlockChildren.Clear` and the `Headers` setters of
  `AssetTable` and `LayerTable` remove children in one pass without copying them: removing each from the front cost
  the number of children squared, 11 ms for 5,000 headers.
- Reading a GameCube sound info asset from TSSM on allocates its audio once, where it allocated three times as much:
  each sound bank was copied whole, then each sample copied out of that and copied again. Writing one streams each
  bank straight out instead of buffering every bank first, where it allocated four times its audio. The bytes read
  and written are the same.
- `AssetView.Describe` allocates less than half as much: mapping every asset of `tssm.hip` allocates 4.8 MB where it
  allocated 11.6 MB. Each read that assigns a member parsed the member's path out of its setter's source text again,
  and each field's path was rebuilt and split again to find its surface. The maps are the same.
- `Archive.Save` and `Serializer.Write` measure each block before writing it and then write the archive start to
  end, rather than writing a placeholder size and seeking back to fill it in. Saving `tssm.hip` sought 2,638 times,
  and each seek flushed the stream, so a `FileStream` wrote every block on its own. The stream no longer needs to
  support seeking, and a block that can't be written throws before any of its root is written.
- Reading assets allocates a third less: `OpenAssets` on `tssm.hip` allocates 1.70 MB where it allocated 2.59 MB,
  and `ReadAssets` 2.68 MB where it allocated 3.57 MB. Each read that assigns a member allocated a delegate, and a
  struct being read moved to the heap, even when no field map was being built. Field maps are the same.
- Reading a `Link`, `ScriptAsset.ScriptEvent` or `ProgressScriptAsset.ProgressEvent` allocates only what it returns:
  a link allocates 320 bytes where it allocated 856. Each was made with four zeroed parameters that the read then
  replaced, and each parameter read copied the bytes the reader had just allocated. A new one still starts with four
  zeroed parameters of its own.
- A motion, a volume's shape, a particle emitter's shape, a camera's kind-specific fields and a dash track's portals are
  read and written in place on the asset's own stream. Each was read from a copy of its bytes or written to a stream of
  its own and copied out: writing a motion allocated about 590 bytes, and a camera, shape or volume bound 400 to 500,
  where each now allocates nothing. Padding is written without allocating an array for it.
- `AssetView.Describe` names the fields inside a volume's shape, a particle emitter's shape, a camera's kind-specific
  region and a dash track's portals, which it mapped as one `Unnamed` field because they were read from a copy.
- Writing a camera whose kind-specific fields run past its 24-byte region, as a `Physical.Reserved` array longer than
  its layout does, throws `InvalidOperationException` rather than cutting the region off at 24 bytes. A motion or shape
  that runs past its block throws `InvalidOperationException` where it threw `OverflowException`.
- `Serializer.Sniff` allocates 6.5 KB for `tssm.hip` where it allocated 91 KB, and no more for an archive of thousands
  of assets than for one of ten: each block's tag and each asset's type was made a string. A stream that can seek is
  sought past the blocks it doesn't look into, where every byte before the asset data was read, and skipping bytes of
  a stream that can't seek no longer clears a 4 KB stack buffer each time.
- `AssetView.Index` holds each of its lists in an array of its exact length rather than a `List`, about a third less
  for as long as the view lives: 135 KB less for `tssm.hip`. `AssetIndex.OfType` and `AssetIndex.ReferencesTo` no
  longer allocate an empty list for a type or ID they find nothing for.
- Reading an `AnimationAsset` reserves the keys, times and offsets its header declares, up to what its bytes can
  hold, rather than growing each list from empty: 3 to 5% less for reading a whole game's archives, and the views
  keep 20 MB less spare capacity across BFBB's.
- Reading a `JawDataTableAsset` copies each entry's `JawData` whole rather than a byte at a time: a quarter less for a
  table of 100 entries of 512 frames.
- `ReadAssets` and `OpenAssets` size their tables for the archive's assets up front: 130 KB less for `tssm.hip`,
  about 5%.
- `AssetSession.Commit` sizes its tables for the assets up front and rebuilds the asset table's order without
  copying it four times: 120 KB less for `tssm.hip`, about 8%.
- `Archive.ReadAssets` no longer hashes every asset's data to check its stored checksum, which a view never writes:
  an asset hashes its bytes only once its `Physical.Checksum` is assigned or it is committed in a session. A third
  faster across BFBB's archives. `Physical.Checksum` reports what it did before.
- An `AssetView`'s payload assets share the view's copy of the archive's data rather than each copying its part, so
  reading allocates and the view keeps less by the size of the payloads: 31% less for reading BFBB's archives, 11%
  for TSSM's. `AssetView.Describe` no longer copies a payload only to discard it. A session's payloads still own
  their bytes, so the archive's data can go once it's open.
- `PayloadAsset.LoadFrom` reads a stream that knows its length straight into an array of that length, rather than
  through a buffer that grows by doubling and is then copied out.
- `Layer.Remove` turns away an asset of another layer without searching for it, and takes the last asset without a
  search too, so emptying a layer from the back is linear: 13 ms to under 0.01 ms for TSSM's largest layer.
- `AssetSession.Commit` hashes a `PayloadAsset` only when its data was replaced since it was opened, rather than every
  one: a fifth to a third less commit time across BFBB's archives, whose payloads are two thirds of their data.
- `Archive.OpenAssets` no longer keeps a copy of each gap between assets that is only the archive's fill byte, which
  committing writes as fill anyway, nor copies the assets to sort them when they are already in offset order: 90 KB
  less for `tssm.hip`.
- Reading a `CreditsAsset` decodes each hunk's text straight out of its body rather than a byte at a time through a
  list, in under half the time and allocating less than half as much. Writing one encodes each text in place and
  builds its body in a pooled buffer of its exact length rather than a growing stream copied out after: about 1.6
  times as fast, allocating a few kilobytes where it allocated more than four times its size. The bytes are the same.
- `AssetSupport.Of`, and reading an asset whose type's codec doesn't read the archive's game, no longer allocate: each
  built the type's shape handler again, 176 bytes a call.
- Reading a `Link`, `ScriptAsset.ScriptEvent` or `ProgressScriptAsset.ProgressEvent` allocates a parameter's bytes
  only when they aren't all zero, as almost all are: a parameter of zero shares one buffer, as a new one's does,
  rather than its own four bytes. Reading a game's GameCube release archives allocates 9 to 19 MB less. Each
  parameter is still its own, so replacing one's `Bytes` leaves the others.

### Fixed

- `AssetSession.Commit` writes every asset of two or more that share an ID, each with its own asset table entry and
  its own bytes. It wrote one entry for the ID and the last such asset's bytes in place of every other's, losing them.
  Reading the archive back keeps the first and reports the rest as listed more than once, as for any archive. An
  archive whose asset table listed an ID twice for one asset now lists it once, as it does every other asset.
- `ReadAssets` and `OpenAssets` throw `InvalidDataException` when the assets the layers list claim more bytes between
  them than the archive's asset data holds, before reading any. Each asset copies, checksums and parses its own
  bytes, so 500 assets over one 64 KiB range made 32 MB of a 94 KB archive, and committing it wrote them all out.
  Every official archive claims no more than its data, even the n100f prototype archives whose textures overlap.
- `OpenAssets` works out where each asset ends in 64 bits when it keeps the bytes between assets. An asset whose
  `Offset` plus `Size` passed 4 GiB wrapped back to the data's start, and each adjacent pair of such assets kept
  its own copy of the data: 500 of them made 32 MB of a 92 KB archive. Such an asset claims no bytes, so the
  check above passed it. The bytes kept between assets now total no more than the data.
- `AssetView.Describe` maps an asset whose codec reads it back to front in n log n time. Each read was sorted into
  the fields read before it as it arrived, so a 300 KB disco floor whose state offsets run backwards took 10 s to
  map, and twice as many states four times that. The map is the same: a read of bytes already read still replaces
  every field it overlaps.
- `AssetIndex.FindByName` takes time in proportion to the assets it finds. Each asset stored under the name was
  checked against every match before it, so 60,000 assets sharing one name took 9 s to look up; they take 40 ms.
- A subtitles asset whose lines' texts aren't laid out one after another in its string pool, each terminated, fails
  its parse with `InvalidDataException`, so reading an archive's assets keeps it as raw bytes with a diagnostic.
  Lines sharing one string each decoded it again: a 65 KiB asset of 2,730 lines made 180 MB of text, and saving it
  wrote 89 MB. Every official subtitles asset is laid out this way, and no other layout could be written back. Its
  lines are also read as the stream holds them, rather than allocated for the declared count first.
- A morph target declaring targets but no vertices fails its parse with `InvalidDataException`, so reading an
  archive's assets keeps it as raw bytes with a diagnostic. Its targets took no bytes, so a 32-byte asset could
  build 65,535 of them. No official morph target has one.
- A length that a stream declares but doesn't hold no longer allocates that many bytes. A 12-byte DPAK declaring
  2 GiB made `Archive.Load` throw `OutOfMemoryException` instead of `EndOfStreamException`. A 24-byte stream made
  `Sniffer.Sniff` allocate 128 MiB. A read longer than 64 KiB now checks a seekable stream for that many bytes first,
  and reads any other stream a chunk at a time. The sniffer and the asset codecs skip padding instead of reading it.
- A length that an asset's bytes give as negative, or that comes out negative from its offsets, fails that asset's
  parse with `InvalidDataException` and no longer passes a negative count to the reader. This covers a sound bank's
  sample count and data sizes, a cutscene header overrun, a disco floor's prefix offsets, and a navigation mesh's
  triangle count.
- An asset alignment that an archive declares no longer decides how much memory a commit allocates. A 448-byte archive
  declaring `ADBG.Alignment` 0x7FFFFFFF opened cleanly, then allocated 2 GiB of padding on `Commit`. `OpenAssets`
  now reports an alignment above `AssetSession.MaxAlignment` as a diagnostic.
- A count that a layer header, jaw data table or disco floor declares but doesn't hold no longer allocates an array of
  that size. A 16-byte LHDR declaring 0x1FFFFFFF assets allocated 2 GiB before `Archive.Load` threw. A jaw data
  table's negative count now fails its parse with `InvalidDataException`.
- A disco floor whose states share mask bytes fails its parse with `InvalidDataException`, and the floor reads as an
  untyped asset. Before, a 9 KB floor could point 2,000 states at one mask and build a full tile list for each. All
  186 official disco floors lay their masks out back to back, as the writer does.
- Blocks nested deeper than `Serializer.MaxBlockDepth` fail `Serializer.Read` and `Archive.Load` with
  `FormatException`. Before, an 80 KB file of 10,000 nested `PACK` headers overflowed the stack and ended the
  process. Writing a tree too deep for the thread's stack throws `InsufficientExecutionStackException` instead of
  overflowing.
- A credits hunk smaller than its 24-byte header, or with a text outside its own bytes, fails the credits parse with
  `InvalidDataException`, and the asset reads as untyped. Before, a hunk of size 0 was read again forever and hung
  `ReadAssets`. Thousands of hunks could also point at one long string and decode a copy each. All 86,510 official
  hunks are at least their header and hold their own text.
- A typed dynamic's fields are named in its field map. Its body was parsed from a copy of its bytes, which the map
  couldn't see; an untyped dynamic's body now maps as its `UnparsedTail`.
- A typed dynamic's `Physical.Kind` keeps the kind assigned to it. A talk box answered and wrote `TalkBox` whatever was
  set.

### Breaking

- `AssetSession.Commit`, and so `Dispose`, throws `InvalidOperationException` when an asset's `Physical.Alignment` is
  above `AssetSession.MaxAlignment`. It checks before changing anything, so the session stays open: lower the
  alignment and commit again.
- `DynamicAsset` takes its `Kind` through its constructor, `DynamicAsset(kind, version)`, and `DynamicAsset.Kind` is no
  longer abstract; `GenericDynamicAsset` and `TalkBoxDynamicAsset` no longer override it.
- `FieldEntry`'s constructor and `Deconstruct` gain `Endianness`.
- `AnimationAsset.Key.Quat` and `Tran` are an `AnimationAsset.FixedQuaternion` and `FixedVector3` of `short`s, as the format
  stores them, in place of a `Vector4` and `Vector3` whose fractions were lost on write. A key's rotation and
  translation are now named in the field map (`Keys[3].Quat.W`).

## 0.5.0

### Added

- **Field maps.** `AssetView.Describe(asset)` returns a `FieldMap`: every byte of the asset as a `FieldEntry` with
  its member path (`Physical.BaseFlags`, `Links[2].Params[1]`, `Motion.Speed`), offset, size, `FieldSurface` and
  `FieldKind`, recorded from the reads its codec makes, and `Locate(offset)`, which gives the field at an offset and
  the offset inside it as a `FieldLocation`. Bytes no read names are `FieldMap.Unnamed`, `Unread` or `UnparsedTail`.
  The base, entity and dynamic prefixes, links, Counter, Timer, Group, Conditional, Dispatcher, Script, Trigger,
  Pickup, SimpleObject, Platform and every motion name all their fields; every other type maps its bytes, with
  names to follow.

### Changed

- Platform and Button motion blocks are read in place. A motion whose fields run past its block now reports
  running out of the asset rather than out of the block.

## 0.4.0

The first version published on NuGet.

### Added

- **Explicit game and platform.** `Archive.Load(stream, game)` and `Archive.Load(stream, game, platform)`,
  `Serializer.Create(game)` and `Serializer.Create(game, platform)`, and `Archive.OpenAssets(Platform)` to supply a
  platform the serializer doesn't state. `Archive.Create(serializer)` builds an empty TSSM archive stamped for its
  platform. `Serializer.Sniff(stream, game)` takes the game from the caller, and a `SniffResult` says where its
  platform came from (`PlatformSource`) and whether the game was fixed (`GameFixed`).
- **Read-only views.** `Archive.ReadAssets()` returns an `AssetView`: the assets parsed as a session parses them,
  with nothing taken from the archive and nothing committed. It gives each asset's bytes (`GetBytes`), each layer's
  image (`GetLayerImage`), readers over either in the platform's byte order, and the layer an asset was read in
  (`LayerOf`).
- **An asset index.** `AssetView.Index` finds assets by ID, by name and by type, and lists the asset IDs each asset
  names (`ReferencesFrom`) and every asset naming an ID (`ReferencesTo`), with the member path of each.
- **Layer layouts.** `AssetView.GetLayout(layer)` lists a layer image's assets and the gaps between them, and
  `Locate(offset)` says what sits at an offset.
- **Support states.** `Asset.Support` says whether an asset is typed, a payload or untyped, including one that
  degraded; `AssetSupport.Of` answers for an asset type or a dynamic kind before any read.
- Typed assets: Button, Duplicator, Navigation Mesh, Portal, Scene Settings, Slide Property, Spline, Villain
  Properties, Volume, Wireframe, Zip Line, Dynamic and its talk box kind, and the PS2 and Xbox sound info headers.
  N100F's camera and button fields, Surface's fields outside Battle for Bikini Bottom, more pipe info fields, and
  GameCube sound modelling.

### Fixed

- Committing an archive that ends with a `HIPB` block.
- The order `ATOC` entries are written in.
- N100F's animation table state.

### Breaking

- `Archive.Load(Stream)`, which sniffed the game and platform, is removed: state them with
  `Archive.Load(stream, game, platform)`.
- The per-game `DefaultProfile` statics (`BFBBSerializer`, `IncrediblesSerializer`, `N100FSerializer`,
  `ROTUSerializer`, `RatatouilleSerializer`, `TSSMSerializer`) are removed: use `Serializer.Create`.
- `FormatProfile.Platform` is a `Platform?`, null when not stated, which changes `FormatProfile`'s constructor and
  `Deconstruct`. `Archive.OpenAssets()` throws `InvalidOperationException` when the serializer states no platform.
- `Serializer.Sniff` no longer falls back to GameCube: an unknown platform is null. `SniffResult`'s constructor and
  `Deconstruct` gain `PlatformSource` and `GameFixed`.
- A second `Archive.OpenAssets()` while a session is open throws `InvalidOperationException` instead of a
  `NullReferenceException`.
- `DynaAsset` and `Physical.IDynaAsset` are replaced by `DynamicAsset` and `Physical.IDynamicAsset`, whose `Kind`
  is a `DynamicKind` in place of `DynaType`.
- `Physical.IEntityAsset`'s members move to `Physical.IEntity`, which it now extends with `Physical.IBaseAsset`.
- `BaseAsset.BaseFlags` moves to `Physical.IBaseAsset.BaseFlags`.
- `SimpleObjectAsset.AnimationSpeed`, `Collision` and `InitialAnimationState` move to
  `Physical.ISimpleObjectAsset`, whose `SimpleFlags` is now a `SimpleObjectAsset.Behavior`; `FaceCamera`,
  `FacePlayer`, `HasCollision` and `Upright` read its bits.
- `PlatformAsset.Flags` moves to `Physical.IPlatformAsset.PlatformFlags`; `Shakes` and `Solid` read its bits.
- `SurfaceAsset.ExtendedData` and `IsEnabled`, and `Physical.ISurfaceAsset.IsEnabled`, are replaced by the modelled
  fields of `Physical.ISurfaceAsset`.
- `SoundInfoAsset.DspHeader` is now `SoundInfoAsset.SoundHeader`, and `SoundInfoAsset.SoundBanks` holds
  `SoundInfoAsset.SoundBank`s instead of byte arrays.
- `CameraKind.Shoulder` is 5; 1 is `CameraKind.FollowWithOffset`.
- `PlatformMotion.Springboard.LockingBehavior.LockView` is now `HighBounceCamera`.
- `PlatformMotion.TeeterTotter.Unknown` is replaced by its modelled fields.

## 0.3.0 and earlier

Released on GitHub only: [0.3.0](https://github.com/Suprnova/EvilHop/releases/tag/v0.3.0),
[0.2.0](https://github.com/Suprnova/EvilHop/releases/tag/v0.2.0),
[0.1.1](https://github.com/Suprnova/EvilHop/releases/tag/v0.1.1),
[0.1.0](https://github.com/Suprnova/EvilHop/releases/tag/v0.1.0).
