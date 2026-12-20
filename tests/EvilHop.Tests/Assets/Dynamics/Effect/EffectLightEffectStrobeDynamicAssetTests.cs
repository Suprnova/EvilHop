using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLightEffectStrobeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(1, Big), .. Single(0.5f, Big), .. Single(0.25f, Big), .. Single(1, Big), // MinColor
        .. Single(0.5f, Big),                                            // FadeUpTime
        .. Single(0.75f, Big),                                           // FadeDownTime
        .. Single(1, Big),                                               // TimeMax
        .. Single(2, Big),                                               // TimeMin
        .. Single(3, Big),                                               // RandomTimeMax
        .. Single(4, Big),                                               // RandomTimeMin
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<EffectLightEffectStrobeDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLightEffectStrobe, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(new Rgba(1, 0.5f, 0.25f, 1), asset.Physical.MinColor);
        Assert.Equal(0.5f, asset.Physical.FadeUpTime);
        Assert.Equal(0.75f, asset.Physical.FadeDownTime);
        Assert.Equal(1f, asset.Physical.TimeMax);
        Assert.Equal(2f, asset.Physical.TimeMin);
        Assert.Equal(3f, asset.Physical.RandomTimeMax);
        Assert.Equal(4f, asset.Physical.RandomTimeMin);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLightEffectStrobe, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.EffectLightEffectStrobe, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
