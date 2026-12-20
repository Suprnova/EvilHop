using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class TurretDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // BaseObjectId
        .. UInt32(0xD2, Big),                                            // GunObjectId
        .. Single(180, Big),                                             // YawRange
        .. Single(80, Big),                                              // YawSpeed
        .. Single(45, Big),                                              // PitchRange
        .. Single(70, Big),                                              // PitchSpeed
        .. Single(0.1f, Big),                                            // RecoveryTime
        .. Single(0.5f, Big),                                            // OverheatFraction
        .. Single(2, Big),                                               // CoolingSpeed
        .. Single(200, Big),                                             // OverheatTime
        .. Int16(25, Big),                                               // HitPoints
        .. UInt16(100, Big),                                             // Damage
        .. Single(0.2f, Big), .. Single(2.25f, Big), .. Single(-1.1f, Big), // CameraOffset
        .. UInt32(0xD3, Big),                                            // FinalPointerId
        0xFF, 0x00, 0x00, 0xFF,                                          // LaserColor
        .. Single(1, Big), .. Single(1.75f, Big), .. Single(2, Big),     // Offset0
        .. Single(-1, Big), .. Single(1.75f, Big), .. Single(3, Big),    // Offset1
        .. Single(5, Big),                                               // LaserLength
        .. Single(0.25f, Big),                                           // LaserThickness
        .. Single(50, Big),                                              // LaserSpeed
        .. UInt32(0xD4, Big),                                            // LaserSoundGroupId
        .. UInt32(0xD5, Big),                                            // TargetTextureId
        .. Single(64, Big), .. Single(32, Big),                          // TargetTextureSize
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<TurretDynamicAsset>(Read([.. Prefix(DynamicKind.Turret, 0, 7), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new AssetId(0xD1), asset.BaseObjectId);
        Assert.Equal(new AssetId(0xD2), asset.GunObjectId);
        Assert.Equal(180f, asset.Physical.YawRange);
        Assert.Equal(80f, asset.Physical.YawSpeed);
        Assert.Equal(45f, asset.Physical.PitchRange);
        Assert.Equal(70f, asset.Physical.PitchSpeed);
        Assert.Equal(0.1f, asset.Physical.RecoveryTime);
        Assert.Equal(0.5f, asset.Physical.OverheatFraction);
        Assert.Equal(2f, asset.Physical.CoolingSpeed);
        Assert.Equal(200f, asset.Physical.OverheatTime);
        Assert.Equal(25, asset.Physical.HitPoints);
        Assert.Equal(100, asset.Physical.Damage);
        Assert.Equal(new Vector3(0.2f, 2.25f, -1.1f), asset.Physical.CameraOffset);
        Assert.Equal(new AssetId(0xD3), asset.FinalPointerId);
        Assert.Equal(new Vector3(1, 1.75f, 2), asset.Physical.Offset0);
        Assert.Equal(new Vector3(-1, 1.75f, 3), asset.Physical.Offset1);
        Assert.Equal(5f, asset.Physical.LaserLength);
        Assert.Equal(0.25f, asset.Physical.LaserThickness);
        Assert.Equal(50f, asset.Physical.LaserSpeed);
        Assert.Equal(new AssetId(0xD4), asset.LaserSoundGroupId);
        Assert.Equal(new AssetId(0xD5), asset.TargetTextureId);
        Assert.Equal(new Vector2(64, 32), asset.Physical.TargetTextureSize);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.Turret, 0, 7), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.Turret, 1, 7), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
