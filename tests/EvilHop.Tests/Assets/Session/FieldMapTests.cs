using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EvilHop.Tests.Assets;

public partial class FieldMapTests
{
    private static readonly byte[] Tail = [0xC1, 0xC2, 0xC3];
    private static readonly byte[] PayloadData = [0x10, 0x20, 0x30, 0x40, 0x50];

    private const uint CounterId = 1;
    private const uint UntypedId = 2;
    private const uint ShapedId = 3;
    private const uint PayloadId = 4;
    private const uint EmptyId = 5;
    private const uint DynamicId = 6;
    private const uint ScriptId = 7;
    private const uint GroupId = 8;
    private const uint ConveyorId = 9;
    private const uint OrbitId = 10;
    private const uint TalkBoxId = 11;
    private const uint EmitterId = 12;
    private const uint CameraId = 13;
    private const uint CreditsId = 14;

    private static readonly string[] BasePrefixPaths =
        ["Physical.BaseId", "Physical.BaseType", "Physical.LinkCount", "Physical.BaseFlags"];

    private static readonly string[] LinkPaths =
    [
        "Links[0].SourceEvent", "Links[0].DestinationEvent", "Links[0].DestinationAssetId",
        "Links[0].Params[0]", "Links[0].Params[1]", "Links[0].Params[2]", "Links[0].Params[3]",
        "Links[0].ParamWidgetAssetId", "Links[0].CheckAssetId",
    ];

    private static readonly (string, FieldSurface)[] EntityPrefixNames =
    [
        ("EntityFlags", FieldSurface.Logical),
        .. Physical("Physical.Subtype", "Physical.PFlags", "Physical.CollisionFlags", "Physical.SurfaceId"),
        .. Logical("Angle", "Position", "Scale", "ColorMultiplier"),
        .. Physical("Physical.SeeThroughSpeed", "Physical.ModelId", "Physical.AnimListId"),
    ];

    private readonly AssetView view;

    public FieldMapTests()
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);

            var counter = new CounterAsset { Id = new AssetId(CounterId), Name = "counter", InitialValue = 7 };
            counter.Links.Add(new Link { DestinationAssetId = new AssetId(UntypedId) });
            counter.SetUnparsedTail(Tail);
            layer.Add(counter);

            var untyped = new GenericAsset((AssetType)0x4E4F4E45) { Id = new AssetId(UntypedId) };
            untyped.SetUnparsedTail(Tail);
            layer.Add(untyped);

            var shaped = new GenericBaseAsset(AssetType.PickupTypes) { Id = new AssetId(ShapedId) };
            shaped.SetUnparsedTail(Tail);
            layer.Add(shaped);

            layer.Add(new GenericPayloadAsset(AssetType.Texture) { Id = new AssetId(PayloadId), Data = PayloadData });
            layer.Add(new EmptyAsset(AssetType.Texture) { Id = new AssetId(EmptyId) });

            var dynamic = new GenericDynamicAsset((DynamicKind)0x12345678) { Id = new AssetId(DynamicId) };
            dynamic.Links.Add(new Link());
            layer.Add(dynamic);

            var script = new ScriptAsset { Id = new AssetId(ScriptId), Loop = true };
            script.Events.Add(new ScriptAsset.ScriptEvent { Time = 1.5f });
            layer.Add(script);

            var group = new GroupAsset { Id = new AssetId(GroupId) };
            group.Items.Add(new AssetId(CounterId));
            group.Items.Add(new AssetId(ScriptId));
            layer.Add(group);

            layer.Add(new PlatformAsset { Id = new AssetId(ConveyorId), Motion = new PlatformMotion.ConveyorBelt { Speed = 3 } });
            layer.Add(new PlatformAsset { Id = new AssetId(OrbitId), Motion = new EntityMotion.Orbit { Width = 4 } });
            layer.Add(new TalkBoxDynamicAsset { Id = new AssetId(TalkBoxId), DialogBoxId = new AssetId(CounterId) });
            layer.Add(new ParticleEmitterAsset
            {
                Id = new AssetId(EmitterId),
                Kind = ParticleEmitterAsset.ShapeKind.Sphere,
                Shape = new ParticleEmitterShape.Sphere { Radius = 2.5f },
            });
            layer.Add(new FollowCameraAsset { Id = new AssetId(CameraId), Distance = 6 });
            layer.Add(new CreditsAsset { Id = new AssetId(CreditsId), Duration = 2 });
        }

        using var stream = new MemoryStream();
        archive.Save(stream);
        view = Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.TSSM, Platform.Xbox).ReadAssets();
    }

    private Asset AssetOf(uint id) =>
        view.Layers.SelectMany(layer => layer.Assets).Single(asset => asset.Id.Value == id);

    private static (uint Offset, uint Size, FieldKind Kind)[] Shape(FieldMap map) =>
        [.. map.Fields.Select(field => (field.Offset, field.Size, field.Kind))];

    private static (string Path, FieldSurface Surface)[] Names(FieldMap map) =>
        [.. map.Fields.Select(field => (field.Path, field.Surface))];

    private static (string, FieldSurface)[] Logical(params string[] paths) =>
        [.. paths.Select(path => (path, FieldSurface.Logical))];

    private static (string, FieldSurface)[] Physical(params string[] paths) =>
        [.. paths.Select(path => (path, FieldSurface.Physical))];

    private static FieldEntry Tailing(uint offset, uint size) =>
        new(offset, size, FieldMap.UnparsedTail, FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Little);

    private static AssetView UnofficialTssm() => Archive.Load(
        new MemoryStream(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "unofficial", "tssm.hip"))),
        GameVersion.TSSM, Platform.GameCube).ReadAssets();

    /// <summary>
    /// Every named field of <paramref name="view"/> whose path doesn't resolve to a member, as the
    /// asset index's member walk writes paths, or whose bytes don't decode to that member's value. Text read as bytes and
    /// decoded by its codec is checked by path alone.
    /// </summary>
    private static string[] MisnamedFields(AssetView view) =>
    [
        .. from asset in view.Layers.SelectMany(layer => layer.Assets)
           let bytes = view.GetBytes(asset)
           from field in view.Describe(asset).Fields
           where field.Surface is not (FieldSurface.Unmodeled or FieldSurface.Runtime) && !IsUnnamed(field.Path) && !IsMemberless(asset, field.Path)
           let read = Decode(bytes.Slice((int)field.Offset, (int)field.Size), field.Kind, field.Endianness)
           let held = ValueAt(asset, field.Path)
           where !Holds(held, read)
           select $"{asset.GetType().Name} '{asset.Name}' {field.Path}: bytes {Show(read)}, member {Show(held)}",
    ];

    internal static void AssertNoneMisnamed(AssetView view)
    {
        string[] misnamed = MisnamedFields(view);
        Assert.True(misnamed.Length == 0, string.Join(Environment.NewLine, misnamed));
    }

    /// <summary>
    /// Named fields no member holds, by class: the type byte of a motion, which its class stands for, and the numbers a
    /// codec works out again on write.
    /// </summary>
    internal static readonly string[] Memberless =
    [
        "AnimationTableAsset Physical.Magic",
        "AnimationTableAsset States[].Effects[].Physical.DataLength",
        "AnimationTableAsset States[].Effects[].Physical.StateId",
        "ButtonAsset Motion.Type",
        "CreditsAsset Sections[].Hunks[].Physical.Size",
        "CreditsAsset Sections[].Hunks[].Physical.Text1Offset",
        "CreditsAsset Sections[].Hunks[].Physical.Text2Offset",
        "CreditsAsset Sections[].Physical.Size",
        "CutsceneAsset Physical.Magic",
        "CutsceneTableAsset Cutscenes[].Physical.Magic",
        "DiscoFloorAsset Physical.OffPrefixOffset",
        "DiscoFloorAsset Physical.OnPrefixOffset",
        "DiscoFloorAsset Physical.StateOffsets[]",
        "DiscoFloorAsset Physical.StatesOffset",
        "DiscoFloorAsset Physical.TransitionPrefixOffset",
        "JawDataTableAsset Entries[].Physical.DataLength",
        "JawDataTableAsset Entries[].Physical.DataStart",
        "ModelInfoAsset Parameters[].Physical.WordLength",
        "NPCSettingsAsset Parameters[].Physical.WordLength",
        "PendulumAsset Motion.Type",
        "PlatformAsset Motion.Type",
        "SoundInfoAsset Physical.FooterOffset",
        "SoundInfoAsset Physical.NonStreamingSoundCount",
        "SoundInfoAsset Physical.SoundBankOffsets[]",
        "SoundInfoAsset Physical.StreamingSoundCount",
        "SubtitlesAsset Lines[].Physical.TextOffset",
    ];

    internal static bool IsMemberless(Asset asset, string path) => Memberless.Contains(ShapeOf(asset, path));

    /// <summary>The class of <paramref name="asset"/> and <paramref name="path"/>, each index written <c>[]</c>.</summary>
    internal static string ShapeOf(Asset asset, string path) => $"{asset.GetType().Name} {Index.Replace(path, "[]")}";

    [GeneratedRegex(@"\[\d+\]")]
    private static partial Regex Index { get; }

    private static bool IsUnnamed(string path) =>
        path == FieldMap.Unnamed || path.EndsWith($".{FieldMap.Unnamed}", StringComparison.Ordinal);

    internal static readonly object Unresolved = "unresolved";

    internal static object? ValueAt(object? value, string path)
    {
        while (path.Length > 0)
        {
            if (value is ICollection collection && path is "Length") return collection.Count;

            string remaining = path;
            var member = value is null ? null : AssetReferenceWalker.PathsOf(value.GetType()).FirstOrDefault(member =>
                remaining.StartsWith(member.Path, StringComparison.Ordinal)
                && (remaining.Length == member.Path.Length || remaining[member.Path.Length] is '.' or '['));
            if (member is null) return Unresolved;

            value = member.Property.GetValue(value);
            path = path[member.Path.Length..];
            while (path.StartsWith('['))
            {
                int close = path.IndexOf(']', StringComparison.Ordinal);
                value = ((IList)value!)[int.Parse(path[1..close], CultureInfo.InvariantCulture)];
                path = path[(close + 1)..];
            }
            path = path.TrimStart('.');
        }
        return value;
    }

    private static object Decode(ReadOnlyMemory<byte> bytes, FieldKind kind, Endianness endianness)
    {
        using var reader = new EndianReader(new MemoryStream(bytes.ToArray()), endianness);
        return kind switch
        {
            FieldKind.U8 => reader.ReadByte(),
            FieldKind.S8 => reader.ReadSByte(),
            FieldKind.S16 => reader.ReadInt16(),
            FieldKind.U16 => reader.ReadUInt16(),
            FieldKind.S32 => reader.ReadInt32(),
            FieldKind.U32 => reader.ReadUInt32(),
            FieldKind.F32 => reader.ReadSingle(),
            FieldKind.Vector2 => reader.ReadVector2(),
            FieldKind.Vector3 => reader.ReadVector3(),
            FieldKind.Rgb => reader.ReadRgb(),
            FieldKind.Rgb24 => reader.ReadRgb24(),
            FieldKind.Rgba => reader.ReadRgba(),
            FieldKind.Rgba32 => reader.ReadRgba32(),
            FieldKind.AssetId => reader.ReadAssetId(),
            _ => bytes.ToArray(),
        };
    }

    private static bool Holds(object? member, object read) => (member, read) switch
    {
        (RawParameter parameter, byte[] bytes) => parameter.Bytes.SequenceEqual(bytes),
        (IEnumerable<byte> held, byte[] bytes) => held.SequenceEqual(bytes),
        (string, byte[]) => true,
        (IConvertible held and not string, IConvertible) => ConvertsTo(held, read),
        _ => Equals(member, read),
    };

    private static bool ConvertsTo(IConvertible held, object read)
    {
        try
        {
            return Convert.ChangeType(held, read.GetType(), CultureInfo.InvariantCulture).Equals(read);
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    private static string Show(object? value) => value switch
    {
        null => "null",
        byte[] bytes => Convert.ToHexString(bytes),
        RawParameter parameter => Convert.ToHexString([.. parameter.Bytes]),
        _ => $"{value}",
    };

    [Fact]
    public void Describe_TypedAsset_GivesOneFieldPerRead()
    {
        var map = view.Describe(AssetOf(CounterId));

        Assert.Equal(
        [
            (0, 4, FieldKind.AssetId), (4, 1, FieldKind.U8), (5, 1, FieldKind.U8), (6, 2, FieldKind.S16),
            (8, 2, FieldKind.S16), (10, 2, FieldKind.Bytes),
            (12, 2, FieldKind.S16), (14, 2, FieldKind.S16), (16, 4, FieldKind.AssetId),
            (20, 4, FieldKind.Bytes), (24, 4, FieldKind.Bytes), (28, 4, FieldKind.Bytes), (32, 4, FieldKind.Bytes),
            (36, 4, FieldKind.AssetId), (40, 4, FieldKind.AssetId),
            (44, 3, FieldKind.Bytes),
        ], Shape(map));
    }

    [Fact]
    public void Describe_TypedAsset_NamesItsPrefixLinksAndTail()
    {
        var map = view.Describe(AssetOf(CounterId));

        Assert.Equal(
            [
                .. Physical(BasePrefixPaths),
                .. Logical("InitialValue"),
                ("InitialValue.Padding", FieldSurface.Unmodeled),
                .. Logical(LinkPaths),
                (FieldMap.UnparsedTail, FieldSurface.Unmodeled),
            ],
            Names(map));
    }

    [Fact]
    public void Describe_Dynamic_NamesThePrefixItPeeksAtAsTheReadAfter()
    {
        var map = view.Describe(AssetOf(DynamicId));

        Assert.Equal(
            [
                .. Physical(BasePrefixPaths),
                .. Physical("Physical.Kind", "Physical.Version", "Physical.Handle"),
                .. Logical(LinkPaths),
            ],
            Names(map));
    }

    [Fact]
    public void Describe_Script_NamesEachEventUnderItsIndex()
    {
        var map = view.Describe(AssetOf(ScriptId));

        Assert.Equal(
            [
                .. Physical(BasePrefixPaths),
                .. Logical("ScaleFactor"),
                .. Physical("Physical.EventCount", "Physical.Loop"),
                ("Physical.Loop.Padding", FieldSurface.Unmodeled),
                .. Logical(
                    "Events[0].Time", "Events[0].WidgetId", "Events[0].ParamEvent",
                    "Events[0].Param[0]", "Events[0].Param[1]", "Events[0].Param[2]", "Events[0].Param[3]",
                    "Events[0].ParamWidgetId"),
            ],
            Names(map));
    }

    [Fact]
    public void Describe_Credits_NamesTheDerivedTotalSizePhysical()
    {
        var map = view.Describe(AssetOf(CreditsId));

        Assert.Equal(
            [
                .. Physical("Physical.Magic", "Physical.Version", "Physical.CreditsId", "Physical.State"),
                .. Logical("Duration"),
                .. Physical("Physical.TotalSize"),
            ],
            Names(map));
    }

    private static AssetView ViewOfCredits(bool isEncrypted)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        using (var session = archive.OpenAssets())
        {
            var section = new CreditsAsset.Section { Duration = 3 };
            section.Presets.Add(new CreditsAsset.Preset { Alignment = CreditsAsset.Alignment.Texture });
            section.Hunks.Add(new CreditsAsset.Hunk { Text1 = "Cast", Text2 = "Crew!!!" });
            var credits = new CreditsAsset { Id = new AssetId(CreditsId), IsEncrypted = isEncrypted };
            credits.Sections.Add(section);
            credits.SetUnparsedTail(Tail);
            session.CreateLayer(LayerType.Default).Add(credits);
        }

        using var stream = new MemoryStream();
        archive.Save(stream);
        return Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.TSSM, Platform.Xbox).ReadAssets();
    }

    // The body is read from a decrypted copy, and its fields belong where the bytes they were decrypted from are.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Describe_CreditsWithABody_NamesItsFieldsWhereTheyAreStored(bool isEncrypted)
    {
        var credits = ViewOfCredits(isEncrypted);
        var asset = Assert.Single(Assert.Single(credits.Layers).Assets);

        var map = credits.Describe(asset);

        const uint sectionStart = 24, presetStart = sectionStart + 56, hunkStart = presetStart + 76, textStart = hunkStart + 24;
        Assert.Equal((uint)credits.GetBytes(asset).Length, map.Length);
        Assert.Equal(("Sections[0].Duration", sectionStart + 4), PathAndOffsetAt(map, sectionStart + 4));
        Assert.Equal(("Sections[0].Presets[0].Alignment", presetStart + 2), PathAndOffsetAt(map, presetStart + 2));
        Assert.Equal(("Sections[0].Presets[0].Textures[1].TextureId", presetStart + 12 + 32), PathAndOffsetAt(map, presetStart + 12 + 32));
        Assert.Equal(("Sections[0].Hunks[0].PresetIndex", hunkStart + 4), PathAndOffsetAt(map, hunkStart + 4));
        Assert.Equal(("Sections[0].Hunks[0].Text1", textStart), PathAndOffsetAt(map, textStart + 4));
        Assert.Equal(("Sections[0].Hunks[0].Text1.Padding", textStart + 5), PathAndOffsetAt(map, textStart + 7));
        Assert.Equal(("Sections[0].Hunks[0].Text2", textStart + 8), PathAndOffsetAt(map, textStart + 15));
        Assert.Equal((FieldMap.UnparsedTail, textStart + 16), PathAndOffsetAt(map, textStart + 16));
    }

    private static (string, uint) PathAndOffsetAt(FieldMap map, uint offset)
    {
        var field = map.Locate(offset)!.Value.Field;
        return (field.Path, field.Offset);
    }

    [Fact]
    public void Describe_CreditsStoredAsIs_HoldItsMembersValues() => AssertNoneMisnamed(ViewOfCredits(isEncrypted: false));

    [Fact]
    public void Describe_Group_NamesEachItemUnderItsIndex()
    {
        var map = view.Describe(AssetOf(GroupId));

        Assert.Equal(
            [.. Physical(BasePrefixPaths), .. Physical("Physical.ItemCount"), .. Logical("GroupFlags", "Items[0]", "Items[1]")],
            Names(map));
    }

    [Fact]
    public void Describe_PlatformWithPlatformMotion_NamesTheMotionUnderMotion()
    {
        var map = view.Describe(AssetOf(ConveyorId));

        Assert.Equal(
            [
                .. Physical(BasePrefixPaths),
                .. EntityPrefixNames,
                .. Physical("Physical.PlatformType"),
                ("Physical.PlatformType.Padding", FieldSurface.Unmodeled),
                .. Physical("Physical.PlatformFlags"),
                .. Logical("Motion.Speed"),
                ("Motion.Speed.Padding", FieldSurface.Unmodeled),
                .. Logical("Motion.Type"),
                ("Motion.Type.Padding", FieldSurface.Unmodeled),
                .. Logical("Motion.Flags"),
                ("Motion.Flags.Padding", FieldSurface.Unmodeled),
            ],
            Names(map));
    }

    [Fact]
    public void Describe_PlatformWithEntityMotion_NamesTheMotionUnderMotion()
    {
        var map = view.Describe(AssetOf(OrbitId));

        Assert.Equal(
            [
                .. Physical(BasePrefixPaths),
                .. EntityPrefixNames,
                .. Physical("Physical.PlatformType"),
                ("Physical.PlatformType.Padding", FieldSurface.Unmodeled),
                .. Physical("Physical.PlatformFlags"),
                ("Physical.PlatformFlags.Padding", FieldSurface.Unmodeled),
                .. Logical("Motion.Type"),
                ("Motion.Type.Padding", FieldSurface.Unmodeled),
                .. Logical("Motion.Flags", "Motion.Center", "Motion.Width", "Motion.Height", "Motion.Period"),
                ("Motion.Period.Padding", FieldSurface.Unmodeled),
            ],
            Names(map));
    }

    [Fact]
    public void Describe_TypedDynamic_NamesItsBodyAfterItsPrefix()
    {
        var map = view.Describe(AssetOf(TalkBoxId));

        Assert.Equal(nameof(TalkBoxDynamicAsset.DialogBoxId), map.Fields[7].Path);
        Assert.Equal(16u, map.Fields[7].Offset);
    }

    [Fact]
    public void Describe_UntypedAssetWithNoShape_IsOneUnparsedTail()
    {
        var map = view.Describe(AssetOf(UntypedId));

        Assert.Equal([Tailing(0, 3)], map.Fields);
    }

    [Fact]
    public void Describe_UntypedAssetWithAShape_HoldsItsPrefixAndTail()
    {
        var map = view.Describe(AssetOf(ShapedId));

        Assert.Equal(
            [(0, 4, FieldKind.AssetId), (4, 1, FieldKind.U8), (5, 1, FieldKind.U8), (6, 2, FieldKind.S16), (8, 3, FieldKind.Bytes)],
            Shape(map));
        Assert.Equal([.. Physical(BasePrefixPaths), (FieldMap.UnparsedTail, FieldSurface.Unmodeled)], Names(map));
    }

    [Fact]
    public void Describe_Payload_IsOneUnmodeledField()
    {
        var map = view.Describe(AssetOf(PayloadId));

        Assert.Equal([new FieldEntry(0, 5, nameof(PayloadAsset.Data), FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Little)], map.Fields);
    }

    [Fact]
    public void Describe_ZeroSizeAsset_HasNoFields()
    {
        var map = view.Describe(AssetOf(EmptyId));

        Assert.Equal(0u, map.Length);
        Assert.Empty(map.Fields);
    }

    [Fact]
    public void Describe_SameAssetTwice_ReturnsTheSameMap() =>
        Assert.Same(view.Describe(AssetOf(CounterId)), view.Describe(AssetOf(CounterId)));

    [Fact]
    public void Describe_AssetNotReadByTheView_ThrowsArgumentException() =>
        Assert.Throws<ArgumentException>(() => view.Describe(new CounterAsset()));

    [Fact]
    public void Describe_EveryAssetOfAnArchive_CoversItsBytesExactly()
    {
        var fixture = UnofficialTssm();

        Assert.All(fixture.Layers.SelectMany(layer => layer.Assets), asset =>
        {
            var map = fixture.Describe(asset);
            uint end = 0;
            foreach (var field in map.Fields)
            {
                Assert.Equal(end, field.Offset);
                Assert.True(field.Size > 0);
                end = field.End;
            }
            Assert.Equal((uint)fixture.GetBytes(asset).Length, end);
            Assert.Equal(end, map.Length);
        });
    }

    // Both blocks were read from a copy of their bytes, so the map had them as one unnamed field.
    [Fact]
    public void Describe_ShapeAndCameraKindBlocks_NamesEachFieldInThem()
    {
        var emitter = Names(view.Describe(AssetOf(EmitterId)));
        var camera = Names(view.Describe(AssetOf(CameraId)));

        Assert.Contains(("Shape.Radius", FieldSurface.Logical), emitter);
        Assert.Contains(("Shape.Radius.Padding", FieldSurface.Unmodeled), emitter);
        Assert.Contains(("Distance", FieldSurface.Logical), camera);
        Assert.DoesNotContain(emitter, name => name.Path == FieldMap.Unnamed);
        Assert.DoesNotContain(camera, name => name.Path == FieldMap.Unnamed);
    }

    [Fact]
    public void Describe_EveryNamedField_HoldsItsMembersValue() => AssertNoneMisnamed(view);

    [Fact]
    public void Describe_EveryNamedFieldOfAnArchive_HoldsItsMembersValue()
    {
        var fixture = UnofficialTssm();

        AssertNoneMisnamed(fixture);
    }

    [Theory]
    [InlineData(16u, 16u, 0u)]
    [InlineData(18u, 16u, 2u)]
    [InlineData(19u, 16u, 3u)]
    [InlineData(46u, 44u, 2u)]
    public void Locate_InsideTheAsset_GivesTheFieldAndOffsetInIt(uint offset, uint fieldOffset, uint offsetInField)
    {
        var map = view.Describe(AssetOf(CounterId));

        var location = map.Locate(offset);

        Assert.NotNull(location);
        Assert.Equal(fieldOffset, location.Value.Field.Offset);
        Assert.Equal(offsetInField, location.Value.OffsetInField);
    }

    [Theory]
    [InlineData(47u)]
    [InlineData(uint.MaxValue)]
    public void Locate_PastTheAssetsEnd_ReturnsNull(uint offset) =>
        Assert.Null(view.Describe(AssetOf(CounterId)).Locate(offset));

    [Fact]
    public void Recorder_BytesReadAgain_BelongToTheLastRead()
    {
        using var stream = new MemoryStream(new byte[8]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.ReadUInt32();
        stream.Position = 2;
        reader.ReadUInt16();
        reader.ReadUInt32();

        Assert.Equal(
            [
                new FieldEntry(0, 2, FieldMap.Unread, FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big),
                new FieldEntry(2, 2, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.U16, Endianness.Big),
                new FieldEntry(4, 4, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.U32, Endianness.Big),
            ],
            recorder.Build(8).Fields);
    }

    // The second read replaces the first, and the third the second, but the third doesn't reach the
    // first: it stays replaced, and its bytes no read still names are unread.
    [Fact]
    public void Recorder_ReadOverlappingAReadThatReplacedAnother_LeavesTheFirstReplaced()
    {
        using var stream = new MemoryStream(new byte[8]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.ReadUInt32();
        stream.Position = 2;
        reader.ReadUInt32();
        stream.Position = 5;
        reader.ReadBytes(3L, "Tail");

        Assert.Equal(
            [
                new FieldEntry(0, 5, FieldMap.Unread, FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big),
                new FieldEntry(5, 3, "Tail", FieldSurface.Logical, FieldKind.Bytes, Endianness.Big),
            ],
            recorder.Build(8).Fields);
    }

    [Fact]
    public void Recorder_ReadsBackToFront_AreFieldsInOffsetOrder()
    {
        using var stream = new MemoryStream(new byte[8]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        stream.Position = 4;
        reader.ReadSingle();
        stream.Position = 0;
        reader.ReadUInt16();

        Assert.Equal(
            [
                new FieldEntry(0, 2, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.U16, Endianness.Big),
                new FieldEntry(2, 2, FieldMap.Unread, FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big),
                new FieldEntry(4, 4, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.F32, Endianness.Big),
            ],
            recorder.Build(8).Fields);
    }

    [Fact]
    public void Recorder_SkippedPaddingAndRuntimeSlots_AreRecordedAsTheBytesTheySkip()
    {
        using var stream = new MemoryStream(new byte[12]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.ReadUInt32("Count");
        reader.SkipPadding(4);
        reader.SkipRuntime(4, "Handle");

        Assert.Equal(
            [
                new FieldEntry(0, 4, "Count", FieldSurface.Logical, FieldKind.U32, Endianness.Big),
                new FieldEntry(4, 4, "Count.Padding", FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big),
                new FieldEntry(8, 4, "Handle", FieldSurface.Runtime, FieldKind.Bytes, Endianness.Big),
            ],
            recorder.Build(12).Fields);
    }

    private sealed class BytesHolder
    {
        public byte[] Data { get; set; } = [];
    }

    private struct BytesStruct
    {
        public byte[] Data { get; set; }
    }

    public static TheoryData<Action<EndianReader>> NegativeLengthReads => new()
    {
        r => r.ReadBytes(-1L, "Data"),
        r => r.ReadBytes(int.MinValue, new BytesHolder(), static (o, v) => o.Data = v),
        r =>
        {
            var holder = new BytesStruct();
            r.ReadBytes(-1L, ref holder, static (ref o, v) => o.Data = v);
        },
        r => r.SkipPadding(-4),
        r => r.SkipRuntime(-1, "Handle"),
        r => r.ReadUnparsedTail(-1L),
    };

    [Theory]
    [MemberData(nameof(NegativeLengthReads))]
    public void NamedRead_NegativeLength_ThrowsInvalidDataException(Action<EndianReader> read)
    {
        using var reader = new EndianReader(new MemoryStream(new byte[8]), Endianness.Big);

        Assert.Throws<InvalidDataException>(() => read(reader));
    }

    [Fact]
    public void Recorder_BytesPassedOver_AreUnread()
    {
        using var stream = new MemoryStream(new byte[8]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.ReadByte();
        stream.Position = 4;
        reader.ReadSingle();

        Assert.Equal(
            [
                new FieldEntry(0, 1, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.U8, Endianness.Big),
                new FieldEntry(1, 3, FieldMap.Unread, FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big),
                new FieldEntry(4, 4, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.F32, Endianness.Big),
            ],
            recorder.Build(8).Fields);
    }

    [Fact]
    public void Recorder_EntityPrefixWithPadding_NamesThePaddingForTheFieldBefore()
    {
        var profile = BFBBSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            EntityAssetPrefix.Write(new GenericEntityAsset(AssetType.Platform), writer, profile);
        stream.Position = 0;
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, profile.Endianness) { Recorder = recorder };

        EntityAssetPrefix.Read(new GenericEntityAsset(AssetType.Platform), reader, profile);

        Assert.Equal(
            [
                (nameof(IEntity.EntityFlags), FieldSurface.Logical),
                .. Physical("Physical.Subtype", "Physical.PFlags", "Physical.CollisionFlags"),
                ("Physical.CollisionFlags.Padding", FieldSurface.Unmodeled),
                .. Physical("Physical.SurfaceId"),
                .. Logical("Angle", "Position", "Scale", "ColorMultiplier"),
                .. Physical("Physical.SeeThroughSpeed", "Physical.ModelId", "Physical.AnimListId"),
            ],
            Names(recorder.Build((uint)stream.Length)));
    }

    [Fact]
    public void Recorder_ReadsInAScope_AreNamedUnderIt()
    {
        using var stream = new MemoryStream(new byte[6]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        using (reader.Field("Events", 3))
        {
            reader.ReadInt16("Physical.Delay");
            reader.ReadInt16();
        }
        reader.ReadInt16("After");

        Assert.Equal(
            [("Events[3].Physical.Delay", FieldSurface.Physical), ("Events[3].Unnamed", FieldSurface.Logical), ("After", FieldSurface.Logical)],
            Names(recorder.Build(6)));
    }

    // A field is physical only when a whole segment of its path is "Physical", in a scope or in its name.
    public static TheoryData<string[], string, string, FieldSurface> ScopedNames => new()
    {
        { [], "Physical", "Physical", FieldSurface.Physical },
        { [], "PhysicalFlags", "PhysicalFlags", FieldSurface.Logical },
        { ["Physical"], "Loop", "Physical.Loop", FieldSurface.Physical },
        { ["Physical[0]"], "Loop", "Physical[0].Loop", FieldSurface.Logical },
        { ["Events[3]", "Inner"], "Physical.Delay", "Events[3].Inner.Physical.Delay", FieldSurface.Physical },
        { ["Outer", "Inner[2]"], "Value", "Outer.Inner[2].Value", FieldSurface.Logical },
    };

    [Theory]
    [MemberData(nameof(ScopedNames))]
    public void Recorder_NameInScopes_IsTheScopesJoinedWithItOnItsSurface(string[] scopes, string name, string path, FieldSurface surface)
    {
        using var stream = new MemoryStream(new byte[2]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        foreach (string scope in scopes) recorder.Push(scope);
        recorder.Name(name);
        reader.ReadInt16();

        Assert.Equal([(path, surface)], Names(recorder.Build(2)));
    }

    [Fact]
    public void Recorder_ScopeClosed_NamesLaterReadsUnderTheScopesStillOpen()
    {
        using var stream = new MemoryStream(new byte[6]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        recorder.Push("Outer");
        recorder.Push("Inner[1]");
        reader.ReadInt16("First");
        recorder.Pop();
        reader.ReadInt16("Second");
        recorder.Pop();
        reader.ReadInt16("Third");

        Assert.Equal(
            [("Outer.Inner[1].First", FieldSurface.Logical), ("Outer.Second", FieldSurface.Logical), ("Third", FieldSurface.Logical)],
            Names(recorder.Build(6)));
    }

    [Fact]
    public void Recorder_PaddingBeforeAnyField_IsNamedPadding()
    {
        using var stream = new MemoryStream(new byte[2]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.SkipPadding(2);

        Assert.Equal([new FieldEntry(0, 2, "Padding", FieldSurface.Unmodeled, FieldKind.Bytes, Endianness.Big)], recorder.Build(2).Fields);
    }

    [Fact]
    public void Recorder_RuntimeSlot_IsNamedOnTheRuntimeSurface()
    {
        using var stream = new MemoryStream(new byte[4]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        using (reader.Field("Entries", 2))
            reader.SkipRuntime(4, "Handle");

        Assert.Equal([new FieldEntry(0, 4, "Entries[2].Handle", FieldSurface.Runtime, FieldKind.Bytes, Endianness.Big)], recorder.Build(4).Fields);
    }

    [Fact]
    public void Recorder_ReadInAnotherByteOrder_RecordsThatOrder()
    {
        using var stream = new MemoryStream(new byte[6]);
        var recorder = new FieldRecorder(stream, Endianness.Big);
        using var reader = new EndianReader(stream, Endianness.Big) { Recorder = recorder };

        reader.ReadInt16();
        reader.WithEndianness(Endianness.Little).ReadAssetId();

        Assert.Equal([Endianness.Big, Endianness.Little], recorder.Build(6).Fields.Select(field => field.Endianness));
    }
}
