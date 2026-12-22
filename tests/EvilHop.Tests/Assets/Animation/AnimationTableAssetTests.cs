using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Assets.AnimationTableAsset.File;

namespace EvilHop.Tests.Serialization;

public class AnimationTableAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new BFBBSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Type = AssetType.AnimationTable;
        header.Debug = debug;

        return (header, debug);
    }

    private static Asset Read(byte[] data, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), profile.Endianness);
        return AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(Asset asset, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static byte[] U16(ushort value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] U32(uint value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] I32(int value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] F32(float value) => [.. BitConverter.GetBytes(value).Reverse()];

    private static byte[] TableHeader(int rawCount, int fileCount, int stateCount, uint constructFunc) =>
    [
        .. U32(0x4C425441), // Magic
        .. U32((uint)rawCount),
        .. U32((uint)fileCount),
        .. U32((uint)stateCount),
        .. U32(constructFunc),
    ];

    private static byte[] File(uint fileFlags, float duration, float timeOffset, ushort numAnimsX, ushort numAnimsY,
        uint rawDataOffset, int physics, int startPose, int endPose) =>
    [
        .. U32(fileFlags), .. F32(duration), .. F32(timeOffset),
        .. U16(numAnimsX), .. U16(numAnimsY),
        .. U32(rawDataOffset), .. I32(physics), .. I32(startPose), .. I32(endPose),
    ];

    private static byte[] State(uint stateId, uint fileIndex, uint effectCount, uint effectOffset, float speed,
        uint subStateId, uint subStateCount) =>
    [
        .. U32(stateId), .. U32(fileIndex), .. U32(effectCount), .. U32(effectOffset),
        .. F32(speed), .. U32(subStateId), .. U32(subStateCount),
    ];

    private static byte[] SingleFileTableData() =>
    [
        .. TableHeader(rawCount: 1, fileCount: 1, stateCount: 1, constructFunc: 36),
        .. U32(0xAAAAAAAA), // Raw[0]
        .. File(0xF0, 0.0f, -1.0f, 1, 1, 0xD4, -1, -1, -1),
        .. State(0x6C9F2581, 0, 0, 0xD4, 1.0f, 0, 0),
        .. U32(0), // trailing raw-index pool: file 0's single index into Raw
    ];

    [Fact]
    public void Read_AnimationTable_ProducesAnimationTableAsset() =>
        Assert.IsType<AnimationTableAsset>(Read(SingleFileTableData()));

    [Fact]
    public void Read_AnimationTable_PopulatesRawFilesAndStates()
    {
        var asset = (AnimationTableAsset)Read(SingleFileTableData());

        Assert.Equal(36u, asset.ConstructFunc);
        var raw = Assert.Single(asset.Raw);
        Assert.Equal(new AssetId(0xAAAAAAAA), raw);

        var file = Assert.Single(asset.Files);
        Assert.Equal((Behavior)0xF0, file.Flags);
        Assert.Equal(-1.0f, file.TimeOffset);
        Assert.Equal(1, file.NumAnimsX);
        Assert.Equal(1, file.NumAnimsY);
        Assert.Equal(-1, file.Physics);
        Assert.Equal(-1, file.StartPose);
        Assert.Equal(-1, file.EndPose);

        var state = Assert.Single(asset.States);
        Assert.Equal(0x6C9F2581u, state.StateId);
        Assert.Equal(0u, state.Physical.EffectCount);
        Assert.Equal(1.0f, state.Speed);
    }

    [Fact]
    public void Read_AnimationTable_RawCountKeepsDerivingAfterRawIsMutated()
    {
        var asset = (AnimationTableAsset)Read(SingleFileTableData());
        Assert.Equal(1u, asset.Physical.RawCount);

        asset.Raw.Add(AssetId.None);

        Assert.Equal(2u, asset.Physical.RawCount);
    }

    [Fact]
    public void RawCount_DisagreeingWithRaw_IsStoredIndependently()
    {
        var asset = new AnimationTableAsset();
        asset.Raw.Add(AssetId.None);

        asset.Physical.RawCount = 5;

        Assert.Equal(5u, asset.Physical.RawCount);
        Assert.Single(asset.Raw);
    }

    [Fact]
    public void Read_ThenWrite_AnimationTable_ReproducesInputBytes()
    {
        byte[] data = SingleFileTableData();

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationTableWithMultipleEntriesAndEffectData_ReproducesInputBytes()
    {
        // These bytes aren't laid out as the offsets say, so they must round-trip in the unparsed tail.
        byte[] data =
        [
            .. TableHeader(rawCount: 2, fileCount: 2, stateCount: 2, constructFunc: 1),
            .. U32(0x11111111), .. U32(0x22222222), // Raw
            .. File(0xF0, 1.0f, 0.0f, 1, 1, 0x60, -1, -1, -1),
            .. File(0xF0, 2.0f, 0.0f, 1, 1, 0x64, -1, -1, -1),
            .. State(0xAAAAAAAA, 0, 1, 0x68, 1.0f, 0, 0),
            .. State(0xBBBBBBBB, 1, 0, 0x68, 1.0f, 0, 0),
            .. new byte[] { 0x01, 0x02, 0x03, 0x04 }, // opaque effect record bytes
            .. U32(0), .. U32(1), // trailing raw-index pool
        ];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationTableWithNoEntries_ReproducesInputBytes()
    {
        byte[] data = TableHeader(rawCount: 0, fileCount: 0, stateCount: 0, constructFunc: 0);

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationTableUnderRatatouille_ReproducesInputBytes()
    {
        byte[] data = SingleFileTableData();
        var profile = RatatouilleSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    /// <summary>A table with an effect of <paramref name="data"/> on its first state, laid out as the games' are.</summary>
    private static byte[] EffectTableData(GameVersion game, byte[] data, uint kind = 1, uint? effectState = null, uint? effectOffset = null, uint? rawOffset = null, uint? dataLength = null)
    {
        const uint pool = 20 + 2 * 4 + 32 + 2 * 28;
        uint length = dataLength ?? (uint)data.Length;
        byte[] effect = game is GameVersion.BFBB
            ? [.. U32(effectState ?? 0x11111111), .. F32(0.5f), .. F32(-1.0f), .. U32(0x21), .. U32(kind), .. U32(length), .. data]
            : [.. U32(effectState ?? 0x11111111), .. F32(0.5f), .. F32(-1.0f), .. U32(length), 0x21, (byte)kind, 75, 0x6D, .. data];
        uint indices = pool + (uint)effect.Length;
        return
        [
            .. TableHeader(rawCount: 2, fileCount: 1, stateCount: 2, constructFunc: 1),
            .. U32(0xAAAAAAAA), .. U32(0xBBBBBBBB), // Raw
            .. File(0x4000, 1.0f, 0.0f, 1, 2, rawOffset ?? indices, -1, -1, -1),
            .. State(0x11111111, 0, 1, effectOffset ?? pool, 1.0f, 0, 0),
            .. State(0x22222222, 0, 0, indices, 1.0f, 0, 0),
            .. effect,
            .. U32(1), .. U32(0), // the file's raw indices
        ];
    }

    private static byte[] SoundData => [.. U32(0x55667788), .. F32(0.75f), .. F32(2.0f), .. U32(128), .. U32(3), .. F32(10.0f)];

    private static byte[] SoundGroupData => [.. U32(0x55667788), 0x02, 0xCC, 0xCD, 0xCE];

    [Fact]
    public void Read_StateWithASound_PopulatesTheEffect()
    {
        var asset = (AnimationTableAsset)Read(EffectTableData(GameVersion.BFBB, SoundData));

        var effect = Assert.Single(asset.States[0].Effects);
        Assert.Equal(0.5f, effect.StartTime);
        Assert.Equal(-1.0f, effect.EndTime);
        Assert.Equal(AnimationTableAsset.Effect.Behavior.StartsAtStartTime | AnimationTableAsset.Effect.Behavior.Persists, effect.Flags);
        Assert.Equal(AnimationTableAsset.EffectKind.Sound, effect.Kind);
        Assert.Equal(100, effect.Probability);
        var sound = Assert.IsType<AnimationTableAsset.EffectData.Sound>(effect.Data);
        Assert.Equal(new AssetId(0x55667788), sound.SoundId);
        Assert.Equal(0.75f, sound.Volume);
        Assert.Equal(2.0f, sound.Pitch);
        Assert.Equal(128u, sound.Priority);
        Assert.Equal(3u, sound.SoundFlags);
        Assert.Equal(10.0f, sound.Radius);
        Assert.Empty(asset.States[1].Effects);
        Assert.Equal([1u, 0u], asset.Files[0].RawIndices);
        Assert.True(asset.GetUnparsedTail().IsEmpty);
    }

    [Theory]
    [InlineData(GameVersion.TSSM, 2)]
    [InlineData(GameVersion.TSSM, 1)]
    [InlineData(GameVersion.Incredibles, 2)]
    [InlineData(GameVersion.ROTU, 2)]
    [InlineData(GameVersion.Ratatouille, 2)]
    public void Read_StateWithASoundGroup_PopulatesTheEffect(GameVersion game, uint kind)
    {
        var asset = (AnimationTableAsset)Read(EffectTableData(game, SoundGroupData, kind), Serializer.DefaultProfileFor(game).OnGameCube());

        var effect = Assert.Single(asset.States[0].Effects);
        Assert.Equal(0.5f, effect.StartTime);
        Assert.Equal((AnimationTableAsset.Effect.Behavior)0x21, effect.Flags);
        Assert.Equal((AnimationTableAsset.EffectKind)kind, effect.Kind);
        Assert.Equal(75, effect.Probability);
        var group = Assert.IsType<AnimationTableAsset.EffectData.SoundGroup>(effect.Data);
        Assert.Equal(new AssetId(0x55667788), group.SoundGroupId);
        Assert.Equal(2, group.Count);
        Assert.Equal([1u, 0u], asset.Files[0].RawIndices);
        Assert.True(asset.GetUnparsedTail().IsEmpty);
    }

    public static TheoryData<GameVersion, uint, byte[]> UnknownEffects => new()
    {
        { GameVersion.BFBB, 0, SoundData },
        { GameVersion.BFBB, 1, SoundGroupData },
        { GameVersion.BFBB, 1, [] },
        { GameVersion.TSSM, 3, SoundGroupData },
        { GameVersion.TSSM, 2, SoundData },
    };

    [Theory]
    [MemberData(nameof(UnknownEffects))]
    public void Read_EffectInNoKnownLayout_KeepsItsBytes(GameVersion game, uint kind, byte[] data)
    {
        var profile = Serializer.DefaultProfileFor(game).OnGameCube();
        byte[] table = EffectTableData(game, data, kind);

        var asset = (AnimationTableAsset)Read(table, profile);

        Assert.Equal(data, Assert.IsType<AnimationTableAsset.EffectData.Raw>(Assert.Single(asset.States[0].Effects).Data).Bytes);
        Assert.Equal(table, Write(asset, profile));
    }

    [Fact]
    public void Read_ThenWrite_TableWithEffects_ReproducesInputBytes()
    {
        byte[] sounds = EffectTableData(GameVersion.BFBB, SoundData), groups = EffectTableData(GameVersion.TSSM, SoundGroupData, kind: 2);
        var tssm = TSSMSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(sounds, Write(Read(sounds)));
        Assert.Equal(groups, Write(Read(groups, tssm), tssm));
    }

    public static TheoryData<byte[]> TablesLaidOutOtherwise =>
    [
        EffectTableData(GameVersion.BFBB, SoundData, effectOffset: 0x78),
        EffectTableData(GameVersion.BFBB, SoundData, rawOffset: 0x74),
        EffectTableData(GameVersion.BFBB, SoundData, effectState: 0x22222222),
        EffectTableData(GameVersion.BFBB, SoundData, dataLength: 0xFFFFFFFF),
        EffectTableData(GameVersion.BFBB, SoundData)[..^4],
        EffectTableData(GameVersion.BFBB, SoundData)[..^40],
    ];

    [Theory]
    [MemberData(nameof(TablesLaidOutOtherwise))]
    public void Read_ThenWrite_TableLaidOutOtherwise_KeepsItInTheUnparsedTail(byte[] data)
    {
        var asset = (AnimationTableAsset)Read(data);

        Assert.All(asset.States, state => Assert.Empty(state.Effects));
        Assert.Empty(asset.Files[0].RawIndices);
        Assert.Equal(1u, asset.States[0].Physical.EffectCount);
        Assert.False(asset.GetUnparsedTail().IsEmpty);
        Assert.Equal(data, Write(asset));
    }

    [Fact]
    public void Read_ThenWrite_StatesWithoutEffectsAtOffsetZero_ReproducesInputBytes()
    {
        byte[] data =
        [
            .. TableHeader(rawCount: 1, fileCount: 1, stateCount: 2, constructFunc: 1),
            .. U32(0xAAAAAAAA), // Raw[0]
            .. File(0xF0, 0.0f, -1.0f, 1, 1, 0x70, -1, -1, -1),
            .. State(0x11111111, 0, 0, 0, 1.0f, 0, 0),
            .. State(0x22222222, 0, 0, 0x70, 1.0f, 0, 0),
            .. U32(0), // the file's raw index
        ];

        var asset = (AnimationTableAsset)Read(data);

        Assert.Equal([0u], asset.Files[0].RawIndices);
        Assert.Equal(data, Write(asset));
    }

    [Fact]
    public void Read_ThenWrite_BytesAfterTheRawIndices_AreTheUnparsedTail()
    {
        byte[] data = [.. EffectTableData(GameVersion.BFBB, SoundData), 0xDE, 0xAD];

        var asset = (AnimationTableAsset)Read(data);

        Assert.Single(asset.States[0].Effects);
        Assert.Equal([0xDE, 0xAD], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }

    [Theory]
    [InlineData(GameVersion.BFBB)]
    [InlineData(GameVersion.N100F)]
    [InlineData(GameVersion.TSSM)]
    public void Write_EffectsAndIndicesAdded_WorksEveryOffsetOut(GameVersion game)
    {
        var profile = Serializer.DefaultProfileFor(game).OnGameCube();
        var asset = (AnimationTableAsset)Read(EffectTableData(GameVersion.BFBB, SoundData));
        asset.States[1].Effects.Add(new() { StartTime = 1.5f, Kind = AnimationTableAsset.EffectKind.None, Data = new AnimationTableAsset.EffectData.Raw { Bytes = [1, 2, 3, 4] } });
        asset.Files.Add(new() { NumAnimsX = 1, NumAnimsY = 1 });
        asset.Files[1].RawIndices.Add(1);
        asset.Raw.Add(new AssetId(0xCCCCCCCC));

        var written = (AnimationTableAsset)Read(Write(asset, profile), profile);

        Assert.True(written.GetUnparsedTail().IsEmpty);
        Assert.Equal(2, written.States.Count);
        Assert.Equal(0.5f, Assert.Single(written.States[0].Effects).StartTime);
        Assert.Equal(1.5f, Assert.Single(written.States[1].Effects).StartTime);
        Assert.Equal(1u, written.States[1].Physical.EffectCount);
        Assert.Equal([1u, 0u], written.Files[0].RawIndices);
        Assert.Equal([1u], written.Files[1].RawIndices);
    }

    [Fact]
    public void EffectCount_DisagreeingWithEffects_IsStoredIndependently()
    {
        var state = new AnimationTableAsset.State();
        state.Effects.Add(new());
        Assert.Equal(1u, state.Physical.EffectCount);

        state.Physical.EffectCount = 3;
        state.Effects.Add(new());
        Assert.Equal(3u, state.Physical.EffectCount);

        state.Physical.EffectCount = 2;
        state.Effects.Clear();
        Assert.Equal(0u, state.Physical.EffectCount);
    }

    private static byte[] N100FTableData(bool hasSpeed = true)
    {
        uint pool = hasSpeed ? 0x60u : 0x58u;
        return
        [
            .. TableHeader(rawCount: 1, fileCount: 1, stateCount: 2, constructFunc: 1),
            .. U32(0xAAAAAAAA), // Raw[0]
            .. File(0xF0, 0.0f, -1.0f, 1, 1, pool, -1, -1, -1),
            .. U32(0x11111111), .. U32(0), .. U32(0), .. U32(pool), .. hasSpeed ? F32(1.5f) : [],
            .. U32(0x22222222), .. U32(0), .. U32(0), .. U32(pool), .. hasSpeed ? F32(2.0f) : [],
            .. U32(0), // the file's raw index
        ];
    }

    [Fact]
    public void Read_AnimationTableUnderN100F_ReadsStatesWithoutSubStateFields()
    {
        var asset = (AnimationTableAsset)Read(N100FTableData(), N100FSerializer.DefaultProfile.OnGameCube());

        Assert.Equal(2, asset.States.Count);
        Assert.Equal(0x22222222u, asset.States[1].StateId);
        Assert.Equal(2.0f, asset.States[1].Speed);
        Assert.Equal(0u, asset.States[1].SubStateId);
        Assert.Equal([0u], asset.Files[0].RawIndices);
        Assert.True(asset.GetUnparsedTail().IsEmpty);
    }

    [Fact]
    public void Read_ThenWrite_AnimationTableUnderN100F_ReproducesInputBytes()
    {
        byte[] data = N100FTableData();
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_AnimationTableWithoutStateSpeed_ReproducesInputBytes()
    {
        byte[] data = N100FTableData(hasSpeed: false);
        var profile = N100FSerializer.DefaultProfile.OnGameCube() with { AnimationTableHasStateSpeed = false };

        var asset = (AnimationTableAsset)Read(data, profile);

        Assert.Equal(0x22222222u, asset.States[1].StateId);
        Assert.Equal([0u], asset.Files[0].RawIndices);
        Assert.True(asset.GetUnparsedTail().IsEmpty);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void FileFlags_Values_MatchDocumentedBits()
    {
        Assert.Equal(0u, (uint)Behavior.None);
        Assert.Equal(0x1000u, (uint)Behavior.Reverse);
        Assert.Equal(0x2000u, (uint)Behavior.ReverseSecondHalf);
        Assert.Equal(0x4000u, (uint)Behavior.Bilinear);
        Assert.Equal(0x8000u, (uint)Behavior.Morph);
    }
}
