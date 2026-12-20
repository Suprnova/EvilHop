using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CheckpointDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(6, Big),                                               // Number
        .. UInt32(0xD1, Big),                                            // TriggerId
        .. UInt32(0xD2, Big),                                            // ScriptId
        .. UInt32(0xD3, Big),                                            // CameraId
        .. UInt32(0xD4, Big),                                            // MrIncrediblePointerId
        .. UInt32(0xD5, Big),                                            // FrozonePointerId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<CheckpointDynamicAsset>(Read([.. Prefix(DynamicKind.Checkpoint, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(6u, asset.Physical.Number);
        Assert.Equal(new AssetId(0xD1), asset.TriggerId);
        Assert.Equal(new AssetId(0xD2), asset.ScriptId);
        Assert.Equal(new AssetId(0xD3), asset.CameraId);
        Assert.Equal(new AssetId(0xD4), asset.MrIncrediblePointerId);
        Assert.Equal(new AssetId(0xD5), asset.FrozonePointerId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.Checkpoint, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.Checkpoint, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
