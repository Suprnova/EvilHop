using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using static EvilHop.Assets.JawDataTableAsset;

namespace EvilHop.Tests.Serialization;

public class JawDataTableAssetTests
{
    private static readonly byte[] JawData1 = [10, 20, 30];
    private static readonly byte[] JawData2 = [5, 15];

    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new N100FSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Type = AssetType.JawDataTable;
        header.Debug = debug;

        return (header, debug);
    }

    private static Asset Read(byte[] data, FormatProfile profile)
    {
        var (header, debug) = HeaderFor();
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

    private static byte[] Count(int count) => [.. BitConverter.GetBytes(count).Reverse()];

    private static int Align4(int value) => (value + 3) & ~3;

    private static int Padding(int size) => (4 - (size % 4)) % 4;

    private static byte[] DirectoryEntry(uint soundId, int dataStart, int dataLength) =>
    [
        .. BitConverter.GetBytes(soundId).Reverse(),
        .. BitConverter.GetBytes(dataStart).Reverse(),
        .. BitConverter.GetBytes(dataLength).Reverse(),
    ];

    // BFBB/TSSM: leading Length is little-endian on every platform, no other fields.
    private static byte[] ClassicJawEntry(byte[] jawData) =>
    [
        .. BitConverter.GetBytes(jawData.Length),
        .. jawData,
        .. new byte[Padding(4 + jawData.Length)],
    ];

    // ROTU: leading Length is platform-endian, followed by an extra unknown field.
    private static byte[] RotuJawEntry(byte[] jawData, uint unknown) =>
    [
        .. BitConverter.GetBytes(jawData.Length).Reverse(),
        .. BitConverter.GetBytes(unknown).Reverse(),
        .. jawData,
        .. new byte[Padding(8 + jawData.Length)],
    ];

    private static byte[] ClassicData() =>
    [
        .. Count(2),
        .. DirectoryEntry(0x11111111, 0, 4 + JawData1.Length),
        .. DirectoryEntry(0x22222222, Align4(4 + JawData1.Length), 4 + JawData2.Length),
        .. ClassicJawEntry(JawData1),
        .. ClassicJawEntry(JawData2),
    ];

    private static byte[] RotuData() =>
    [
        .. Count(2),
        .. DirectoryEntry(0x11111111, 0, 8 + JawData1.Length),
        .. DirectoryEntry(0x22222222, Align4(8 + JawData1.Length), 8 + JawData2.Length),
        .. RotuJawEntry(JawData1, 1),
        .. RotuJawEntry(JawData2, 2),
    ];

    [Fact]
    public void Read_JawDataTable_UnderBfbb_ProducesJawDataTableAsset() =>
        Assert.IsType<JawDataTableAsset>(Read(ClassicData(), BFBBSerializer.DefaultProfile.OnGameCube()));

    [Fact]
    public void Read_JawDataTable_UnderBfbb_PopulatesEveryField()
    {
        var asset = (JawDataTableAsset)Read(ClassicData(), BFBBSerializer.DefaultProfile.OnGameCube());

        Assert.Equal(2, asset.Entries.Count);

        var first = asset.Entries[0];
        Assert.Equal(new AssetId(0x11111111), first.SoundId);
        Assert.Equal(JawData1, (byte[])[.. first.JawData]);
        Assert.Equal(0u, first.Unknown);

        var second = asset.Entries[1];
        Assert.Equal(new AssetId(0x22222222), second.SoundId);
        Assert.Equal(JawData2, (byte[])[.. second.JawData]);
        Assert.Equal(0u, second.Unknown);
    }

    [Fact]
    public void Read_JawDataTable_JawDataCanStillBeEdited()
    {
        var asset = (JawDataTableAsset)Read(ClassicData(), BFBBSerializer.DefaultProfile.OnGameCube());
        var jawData = asset.Entries[0].JawData;

        jawData.Add(40);
        jawData.RemoveAt(0);

        Assert.Equal([20, 30, 40], (byte[])[.. jawData]);
    }

    [Fact]
    public void Read_JawDataTable_UnderROTU_PopulatesUnknownField()
    {
        var asset = (JawDataTableAsset)Read(RotuData(), ROTUSerializer.DefaultProfile.OnGameCube());

        var first = asset.Entries[0];
        Assert.Equal(JawData1, (byte[])[.. first.JawData]);
        Assert.Equal(1u, first.Unknown);

        var second = asset.Entries[1];
        Assert.Equal(JawData2, (byte[])[.. second.JawData]);
        Assert.Equal(2u, second.Unknown);
    }

    [Fact]
    public void Read_ThenWrite_JawDataTableUnderBfbb_ReproducesInputBytes()
    {
        byte[] data = ClassicData();
        var profile = BFBBSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_JawDataTableUnderTSSM_ReproducesInputBytes()
    {
        byte[] data = ClassicData();
        var profile = TSSMSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_JawDataTableUnderROTU_ReproducesInputBytes()
    {
        byte[] data = RotuData();
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_JawDataTableWithNoEntries_ReproducesInputBytes()
    {
        byte[] data = Count(0);
        var profile = BFBBSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_JawDataTableWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. ClassicData(), 0xDE, 0xAD, 0xBE, 0xEF];
        var profile = BFBBSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_JawDataTable_UnderN100F_DegradesToGenericAsset()
    {
        byte[] data = ClassicData();

        var asset = Read(data, N100FSerializer.DefaultProfile.OnGameCube());

        Assert.IsNotType<JawDataTableAsset>(asset);
        Assert.Equal(data, asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Count_DisagreeingWithEntries_IsStoredIndependently()
    {
        var asset = new JawDataTableAsset();
        asset.Entries.Add(new Entry());

        asset.Physical.Count = 5;

        Assert.Equal(5, asset.Physical.Count);
        Assert.Single(asset.Entries);
    }

    [Fact]
    public void Count_MatchingEntries_DerivesFromEntries()
    {
        var asset = new JawDataTableAsset();
        asset.Entries.Add(new Entry());
        asset.Entries.Add(new Entry());

        asset.Physical.Count = 2;
        asset.Entries.Add(new Entry());

        Assert.Equal(3, asset.Physical.Count);
    }

    [Theory]
    [InlineData(0x1FFFFFFF)]
    [InlineData(int.MaxValue)]
    public void Read_MoreEntriesThanTheTableHolds_ThrowsEndOfStreamExceptionWithoutAllocatingThem(int count) =>
        Allocations.AssertThrowsWithinBudget<EndOfStreamException>(() =>
            Read([.. Count(count), .. DirectoryEntry(0x11111111, 0, 4)], BFBBSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Read_NegativeCount_ThrowsInvalidDataException(int count) =>
        Assert.Throws<InvalidDataException>(() => Read(Count(count), BFBBSerializer.DefaultProfile.OnGameCube()));

    // An entry whose own count of frames played disagrees with the frames it stores: BFBB's leftover
    // gl01.HOP archives store up to five past the ones they play, ROTU's boot.HIP half the ones it claims.
    private static byte[] ClassicDataPlaying(int frameCount) =>
    [
        .. Count(2),
        .. DirectoryEntry(0x11111111, 0, 4 + JawData1.Length),
        .. DirectoryEntry(0x22222222, Align4(4 + JawData1.Length), 4 + JawData2.Length),
        .. BitConverter.GetBytes(frameCount), .. JawData1, .. new byte[Padding(4 + JawData1.Length)],
        .. ClassicJawEntry(JawData2),
    ];

    private static byte[] RotuDataPlaying(int frameCount) =>
    [
        .. Count(2),
        .. DirectoryEntry(0x11111111, 0, 8 + JawData1.Length),
        .. DirectoryEntry(0x22222222, Align4(8 + JawData1.Length), 8 + JawData2.Length),
        .. BitConverter.GetBytes(frameCount).Reverse(), .. BitConverter.GetBytes(1u).Reverse(), .. JawData1, .. new byte[Padding(8 + JawData1.Length)],
        .. RotuJawEntry(JawData2, 2),
    ];

    public static TheoryData<int> DisagreeingFrameCounts => [0, 2, 497, int.MaxValue];

    [Theory]
    [MemberData(nameof(DisagreeingFrameCounts))]
    public void Read_EntryWhoseFrameCountDisagreesUnderBfbb_KeepsEveryStoredFrameAndTheCount(int frameCount)
    {
        var asset = (JawDataTableAsset)Read(ClassicDataPlaying(frameCount), BFBBSerializer.DefaultProfile.OnGameCube());

        Assert.Equal(JawData1, (byte[])[.. asset.Entries[0].JawData]);
        Assert.Equal(frameCount, asset.Entries[0].FrameCount);
        Assert.Equal(JawData2, (byte[])[.. asset.Entries[1].JawData]);
    }

    [Theory]
    [MemberData(nameof(DisagreeingFrameCounts))]
    public void Read_EntryWhoseFrameCountDisagreesUnderROTU_KeepsEveryStoredFrameAndTheCount(int frameCount)
    {
        var asset = (JawDataTableAsset)Read(RotuDataPlaying(frameCount), ROTUSerializer.DefaultProfile.OnGameCube());

        Assert.Equal(JawData1, (byte[])[.. asset.Entries[0].JawData]);
        Assert.Equal(frameCount, asset.Entries[0].FrameCount);
        Assert.Equal(1u, asset.Entries[0].Unknown);
        Assert.Equal(JawData2, (byte[])[.. asset.Entries[1].JawData]);
    }

    [Theory]
    [MemberData(nameof(DisagreeingFrameCounts))]
    public void Read_ThenWrite_EntryWhoseFrameCountDisagreesUnderBfbb_ReproducesInputBytes(int frameCount)
    {
        byte[] data = ClassicDataPlaying(frameCount);
        var profile = BFBBSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Theory]
    [MemberData(nameof(DisagreeingFrameCounts))]
    public void Read_ThenWrite_EntryWhoseFrameCountDisagreesUnderROTU_ReproducesInputBytes(int frameCount)
    {
        byte[] data = RotuDataPlaying(frameCount);
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(12)]
    public void Read_EntryNotWhereThePreviousOneEnds_ThrowsInvalidDataException(int secondStart)
    {
        byte[] data =
        [
            .. Count(2),
            .. DirectoryEntry(0x11111111, 0, 4 + JawData1.Length),
            .. DirectoryEntry(0x22222222, secondStart, 4 + JawData2.Length),
            .. ClassicJawEntry(JawData1),
            .. ClassicJawEntry(JawData2),
        ];

        Assert.Throws<InvalidDataException>(() => Read(data, BFBBSerializer.DefaultProfile.OnGameCube()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(-1)]
    public void Read_EntryShorterThanItsHeaderUnderBfbb_ThrowsInvalidDataException(int dataLength) =>
        Assert.Throws<InvalidDataException>(() =>
            Read([.. Count(1), .. DirectoryEntry(0x11111111, 0, dataLength), .. ClassicJawEntry(JawData1)], BFBBSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    public void Read_EntryShorterThanItsHeaderUnderROTU_ThrowsInvalidDataException(int dataLength) =>
        Assert.Throws<InvalidDataException>(() =>
            Read([.. Count(1), .. DirectoryEntry(0x11111111, 0, dataLength), .. RotuJawEntry(JawData1, 1)], ROTUSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [InlineData(0)]
    [InlineData(250)]
    public void FrameCount_DisagreeingWithJawData_IsStoredIndependently(int frameCount)
    {
        var entry = new Entry();
        entry.JawData.Add(10);

        entry.FrameCount = frameCount;
        entry.JawData.Add(20);

        Assert.Equal(frameCount, entry.FrameCount);
    }

    [Fact]
    public void FrameCount_MatchingJawData_DerivesFromJawData()
    {
        var entry = new Entry();
        entry.JawData.Add(10);

        entry.FrameCount = 1;
        entry.JawData.Add(20);

        Assert.Equal(2, entry.FrameCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(250)]
    public void Write_EntryWithFrameCountSet_WritesItInPlaceOfJawDataCount(int frameCount)
    {
        var asset = new JawDataTableAsset();
        var entry = new Entry { SoundId = new AssetId(0x11111111) };
        foreach (byte frame in JawData1) entry.JawData.Add(frame);
        entry.FrameCount = frameCount;
        asset.Entries.Add(entry);

        byte[] written = Write(asset, BFBBSerializer.DefaultProfile.OnGameCube());

        Assert.Equal(frameCount, BitConverter.ToInt32(written, 4 + 12));
        Assert.Equal(4 + JawData1.Length, BinaryPrimitives.ReadInt32BigEndian(written.AsSpan(4 + 8)));
    }
}
