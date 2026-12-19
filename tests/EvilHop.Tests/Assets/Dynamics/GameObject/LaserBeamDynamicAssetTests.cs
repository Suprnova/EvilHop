using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Assets.LaserBeamDynamicAsset;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class LaserBeamDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Pulse() =>
        [.. Single(2, Big), .. Single(0.5f, Big), .. Single(1, Big), .. Single(0.25f, Big), .. Single(0.75f, Big)];

    private static byte[] Body(bool revised, byte colorAnimType = 1, byte[]? colorAnim = null) =>
    [
        .. UInt32(0x210, Big),                                           // BeamFlags
        .. UInt32(0xD1, Big),                                            // AttachToId
        .. UInt32(0xD2, Big),                                            // TargetId
        .. UInt32(0xD3, Big),                                            // OriginEmitterId
        .. UInt32(0xD4, Big),                                            // StrikeEmitterId
        .. Single(1, Big), .. Single(2, Big), .. Single(3, Big),          // Origin
        .. (revised ? [.. Single(4, Big), .. Single(5, Big), .. Single(6, Big)] : (byte[])[]), // TargetOffset
        .. Single(100, Big),                                             // Speed
        .. Single(0.5f, Big),                                            // SegmentDist
        .. Single(25, Big),                                              // Knockback
        0x02, 0x03, 0x04, colorAnimType,                                 // Movement, AttachBone, TargetBone, ColorAnimType
        0x02, 0x01, 0x00, 0x00,                                          // FadeInType, FadeOutType, padding
        .. Single(0.1f, Big),                                            // FadeInTime
        .. Single(0.2f, Big),                                            // FadeOutTime
        .. Single(10, Big),                                              // DamagePlayer
        .. (revised ? (byte[])[] : Single(20, Big)),                     // DamageNPC
        .. Single(30, Big),                                              // DamageOther
        .. UInt32(0xE1, Big),                                            // Beam.TextureId
        .. Single(0.25f, Big), .. Single(40, Big), .. Single(100, Big), .. Single(0.5f, Big), // Thickness, FadeDist, MaxDist, Taper
        0x03, 0x01, 0x00, 0x00,                                          // Volume, BlendMode, padding
        0xFF, 0x80, 0x80, 0x50,                                          // Color
        .. UInt32(0xE2, Big),                                            // Ribbon.TextureId
        .. Single(1, Big), .. Single(2, Big),                            // LifeTime, Scale
        0x01, 0x02, 0x03, 0x04,                                          // Orient, ResponseCurve, BlendMode, Glow
        .. (colorAnim ?? Pulse()),                                       // ColorAnimation
    ];

    public static TheoryData<GameVersion, short> Layouts => new()
    {
        { GameVersion.Incredibles, 2 },
        { GameVersion.ROTU, 4 },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, short version)
    {
        bool revised = version == 4;
        var asset = Assert.IsType<LaserBeamDynamicAsset>(Read([.. Prefix(DynamicKind.LaserBeam, 0, version), .. Body(revised)], ProfileFor(game)));

        Assert.Equal(0x210u, asset.Physical.BeamFlags);
        Assert.Equal(new AssetId(0xD1), asset.AttachToId);
        Assert.Equal(new AssetId(0xD2), asset.TargetId);
        Assert.Equal(new AssetId(0xD3), asset.Physical.OriginEmitterId);
        Assert.Equal(new AssetId(0xD4), asset.Physical.StrikeEmitterId);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Origin);
        Assert.Equal(revised ? new Vector3(4, 5, 6) : Vector3.Zero, asset.Physical.TargetOffset);
        Assert.Equal(100f, asset.Physical.Speed);
        Assert.Equal(0.5f, asset.Physical.SegmentDist);
        Assert.Equal(25f, asset.Physical.Knockback);
        Assert.Equal(2, asset.Physical.Movement);
        Assert.Equal(3, asset.Physical.AttachBone);
        Assert.Equal(4, asset.Physical.TargetBone);
        Assert.Equal(1, asset.Physical.ColorAnimType);
        Assert.Equal(2, asset.Physical.FadeInType);
        Assert.Equal(1, asset.Physical.FadeOutType);
        Assert.Equal(0.1f, asset.Physical.FadeInTime);
        Assert.Equal(0.2f, asset.Physical.FadeOutTime);
        Assert.Equal(10f, asset.Physical.DamagePlayer);
        Assert.Equal(revised ? 0 : 20f, asset.Physical.DamageNPC);
        Assert.Equal(30f, asset.Physical.DamageOther);
        Assert.Equal(new AssetId(0xE1), asset.Beam.TextureId);
        Assert.Equal(0.25f, asset.Beam.Thickness);
        Assert.Equal(40f, asset.Beam.FadeDist);
        Assert.Equal(100f, asset.Beam.MaxDist);
        Assert.Equal(0.5f, asset.Beam.Taper);
        Assert.Equal(3, asset.Beam.Volume);
        Assert.Equal(1, asset.Beam.BlendMode);
        Assert.Equal(new Rgba(1, 0x80 / 255f, 0x80 / 255f, 0x50 / 255f), asset.Beam.Color);
        Assert.Equal(new AssetId(0xE2), asset.Ribbon.TextureId);
        Assert.Equal(1f, asset.Ribbon.LifeTime);
        Assert.Equal(2f, asset.Ribbon.Scale);
        Assert.Equal(1, asset.Ribbon.Orient);
        Assert.Equal(2, asset.Ribbon.ResponseCurve);
        Assert.Equal(3, asset.Ribbon.BlendMode);
        Assert.Equal(4, asset.Ribbon.Glow);
        var pulse = Assert.IsType<ColorAnimationData.Pulse>(asset.ColorAnimation);
        Assert.Equal(2f, pulse.Frequency);
        Assert.Equal(0.5f, pulse.IntensityMin);
        Assert.Equal(1f, pulse.IntensityMax);
        Assert.Equal(0.25f, pulse.GlowMin);
        Assert.Equal(0.75f, pulse.GlowMax);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_NoColorAnimation_ReadsNone()
    {
        var asset = (LaserBeamDynamicAsset)Read([.. Prefix(DynamicKind.LaserBeam, 0, 4), .. Body(true, 0, new byte[20])], ProfileFor(GameVersion.ROTU));

        Assert.IsType<ColorAnimationData.None>(asset.ColorAnimation);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_Flicker_ReadsItsWord()
    {
        byte[] flicker = [.. Single(3, Big), .. new byte[16]];

        var asset = (LaserBeamDynamicAsset)Read([.. Prefix(DynamicKind.LaserBeam, 0, 2), .. Body(false, 2, flicker)], ProfileFor(GameVersion.Incredibles));

        Assert.Equal(3f, Assert.IsType<ColorAnimationData.Flicker>(asset.ColorAnimation).Dummy);
    }

    [Fact]
    public void Read_UnknownColorAnimType_Throws() =>
        Assert.Throws<InvalidDataException>(() => Read([.. Prefix(DynamicKind.LaserBeam, 0, 2), .. Body(false, 3)], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.LaserBeam, 0, 4), .. Body(true)], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.LaserBeam, 1, version), .. Body(version == 4), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void ColorAnimType_FollowsColorAnimation()
    {
        var asset = new LaserBeamDynamicAsset { ColorAnimation = new ColorAnimationData.Flicker() };

        Assert.Equal(2, asset.Physical.ColorAnimType);
    }

    [Fact]
    public void Write_ByVersion_WritesItsLayout()
    {
        var asset = new LaserBeamDynamicAsset();
        var profile = ProfileFor(GameVersion.ROTU);

        Assert.Equal(16 + 136, Write(asset, profile).Length);
        asset.Physical.Version = 4;
        Assert.Equal(16 + 144, Write(asset, profile).Length);
    }
}
