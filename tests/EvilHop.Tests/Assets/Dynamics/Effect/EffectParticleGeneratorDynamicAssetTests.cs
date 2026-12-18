using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Assets.EffectParticleGeneratorDynamicAsset;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectParticleGeneratorDynamicAssetTests
{
    private static bool HasLateFields(GameVersion game) => game is GameVersion.ROTU or GameVersion.Ratatouille;

    /// <summary>
    /// A whole region: an entity attachment, spiral motion, a circle volume and earth dust settings, each block padded.
    /// </summary>
    private static byte[] Body(GameVersion game, Endianness order, byte systemType = 6, byte padding = 0) =>
    [
        0xDC, 0x03, 0x80, 0x03,                                                          // flags bytes
        .. Single(30, order),                                                            // Rate
        .. UInt32(0xD1, order),                                                          // TextureId
        .. (HasLateFields(game) ? Single(50, order) : []),                               // EmitDistance
        0x01, 0x01, 0x02, systemType,                                                    // types
        .. Single(-12.5f, order), .. Single(4.25f, order), .. Single(88f, order),        // Location
        .. Single(90, order), .. Single(-45, order), .. Single(0, order),                // Yaw, Pitch, Roll
        // attach: entity
        .. UInt32(0xD2, order), 0x05, padding, padding, padding, .. new byte[8],
        // motion: spiral
        0x01, 0x08, padding, padding,
        .. Single(1, order), .. Single(2, order), .. Single(3, order), .. Single(0.5f, order),
        // volume: circle
        .. Single(6, order), .. Single(1.5f, order), .. (HasLateFields(game) ? Single(2, order) : new byte[4]),
        // settings: earth dust
        .. Single(-9.8f, order), .. Single(0.25f, order), .. Single(1.5f, order), .. Single(2, order),
        .. Single(3, order), .. Single(1, order), .. Single(0, order), .. UInt32(0xD3, order),
        .. Single(5, order), .. Single(0.75f, order), .. Single(0.125f, order), .. new byte[32],
    ];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.ROTU, Platform.Xbox },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;

        var asset = Assert.IsType<EffectParticleGeneratorDynamicAsset>(
            Read([.. Prefix(DynamicKind.EffectParticleGenerator, 0, 1, order), .. Body(game, order)], profile));

        Assert.Equal(0xDC, asset.Physical.GeneratorFlags);
        Assert.Equal(0x03, asset.Physical.AttachFlags);
        Assert.Equal(0x80, asset.Physical.MotionFlags);
        Assert.Equal(0x03, asset.Physical.VolumeFlags);
        Assert.Equal(30f, asset.Physical.Rate);
        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Equal(HasLateFields(game) ? 50f : 0f, asset.Physical.EmitDistance);
        Assert.Equal(new Vector3(-12.5f, 4.25f, 88f), asset.Physical.Location);
        Assert.Equal(90f, asset.Physical.Yaw);
        Assert.Equal(-45f, asset.Physical.Pitch);
        Assert.Equal(0f, asset.Physical.Roll);

        var attach = Assert.IsType<AttachData.Entity>(asset.Attach);
        Assert.Equal(new AssetId(0xD2), attach.EntityId);
        Assert.Equal(5, attach.Bone);

        var motion = Assert.IsType<MotionData.Spiral>(asset.Motion);
        Assert.Equal(1, motion.SpiralFlags);
        Assert.Equal(8, motion.Points);
        Assert.Equal(1f, motion.RadiusInner);
        Assert.Equal(2f, motion.RadiusOuter);
        Assert.Equal(3f, motion.Duration);
        Assert.Equal(0.5f, motion.Frequency);

        var volume = Assert.IsType<VolumeData.Circle>(asset.Volume);
        Assert.Equal(6f, volume.Radius);
        Assert.Equal(1.5f, volume.ArcLength);
        Assert.Equal(HasLateFields(game) ? 2f : 0f, volume.Height);

        var settings = Assert.IsType<SystemSettings.EarthDust>(asset.Settings);
        Assert.Equal(-9.8f, settings.Gravity);
        Assert.Equal(0.25f, settings.Drift);
        Assert.Equal(1.5f, settings.Size);
        Assert.Equal(2f, settings.RotationSpeed);
        Assert.Equal(3f, settings.Lifetime);
        Assert.Equal(1f, settings.BirthAlpha);
        Assert.Equal(0f, settings.DeathAlpha);
        Assert.Equal(new AssetId(0xD3), settings.ShrapnelId);
        Assert.Equal(5f, settings.ShrapnelEmitRate);
        Assert.Equal(0.75f, settings.InitialDownVelocity);
        Assert.Equal(0.125f, settings.RandomVelocity);

        Assert.Equal(0x01, asset.Physical.AttachType);
        Assert.Equal(0x01, asset.Physical.MotionType);
        Assert.Equal(0x02, asset.Physical.VolumeType);
        Assert.Equal(0x06, asset.Physical.SystemType);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;
        byte[] data = [.. Prefix(DynamicKind.EffectParticleGenerator, 1, 1, order), .. Body(game, order), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77, order)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0xCD)]
    public void ReadAndWrite_NonZeroPadding_WritesZeroPadding(byte padding)
    {
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();
        var asset = Read([.. Prefix(DynamicKind.EffectParticleGenerator, 0, 1), .. Body(GameVersion.ROTU, Endianness.Big, padding: padding)], profile);

        Assert.Equal([.. Prefix(DynamicKind.EffectParticleGenerator, 0, 1), .. Body(GameVersion.ROTU, Endianness.Big)], Write(asset, profile));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(0xFF)]
    public void Read_UnknownSystemType_Throws(byte systemType)
    {
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();
        byte[] data = [.. Prefix(DynamicKind.EffectParticleGenerator, 0, 1), .. Body(GameVersion.ROTU, Endianness.Big, systemType)];

        Assert.Throws<InvalidDataException>(() => Read(data, profile));
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read(
            [.. Prefix(DynamicKind.EffectParticleGenerator, 0, 2), .. Body(GameVersion.TSSM, Endianness.Big)], GameCubeProfile));

    public static TheoryData<AttachData, MotionData, VolumeData, SystemSettings> Kinds => new()
    {
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Point(), new SystemSettings.Dummy() },
        { new AttachData.EntityTag { EntityId = new AssetId(0xD4), Tag = new(1, 2, 3) }, new MotionData.None(),
            new VolumeData.Sphere { Radius = 4 }, new SystemSettings.Waterfall { WaterfallFlags = 1, WidthMin = 2, Color = new(1, 0, 1, 1), KillYOffset = -3 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Line { LineFlags = 1, Radius = 2, Length = 3 },
            new SystemSettings.WaterfallMist { LifeMin = 1, RotationVelocityMax = 2, Color = new(0, 1, 0, 1) } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Model { ModelFlags = 1, Exclude = 2, Expand = 3 },
            new SystemSettings.WaterfallSplash { VelocityPitchMin = 1, Gravity = -9, KillYOffset = 2 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Box { Dimensions = new(4, 5, 6) },
            new SystemSettings.Snow { Gravity = -1, MaxRotationSpeed = 7 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Point(), new SystemSettings.Rain { DropWidth = 0.5f, DropLength = 4 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Point(), new SystemSettings.Pop { OutVelocity = 3, MaxAlpha = 1 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Point(),
            new SystemSettings.BurrowKickup { InitialUpVelocity = 2, ShrapnelId = new AssetId(0xD5), RandomVelocity = 1 } },
        { new AttachData.Fixed(), new MotionData.None(), new VolumeData.Point(),
            new SystemSettings.Puffer { MinTimeOn = 1, MaxTimeOff = 4, ShrapnelId = new AssetId(0xD6), RandomVelocity = 2 } },
    };

    [Theory]
    [MemberData(nameof(Kinds))]
    public void WriteAndRead_EveryKind_ReadsBackTheSameKindAndBytes(AttachData attach, MotionData motion, VolumeData volume, SystemSettings settings)
    {
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();
        var asset = new EffectParticleGeneratorDynamicAsset { Attach = attach, Motion = motion, Volume = volume, Settings = settings };

        byte[] data = Write(asset, profile);
        var read = Assert.IsType<EffectParticleGeneratorDynamicAsset>(Read(data, profile));

        Assert.Equal(16 + 168, data.Length);
        Assert.IsType(attach.GetType(), read.Attach);
        Assert.IsType(motion.GetType(), read.Motion);
        Assert.IsType(volume.GetType(), read.Volume);
        Assert.IsType(settings.GetType(), read.Settings);
        Assert.Equal(data, Write(read, profile));
    }

    [Fact]
    public void PhysicalSystemType_AfterSettingsChange_FollowsTheNewKind()
    {
        var asset = new EffectParticleGeneratorDynamicAsset();

        asset.Settings = new SystemSettings.Puffer();

        Assert.Equal(9, asset.Physical.SystemType);
    }

    [Fact]
    public void PhysicalVolumeType_Overridden_WritesTheOverride()
    {
        var profile = TSSMSerializer.DefaultProfile.OnGameCube();
        var asset = new EffectParticleGeneratorDynamicAsset { Volume = new VolumeData.Sphere() };

        asset.Physical.VolumeType = 0x0B;

        Assert.Equal(0x0B, Write(asset, profile)[16 + 14]);
    }
}
