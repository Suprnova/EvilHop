using EvilHop.Assets;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBNeptuneDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0x11111111, endianness), // Unknown1
        .. UInt32(0x22222222, endianness), // Unknown2
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBNeptuneDynamicAsset() =>
        Assert.IsType<EnemySBNeptuneDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBNeptune, 0, 4), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBNeptune, 0, 3), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBNeptuneDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBNeptune, 0, 4), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(0x11111111u, asset.Physical.Unknown1);
        Assert.Equal(0x22222222u, asset.Physical.Unknown2);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBNeptune, 0, 4), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBNeptune, 1, 4),
            .. Body(),
            0x99, 0xAA,
            .. LinkBytes(1, 2, 0x77),
        ];

        var asset = (EnemySBNeptuneDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0x99, 0xAA], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
