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

    private static byte[] VersionOneBody() =>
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
        .. UInt32(1, Big),                                               // flags (Tilts)
    ];

    private static byte[] VersionTwoBody() =>
    [
        .. UInt32(0xC1, Big),                                            // TriggerId
        0x01, 0x00, 0x00, 0x00,                                          // StartsActive, padding
        .. UInt32(0xC2, Big),                                            // ForwardScriptId
        .. UInt32(0xC3, Big),                                            // LiftObjectId
        .. UInt32(0xC4, Big),                                            // StandPointerId
        .. Single(1.5f, Big),                                            // ProgressSpeed
        .. Single(4, Big),                                               // FinalPosition
        .. Single(2, Big),                                               // TossSpeed
        .. Single(10, Big),                                              // DropGravity
        .. UInt32(1, Big),                                               // flags (Tilts)
    ];

    [Fact]
    public void Read_IncrediblesVersionOne_PopulatesFields()
    {
        var asset = Assert.IsType<InteractionLiftDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLift, 0, 1), .. VersionOneBody()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.ForwardScriptId);
        Assert.Equal(new AssetId(0xD2), asset.BackwardScriptId);
        Assert.Equal(new AssetId(0xD3), asset.LiftObjectId);
        Assert.Equal(new AssetId(0xD4), asset.StandPointerId);
        Assert.Equal(4f, asset.ButtonFrequency);
        Assert.Equal(0.5f, asset.ProgressSpeed);
        Assert.Equal(0.3f, asset.SlipSpeed);
        Assert.Equal(15f, asset.FinalPosition);
        Assert.Equal(50f, asset.TossSpeed);
        Assert.Equal(90f, asset.DropGravity);
        Assert.True(asset.Tilts);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_ROTUVersionTwo_PopulatesFields()
    {
        var asset = Assert.IsType<InteractionLiftDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLift, 0, 2), .. VersionTwoBody()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(new AssetId(0xC1), asset.TriggerId);
        Assert.True(asset.StartsActive);
        Assert.Equal(new AssetId(0xC2), asset.ForwardScriptId);
        Assert.Equal(new AssetId(0xC3), asset.LiftObjectId);
        Assert.Equal(new AssetId(0xC4), asset.StandPointerId);
        Assert.Equal(1.5f, asset.ProgressSpeed);
        Assert.Equal(4f, asset.FinalPosition);
        Assert.Equal(2f, asset.TossSpeed);
        Assert.Equal(10f, asset.DropGravity);
        Assert.True(asset.Tilts);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_ROTUVersionOne_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLift, 0, 1), .. VersionOneBody()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_VersionOneWithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.InteractionLift, 1, 1), .. VersionOneBody(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void ReadAndWrite_VersionTwo_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.InteractionLift, 0, 2), .. VersionTwoBody()];

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Write_VersionTwo_LeavesOutVersionOneFields()
    {
        var asset = new InteractionLiftDynamicAsset
        {
            Id = new AssetId(0x1234),
            BackwardScriptId = new AssetId(0xFF),
            ButtonFrequency = 9,
            SlipSpeed = 9,
        };
        asset.Physical.Version = 2;

        Assert.Equal(16 + 40, Write(asset, ProfileFor(GameVersion.ROTU)).Length);
    }
}
