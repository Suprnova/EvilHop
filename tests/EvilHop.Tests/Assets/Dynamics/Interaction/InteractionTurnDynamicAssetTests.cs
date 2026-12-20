using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class InteractionTurnDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // ForwardScriptId
        .. UInt32(0xD2, Big),                                            // BackwardScriptId
        .. UInt32(0xD3, Big),                                            // TurnObjectId
        .. Single(60, Big),                                              // Increment
        .. Single(45, Big),                                              // TurnRate
        .. Single(3.75f, Big),                                           // RestoreRate
        .. Int32(18, Big),                                               // GoalIncrement
        .. Int32(-28, Big),                                              // MinIncrement
        .. Int32(54, Big),                                               // MaxIncrement
        .. UInt32(5, Big),                                               // TurnFlags
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<InteractionTurnDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionTurn, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.ForwardScriptId);
        Assert.Equal(new AssetId(0xD2), asset.BackwardScriptId);
        Assert.Equal(new AssetId(0xD3), asset.TurnObjectId);
        Assert.Equal(60f, asset.Physical.Increment);
        Assert.Equal(45f, asset.Physical.TurnRate);
        Assert.Equal(3.75f, asset.Physical.RestoreRate);
        Assert.Equal(18, asset.Physical.GoalIncrement);
        Assert.Equal(-28, asset.Physical.MinIncrement);
        Assert.Equal(54, asset.Physical.MaxIncrement);
        Assert.Equal(5u, asset.Physical.TurnFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionTurn, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.InteractionTurn, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
