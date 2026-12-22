using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class CutsceneTableAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor(Serializer serializer)
    {
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Type = AssetType.CutsceneTable;
        header.Debug = debug;

        return (header, debug);
    }

    private static Asset Read(byte[] data, FormatProfile profile, Serializer serializer)
    {
        var (header, debug) = HeaderFor(serializer);
        using var reader = new EndianReader(new MemoryStream(data), profile.Endianness);
        return AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(Asset asset, FormatProfile profile)
    {
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    // N100F's Cutscene/CutsceneTable payloads are little-endian even on GameCube - see
    // ICutsceneHeader.HeaderReader/HeaderWriter - unlike every other field these fixtures build.
    private static byte[] Count(uint value) => BitConverter.GetBytes(value);

    private static byte[] Header(uint assetId, uint numData, uint numTime, uint headerSize) =>
    [
        .. BitConverter.GetBytes(0x4E535443u), // Magic "CTSN"
        .. BitConverter.GetBytes(assetId),
        .. BitConverter.GetBytes(numData),
        .. BitConverter.GetBytes(numTime),
        0x00, 0x00, 0x00, 0x00, // MaxModel
        0x00, 0x00, 0x00, 0x00, // MaxBufEven
        0x00, 0x00, 0x00, 0x00, // MaxBufOdd
        .. BitConverter.GetBytes(headerSize),
        0x00, 0x00, 0x00, 0x00, // VisCount
        0x00, 0x00, 0x00, 0x00, // VisSize
        0x00, 0x00, 0x00, 0x00, // BreakCount
        0x00, 0x00, 0x00, 0x00, // pad
    ];

    private static byte[] FixedString(string value, int length) =>
    [
        .. System.Text.Encoding.ASCII.GetBytes(value),
        .. new byte[length - value.Length],
    ];

    private static byte[] DataEntry(uint dataType, uint assetId, uint chunkSize, uint fileOffset) =>
    [
        .. BitConverter.GetBytes(dataType),
        .. BitConverter.GetBytes(assetId),
        .. BitConverter.GetBytes(chunkSize),
        .. BitConverter.GetBytes(fileOffset),
    ];

    // One data entry (0x10) plus a 4-byte remainder, too short for the (NumTime + 1) TimeChunk offsets the header
    // counts, so it stays unparsed.
    private static byte[] EntryWithDataAndTail(uint assetId) =>
    [
        .. Header(assetId, numData: 1, numTime: 1, headerSize: 0x64),
        .. FixedString("boss_intro", 16),
        .. FixedString(string.Empty, 16),
        .. DataEntry(1, 0xAABBCCDD, 100, 2048),
        0xDE, 0xAD, 0xBE, 0xEF,
    ];

    // No data entries and no remainder - HeaderSize exactly covers the fixed header and sound names.
    private static byte[] EntryWithoutDataOrTail(uint assetId) =>
    [
        .. Header(assetId, numData: 0, numTime: 0, headerSize: 0x50),
        .. FixedString(string.Empty, 16),
        .. FixedString(string.Empty, 16),
    ];

    private static byte[] N100FData(byte[]? tail = null) =>
    [
        .. Count(2),
        .. EntryWithDataAndTail(0x11111111),
        .. EntryWithoutDataOrTail(0x22222222),
        .. tail ?? [],
    ];

    [Fact]
    public void Read_CutsceneTable_ProducesCutsceneTableAsset() =>
        Assert.IsType<CutsceneTableAsset>(Read(N100FData(), N100FSerializer.DefaultProfile.OnGameCube(), new N100FSerializer()));

    [Fact]
    public void Read_CutsceneTable_UnderN100F_PopulatesEntries()
    {
        var asset = (CutsceneTableAsset)Read(N100FData(), N100FSerializer.DefaultProfile.OnGameCube(), new N100FSerializer());

        Assert.Equal(2u, asset.Physical.Count);
        Assert.Equal(2, asset.Cutscenes.Count);

        var first = asset.Cutscenes[0];
        Assert.Equal(new AssetId(0x11111111), first.Physical.AssetId);
        Assert.Equal("boss_intro", first.SoundLeft);
        var entry = Assert.Single(first.Data);
        Assert.Equal(CutsceneAsset.ModelKind.RWModel, entry.ModelKind);
        Assert.Equal(new AssetId(0xAABBCCDD), entry.AssetId);

        var second = asset.Cutscenes[1];
        Assert.Equal(new AssetId(0x22222222), second.Physical.AssetId);
        Assert.Empty(second.Data);
    }

    [Fact]
    public void Describe_CutsceneTable_MapsAnEntrysHeaderRemainderAsItsTail()
    {
        var map = AssetReader.Describe(N100FData(), Range.All, AssetType.CutsceneTable, N100FSerializer.DefaultProfile.OnGameCube());

        var tail = Assert.Single(map.Fields, field => field.Path == $"Cutscenes[0].{FieldMap.UnparsedTail}");
        Assert.Equal((4u, FieldSurface.Unmodeled), (tail.Size, tail.Surface));
        Assert.DoesNotContain(map.Fields, field => field.Path.EndsWith(FieldMap.Unnamed, StringComparison.Ordinal));
    }

    [Fact]
    public void Read_CutsceneTable_KeepsEachEntrysHeaderRemainderSeparate()
    {
        var asset = (CutsceneTableAsset)Read(N100FData(), N100FSerializer.DefaultProfile.OnGameCube(), new N100FSerializer());

        Assert.Equal(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, asset.Cutscenes[0].GetUnparsedTail().ToArray());
        Assert.Empty(asset.Cutscenes[1].GetUnparsedTail().ToArray());
    }

    /// <summary>
    /// A table of one cutscene of two TimeChunks, two visibility tracks and two breaks, as <paramref name="game"/>'s
    /// GameCube build stores it: N100F's is little-endian.
    /// </summary>
    private static byte[] ListsData(GameVersion game, uint visSize = 7, uint visCount = 2, ushort firstEndFrame = 40, uint extraSize = 0)
    {
        byte[] sounds = new byte[game is GameVersion.TSSM ? 32 * (8 + 2 * 12) : 2 * 16];
        const uint lists = 16 + 3 * 4 + 7 * 4 + 2 * 8;
        return
        [
            .. U32(1),
            .. U32(0x4E535443), .. U32(0x11111111), .. U32(1), .. U32(2), .. U32(0), .. U32(0), .. U32(0),
            .. U32(0x30 + (uint)sounds.Length + lists + extraSize), .. U32(visCount), .. U32(visSize), .. U32(2), .. U32(0),
            .. sounds,
            .. U32(1), .. U32(0xAABBCCDD), .. U32(100), .. U32(2048), // Data
            .. U32(2048), .. U32(4096), .. U32(6144), // TimeChunk offsets
            .. U32(0x00030000), .. U32((uint)firstEndFrame << 16 | 5), .. U32(0x0000000F), .. U32(0x80000000),
            .. U32(0xFFFFFFFF), .. U32(0x001F0000), .. U32(0xFFFFFFFF),
            .. F32(1.5f), .. U32(0xFFFFFFFF),
            .. F32(2.5f), .. U32(0),
            .. new byte[extraSize],
        ];

        byte[] U32(uint value) => game is GameVersion.N100F ? BitConverter.GetBytes(value) : [.. BitConverter.GetBytes(value).Reverse()];
        byte[] F32(float value) => U32(BitConverter.SingleToUInt32Bits(value));
    }

    private static (CutsceneTableAsset Asset, FormatProfile Profile) ReadLists(GameVersion game, byte[] data)
    {
        var serializer = Serializer.Create(game, Platform.GameCube);
        return ((CutsceneTableAsset)Read(data, serializer.Profile, serializer), serializer.Profile);
    }

    [Theory]
    [InlineData(GameVersion.N100F)]
    [InlineData(GameVersion.BFBB)]
    [InlineData(GameVersion.TSSM)]
    public void Read_EntryWithLists_PopulatesThem(GameVersion game)
    {
        var (asset, _) = ReadLists(game, ListsData(game));

        var entry = Assert.Single(asset.Cutscenes);
        Assert.Equal([2048u, 4096u, 6144u], entry.TimeChunkOffsets);

        Assert.Equal(2, entry.Visibility.Count);
        var track = entry.Visibility[0];
        Assert.Equal((0, 3, 5, 40), (track.ModelIndex, track.AtomicIndex, track.StartFrame, track.EndFrame));
        Assert.Equal([0x0000000Fu, 0x80000000u], track.Frames);
        Assert.Equal((0xFFFF, 0xFFFF), (entry.Visibility[1].ModelIndex, entry.Visibility[1].AtomicIndex));
        Assert.Equal([0xFFFFFFFFu], entry.Visibility[1].Frames);

        Assert.Equal([1.5f, 2.5f], entry.Breaks.Select(b => b.Time));
        Assert.Equal([CutsceneTableEntry.TimeBreak.Camera, 0], entry.Breaks.Select(b => b.ModelIndex));
        Assert.True(entry.GetUnparsedTail().IsEmpty);
    }

    [Theory]
    [InlineData(GameVersion.N100F, 0)]
    [InlineData(GameVersion.BFBB, 0)]
    [InlineData(GameVersion.BFBB, 4)]
    [InlineData(GameVersion.TSSM, 0)]
    public void Read_ThenWrite_EntryWithLists_ReproducesInputBytes(GameVersion game, uint extraSize)
    {
        byte[] data = ListsData(game, extraSize: extraSize);
        var (asset, profile) = ReadLists(game, data);

        Assert.Equal((int)extraSize, asset.Cutscenes[0].GetUnparsedTail().Length);
        Assert.Equal(data, Write(asset, profile));
    }

    public static TheoryData<byte[]> ListsThatDoNotFit =>
    [
        ListsData(GameVersion.BFBB, visSize: 6),
        ListsData(GameVersion.BFBB, visSize: 8),
        ListsData(GameVersion.BFBB, visSize: 0x40000000),
        ListsData(GameVersion.BFBB, visCount: 1),
        ListsData(GameVersion.BFBB, visCount: 3),
        ListsData(GameVersion.BFBB, firstEndFrame: 4),
        ListsData(GameVersion.BFBB, firstEndFrame: 400),
    ];

    [Theory]
    [MemberData(nameof(ListsThatDoNotFit))]
    public void Read_ThenWrite_ListsThatDoNotFit_KeepsThemInTheUnparsedTail(byte[] data)
    {
        var (asset, profile) = ReadLists(GameVersion.BFBB, data);

        var entry = Assert.Single(asset.Cutscenes);
        Assert.Empty(entry.TimeChunkOffsets);
        Assert.Empty(entry.Visibility);
        Assert.Empty(entry.Breaks);
        Assert.Equal(56, entry.GetUnparsedTail().Length);
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [InlineData(GameVersion.N100F)]
    [InlineData(GameVersion.BFBB)]
    [InlineData(GameVersion.TSSM)]
    public void Write_EntryWithListsChanged_CountsAndSizesThemAgain(GameVersion game)
    {
        var (asset, profile) = ReadLists(game, ListsData(game));
        var entry = asset.Cutscenes[0];
        uint headerSize = entry.Physical.HeaderSize;
        entry.Data.Add(new() { AssetId = new AssetId(0x33333333) });
        entry.TimeChunkOffsets.Add(8192);
        entry.Visibility.RemoveAt(1);
        entry.Visibility[0].Frames.Add(7);
        entry.Visibility[0].EndFrame = 70;
        entry.Breaks.Add(new() { Time = 3.5f });

        var written = ReadLists(game, Write(asset, profile)).Asset.Cutscenes[0];

        Assert.Equal(headerSize + 16 + 4 - 12 + 4 + 8, written.Physical.HeaderSize);
        Assert.Equal((2u, 3u, 1u, 5u, 3u), (written.Physical.NumData, written.Physical.NumTime, written.Physical.VisCount, written.Physical.VisSize, written.Physical.BreakCount));
        Assert.Equal([2048u, 4096u, 6144u, 8192u], written.TimeChunkOffsets);
        Assert.Equal([0x0000000Fu, 0x80000000u, 7u], Assert.Single(written.Visibility).Frames);
        Assert.Equal([1.5f, 2.5f, 3.5f], written.Breaks.Select(b => b.Time));
        Assert.True(written.GetUnparsedTail().IsEmpty);
    }

    [Fact]
    public void Counts_DisagreeingWithTheLists_AreStoredIndependently()
    {
        var entry = new CutsceneTableEntry();
        Assert.Equal(0u, entry.Physical.NumTime);
        entry.TimeChunkOffsets.Add(2048);
        entry.TimeChunkOffsets.Add(4096);
        entry.Breaks.Add(new());
        Assert.Equal((1u, 1u), (entry.Physical.NumTime, entry.Physical.BreakCount));

        entry.Physical.NumTime = 7;
        entry.Physical.BreakCount = 8;
        entry.Physical.VisCount = 9;
        entry.Physical.VisSize = 10;

        Assert.Equal((7u, 8u, 9u, 10u), (entry.Physical.NumTime, entry.Physical.BreakCount, entry.Physical.VisCount, entry.Physical.VisSize));
    }

    [Fact]
    public void Read_ThenWrite_CutsceneTable_UnderN100F_ReproducesInputBytes()
    {
        byte[] data = N100FData();
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile, new N100FSerializer()), profile));
    }

    [Fact]
    public void Read_ThenWrite_CutsceneTableWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = N100FData([0xCA, 0xFE]);
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile, new N100FSerializer()), profile));
    }

    [Fact]
    public void Read_ThenWrite_EmptyCutsceneTable_ReproducesInputBytes()
    {
        byte[] data = Count(0);
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile, new N100FSerializer()), profile));
    }

    [Fact]
    public void Read_CutsceneTable_UnderUnsupportedGame_DegradesToGenericAsset()
    {
        byte[] data = N100FData();

        var asset = Read(data, RatatouilleSerializer.DefaultProfile.OnGameCube(), new RatatouilleSerializer());

        Assert.IsNotType<CutsceneTableAsset>(asset);
    }

    [Fact]
    public void Count_WhenNotOverridden_DerivesFromCutscenesCount()
    {
        var asset = new CutsceneTableAsset();
        asset.Cutscenes.Add(new CutsceneTableEntry());
        asset.Cutscenes.Add(new CutsceneTableEntry());

        Assert.Equal(2u, asset.Physical.Count);
    }

    [Fact]
    public void Count_WhenOverridden_DivergesFromCutscenesCount()
    {
        var asset = new CutsceneTableAsset();
        asset.Cutscenes.Add(new CutsceneTableEntry());

        asset.Physical.Count = 5;

        Assert.Equal(5u, asset.Physical.Count);
        Assert.Single(asset.Cutscenes);
    }
}
