using EvilHop.Assets;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBTurretDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. Single(1.25f, endianness),      // Unknown1
        .. UInt32(0x11111111, endianness), // Unknown2
        .. Int32(-42, endianness),         // Unknown3
        .. UInt32(0x22222222, endianness), // Unknown4
        .. UInt32(0x33333333, endianness), // Unknown5
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBTurretDynamicAsset() =>
        Assert.IsType<EnemySBTurretDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBTurret, 0, 4), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBTurret, 0, 3), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBTurretDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBTurret, 0, 4), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(1.25f, asset.Physical.Unknown1);
        Assert.Equal(0x11111111u, asset.Physical.Unknown2);
        Assert.Equal(-42, asset.Physical.Unknown3);
        Assert.Equal(0x22222222u, asset.Physical.Unknown4);
        Assert.Equal(0x33333333u, asset.Physical.Unknown5);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBTurret, 0, 4), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBTurret, 1, 4),
            .. Body(),
            0x55, 0x66,
            .. LinkBytes(1, 2, 0x55),
        ];

        var asset = (EnemySBTurretDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0x55, 0x66], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
