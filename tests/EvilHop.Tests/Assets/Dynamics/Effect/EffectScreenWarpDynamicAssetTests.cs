using EvilHop.Assets;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectScreenWarpDynamicAssetTests
{
    private static FormatProfile Profile => ROTUSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(2, Endianness.Big),                                                                   // EffectType
        .. UInt32(1, Endianness.Big),                                                                   // WarpFlags
        .. Single(299.75f, Endianness.Big), .. Single(128f, Endianness.Big), .. Single(-92.5f, Endianness.Big), // Position
        .. Single(25, Endianness.Big),                                                                  // Radius
        .. Single(1.5f, Endianness.Big),                                                                // Duration
        .. Single(3, Endianness.Big),                                                                   // RepeatDelay
        .. Single(0.5f, Endianness.Big),                                                                // Intensity
        .. Single(4, Endianness.Big),                                                                   // Frequency
        .. Single(200, Endianness.Big),                                                                 // TriggerDistance
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEffectScreenWarpDynamicAsset() =>
        Assert.IsType<EffectScreenWarpDynamicAsset>(Read([.. Prefix(DynamicKind.EffectScreenWarp, 0, 1), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectScreenWarp, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (EffectScreenWarpDynamicAsset)Read([.. Prefix(DynamicKind.EffectScreenWarp, 0, 1), .. Body()], Profile);

        Assert.Equal(2u, asset.Physical.EffectType);
        Assert.Equal(1u, asset.Physical.WarpFlags);
        Assert.Equal(new Vector3(299.75f, 128f, -92.5f), asset.Physical.Position);
        Assert.Equal(25f, asset.Physical.Radius);
        Assert.Equal(1.5f, asset.Physical.Duration);
        Assert.Equal(3f, asset.Physical.RepeatDelay);
        Assert.Equal(0.5f, asset.Physical.Intensity);
        Assert.Equal(4f, asset.Physical.Frequency);
        Assert.Equal(200f, asset.Physical.TriggerDistance);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EffectScreenWarp, 1, 1), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }
}
