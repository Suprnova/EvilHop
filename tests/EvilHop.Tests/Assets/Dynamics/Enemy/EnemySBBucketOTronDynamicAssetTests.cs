using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBBucketOTronDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Little) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness), // SpawnGroupId
        .. Int32(2, endianness),     // SpawnMode (AmbushWave)
        .. Single(3.5f, endianness), // SpawnDelay
        .. Int32(7, endianness),     // BucketFlags
        .. Int32(12, endianness),    // MaxSpawn
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBBucketOTronDynamicAsset() =>
        Assert.IsType<EnemySBBucketOTronDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBBucketOTron, 0, 4, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBBucketOTron, 0, 3, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_Xbox_PopulatesEntityAndTail()
    {
        var asset = (EnemySBBucketOTronDynamicAsset)Read(
            [.. Prefix(DynamicKind.EnemySBBucketOTron, 0, 4, Endianness.Little), .. Body()],
            XboxProfile);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.SpawnGroupId);
        Assert.Equal(EnemySBBucketOTronDynamicAsset.BucketSpawnMode.AmbushWave, asset.Physical.SpawnMode);
        Assert.Equal(3.5f, asset.Physical.SpawnDelay);
        Assert.Equal(7, asset.Physical.BucketFlags);
        Assert.Equal(12, asset.Physical.MaxSpawn);
    }

    [Fact]
    public void ReadAndWrite_Xbox_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBBucketOTron, 0, 4, Endianness.Little), .. Body()];

        Assert.Equal(data, Write(Read(data, XboxProfile), XboxProfile));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBBucketOTron, 1, 4, Endianness.Little),
            .. Body(),
            0x01, 0x02, 0x03, 0x04,
            .. LinkBytes(5, 6, 0x88, Endianness.Little),
        ];

        var asset = (EnemySBBucketOTronDynamicAsset)Read(data, XboxProfile);

        Assert.Single(asset.Links);
        Assert.Equal([0x01, 0x02, 0x03, 0x04], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, XboxProfile));
    }
}
