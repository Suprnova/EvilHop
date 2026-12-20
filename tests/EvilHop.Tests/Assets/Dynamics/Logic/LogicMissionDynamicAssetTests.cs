using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class LogicMissionDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xC0, Big),                                            // RequiredMissionIds[0]
        .. UInt32(0xC1, Big),                                            // RequiredMissionIds[1]
        .. UInt32(0, Big),                                               // RequiredMissionIds[2]
        .. UInt32(0, Big),                                               // RequiredMissionIds[3]
        .. UInt32(2, Big),                                               // InitialLockStatus
        0x01, 0x01, 0x00, 0x00,                                          // OnceOnly, LoadInSlot, padding
        .. UInt32(0xE0, Big),                                            // TaskIds[0]
        .. UInt32(0xE1, Big),                                            // TaskIds[1]
        .. UInt32(0xE2, Big),                                            // TaskIds[2]
        .. UInt32(0, Big),                                               // TaskIds[3]
        .. UInt32(0, Big),                                               // TaskIds[4]
        .. UInt32(0, Big),                                               // TaskIds[5]
        .. UInt32(0, Big),                                               // TaskIds[6]
        .. UInt32(0, Big),                                               // TaskIds[7]
        .. UInt32(0, Big),                                               // TaskIds[8]
        .. UInt32(0, Big),                                               // TaskIds[9]
        .. UInt32(0, Big),                                               // TaskIds[10]
        .. UInt32(0, Big),                                               // TaskIds[11]
        .. UInt32(0, Big),                                               // TaskIds[12]
        .. UInt32(0, Big),                                               // TaskIds[13]
        .. UInt32(0, Big),                                               // TaskIds[14]
        .. UInt32(0, Big),                                               // TaskIds[15]
        .. UInt32(0xD1, Big),                                            // ExternalLoadId
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<LogicMissionDynamicAsset>(Read([.. Prefix(DynamicKind.LogicMission, 0, 2), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xC0), asset.Physical.RequiredMissionIds[0]);
        Assert.Equal(new AssetId(0xC1), asset.Physical.RequiredMissionIds[1]);
        Assert.Equal(AssetId.None, asset.Physical.RequiredMissionIds[3]);
        Assert.Equal(LogicMissionDynamicAsset.MissionStatus.Completed, asset.Physical.InitialLockStatus);
        Assert.Equal(1, asset.Physical.OnceOnly);
        Assert.Equal(1, asset.Physical.LoadInSlot);
        Assert.Equal(16, asset.TaskIds.Length);
        Assert.Equal(new AssetId(0xE0), asset.TaskIds[0]);
        Assert.Equal(new AssetId(0xE2), asset.TaskIds[2]);
        Assert.Equal(AssetId.None, asset.TaskIds[15]);
        Assert.Equal(new AssetId(0xD1), asset.Physical.ExternalLoadId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.LogicMission, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.LogicMission, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
