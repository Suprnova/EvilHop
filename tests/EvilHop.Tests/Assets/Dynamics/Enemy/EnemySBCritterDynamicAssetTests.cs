using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBCritterDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness),       // MovePointId
        .. UInt32(0x12345678, endianness), // Unknown1
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBCritterDynamicAsset() =>
        Assert.IsType<EnemySBCritterDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBCritter, 0, 2), .. Body()]));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemySBCritter, 0, 1), .. Body()]));

    [Fact]
    public void Read_PopulatesEntityAndTail()
    {
        var asset = (EnemySBCritterDynamicAsset)Read([.. Prefix(DynamicKind.EnemySBCritter, 0, 2), .. Body()]);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.MovePointId);
        Assert.Equal(0x12345678u, asset.Physical.Unknown1);
    }

    [Fact]
    public void ReadAndWrite_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBCritter, 0, 2), .. Body()];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBCritter, 1, 2),
            .. Body(),
            0xAA, 0xBB,
            .. LinkBytes(1, 2, 0x33),
        ];

        var asset = (EnemySBCritterDynamicAsset)Read(data);

        Assert.Single(asset.Links);
        Assert.Equal([0xAA, 0xBB], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset));
    }
}
