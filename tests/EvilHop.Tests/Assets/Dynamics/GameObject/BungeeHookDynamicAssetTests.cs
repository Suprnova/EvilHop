using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class BungeeHookDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // EntityId
        .. Single(1, Big), .. Single(2, Big), .. Single(3, Big), // Center
        .. Single(4, Big),                                               // AttachDistance
        .. Single(5, Big),                                               // AttachTravelTime
        .. Single(6, Big),                                               // DetachDistance
        .. Single(7, Big),                                               // DetachFreeFallTime
        .. Single(8, Big),                                               // DetachAcceleration
        .. Single(9, Big),                                               // TurnUnused1
        .. Single(10, Big),                                              // TurnUnused2
        .. Single(11, Big),                                              // VerticalFrequency
        .. Single(12, Big),                                              // VerticalGravity
        .. Single(13, Big),                                              // VerticalDive
        .. Single(14, Big),                                              // VerticalMinDistance
        .. Single(15, Big),                                              // VerticalMaxDistance
        .. Single(16, Big),                                              // VerticalDamp
        .. Single(17, Big),                                              // HorizontalMaxDistance
        .. Single(18, Big),                                              // CameraRestDistance
        .. Single(19, Big),                                              // CameraViewAngle
        .. Single(20, Big),                                              // CameraOffset
        .. Single(21, Big),                                              // CameraOffsetDirection
        .. Single(22, Big),                                              // CameraTurnSpeed
        .. Single(23, Big),                                              // CameraVelocityScale
        .. Single(24, Big),                                              // CameraRollSpeed
        .. Single(25, Big), .. Single(26, Big), .. Single(27, Big), // CameraUnused1
        .. Single(28, Big),                                              // CollisionHitLoss
        .. Single(29, Big),                                              // CollisionDamageVelocity
        .. Single(30, Big),                                              // CollisionHitVelocity
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.BFBB, GameVersion.TSSM];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<BungeeHookDynamicAsset>(Read([.. Prefix(DynamicKind.BungeeHook, 0, 13), .. Body()], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.EntityId);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Center);
        Assert.Equal(4f, asset.Physical.AttachDistance);
        Assert.Equal(5f, asset.Physical.AttachTravelTime);
        Assert.Equal(6f, asset.Physical.DetachDistance);
        Assert.Equal(7f, asset.Physical.DetachFreeFallTime);
        Assert.Equal(8f, asset.Physical.DetachAcceleration);
        Assert.Equal(9f, asset.Physical.TurnUnused1);
        Assert.Equal(10f, asset.Physical.TurnUnused2);
        Assert.Equal(11f, asset.Physical.VerticalFrequency);
        Assert.Equal(12f, asset.Physical.VerticalGravity);
        Assert.Equal(13f, asset.Physical.VerticalDive);
        Assert.Equal(14f, asset.Physical.VerticalMinDistance);
        Assert.Equal(15f, asset.Physical.VerticalMaxDistance);
        Assert.Equal(16f, asset.Physical.VerticalDamp);
        Assert.Equal(17f, asset.Physical.HorizontalMaxDistance);
        Assert.Equal(18f, asset.Physical.CameraRestDistance);
        Assert.Equal(19f, asset.Physical.CameraViewAngle);
        Assert.Equal(20f, asset.Physical.CameraOffset);
        Assert.Equal(21f, asset.Physical.CameraOffsetDirection);
        Assert.Equal(22f, asset.Physical.CameraTurnSpeed);
        Assert.Equal(23f, asset.Physical.CameraVelocityScale);
        Assert.Equal(24f, asset.Physical.CameraRollSpeed);
        Assert.Equal(new Vector3(25, 26, 27), asset.Physical.CameraUnused1);
        Assert.Equal(28f, asset.Physical.CollisionHitLoss);
        Assert.Equal(29f, asset.Physical.CollisionDamageVelocity);
        Assert.Equal(30f, asset.Physical.CollisionHitVelocity);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.BungeeHook, 0, 13), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.BungeeHook, 1, 13), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
