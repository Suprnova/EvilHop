using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class RbandCameraAssetDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(10, Big),                                              // SpringLength
        .. Single(3.5f, Big),                                            // SpringConstant
        .. Single(3.25f, Big),                                           // DampConstant
        .. Single(2, Big),                                               // VerticalOffset
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<RbandCameraAssetDynamicAsset>(Read([.. Prefix(DynamicKind.RbandCameraAsset, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(10f, asset.Physical.SpringLength);
        Assert.Equal(3.5f, asset.Physical.SpringConstant);
        Assert.Equal(3.25f, asset.Physical.DampConstant);
        Assert.Equal(2f, asset.Physical.VerticalOffset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.RbandCameraAsset, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.RbandCameraAsset, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
