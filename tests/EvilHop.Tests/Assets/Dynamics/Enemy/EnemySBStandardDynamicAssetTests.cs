using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBStandardDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness),       // MovePointId
        .. UInt32(0xD2, endianness),       // MovePointGroupId
        .. UInt32(0x00000005, endianness), // EnemyFlags
        .. UInt32(0x11111111, endianness), // Unknown1
        .. UInt32(0x22222222, endianness), // Unknown2
        .. UInt32(0x33333333, endianness), // Unknown3
        .. UInt32(0x44444444, endianness), // Unknown4
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBStandardDynamicAsset() =>
        Assert.IsType<EnemySBStandardDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBStandard, 0, 7), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBStandard, 0, 6), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBStandardDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBStandard, 0, 7), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.MovePointId);
        Assert.Equal(new AssetId(0xD2), asset.MovePointGroupId);
        Assert.Equal(0x00000005u, asset.Physical.EnemyFlags);
        Assert.Equal(0x11111111u, asset.Physical.Unknown1);
        Assert.Equal(0x22222222u, asset.Physical.Unknown2);
        Assert.Equal(0x33333333u, asset.Physical.Unknown3);
        Assert.Equal(0x44444444u, asset.Physical.Unknown4);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBStandard, 0, 7), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBStandard, 1, 7),
            .. Body(),
            0xCA, 0xFE, 0xBA, 0xBE,
            .. LinkBytes(3, 4, 0x77),
        ];

        var asset = (EnemySBStandardDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE, 0xBA, 0xBE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
