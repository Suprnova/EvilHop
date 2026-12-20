using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class TrainJunctionDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // InSplineId
        0x01, 0x00, 0x00, 0x00,                                          // InIsFromForward, padding
        .. UInt32(0xD2, Big),                                            // OutSpline1Id
        0x02, 0x00, 0x00, 0x00,                                          // Out1IsForward, padding
        .. UInt32(0xD3, Big),                                            // OutSpline2Id
        0x03, 0x00, 0x00, 0x00,                                          // Out2IsForward, padding
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<TrainJunctionDynamicAsset>(Read([.. Prefix(DynamicKind.TrainJunction, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.InSplineId);
        Assert.Equal(1, asset.Physical.InIsFromForward);
        Assert.Equal(new AssetId(0xD2), asset.OutSpline1Id);
        Assert.Equal(2, asset.Physical.Out1IsForward);
        Assert.Equal(new AssetId(0xD3), asset.Physical.OutSpline2Id);
        Assert.Equal(3, asset.Physical.Out2IsForward);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.TrainJunction, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.TrainJunction, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
