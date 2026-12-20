using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLightEffectFlickerDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(0.3f, Big), .. Single(0.5f, Big), .. Single(0.75f, Big), .. Single(1, Big), // MaxColorVariation
        .. Single(0.05f, Big),                                           // FlickerRate
        .. Single(0.2f, Big),                                            // RandomFlickerRate
        .. Single(0.03f, Big),                                           // BlendTime
        .. UInt32(1, Big),                                               // FlickerFlags
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectLightEffectFlickerDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLightEffectFlicker, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new Rgba(0.3f, 0.5f, 0.75f, 1), asset.Physical.MaxColorVariation);
        Assert.Equal(0.05f, asset.Physical.FlickerRate);
        Assert.Equal(0.2f, asset.Physical.RandomFlickerRate);
        Assert.Equal(0.03f, asset.Physical.BlendTime);
        Assert.Equal(1u, asset.Physical.FlickerFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLightEffectFlicker, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectLightEffectFlicker, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
