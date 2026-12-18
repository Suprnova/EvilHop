using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemyNPCGateDynamicAssetTests
{
    private static FormatProfile Profile => RatatouilleSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Endianness.Big),       // TriggerId
        .. UInt32(0x00000002, Endianness.Big), // GateFacing
        .. UInt32(0xD2, Endianness.Big),       // NPCGroupId
        .. UInt32(0x00000004, Endianness.Big), // GateFlags
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemyNPCGateDynamicAsset() =>
        Assert.IsType<EnemyNPCGateDynamicAsset>(Read([.. Prefix(DynamicKind.EnemyNPCGate, 0, 3), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EnemyNPCGate, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (EnemyNPCGateDynamicAsset)Read([.. Prefix(DynamicKind.EnemyNPCGate, 0, 3), .. Body()], Profile);

        Assert.Equal(new AssetId(0xD1), asset.TriggerId);
        Assert.Equal(2u, asset.Physical.GateFacing);
        Assert.Equal(new AssetId(0xD2), asset.NPCGroupId);
        Assert.Equal(4u, asset.Physical.GateFlags);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemyNPCGate, 1, 3), .. Body(), 0xCA, 0xFE, 0xBA, 0xBE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE, 0xBA, 0xBE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, Profile));
    }
}
