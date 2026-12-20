using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectSplashDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(-1.5f, Big), .. Single(3.15f, Big), .. Single(-399, Big), // Position
        .. UInt32(0x063CFD72, Big),                                      // MotionType
        .. UInt32(0xD1, Big),                                            // SoundGroupId
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<EffectSplashDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSplash, 0, 2), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new Vector3(-1.5f, 3.15f, -399), asset.Physical.Position);
        Assert.Equal(0x063CFD72u, asset.Physical.MotionType);
        Assert.Equal(new AssetId(0xD1), asset.SoundGroupId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSplash, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.EffectSplash, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
