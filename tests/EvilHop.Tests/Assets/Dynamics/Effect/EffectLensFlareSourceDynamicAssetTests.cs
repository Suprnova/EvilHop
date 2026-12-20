using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLensFlareSourceDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // ObjectId
        .. UInt32(0xD2, Big),                                            // ElementId
        .. UInt32(0, Big),                                               // elementArray (runtime)
        .. UInt32(4, Big),                                               // ElementCount
        .. Single(1, Big),                                               // Size
        .. Single(0.5f, Big),                                            // Intensity
        .. Single(90, Big),                                              // ConeAngle
        .. UInt32(2, Big),                                               // DistanceAttenuationMode
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<EffectLensFlareSourceDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLensFlareSource, 0, 3), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.Physical.ObjectId);
        Assert.Equal(new AssetId(0xD2), asset.Physical.ElementId);
        Assert.Equal(4u, asset.Physical.ElementCount);
        Assert.Equal(1f, asset.Physical.Size);
        Assert.Equal(0.5f, asset.Physical.Intensity);
        Assert.Equal(90f, asset.Physical.ConeAngle);
        Assert.Equal(2u, asset.Physical.DistanceAttenuationMode);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLensFlareSource, 0, 3), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.EffectLensFlareSource, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
