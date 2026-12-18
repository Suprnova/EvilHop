using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class ContextObjectSpringboardDynamicAssetTests
{
    private static FormatProfile Profile => RatatouilleSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body(byte padding = 0) =>
    [
        .. Single(38.5f, Endianness.Big), .. Single(14.75f, Endianness.Big), .. Single(33.25f, Endianness.Big), // Position
        .. Single(3.125f, Endianness.Big),  // Yaw
        .. Single(0, Endianness.Big),       // Pitch
        .. Single(6f, Endianness.Big),      // Roll
        .. UInt32(0xB39AC50E, Endianness.Big), // ModelId
        .. Single(0.25f, Endianness.Big),   // Adjustment
        0x01,                               // Top
        0x02,                               // SpringboardType
        0x02,                               // Size
        padding,
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesContextObjectSpringboardDynamicAsset() =>
        Assert.IsType<ContextObjectSpringboardDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectSpringboard, 0, 4), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectSpringboard, 0, 3), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (ContextObjectSpringboardDynamicAsset)Read([.. Prefix(DynamicKind.ContextObjectSpringboard, 0, 4), .. Body()], Profile);

        Assert.Equal(new Vector3(38.5f, 14.75f, 33.25f), asset.Physical.Position);
        Assert.Equal(3.125f, asset.Physical.Yaw);
        Assert.Equal(0f, asset.Physical.Pitch);
        Assert.Equal(6f, asset.Physical.Roll);
        Assert.Equal(new AssetId(0xB39AC50E), asset.Physical.ModelId);
        Assert.Equal(0.25f, asset.Physical.Adjustment);
        Assert.Equal(1, asset.Physical.Top);
        Assert.Equal(2, asset.Physical.SpringboardType);
        Assert.Equal(2, asset.Physical.Size);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.ContextObjectSpringboard, 1, 4), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0xFF)]
    public void ReadAndWrite_NonZeroPadding_WritesZeroPadding(byte padding)
    {
        var asset = Read([.. Prefix(DynamicKind.ContextObjectSpringboard, 0, 4), .. Body(padding)], Profile);

        Assert.Equal([.. Prefix(DynamicKind.ContextObjectSpringboard, 0, 4), .. Body()], Write(asset, Profile));
    }
}
