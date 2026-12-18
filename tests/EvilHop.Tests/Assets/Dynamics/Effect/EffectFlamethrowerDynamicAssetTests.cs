using EvilHop.Assets;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectFlamethrowerDynamicAssetTests
{
    private static FormatProfile Profile => IncrediblesSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body(byte padding = 0) =>
    [
        .. Single(44.5f, Endianness.Big), .. Single(17f, Endianness.Big), .. Single(-122.25f, Endianness.Big), // Position
        .. Single(90, Endianness.Big), .. Single(-2, Endianness.Big), .. Single(0, Endianness.Big),          // Rotation
        0x01, padding, padding, padding,                                                                      // Visible
        .. Single(7, Endianness.Big),          // OnLength
        .. Single(1, Endianness.Big),          // OffLength
        0xFF, 0x80, 0x40, 0xFF,                // Color
        .. Int32(20, Endianness.Big),          // Damage
        .. Single(10, Endianness.Big),         // Knockback
        .. Single(0.5f, Endianness.Big),       // DamageRadius
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEffectFlamethrowerDynamicAsset() =>
        Assert.IsType<EffectFlamethrowerDynamicAsset>(Read([.. Prefix(DynamicKind.EffectFlamethrower, 0, 3), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectFlamethrower, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (EffectFlamethrowerDynamicAsset)Read([.. Prefix(DynamicKind.EffectFlamethrower, 0, 3), .. Body()], Profile);

        Assert.Equal(new Vector3(44.5f, 17f, -122.25f), asset.Physical.Position);
        Assert.Equal(new Vector3(90, -2, 0), asset.Physical.Rotation);
        Assert.Equal(1, asset.Physical.Visible);
        Assert.Equal(7f, asset.Physical.OnLength);
        Assert.Equal(1f, asset.Physical.OffLength);
        Assert.Equal(new Rgba(1f, 128 / 255f, 64 / 255f, 1f), asset.Physical.Color);
        Assert.Equal(20, asset.Physical.Damage);
        Assert.Equal(10f, asset.Physical.Knockback);
        Assert.Equal(0.5f, asset.Physical.DamageRadius);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EffectFlamethrower, 1, 3), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0xCD)]
    public void ReadAndWrite_NonZeroPadding_WritesZeroPadding(byte padding)
    {
        var asset = Read([.. Prefix(DynamicKind.EffectFlamethrower, 0, 3), .. Body(padding)], Profile);

        Assert.Equal([.. Prefix(DynamicKind.EffectFlamethrower, 0, 3), .. Body()], Write(asset, Profile));
    }
}
