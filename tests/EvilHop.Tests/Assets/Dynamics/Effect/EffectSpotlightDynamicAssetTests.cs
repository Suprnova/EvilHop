using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectSpotlightDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(5, Big),                                               // SpotlightFlags
        .. UInt32(0xD1, Big),                                            // AttachToId
        .. UInt32(0xD2, Big),                                            // TargetId
        0x02, 0x03, 0x00, 0x00,                                          // AttachBone, TargetBone, padding
        .. Single(0.25f, Big),                                           // Radius
        .. Single(0.5f, Big),                                            // ViewAngle
        .. Single(20, Big),                                              // MaxDist
        0xFF, 0x00, 0x00, 0xFF,                                          // LightColor
        0x00, 0x00, 0x00, 0x64,                                          // AuraColor
        .. UInt32(0xD3, Big),                                            // Flare.TextureId
        0x00, 0xFF, 0xFF, 0xFF,                                          // Flare.Color
        .. Single(1, Big),                                               // Flare.SizeMin
        .. Single(0.25f, Big),                                           // Flare.SizeMax
        0x0A, 0x14, 0x00, 0x00,                                          // Flare.GlowMin, Flare.GlowMax, padding
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectSpotlightDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSpotlight, 0, 2), .. Body()], ProfileFor(game)));

        Assert.Equal(5u, asset.Physical.SpotlightFlags);
        Assert.Equal(new AssetId(0xD1), asset.AttachToId);
        Assert.Equal(new AssetId(0xD2), asset.TargetId);
        Assert.Equal(2, asset.Physical.AttachBone);
        Assert.Equal(3, asset.Physical.TargetBone);
        Assert.Equal(0.25f, asset.Physical.Radius);
        Assert.Equal(0.5f, asset.Physical.ViewAngle);
        Assert.Equal(20f, asset.Physical.MaxDist);
        Assert.Equal(new Rgba(1, 0, 0, 1), asset.Physical.LightColor);
        Assert.Equal(new Rgba(0, 0, 0, 0x64 / 255f), asset.Physical.AuraColor);
        Assert.Equal(new AssetId(0xD3), asset.Flare.TextureId);
        Assert.Equal(new Rgba(0, 1, 1, 1), asset.Flare.Color);
        Assert.Equal(1f, asset.Flare.SizeMin);
        Assert.Equal(0.25f, asset.Flare.SizeMax);
        Assert.Equal(10, asset.Flare.GlowMin);
        Assert.Equal(20, asset.Flare.GlowMax);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderRatatouille_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSpotlight, 0, 2), .. Body()], ProfileFor(GameVersion.Ratatouille)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectSpotlight, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
