using EvilHop.Assets;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBCastNCrewDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) => EntityBody(endianness);

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBCastNCrewDynamicAsset() =>
        Assert.IsType<EnemySBCastNCrewDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBCastNCrew, 0, 1), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBCastNCrew, 0, 2), .. Body()]));

    [Fact]
    public void Read_PopulatesEntity()
    {
        var asset = (EnemySBCastNCrewDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBCastNCrew, 0, 1), .. Body()]);

        AssertPopulatedEntity(asset);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBCastNCrew, 0, 1), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBCastNCrew, 1, 1),
            .. Body(),
            0xDD, 0xEE,
            .. LinkBytes(1, 2, 0x99),
        ];

        var asset = (EnemySBCastNCrewDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0xDD, 0xEE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
