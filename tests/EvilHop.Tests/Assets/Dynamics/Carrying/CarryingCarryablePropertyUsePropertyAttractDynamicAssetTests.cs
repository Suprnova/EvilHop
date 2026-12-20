using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CarryingCarryablePropertyUsePropertyAttractDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // ShrapnelId
        .. UInt32(0x6B2CBBF5, Big),                                      // AnimCode
        0x01, 0x00, 0x00, 0x00,                                          // DestroyDrop, padding
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<CarryingCarryablePropertyUsePropertyAttractDynamicAsset>(Read([.. Prefix(DynamicKind.CarryingCarryablePropertyUsePropertyAttract, 0, 1), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xD1), asset.Physical.ShrapnelId);
        Assert.Equal(0x6B2CBBF5u, asset.Physical.AnimCode);
        Assert.Equal(1, asset.Physical.DestroyDrop);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CarryingCarryablePropertyUsePropertyAttract, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.CarryingCarryablePropertyUsePropertyAttract, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
