using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBSupplyCrateDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness), // MovePointId
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBSupplyCrateDynamicAsset() =>
        Assert.IsType<EnemySBSupplyCrateDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBSupplyCrate, 0, 2), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBSupplyCrate, 0, 1), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBSupplyCrateDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBSupplyCrate, 0, 2), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.MovePointId);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBSupplyCrate, 0, 2), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBSupplyCrate, 1, 2),
            .. Body(),
            0xDE, 0xAD, 0xBE, 0xEF,
            .. LinkBytes(1, 2, 0x99),
        ];

        var asset = (EnemySBSupplyCrateDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0xDE, 0xAD, 0xBE, 0xEF], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
