using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class InteractionLiftDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // ForwardScriptId
        .. UInt32(0xD2, Big),                                            // BackwardScriptId
        .. UInt32(0xD3, Big),                                            // LiftObjectId
        .. UInt32(0xD4, Big),                                            // StandPointerId
        .. Single(4, Big),                                               // ButtonFrequency
        .. Single(0.5f, Big),                                            // ProgressSpeed
        .. Single(0.3f, Big),                                            // SlipSpeed
        .. Single(15, Big),                                              // FinalPosition
        .. Single(50, Big),                                              // TossSpeed
        .. Single(90, Big),                                              // DropGravity
        .. UInt32(1, Big),                                               // LiftFlags
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<InteractionLiftDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLift, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.ForwardScriptId);
        Assert.Equal(new AssetId(0xD2), asset.BackwardScriptId);
        Assert.Equal(new AssetId(0xD3), asset.LiftObjectId);
        Assert.Equal(new AssetId(0xD4), asset.StandPointerId);
        Assert.Equal(4f, asset.Physical.ButtonFrequency);
        Assert.Equal(0.5f, asset.Physical.ProgressSpeed);
        Assert.Equal(0.3f, asset.Physical.SlipSpeed);
        Assert.Equal(15f, asset.Physical.FinalPosition);
        Assert.Equal(50f, asset.Physical.TossSpeed);
        Assert.Equal(90f, asset.Physical.DropGravity);
        Assert.Equal(1u, asset.Physical.LiftFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_ROTUVersionTwo_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLift, 0, 2), .. Body()[..40]], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.InteractionLift, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
