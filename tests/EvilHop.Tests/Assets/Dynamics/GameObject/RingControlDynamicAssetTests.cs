using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class RingControlDynamicAssetTests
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

    private static byte[] Prefix(byte linkCount, short version = 3) =>
    [
        0x00, 0x00, 0x12, 0x34, // BaseId
        0x00,                   // BaseType
        linkCount,
        0x00, 0x1D,             // BaseFlags
        0x18, 0x02, 0x8C, 0xA7, // Kind (game_object:RingControl)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static byte[] Body(uint ringCount, params uint[] rings)
    {
        List<byte> bytes =
        [
            0x00, 0x00, 0x00, 0x01, // player
            0x00, 0x00, 0x00, 0xA1, // modelForRings
            0x40, 0x20, 0x00, 0x00, // defaultWarningTime (2.5)
            (byte)(ringCount >> 24), (byte)(ringCount >> 16), (byte)(ringCount >> 8), (byte)ringCount,
            0x00, 0x00, 0x00, 0x28, // notUsedOffset
            0x00, 0x00, 0x00, 0xB1, // sounds[0]
            0x00, 0x00, 0x00, 0xB2, // sounds[1]
            0x00, 0x00, 0x00, 0xB3, // sounds[2]
            0x00, 0x00, 0x00, 0xB4, // sounds[3]
            0x00, 0x00, 0x00, 0x02, // numNextRingsToShow
        ];
        foreach (uint ring in rings)
        {
            bytes.Add((byte)(ring >> 24));
            bytes.Add((byte)(ring >> 16));
            bytes.Add((byte)(ring >> 8));
            bytes.Add((byte)ring);
        }
        return [.. bytes];
    }

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesRingControlDynamicAsset() =>
        Assert.IsType<RingControlDynamicAsset>(Read([.. Prefix(0), .. Body(0)]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 2), .. Body(0)]));

    [Fact]
    public void Read_RingControl_ZeroRings_PopulatesFields()
    {
        var asset = (RingControlDynamicAsset)Read([.. Prefix(0), .. Body(0)]);

        Assert.Equal(1, asset.Physical.Player);
        Assert.Equal(new AssetId(0xA1), asset.Physical.ModelForRings);
        Assert.Equal(2.5f, asset.Physical.DefaultWarningTime);
        Assert.Equal(0u, asset.Physical.RingCount);
        Assert.Equal(0x28u, asset.Physical.NotUsedOffset);
        Assert.Equal([new AssetId(0xB1), new AssetId(0xB2), new AssetId(0xB3), new AssetId(0xB4)], asset.Physical.Sounds);
        Assert.Equal(2u, asset.Physical.NumNextRingsToShow);
        Assert.Empty(asset.Rings);
    }

    [Fact]
    public void Read_RingControl_SeveralRings_PopulatesRings()
    {
        var asset = (RingControlDynamicAsset)Read([.. Prefix(0), .. Body(3, 0xC1, 0xC2, 0xC3)]);

        Assert.Equal(3u, asset.Physical.RingCount);
        Assert.Equal([new AssetId(0xC1), new AssetId(0xC2), new AssetId(0xC3)], asset.Rings);
    }

    [Fact]
    public void PhysicalRingCount_DerivesFromRingsAfterMutation()
    {
        var asset = (RingControlDynamicAsset)Read([.. Prefix(0), .. Body(0)]);

        asset.Rings.Add(new AssetId(0xC1));
        asset.Rings.Add(new AssetId(0xC2));

        Assert.Equal(2u, asset.Physical.RingCount);
    }

    [Fact]
    public void PhysicalSounds_WrongLength_ThrowsArgumentException()
    {
        var asset = new RingControlDynamicAsset();

        Assert.Throws<ArgumentException>(() => asset.Physical.Sounds = [AssetId.None]);
    }

    [Fact]
    public void Read_ThenWrite_RingControlWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body(3, 0xC1, 0xC2, 0xC3), .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_RingControlWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body(2, 0xC1, 0xC2), 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewRingControl_WritesItsKindAndVersion()
    {
        var asset = new RingControlDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
