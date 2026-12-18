using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class InteractionSwitchLeverDynamicAssetTests
{
    private static FormatProfile Profile => ROTUSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body(byte padding = 0) =>
    [
        .. UInt32(0xD1, Endianness.Big),                                                           // TriggerId
        0x01, padding, padding, padding,                                                           // InitiallyActive
        .. Single(8.5f, Endianness.Big), .. Single(17.25f, Endianness.Big), .. Single(31.75f, Endianness.Big), // Position
        .. Single(1.5f, Endianness.Big),                                                           // Yaw
        .. UInt32(0xD2, Endianness.Big),                                                           // ModelId
        .. UInt32(0x1C8A2904, Endianness.Big),                                                     // OffIdleAnimation
        .. UInt32(0xF7815B53, Endianness.Big),                                                     // OnIdleAnimation
        .. UInt32(0x6B126904, Endianness.Big),                                                     // SwitchOffAnimation
        .. UInt32(0x92DA7FA3, Endianness.Big),                                                     // SwitchOnAnimation
        .. UInt32(0xD3, Endianness.Big),                                                           // LightId
        .. UInt32(0xD4, Endianness.Big),                                                           // SparkOffId
        .. UInt32(0xD5, Endianness.Big),                                                           // SparkOnId
        0x01, padding, padding, padding,                                                           // InitiallyOn
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesInteractionSwitchLeverDynamicAsset() =>
        Assert.IsType<InteractionSwitchLeverDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionSwitchLever, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionSwitchLever, 0, 1), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (InteractionSwitchLeverDynamicAsset)Read([.. Prefix(DynamicKind.InteractionSwitchLever, 0, 2), .. Body()], Profile);

        Assert.Equal(new AssetId(0xD1), asset.TriggerId);
        Assert.Equal(1, asset.Physical.InitiallyActive);
        Assert.Equal(new Vector3(8.5f, 17.25f, 31.75f), asset.Physical.Position);
        Assert.Equal(1.5f, asset.Physical.Yaw);
        Assert.Equal(new AssetId(0xD2), asset.Physical.ModelId);
        Assert.Equal(0x1C8A2904u, asset.Physical.OffIdleAnimation);
        Assert.Equal(0xF7815B53u, asset.Physical.OnIdleAnimation);
        Assert.Equal(0x6B126904u, asset.Physical.SwitchOffAnimation);
        Assert.Equal(0x92DA7FA3u, asset.Physical.SwitchOnAnimation);
        Assert.Equal(new AssetId(0xD3), asset.LightId);
        Assert.Equal(new AssetId(0xD4), asset.SparkOffId);
        Assert.Equal(new AssetId(0xD5), asset.SparkOnId);
        Assert.Equal(1, asset.Physical.InitiallyOn);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.InteractionSwitchLever, 1, 2), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0xCD)]
    public void ReadAndWrite_NonZeroPadding_WritesZeroPadding(byte padding)
    {
        var asset = Read([.. Prefix(DynamicKind.InteractionSwitchLever, 0, 2), .. Body(padding)], Profile);

        Assert.Equal([.. Prefix(DynamicKind.InteractionSwitchLever, 0, 2), .. Body()], Write(asset, Profile));
    }
}
