using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class FreezableObjectDynamicAssetTests
{
    private static FormatProfile Profile => ROTUSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(20.5f, Endianness.Big), .. Single(-1.25f, Endianness.Big), .. Single(62f, Endianness.Big), // Position
        .. UInt32(0xD1, Endianness.Big),       // ModelId
        .. UInt32(0xD2, Endianness.Big),       // ShrapnelId
        .. UInt32(0xD3, Endianness.Big),       // KilledTargetId
        .. UInt32(0xD4, Endianness.Big),       // DriverId
        .. UInt32(0x00000001, Endianness.Big), // FreezeFlags
        .. Single(4f, Endianness.Big),         // TimeToFreeze
        .. Single(0.5f, Endianness.Big),       // IceScaleMin
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesFreezableObjectDynamicAsset() =>
        Assert.IsType<FreezableObjectDynamicAsset>(Read([.. Prefix(DynamicKind.FreezableObject, 0, 4), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.FreezableObject, 0, 3), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (FreezableObjectDynamicAsset)Read([.. Prefix(DynamicKind.FreezableObject, 0, 4), .. Body()], Profile);

        Assert.Equal(new Vector3(20.5f, -1.25f, 62f), asset.Physical.Position);
        Assert.Equal(new AssetId(0xD1), asset.Physical.ModelId);
        Assert.Equal(new AssetId(0xD2), asset.ShrapnelId);
        Assert.Equal(new AssetId(0xD3), asset.KilledTargetId);
        Assert.Equal(new AssetId(0xD4), asset.DriverId);
        Assert.Equal(1u, asset.Physical.FreezeFlags);
        Assert.Equal(4f, asset.Physical.TimeToFreeze);
        Assert.Equal(0.5f, asset.Physical.IceScaleMin);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.FreezableObject, 1, 4), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }

    [Fact]
    public void HasModel_ModelId_ReadsAndWritesPhysicalModelId()
    {
        var asset = new FreezableObjectDynamicAsset();
        IHasModel hasModel = asset;

        hasModel.ModelId = new AssetId(0xDEAD1234);

        Assert.Equal(new AssetId(0xDEAD1234), asset.Physical.ModelId);
    }
}
