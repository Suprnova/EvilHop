using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLensFlareElementDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // TextureId
        .. UInt32(0, Big),                                               // texture (runtime)
        .. Single(0.75f, Big),                                           // Position
        .. Single(0.3f, Big),                                            // Width
        .. Single(0.2f, Big),                                            // Height
        .. Single(0.5f, Big), .. Single(0, Big),                         // U0, V0
        .. Single(1, Big), .. Single(0.5f, Big),                         // U1, V1
        0xFF, 0x80, 0x40, 0xFF,                                          // Color
        .. UInt32(2, Big),                                               // Mode
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<EffectLensFlareElementDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLensFlareElement, 0, 3), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Equal(0.75f, asset.Physical.Position);
        Assert.Equal(0.3f, asset.Physical.Width);
        Assert.Equal(0.2f, asset.Physical.Height);
        Assert.Equal(0.5f, asset.Physical.U0);
        Assert.Equal(0f, asset.Physical.V0);
        Assert.Equal(1f, asset.Physical.U1);
        Assert.Equal(0.5f, asset.Physical.V1);
        Assert.Equal(2u, asset.Physical.Mode);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLensFlareElement, 0, 3), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.EffectLensFlareElement, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
