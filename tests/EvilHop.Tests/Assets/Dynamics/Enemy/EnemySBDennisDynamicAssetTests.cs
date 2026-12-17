using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBDennisDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0x11111111, endianness), // Unknown1
        .. UInt32(0xD1, endianness),       // MovePointGroupId
        .. UInt32(0x22222222, endianness), // Unknown2
        .. UInt32(0x33333333, endianness), // Unknown3
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBDennisDynamicAsset() =>
        Assert.IsType<EnemySBDennisDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBDennis, 0, 3), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBDennis, 0, 2), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBDennisDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBDennis, 0, 3), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(0x11111111u, asset.Physical.Unknown1);
        Assert.Equal(new AssetId(0xD1), asset.MovePointGroupId);
        Assert.Equal(0x22222222u, asset.Physical.Unknown2);
        Assert.Equal(0x33333333u, asset.Physical.Unknown3);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBDennis, 0, 3), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBDennis, 1, 3),
            .. Body(),
            0x77, 0x88,
            .. LinkBytes(1, 2, 0x66),
        ];

        var asset = (EnemySBDennisDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0x77, 0x88], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
