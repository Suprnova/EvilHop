using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class LogicTaskDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // CheckpointId
        0x01, 0x00, 0x00, 0x00,                                          // Required, padding
        .. UInt32(1, Big),                                               // InitialAvailability
        .. UInt32(224, Big),                                             // RequiredTaskIds[0]
        .. UInt32(225, Big),                                             // RequiredTaskIds[1]
        .. UInt32(0, Big),                                               // RequiredTaskIds[2]
        .. UInt32(0, Big),                                               // RequiredTaskIds[3]
        .. UInt32(0, Big),                                               // RequiredTaskIds[4]
        .. UInt32(0, Big),                                               // RequiredTaskIds[5]
        .. UInt32(0, Big),                                               // RequiredTaskIds[6]
        .. UInt32(0, Big),                                               // RequiredTaskIds[7]
        .. UInt32(0, Big),                                               // RequiredTaskIds[8]
        .. UInt32(0, Big),                                               // RequiredTaskIds[9]
        .. UInt32(0, Big),                                               // RequiredTaskIds[10]
        .. UInt32(0, Big),                                               // RequiredTaskIds[11]
        .. UInt32(0, Big),                                               // RequiredTaskIds[12]
        .. UInt32(0, Big),                                               // RequiredTaskIds[13]
        .. UInt32(0, Big),                                               // RequiredTaskIds[14]
        .. UInt32(0, Big),                                               // RequiredTaskIds[15]
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<LogicTaskDynamicAsset>(Read([.. Prefix(DynamicKind.LogicTask, 0, 2), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xD1), asset.Physical.CheckpointId);
        Assert.Equal(1, asset.Physical.Required);
        Assert.Equal(LogicTaskDynamicAsset.TaskAvailability.Available, asset.Physical.InitialAvailability);
        Assert.Equal(16, asset.Physical.RequiredTaskIds.Length);
        Assert.Equal(new AssetId(0xE0), asset.Physical.RequiredTaskIds[0]);
        Assert.Equal(new AssetId(0xE1), asset.Physical.RequiredTaskIds[1]);
        Assert.Equal(AssetId.None, asset.Physical.RequiredTaskIds[15]);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.LogicTask, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.LogicTask, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
