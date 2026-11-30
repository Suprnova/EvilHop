using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class TeleportDynamicAssetTests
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

    private static byte[] Prefix(byte linkCount, short version = 2) =>
    [
        0x00, 0x00, 0x12, 0x34, // BaseId
        0x00,                   // BaseType
        linkCount,
        0x00, 0x1D,             // BaseFlags
        0x70, 0xAD, 0xB7, 0xF9, // Kind (game_object:Teleport)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body16 =
    [
        0x00, 0x00, 0x00, 0xA1, // marker
        0x00, 0x00, 0x00, 0x01, // opened
        0x00, 0x00, 0x00, 0x2D, // launchAngle (45)
        0x00, 0x00, 0x00, 0xA2, // targetID
    ];

    private static readonly byte[] Body20 =
    [
        0x00, 0x00, 0x00, 0xA1, // marker
        0x00, 0x00, 0x00, 0x01, // opened
        0x00, 0x00, 0x00, 0x2D, // launchAngle (45)
        0x00, 0x00, 0x00, 0x5A, // camAngle (90)
        0x00, 0x00, 0x00, 0xA2, // targetID
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Theory]
    [InlineData(GameVersion.BFBB, 1)]
    [InlineData(GameVersion.BFBB, 2)]
    [InlineData(GameVersion.TSSM, 2)]
    public void Read_SupportedLayout_ProducesTeleportDynamicAsset(GameVersion game, short version)
    {
        byte[] body = (game, version) is (GameVersion.BFBB, 2) ? Body20 : Body16;
        var profile = BFBBSerializer.DefaultProfile.OnGameCube() with { Game = game };

        Assert.IsType<TeleportDynamicAsset>(Read([.. Prefix(0, version), .. body], profile));
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 3), .. Body20]));

    [Fact]
    public void Read_BfbbVersion2_PopulatesCameraAngleAndFields()
    {
        var asset = (TeleportDynamicAsset)Read([.. Prefix(0, version: 2), .. Body20]);

        Assert.Equal(new AssetId(0xA1), asset.MarkerId);
        Assert.Equal(1u, asset.Physical.Opened);
        Assert.Equal(45u, asset.LaunchAngle);
        Assert.Equal(90u, asset.Physical.CameraAngle);
        Assert.Equal(new AssetId(0xA2), asset.TargetId);
    }

    [Theory]
    [InlineData(GameVersion.BFBB, 1)]
    [InlineData(GameVersion.TSSM, 2)]
    public void Read_SixteenByteLayout_OmitsCameraAngle(GameVersion game, short version)
    {
        var profile = BFBBSerializer.DefaultProfile.OnGameCube() with { Game = game };
        var asset = (TeleportDynamicAsset)Read([.. Prefix(0, version), .. Body16], profile);

        Assert.Equal(new AssetId(0xA1), asset.MarkerId);
        Assert.Equal(1u, asset.Physical.Opened);
        Assert.Equal(45u, asset.LaunchAngle);
        Assert.Equal(0u, asset.Physical.CameraAngle);
        Assert.Equal(new AssetId(0xA2), asset.TargetId);
    }

    [Fact]
    public void Read_ThenWrite_BfbbV2WithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1, version: 2), .. Body20, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Theory]
    [InlineData(GameVersion.BFBB, 1)]
    [InlineData(GameVersion.TSSM, 2)]
    public void Read_ThenWrite_SixteenByteLayoutWithLinks_ReproducesInputBytes(GameVersion game, short version)
    {
        var profile = BFBBSerializer.DefaultProfile.OnGameCube() with { Game = game };
        byte[] data = [.. Prefix(1, version), .. Body16, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_TeleportWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1, version: 2), .. Body20, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewTeleport_WritesItsKindAndVersion()
    {
        var asset = new TeleportDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
