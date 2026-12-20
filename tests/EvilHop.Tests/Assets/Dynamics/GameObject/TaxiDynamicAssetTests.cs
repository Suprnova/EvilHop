using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class TaxiDynamicAssetTests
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
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), Endianness.Big);
        return (DynamicAsset)AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(DynamicAsset asset, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static byte[] Prefix(byte linkCount, short version = 1) =>
    [
        0x00, 0x00, 0x12, 0x34, // BaseId
        0x00,                   // BaseType
        linkCount,
        0x00, 0x1D,             // BaseFlags
        0x4D, 0xC4, 0x49, 0xFC, // Kind (game_object:Taxi)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body =
    [
        0x00, 0x00, 0x00, 0xA1, // marker
        0x00, 0x00, 0x00, 0xA2, // cameraID
        0x00, 0x00, 0x00, 0xA3, // portalID
        0x00, 0x00, 0x00, 0xA4, // talkBoxID
        0x00, 0x00, 0x00, 0xA5, // textID
        0x00, 0x00, 0x00, 0xA6, // taxiID
        0x3F, 0x80, 0x00, 0x00, // invDelay (1.0)
        0x40, 0x20, 0x00, 0x00, // portalDelay (2.5)
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Fact]
    public void Read_BFBB_ProducesTaxiDynamicAsset() =>
        Assert.IsType<TaxiDynamicAsset>(Read([.. Prefix(0), .. Body]));

    [Fact]
    public void Read_UnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0), .. Body], BFBBSerializer.DefaultProfile.OnGameCube() with { Game = GameVersion.TSSM }));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 2), .. Body]));

    [Fact]
    public void Read_Taxi_PopulatesFields()
    {
        var asset = (TaxiDynamicAsset)Read([.. Prefix(0), .. Body]);

        Assert.Equal(new AssetId(0xA1), asset.MarkerId);
        Assert.Equal(new AssetId(0xA2), asset.CameraId);
        Assert.Equal(new AssetId(0xA3), asset.PortalId);
        Assert.Equal(new AssetId(0xA4), asset.TalkBoxId);
        Assert.Equal(new AssetId(0xA5), asset.TextId);
        Assert.Equal(new AssetId(0xA6), asset.TaxiId);
        Assert.Equal(1.0f, asset.InvisibleDelay);
        Assert.Equal(2.5f, asset.PortalDelay);
    }

    [Fact]
    public void Read_ThenWrite_TaxiWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_TaxiWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewTaxi_WritesItsKindAndVersion()
    {
        var asset = new TaxiDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
