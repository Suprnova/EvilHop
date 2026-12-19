using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CameraTransitionTimeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(1, Big),                                               // TransitionVersion
        .. Int32(0, Big),                                                // TransitionType
        .. UInt32(4, Big),                                               // TransitionFlags
        .. UInt32(0xD1, Big),                                            // DestinationCameraId
        .. Single(2, Big),                                               // Time
        .. Single(1.5f, Big),                                            // Acceleration
        .. Single(0.5f, Big),                                            // Deceleration
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<CameraTransitionTimeDynamicAsset>(
            Read([.. Prefix(DynamicKind.CameraTransitionTime, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(1u, asset.Physical.TransitionVersion);
        Assert.Equal(0, asset.Physical.TransitionType);
        Assert.Equal(4u, asset.Physical.TransitionFlags);
        Assert.Equal(new AssetId(0xD1), asset.DestinationCameraId);
        Assert.Equal(2f, asset.Physical.Time);
        Assert.Equal(1.5f, asset.Physical.Acceleration);
        Assert.Equal(0.5f, asset.Physical.Deceleration);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CameraTransitionTime, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void New_WritesTransitionVersionOne() =>
        Assert.Equal(1u, new CameraTransitionTimeDynamicAsset().Physical.TransitionVersion);

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.CameraTransitionTime, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
