using EvilHop.Assets;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class InterestPointerDynamicAssetTests
{
    private static FormatProfile Profile => ROTUSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(123.5f, Endianness.Big), .. Single(-1.75f, Endianness.Big), .. Single(48.5f, Endianness.Big), // Position
        .. Single(230f, Endianness.Big), // Yaw
        .. Single(15f, Endianness.Big),  // Pitch
        .. Single(-5f, Endianness.Big),  // Roll
        .. UInt32(1, Endianness.Big),    // InterestType
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesInterestPointerDynamicAsset() =>
        Assert.IsType<InterestPointerDynamicAsset>(Read([.. Prefix(DynamicKind.InterestPointer, 0, 1), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InterestPointer, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (InterestPointerDynamicAsset)Read([.. Prefix(DynamicKind.InterestPointer, 0, 1), .. Body()], Profile);

        Assert.Equal(new Vector3(123.5f, -1.75f, 48.5f), asset.Physical.Position);
        Assert.Equal(230f, asset.Physical.Yaw);
        Assert.Equal(15f, asset.Physical.Pitch);
        Assert.Equal(-5f, asset.Physical.Roll);
        Assert.Equal(1u, asset.Physical.InterestType);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.InterestPointer, 1, 1), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }
}
