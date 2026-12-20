using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CarryingCarryableObjectDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. EntityBody(),
        .. Single(1, Big),                                               // AnimationSpeed
        .. UInt32(3, Big),                                               // InitialAnimationState
        0x02, 0x01, 0x00, 0x00,                                          // Collision, SimpleFlags, padding
        .. UInt32(0xD1, Big),                                            // PropertyId
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<CarryingCarryableObjectDynamicAsset>(Read([.. Prefix(DynamicKind.CarryingCarryableObject, 0, 1), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0x1234), asset.Physical.EntityBaseId);
        Assert.Equal(0x1E, asset.Physical.EntityBaseType);
        Assert.Equal((BaseAssetFlags)0x1D, asset.Physical.EntityBaseFlags);
        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xB1), ((IHasModel)asset).ModelId);
        Assert.Equal(1f, asset.Physical.AnimationSpeed);
        Assert.Equal(3u, asset.Physical.InitialAnimationState);
        Assert.Equal((SimpleObjectAsset.CollisionKind)2, asset.Physical.Collision);
        Assert.Equal((SimpleObjectAsset.Behavior)1, asset.Physical.SimpleFlags);
        Assert.Equal(new AssetId(0xD1), asset.PropertyId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CarryingCarryableObject, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.CarryingCarryableObject, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
