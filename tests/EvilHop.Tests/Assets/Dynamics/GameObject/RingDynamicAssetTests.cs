using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Tests.Serialization;

public class RingDynamicAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new TSSMSerializer();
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
        0x4D, 0x81, 0xC1, 0xEE, // Kind (game_object:Ring)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body =
    [
        0x3F, 0x80, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, 0x40, 0x40, 0x00, 0x00, // location (1, 2, 3)
        0x00, 0x00, 0x00, 0x00, 0x3F, 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, // direction (0, 1, 0)
        0x3F, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xBF, 0x00, 0x00, 0x00, // offset (0.5, 0, -0.5)
        0x40, 0x00, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, // scale (2, 2, 2)
        0x00, 0x00, 0x00, 0x01, // triggerBoundsType
        0x40, 0x80, 0x00, 0x00, // radius (4.0)
        0x40, 0xA0, 0x00, 0x00, // width (5.0)
        0x40, 0xC0, 0x00, 0x00, // height (6.0)
        0x41, 0x20, 0x00, 0x00, // timeOut (10.0)
        0x40, 0x40, 0x00, 0x00, // warningTime (3.0)
        0x00, 0x00, 0x00, 0xA1, // drivenByID
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesRingDynamicAsset() =>
        Assert.IsType<RingDynamicAsset>(Read([.. Prefix(0), .. Body]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 1), .. Body]));

    [Fact]
    public void Read_Ring_PopulatesPhysicalFields()
    {
        var asset = (RingDynamicAsset)Read([.. Prefix(0), .. Body]);

        Assert.Equal(new Vector3(1.0f, 2.0f, 3.0f), asset.Physical.Location);
        Assert.Equal(new Vector3(0.0f, 1.0f, 0.0f), asset.Physical.Direction);
        Assert.Equal(new Vector3(0.5f, 0.0f, -0.5f), asset.Physical.Offset);
        Assert.Equal(new Vector3(2.0f, 2.0f, 2.0f), asset.Physical.Scale);
        Assert.Equal(1u, asset.Physical.TriggerBoundsType);
        Assert.Equal(4.0f, asset.Physical.Radius);
        Assert.Equal(5.0f, asset.Physical.Width);
        Assert.Equal(6.0f, asset.Physical.Height);
        Assert.Equal(10.0f, asset.Physical.TimeOut);
        Assert.Equal(3.0f, asset.Physical.WarningTime);
        Assert.Equal(new AssetId(0xA1), asset.Physical.DrivenById);
    }

    [Fact]
    public void Read_ThenWrite_RingWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_RingWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewRing_WritesItsKindAndVersion()
    {
        var asset = new RingDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
