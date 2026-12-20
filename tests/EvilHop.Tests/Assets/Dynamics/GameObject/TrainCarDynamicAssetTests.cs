using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class TrainCarDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. EntityBody(),
        .. UInt32(0xD1, Big),                                            // ParentCarId
        .. UInt32(0xD2, Big),                                            // StartSplineId
        .. Single(0.5f, Big),                                            // InitialU
        .. Single(1.5f, Big),                                            // FrontAxleDistance
        .. Single(1.25f, Big),                                           // RearAxleDistance
        .. Single(3.5f, Big),                                            // FrontHitchDistance
        .. Single(30, Big),                                              // RearHitchDistance
        .. Single(2, Big),                                               // AxleWidth
        0x01,                                                            // HaveSparks
        0x01,                                                            // Destructible
        0x00, 0x00,                                                      // padding
        .. UInt32(0xD3, Big),                                            // NavigationMeshId
        0x02,                                                            // NavigationMeshGroupIndex
        0x00, 0x00, 0x00,                                                // padding
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<TrainCarDynamicAsset>(Read([.. Prefix(DynamicKind.TrainCar, 0, 7), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0x1234), asset.Physical.EntityBaseId);
        Assert.Equal(0x1E, asset.Physical.EntityBaseType);
        Assert.Equal(0, asset.Physical.EntityLinkCount);
        Assert.Equal((BaseAssetFlags)0x1D, asset.Physical.EntityBaseFlags);
        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xB1), ((IHasModel)asset).ModelId);
        Assert.Equal(new AssetId(0xD1), asset.ParentCarId);
        Assert.Equal(new AssetId(0xD2), asset.StartSplineId);
        Assert.Equal(0.5f, asset.Physical.InitialU);
        Assert.Equal(1.5f, asset.Physical.FrontAxleDistance);
        Assert.Equal(1.25f, asset.Physical.RearAxleDistance);
        Assert.Equal(3.5f, asset.Physical.FrontHitchDistance);
        Assert.Equal(30f, asset.Physical.RearHitchDistance);
        Assert.Equal(2f, asset.Physical.AxleWidth);
        Assert.Equal(1, asset.Physical.HaveSparks);
        Assert.Equal(1, asset.Physical.Destructible);
        Assert.Equal(new AssetId(0xD3), asset.Physical.NavigationMeshId);
        Assert.Equal(2, asset.Physical.NavigationMeshGroupIndex);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.TrainCar, 0, 7), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.TrainCar, 1, 7), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
