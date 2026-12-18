using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemyNPCWallsDynamicAssetTests
{
    private static FormatProfile Profile => RatatouilleSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Endianness.Big),       // WallsGroupId
        .. UInt32(0x00000001, Endianness.Big), // WallsFlags
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemyNPCWallsDynamicAsset() =>
        Assert.IsType<EnemyNPCWallsDynamicAsset>(Read([.. Prefix(DynamicKind.EnemyNPCWalls, 0, 1), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemyNPCWalls, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (EnemyNPCWallsDynamicAsset)Read([.. Prefix(DynamicKind.EnemyNPCWalls, 0, 1), .. Body()], Profile);

        Assert.Equal(new AssetId(0xD1), asset.WallsGroupId);
        Assert.Equal(1u, asset.Physical.WallsFlags);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemyNPCWalls, 1, 1), .. Body(), 0xCA, 0xFE, 0xBA, 0xBE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE, 0xBA, 0xBE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, Profile));
    }
}
