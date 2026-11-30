using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Tests.Serialization;

public class PointerDynamicAssetTests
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
        0x21, 0x96, 0xC1, 0x35, // Kind (pointer)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body =
    [
        0x3F, 0x80, 0x00, 0x00, // loc.x (1.0)
        0x40, 0x00, 0x00, 0x00, // loc.y (2.0)
        0x40, 0x40, 0x00, 0x00, // loc.z (3.0)
        0x42, 0xB4, 0x00, 0x00, // yaw (90.0)
        0x41, 0x70, 0x00, 0x00, // pitch (15.0)
        0xC0, 0xA0, 0x00, 0x00, // roll (-5.0)
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Theory]
    [InlineData(GameVersion.BFBB, 0)]
    [InlineData(GameVersion.BFBB, 1)]
    [InlineData(GameVersion.Incredibles, 1)]
    [InlineData(GameVersion.TSSM, 1)]
    [InlineData(GameVersion.ROTU, 1)]
    [InlineData(GameVersion.Ratatouille, 1)]
    public void Read_SupportedLayout_ProducesPointerDynamicAsset(GameVersion game, short version) =>
        Assert.IsType<PointerDynamicAsset>(Read([.. Prefix(0, version), .. Body], BFBBSerializer.DefaultProfile.OnGameCube() with { Game = game }));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 2), .. Body]));

    [Fact]
    public void Read_Pointer_PopulatesFields()
    {
        var asset = (PointerDynamicAsset)Read([.. Prefix(0), .. Body]);

        Assert.Equal(new Vector3(1.0f, 2.0f, 3.0f), asset.Position);
        Assert.Equal(90.0f, asset.Yaw);
        Assert.Equal(15.0f, asset.Pitch);
        Assert.Equal(-5.0f, asset.Roll);
    }

    [Fact]
    public void Read_ThenWrite_PointerWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_PointerWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewPointer_WritesItsKindAndVersion()
    {
        var asset = new PointerDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
