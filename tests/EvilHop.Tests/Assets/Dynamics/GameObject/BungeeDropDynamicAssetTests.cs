using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class BungeeDropDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // MarkerId
        .. UInt32(1, Big),                                               // SetViewAngle
        .. Single(110, Big),                                             // ViewAngle
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.BFBB, GameVersion.TSSM];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<BungeeDropDynamicAsset>(Read([.. Prefix(DynamicKind.BungeeDrop, 0, 2), .. Body()], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.MarkerId);
        Assert.Equal(1u, asset.Physical.SetViewAngle);
        Assert.Equal(110f, asset.Physical.ViewAngle);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.BungeeDrop, 0, 2), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.BungeeDrop, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
