using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class BulletTimeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(0.1f, Big),                                            // Frequency
        .. Single(0.2f, Big),                                            // FadeOut
        .. Single(0.3f, Big),                                            // OriginalTimer
        .. Single(4, Big),                                               // OriginalScale
        0x01, 0x00, 0x00, 0x00,                                          // GlobalFlag, padding
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<BulletTimeDynamicAsset>(Read([.. Prefix(DynamicKind.BulletTime, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(0.1f, asset.Physical.Frequency);
        Assert.Equal(0.2f, asset.Physical.FadeOut);
        Assert.Equal(0.3f, asset.Physical.OriginalTimer);
        Assert.Equal(4f, asset.Physical.OriginalScale);
        Assert.Equal(1, asset.Physical.GlobalFlag);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.BulletTime, 0, 1), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.BulletTime, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
