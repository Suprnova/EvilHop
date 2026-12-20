using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectScreenFadeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        0x00, 0x00, 0x00, 0xFF,                                          // Destination
        .. Single(0.5f, Big),                                            // FadeDownTime
        .. Single(1, Big),                                               // WaitTime
        .. Single(-1, Big),                                              // FadeUpTime
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectScreenFadeDynamicAsset>(Read([.. Prefix(DynamicKind.EffectScreenFade, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new Rgba(0, 0, 0, 1), asset.Physical.Destination);
        Assert.Equal(0.5f, asset.Physical.FadeDownTime);
        Assert.Equal(1f, asset.Physical.WaitTime);
        Assert.Equal(-1f, asset.Physical.FadeUpTime);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectScreenFade, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectScreenFade, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
