using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectRumbleDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(0.5f, Big),                                            // Time
        .. Single(0.3f, Big),                                            // Intensity
        .. UInt32(2, Big),                                               // RumbleId
        0x80, 0x03, 0x01, 0x00,                                          // Priority, RumbleType, RumbleInPause, padding
        .. Single(1, Big),                                               // Param1
        .. Single(1.3f, Big),                                            // Param2
        .. Single(0.1f, Big),                                            // ShakeMagnitude
        .. Single(0.05f, Big),                                           // ShakeCycleMax
        .. Single(0.2f, Big),                                            // ShakeRotationalMagnitude
        0x01, 0x00, 0x00, 0x00,                                          // ShakeY, padding
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectRumbleDynamicAsset>(Read([.. Prefix(DynamicKind.EffectRumble, 0, 3), .. Body()], ProfileFor(game)));

        Assert.Equal(0.5f, asset.Physical.Time);
        Assert.Equal(0.3f, asset.Physical.Intensity);
        Assert.Equal(2u, asset.Physical.RumbleId);
        Assert.Equal(0x80, asset.Physical.Priority);
        Assert.Equal(3, asset.Physical.RumbleType);
        Assert.Equal(1, asset.Physical.RumbleInPause);
        Assert.Equal(1f, asset.Physical.Param1);
        Assert.Equal(1.3f, asset.Physical.Param2);
        Assert.Equal(0.1f, asset.Physical.ShakeMagnitude);
        Assert.Equal(0.05f, asset.Physical.ShakeCycleMax);
        Assert.Equal(0.2f, asset.Physical.ShakeRotationalMagnitude);
        Assert.Equal(1, asset.Physical.ShakeY);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectRumble, 0, 2), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectRumble, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
