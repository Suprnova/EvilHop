using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class RaceTimerDynamicAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new BFBBSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Id = 0x1234;
        header.Type = AssetType.Dynamic;
        header.Debug = debug;

        return (header, debug);
    }

    private static DynamicAsset Read(byte[] data, FormatProfile? profile = null)
    {
        profile ??= TSSMSerializer.DefaultProfile.OnGameCube();
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), Endianness.Big);
        return (DynamicAsset)AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(DynamicAsset asset, FormatProfile? profile = null)
    {
        profile ??= TSSMSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static byte[] Prefix(byte linkCount, short version = 2) =>
    [
        0x00, 0x00, 0x12, 0x34, // BaseId
        0x00,                   // BaseType
        linkCount,
        0x00, 0x1D,             // BaseFlags
        0x84, 0x4B, 0xCF, 0x76, // Kind (game_object:RaceTimer)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body =
    [
        0x01, 0x00, 0x00, 0x00, // countDown + padding
        0x00, 0x00, 0x00, 0x3C, // startTime (60)
        0x00, 0x00, 0x00, 0x1E, // victoryTime (30)
        0x41, 0x20, 0x00, 0x00, // warnTime1 (10.0)
        0x40, 0xA0, 0x00, 0x00, // warnTime2 (5.0)
        0x40, 0x00, 0x00, 0x00, // warnTime3 (2.0)
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Theory]
    [InlineData(GameVersion.Incredibles)]
    [InlineData(GameVersion.TSSM)]
    public void Read_SupportedGame_ProducesRaceTimerDynamicAsset(GameVersion game) =>
        Assert.IsType<RaceTimerDynamicAsset>(Read([.. Prefix(0), .. Body], TSSMSerializer.DefaultProfile.OnGameCube() with { Game = game }));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 1), .. Body]));

    [Fact]
    public void Read_RaceTimer_PopulatesPhysicalFields()
    {
        var asset = (RaceTimerDynamicAsset)Read([.. Prefix(0), .. Body]);

        Assert.Equal(1, asset.Physical.CountDown);
        Assert.Equal(60, asset.Physical.StartTime);
        Assert.Equal(30, asset.Physical.VictoryTime);
        Assert.Equal(10.0f, asset.Physical.WarnTime1);
        Assert.Equal(5.0f, asset.Physical.WarnTime2);
        Assert.Equal(2.0f, asset.Physical.WarnTime3);
    }

    [Fact]
    public void Read_ThenWrite_RaceTimerWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_RaceTimerWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewRaceTimer_WritesItsKindAndVersion()
    {
        var asset = new RaceTimerDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
