using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class BulletMarkDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // TextureId
        .. Single(0.2f, Big),                                            // Size
        .. Single(30, Big),                                              // Lifetime
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<BulletMarkDynamicAsset>(Read([.. Prefix(DynamicKind.BulletMark, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Equal(0.2f, asset.Physical.Size);
        Assert.Equal(30f, asset.Physical.Lifetime);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.BulletMark, 0, 1), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.BulletMark, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
