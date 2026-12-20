using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectGrassDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        0x02, 0x00,                                                      // Orient, padding
        .. UInt16(1, Big),                                               // GrassFlags
        .. UInt32(0xD1, Big),                                            // MeshId
        .. UInt32(0xD2, Big),                                            // ModelId
        .. Single(1.5f, Big),                                            // WidthScale
        .. Single(0.4f, Big),                                            // HeightScale
        .. Single(1.2f, Big),                                            // DensityScale
        .. Single(0.2f, Big),                                            // WidthMin
        .. Single(0.9f, Big),                                            // HeightMin
        .. Single(1, Big),                                               // Animate
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<EffectGrassDynamicAsset>(Read([.. Prefix(DynamicKind.EffectGrass, 0, 2), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(2, asset.Physical.Orient);
        Assert.Equal(1, asset.Physical.GrassFlags);
        Assert.Equal(new AssetId(0xD1), asset.MeshId);
        Assert.Equal(new AssetId(0xD2), asset.ModelId);
        Assert.Equal(1.5f, asset.Physical.WidthScale);
        Assert.Equal(0.4f, asset.Physical.HeightScale);
        Assert.Equal(1.2f, asset.Physical.DensityScale);
        Assert.Equal(0.2f, asset.Physical.WidthMin);
        Assert.Equal(0.9f, asset.Physical.HeightMin);
        Assert.Equal(1f, asset.Physical.Animate);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectGrass, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.EffectGrass, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
