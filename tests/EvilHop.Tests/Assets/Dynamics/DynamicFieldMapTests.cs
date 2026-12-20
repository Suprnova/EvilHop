using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;

namespace EvilHop.Tests.Serialization;

/// <summary>
/// Field maps of typed dynamics in a saved archive, one archive per game holding every kind typed for it.
/// </summary>
public class DynamicFieldMapTests
{
    private static IEnumerable<DynamicAsset> KindsOf(GameVersion game)
    {
        var vent = new VentDynamicAsset { VentTypeId = new AssetId(0xD1) };
        vent.Physical.Location = new(1, 2, 3);
        vent.Physical.Direction = new(4, 5, 6);
        vent.Physical.LowerLeft = new(-1, -2, -3);
        vent.Physical.UpperRight = new(7, 8, 9);
        vent.Physical.BoulderInfluence = 0.5f;
        vent.Physical.VentFlags = 2;
        vent.Physical.IdleTime = 10;
        vent.Physical.WarnTime = 1.5f;
        vent.Physical.DamageTime = 2.5f;
        if (game != GameVersion.TSSM) vent.Physical.DamagePoints = 1000;

        var pickup = new INPickupDynamicAsset();
        pickup.Physical.TypeHash = 0x66BFB803;
        pickup.Physical.Position = new(-174.5f, 20.25f, 31.5f);

        switch (game)
        {
            case GameVersion.TSSM:
                yield return vent;
                break;
            case GameVersion.Incredibles:
                yield return pickup;
                var preset = new CameraPresetDynamicAsset { CheckpointId = new AssetId(0xD2) };
                preset.Physical.PresetFlags = 7;
                preset.Physical.Location = new(55.25f, -2.75f, 60.5f);
                preset.Physical.Yaw = 2.5f;
                preset.Physical.Pitch = 0.375f;
                preset.Physical.Roll = -0.125f;
                yield return preset;
                break;
            case GameVersion.ROTU:
                yield return vent;
                yield return pickup;
                var freezable = new FreezableObjectDynamicAsset
                {
                    ShrapnelId = new AssetId(0xD3),
                    KilledTargetId = new AssetId(0xD4),
                    DriverId = new AssetId(0xD5),
                };
                freezable.Physical.Position = new(20.5f, -1.25f, 62f);
                freezable.Physical.ModelId = new AssetId(0xD6);
                freezable.Physical.FreezeFlags = 1;
                freezable.Physical.TimeToFreeze = 4;
                freezable.Physical.IceScaleMin = 0.5f;
                yield return freezable;
                var lever = new InteractionSwitchLeverDynamicAsset
                {
                    TriggerId = new AssetId(0xD7),
                    LightId = new AssetId(0xD8),
                    SparkOffId = new AssetId(0xD9),
                    SparkOnId = new AssetId(0xDA),
                };
                lever.Physical.InitiallyActive = 1;
                lever.Physical.Position = new(8.5f, 17.25f, 31.75f);
                lever.Physical.Yaw = 1.5f;
                lever.Physical.ModelId = new AssetId(0xDB);
                lever.Physical.OffIdleAnimation = 0x1C8A2904;
                lever.Physical.OnIdleAnimation = 0xF7815B53;
                lever.Physical.SwitchOffAnimation = 0x6B126904;
                lever.Physical.SwitchOnAnimation = 0x92DA7FA3;
                lever.Physical.InitiallyOn = 1;
                yield return lever;
                var pointer = new InterestPointerDynamicAsset();
                pointer.Physical.Position = new(123.5f, -1.75f, 48.5f);
                pointer.Physical.Yaw = 230;
                pointer.Physical.Pitch = 15;
                pointer.Physical.Roll = -5;
                pointer.Physical.InterestType = 1;
                yield return pointer;
                break;
            case GameVersion.Ratatouille:
                yield return vent;
                yield return pickup;
                var springboard = new ContextObjectSpringboardDynamicAsset();
                springboard.Physical.Position = new(38.5f, 14.75f, 33.25f);
                springboard.Physical.Yaw = 3.125f;
                springboard.Physical.Roll = 6;
                springboard.Physical.ModelId = new AssetId(0xB39AC50E);
                springboard.Physical.Adjustment = 0.25f;
                springboard.Physical.Top = 1;
                springboard.Physical.SpringboardType = 2;
                springboard.Physical.Size = 2;
                yield return springboard;
                break;
        }
    }

    private static IEnumerable<DynamicAsset> EffectsOf(GameVersion game)
    {
        var lightning = new EffectLightningDynamicAsset
        {
            MainTextureId = new AssetId(0xE1),
            BranchTextureId = new AssetId(0xE2),
            SoundId = new AssetId(0xE3),
            SoundHit1Id = new AssetId(0xE4),
            SoundHit2Id = new AssetId(0xE5),
            FollowStartId = new AssetId(0xE6),
            FollowEndId = new AssetId(0xE7),
        };
        lightning.Physical.StartPosition = new(-131.75f, 11.5f, -45.5f);
        lightning.Physical.EndPosition = new(-138.25f, 10.5f, -41.75f);
        lightning.Physical.Color = new(1, 0.8f, 0.8f, 1);
        lightning.Physical.Thickness = 1.5f;
        lightning.Physical.BranchSpeed = 0.25f;
        lightning.Physical.Damage = 10;
        lightning.Physical.KnockBackSpeed = 10;
        lightning.Physical.CollisionEnabled = 1;
        yield return lightning;

        var smoke = new EffectSmokeEmitterDynamicAsset { AttachToId = new AssetId(0xE8), TextureId = new AssetId(0xE9) };
        smoke.Physical.EmitterFlags = 1;
        smoke.Physical.Location = new(-160.25f, 2.5f, 44.5f);
        smoke.Physical.Direction = new(0, 1.5f, 0);
        smoke.Physical.Scale = new(1, 2, 3);
        smoke.Physical.TextureRows = 2;
        smoke.Physical.TextureColumns = 4;
        smoke.Physical.Rate = 30;
        smoke.Physical.LifeMin = 2;
        smoke.Physical.LifeMax = 4;
        smoke.Physical.SizeMin = 0.5f;
        smoke.Physical.SizeMax = 1.5f;
        smoke.Physical.VelocityMin = 2;
        smoke.Physical.VelocityMax = 3;
        smoke.Physical.Growth = 2.5f;
        smoke.Physical.VelocityDirection = new(0, 1, 0);
        smoke.Physical.VelocityDirectionVary = 0.25f;
        smoke.Physical.Wind = 1.5f;
        smoke.Physical.ColorBirth = new(1, 1, 1, 0.8f);
        smoke.Physical.ColorDeath = new(0, 1, 1, 1);
        yield return smoke;

        var generator = new EffectParticleGeneratorDynamicAsset
        {
            TextureId = new AssetId(0xEE),
            Attach = new EffectParticleGeneratorDynamicAsset.AttachData.Entity { EntityId = new AssetId(0xEF), Bone = 5 },
            Motion = new EffectParticleGeneratorDynamicAsset.MotionData.Spiral
            {
                SpiralFlags = 1,
                Points = 8,
                RadiusInner = 1,
                RadiusOuter = 2,
                Duration = 3,
                Frequency = 0.5f,
            },
            Volume = new EffectParticleGeneratorDynamicAsset.VolumeData.Circle
            {
                Radius = 6,
                ArcLength = 1.5f,
                Height = game is GameVersion.ROTU or GameVersion.Ratatouille ? 2 : 0,
            },
            Settings = new EffectParticleGeneratorDynamicAsset.SystemSettings.Puffer
            {
                MinTimeOn = 1,
                MaxTimeOn = 2,
                MinTimeOff = 3,
                MaxTimeOff = 4,
                Gravity = -9.5f,
                Size = 1.5f,
                RotationSpeed = 2.5f,
                Lifetime = 3.5f,
                MaxAlpha = 1,
                InitialUpVelocity = 4.5f,
                RandomOutVelocity = 5.5f,
                ShrapnelId = new AssetId(0xF0),
                ShrapnelEmitRate = 6.5f,
                InitialDownVelocity = 7.5f,
                RandomVelocity = 8.5f,
            },
        };
        generator.Physical.GeneratorFlags = 0xDC;
        generator.Physical.AttachFlags = 3;
        generator.Physical.MotionFlags = 0x80;
        generator.Physical.VolumeFlags = 3;
        generator.Physical.Rate = 30;
        if (game is GameVersion.ROTU or GameVersion.Ratatouille) generator.Physical.EmitDistance = 50;
        generator.Physical.Location = new(-12.5f, 4.25f, 88f);
        generator.Physical.Yaw = 90;
        generator.Physical.Pitch = -45;
        generator.Physical.Roll = 10;
        yield return generator;

        if (game is GameVersion.TSSM or GameVersion.Incredibles or GameVersion.ROTU)
        {
            var rumble = new EffectRumbleSphericalEmitterDynamicAsset { EffectId = new AssetId(0xEA) };
            rumble.Physical.Radius = 15;
            rumble.Physical.Position = new(32.5f, -26.5f, 221.75f);
            rumble.Physical.OnlyRumbleOnY = 1;
            rumble.Physical.FallOff = 1;
            rumble.Physical.OnlyOnFloor = 1;
            yield return rumble;
        }

        if (game is GameVersion.Incredibles)
        {
            var flamethrower = new EffectFlamethrowerDynamicAsset();
            flamethrower.Physical.Position = new(44.5f, 17f, -122.25f);
            flamethrower.Physical.Rotation = new(90, -2, 0);
            flamethrower.Physical.Visible = 1;
            flamethrower.Physical.OnLength = 7;
            flamethrower.Physical.OffLength = 1;
            flamethrower.Physical.Color = new(1, 0.5f, 0.25f, 1);
            flamethrower.Physical.Damage = 20;
            flamethrower.Physical.Knockback = 10;
            flamethrower.Physical.DamageRadius = 0.5f;
            yield return flamethrower;
        }

        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            var light = new EffectLightDynamicAsset
            {
                LightEffectId = new AssetId(0xEB),
                AttachId = new AssetId(0xEC),
                LightCardId = new AssetId(0xED),
            };
            light.Physical.LightType = EffectLightDynamicAsset.LightKind.Point;
            light.Physical.LightEffectSpeed = 1.3f;
            light.Physical.LightFlags = 0x1F;
            light.Physical.LightColor = new(1, 0.5f, 0.25f, 1);
            light.Physical.Center = new(57.5f, -5.5f, 18.25f);
            light.Physical.Radius = 40;
            light.Physical.LightCardScale = 2;
            yield return light;
        }

        if (game is GameVersion.ROTU)
        {
            var warp = new EffectScreenWarpDynamicAsset();
            warp.Physical.EffectType = 2;
            warp.Physical.WarpFlags = 1;
            warp.Physical.Position = new(299.75f, 128f, -92.5f);
            warp.Physical.Radius = 25;
            warp.Physical.Duration = 1.5f;
            warp.Physical.RepeatDelay = 3;
            warp.Physical.Intensity = 0.5f;
            warp.Physical.Frequency = 4;
            warp.Physical.TriggerDistance = 200;
            yield return warp;
        }
    }

    private static IEnumerable<DynamicAsset> UIOf(GameVersion game)
    {
        var controller = new UIControllerDynamicAsset();
        UITestHelpers.SetUI(controller);
        yield return controller;

        var text = new UITextDynamicAsset { TextId = new AssetId(0xF1) };
        UITestHelpers.SetUI(text);
        text.Physical.Font = 1;
        text.Physical.FontSizeW = 0x12;
        text.Physical.FontSizeH = 0x14;
        text.Physical.JustifyY = 0xBD;
        text.Physical.TextFlags = 3;
        text.Physical.ShadowColor = new(0, 0, 0, 1);
        text.Physical.ShadowOffset = new(2, -2);
        text.Physical.TextScale = new(1, 1.5f);
        yield return text;

        var image = new UIImageDynamicAsset { TextureId = new AssetId(0xF2) };
        UITestHelpers.SetUI(image);
        image.Physical.UV2 = new(1, 0.25f);
        image.Physical.Rotation = 90;
        image.Physical.ImageFlags = 5;
        image.Physical.AddressModeU = 1;
        image.Physical.Color1 = new(1, 1, 1, 1);
        if (game != GameVersion.TSSM) image.Physical.ForceAlphaWrite = 1;
        yield return image;

        var box = new UIBoxDynamicAsset();
        UITestHelpers.SetUI(box);
        foreach (var (part, i) in box.Parts.Select((part, i) => (part, i)))
        {
            part.TextureId = new AssetId(0xF3 + (uint)i);
            part.Color = new(1, 1, 1, 1);
            part.UV3 = new(0.3125f, 1);
            part.Rotation = i * 90;
            part.Enabled = 1;
        }
        box.Physical.BorderWidth = 4;
        box.Physical.CenterHeightPerUV = 0.5f;
        box.Physical.ScaleHSide = 1;
        box.Physical.StretchUVsOnMotionScale = 1;
        box.Physical.ForceAlphaWrite = 1;
        yield return box;

        if (game is GameVersion.TSSM or GameVersion.ROTU)
        {
            var model = new UIModelDynamicAsset();
            UITestHelpers.SetUI(model);
            model.Physical.ModelId = new AssetId(0xFC);
            model.Physical.AnimListId = new AssetId(0xFD);
            yield return model;
        }

        if (game is not GameVersion.TSSM)
        {
            var userString = new UITextUserStringDynamicAsset { TextId = new AssetId(0xFE), HardMaxChars = 0x20, SoftMaxChars = 0x10 };
            UITestHelpers.SetUI(userString);
            yield return userString;
        }
    }

    private static IEnumerable<DynamicAsset> GroupTwoOf(GameVersion game)
    {
        var flame = new FlameEmitterDynamicAsset();
        flame.Physical.EmitterFlags = 2;
        flame.Physical.Location = new(1, 2, 3);
        flame.Physical.Direction = new(0, 1, 0);
        flame.Physical.Scale = new(2, 3.5f, 1);
        flame.Physical.HeatRandom = 0.1f;
        flame.Physical.Damage = 15;
        flame.Physical.Knockback = 10;
        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            flame.Physical.Version = 5;
            flame.Physical.DamageBoxHeightRatio = 0.33f;
            flame.DriverId = new AssetId(0xA2);
        }
        if (game != GameVersion.TSSM) flame.SoundId = new AssetId(0xA1);
        yield return flame;

        if (game is GameVersion.Incredibles or GameVersion.ROTU)
        {
            var laser = new LaserBeamDynamicAsset
            {
                AttachToId = new AssetId(0xA3),
                TargetId = new AssetId(0xA4),
                Beam = new() { TextureId = new AssetId(0xA5), Thickness = 0.25f, MaxDist = 100, Volume = 3, Color = new(1, 1, 1, 1) },
                Ribbon = new() { TextureId = new AssetId(0xA6), LifeTime = 1, Glow = 4 },
                ColorAnimation = new LaserBeamDynamicAsset.ColorAnimationData.Pulse { Frequency = 2, GlowMax = 0.75f },
            };
            laser.Physical.BeamFlags = 0x210;
            laser.Physical.Origin = new(1, 2, 3);
            laser.Physical.Speed = 100;
            laser.Physical.Movement = 2;
            laser.Physical.FadeInType = 2;
            laser.Physical.FadeInTime = 0.1f;
            laser.Physical.DamagePlayer = 10;
            laser.Physical.DamageOther = 30;
            if (game == GameVersion.ROTU)
            {
                laser.Physical.Version = 4;
                laser.Physical.TargetOffset = new(4, 5, 6);
            }
            else
            {
                laser.Physical.DamageNPC = 20;
            }
            yield return laser;
        }

        if (game == GameVersion.ROTU)
            yield return new AudioConversationDynamicAsset { SoundGroupId = new AssetId(0xA7) };
    }

    private static IEnumerable<DynamicAsset> GroupThreeOf(GameVersion game)
    {
        var rumble = new EffectRumbleDynamicAsset();
        rumble.Physical.Time = 0.5f;
        rumble.Physical.Intensity = 0.3f;
        rumble.Physical.RumbleId = 2;
        rumble.Physical.Priority = 0x80;
        rumble.Physical.RumbleType = 3;
        rumble.Physical.RumbleInPause = 1;
        rumble.Physical.Param1 = 1;
        rumble.Physical.ShakeMagnitude = 0.1f;
        rumble.Physical.ShakeY = 1;
        yield return rumble;

        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            var transition = new CameraTransitionTimeDynamicAsset { DestinationCameraId = new AssetId(0xB1) };
            transition.Physical.TransitionFlags = 4;
            transition.Physical.Time = 2;
            transition.Physical.Acceleration = 1.5f;
            transition.Physical.Deceleration = 0.5f;
            yield return transition;
        }

        if (game != GameVersion.Ratatouille)
        {
            var boulders = new BoulderGeneratorDynamicAsset { ObjectId = new AssetId(0xB2) };
            boulders.Physical.Offset = new(1, 2, 3);
            boulders.Physical.OffsetRand = 0.5f;
            boulders.Physical.InitialVelocity = new(0, -2, 5);
            boulders.Physical.VelocityAngleRand = 45;
            boulders.Physical.Rotation = new(0, 90, 0);
            boulders.Physical.GeneratorFlags = 1;
            yield return boulders;
        }

        var textBox = new TextBoxDynamicAsset
        {
            TextId = new AssetId(0xB3),
            Backdrop = new() { Type = 3, Color = new(0, 0, 0, 0.5f), TextureId = new AssetId(0xB4), BorderU = 0.2f },
        };
        textBox.Physical.Version = game is GameVersion.ROTU or GameVersion.Ratatouille ? (short)4 : (short)3;
        textBox.Physical.BoundsPosition = new(0.1f, 0.2f);
        textBox.Physical.BoundsSize = new(0.8f, 0.4f);
        textBox.Physical.AutoCenterOnScreen = 1;
        textBox.Physical.Font = 3;
        textBox.Physical.Size = new(0.03f, 0.05f);
        textBox.Physical.Color = new(1, 1, 1, 1);
        textBox.Physical.InsetLeft = 0.01f;
        textBox.Physical.YJustify = 2;
        textBox.Physical.Expand = 100;
        textBox.Physical.ShadowOffset = new(2, -2);
        yield return textBox;
    }

    private static IEnumerable<DynamicAsset> GroupFourOf(GameVersion game)
    {
        if (game != GameVersion.Ratatouille)
        {
            var spotlight = new EffectSpotlightDynamicAsset
            {
                AttachToId = new AssetId(0xC1),
                TargetId = new AssetId(0xC2),
                Flare = new() { TextureId = new AssetId(0xC3), Color = new(1, 1, 1, 1), SizeMin = 1, GlowMax = 20 },
            };
            spotlight.Physical.SpotlightFlags = 5;
            spotlight.Physical.AttachBone = 2;
            spotlight.Physical.Radius = 0.25f;
            spotlight.Physical.MaxDist = 20;
            spotlight.Physical.LightColor = new(1, 0, 0, 1);
            yield return spotlight;
        }

        if (game is GameVersion.Incredibles or GameVersion.ROTU)
        {
            var hangable = new HangableDynamicAsset { ObjectId = new AssetId(0xC4) };
            hangable.Physical.Pivot = new(0, 5, 0);
            hangable.Physical.HangHandle = new(0, -4.5f, 0);
            hangable.Physical.OnGravity = 30;
            hangable.Physical.MinArcDegrees = 15;
            hangable.Physical.HangFlags = 0xF;
            yield return hangable;
        }

        if (game != GameVersion.Incredibles)
        {
            var fade = new EffectScreenFadeDynamicAsset();
            fade.Physical.Destination = new(0, 0, 0, 1);
            fade.Physical.FadeDownTime = 0.5f;
            fade.Physical.WaitTime = 1;
            fade.Physical.FadeUpTime = -1;
            yield return fade;
        }

        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            var sparks = new EffectSparkEmitterDynamicAsset
            {
                AttachToId = new AssetId(0xC5),
                SoundId = new AssetId(0xC6),
                Glint = new() { LengthMin = 0.3f, LengthMax = 0.5f },
                Light = new() { Color = new(1, 0.7f, 0.1f, 1), Radius = 5 },
            };
            sparks.Physical.UpdateDistance = 50;
            sparks.Physical.EmitterFlags = 2;
            sparks.Physical.Position = new(1, 2, 3);
            sparks.Physical.SparkCount = 30;
            sparks.Physical.Gravity = 20;
            yield return sparks;
        }

        if (game is GameVersion.TSSM or GameVersion.ROTU)
            yield return new JSPExtraDataDynamicAsset { JSPId = new AssetId(0xC7), GroupId = new AssetId(0xC8) };
    }

    private static IEnumerable<DynamicAsset> GroupFiveOf(GameVersion game)
    {
        if (game == GameVersion.Incredibles)
        {
            var lift = new InteractionLiftDynamicAsset
            {
                ForwardScriptId = new AssetId(0xE1),
                BackwardScriptId = new AssetId(0xE2),
                LiftObjectId = new AssetId(0xE3),
                StandPointerId = new AssetId(0xE4),
                ButtonFrequency = 4,
                SlipSpeed = 0.3f,
                DropGravity = 90,
                Tilts = true,
            };
            yield return lift;

            var icon = new IncrediblesIconDynamicAsset();
            icon.Physical.Position = new(-119, 11, -125);
            icon.Physical.Pitch = -90;
            icon.Physical.Radius = 10;
            icon.Physical.IconFlags = 1;
            yield return icon;

            var group = new NPCGroupDynamicAsset();
            group.Physical.MaxAttackers = 3;
            yield return group;
        }

        if (game == GameVersion.ROTU)
        {
            var lift = new InteractionLiftDynamicAsset
            {
                TriggerId = new AssetId(0xEB),
                StartsActive = true,
                ForwardScriptId = new AssetId(0xEC),
                LiftObjectId = new AssetId(0xED),
                StandPointerId = new AssetId(0xEE),
                ProgressSpeed = 1.5f,
                FinalPosition = 4,
                Tilts = true,
            };
            lift.Physical.Version = 2;
            yield return lift;
        }

        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            var checkpoint = new CheckpointDynamicAsset
            {
                TriggerId = new AssetId(0xE5),
                ScriptId = new AssetId(0xE6),
                CameraId = new AssetId(0xE7),
                MrIncrediblePointerId = new AssetId(0xE8),
                FrozonePointerId = new AssetId(0xE9),
            };
            checkpoint.Physical.Number = 6;
            yield return checkpoint;
        }

        yield return new LogicReferenceDynamicAsset { InitialId = new AssetId(0xEA) };
    }

    private static IEnumerable<DynamicAsset> GroupSixOf(GameVersion game)
    {
        if (game == GameVersion.BFBB)
        {
            var settings = new NPCSettingsDynamicAsset();
            settings.Physical.BasisType = 2;
            settings.Physical.AllowPatrol = 1;
            settings.Physical.AssumeFieldOfView = 1;
            settings.Physical.DuploSpawnDelay = 2.5f;
            settings.Physical.DuploSpawnLifeMax = -1;
            yield return settings;
        }

        if (game == GameVersion.Incredibles)
        {
            var grapple = new GrappleDynamicAsset { ObjectId = new AssetId(0xF1) };
            grapple.Physical.Offset = new(0.5f, -1.5f, 2);
            grapple.Physical.GrappleFlags = 3;
            yield return grapple;

            var camera = new CameraParamAssetDynamicAsset();
            camera.Physical.Position = new(-191, 14, -130);
            camera.Physical.FovFilterPeriod = 2;
            camera.Physical.EndFov = 0.25f;
            yield return camera;

            var car = new TrainCarDynamicAsset
            {
                Position = new(1, 2, 3),
                Scale = new(1, 1, 1),
                ParentCarId = new AssetId(0xF2),
                StartSplineId = new AssetId(0xF3),
            };
            car.Physical.EntityBaseFlags = (BaseAssetFlags)0x1D;
            car.Physical.ModelId = new AssetId(0xF4);
            car.Physical.FrontAxleDistance = 1.5f;
            car.Physical.AxleWidth = 2;
            car.Physical.HaveSparks = 1;
            car.Physical.NavigationMeshGroupIndex = 2;
            yield return car;
        }

        if (game == GameVersion.ROTU)
        {
            var customAV = new NPCNPCCustomAVDynamicAsset();
            customAV.Physical.AnimationId = 0xF5;
            customAV.Physical.SoundGroupId = new AssetId(0xF6);
            customAV.Physical.WaitOnSound = 1;
            customAV.Physical.FaceTargetId = new AssetId(0xF7);
            customAV.Physical.SpeedMax = 1.2f;
            customAV.Physical.RandomStartTime = 1;
            yield return customAV;
        }
    }

    private static IEnumerable<DynamicAsset> GroupSevenOf(GameVersion game)
    {
        if (game == GameVersion.Incredibles)
        {
            var grass = new EffectGrassDynamicAsset { MeshId = new AssetId(0xF8), ModelId = new AssetId(0xF9) };
            grass.Physical.Orient = 2;
            grass.Physical.GrassFlags = 1;
            grass.Physical.DensityScale = 1.2f;
            grass.Physical.Animate = 1;
            yield return grass;

            var turn = new InteractionTurnDynamicAsset
            {
                ForwardScriptId = new AssetId(0xFA),
                BackwardScriptId = new AssetId(0xFB),
                TurnObjectId = new AssetId(0xFC),
            };
            turn.Physical.TurnRate = 45;
            turn.Physical.MinIncrement = -28;
            turn.Physical.TurnFlags = 5;
            yield return turn;
        }

        if (game is GameVersion.Incredibles or GameVersion.Ratatouille)
        {
            var image = new HUDImageDynamicAsset { TextureId = new AssetId(0xFD) };
            image.Physical.Location = new(494, 37, 0);
            image.Physical.Size = new(64, 32, 0);
            yield return image;
        }

        if (game == GameVersion.ROTU)
        {
            var cover = new NPCCoverPointDynamicAsset { ObjectId = new AssetId(0xFE) };
            cover.Physical.Location = new(-281, 29, 305);
            cover.Physical.DirectionPitch = -90;
            yield return cover;

            var binary = new CameraBinaryPOIDynamicAsset { TargetId = new AssetId(0xFF) };
            binary.Physical.BinaryFlags = 3;
            binary.Physical.TargetMarginAngle = -30;
            binary.Physical.FarWallScale = 1.25f;
            yield return binary;
        }
    }

    private static IEnumerable<DynamicAsset> GroupEightOf(GameVersion game)
    {
        if (game is GameVersion.TSSM or GameVersion.Incredibles or GameVersion.ROTU)
        {
            var water = new EffectWaterBodyDynamicAsset
            {
                BodyId = new AssetId(0x101),
                RefractionFacadeId = new AssetId(0x102),
                ReflectionFacadeId = new AssetId(0x103),
            };
            water.Physical.WaterFlags = 3;
            water.Physical.MotionType = 0xC909F279;
            yield return water;
        }

        if (game is GameVersion.BFBB or GameVersion.TSSM or GameVersion.Incredibles or GameVersion.Ratatouille)
        {
            var tweak = new CameraTweakDynamicAsset();
            tweak.Physical.Priority = 5;
            tweak.Physical.PitchAdjust = -10;
            if (game == GameVersion.Ratatouille)
            {
                tweak.Physical.Version = 2;
                tweak.Physical.FovAdjust = -30;
            }

            yield return tweak;

            var text = new HUDTextDynamicAsset { TextBoxId = new AssetId(0x104), TextId = new AssetId(0x105) };
            text.Physical.Location = new(500, 72, 0);
            text.Physical.Size = new(190, 48, 0);
            yield return text;
        }

        if (game is GameVersion.Incredibles or GameVersion.ROTU)
        {
            var rubble = new RubbleGeneratorDynamicAsset
            {
                SpawnFromId = new AssetId(0x106),
                SpawnToId = new AssetId(0x107),
                LandSoundGroupId = new AssetId(0x108),
                Models = { new AssetId(0x109), new AssetId(0x10A) },
            };
            rubble.Physical.SpawnRate = 0.4f;
            if (game == GameVersion.ROTU)
            {
                rubble.Physical.Version = 8;
                rubble.Physical.MaxLaunchAngle = 45;
                rubble.Physical.MinRotations = 2;
            }
            else
            {
                rubble.Physical.MaxVelocity = 13;
                rubble.Physical.MaxRotationCount = 3;
            }

            yield return rubble;
        }

        if (game == GameVersion.Incredibles)
            yield return new DashCameraSplineDynamicAsset { SplineId = new AssetId(0x10B) };
    }

    private static IEnumerable<DynamicAsset> GroupNineOf(GameVersion game)
    {
        if (game == GameVersion.Incredibles)
        {
            var launch = new InteractionLaunchDynamicAsset { LaunchObjectId = new AssetId(0x111), TargetId = new AssetId(0x112) };
            launch.Physical.LaunchType = 0x0ACEA99D;
            launch.Physical.Height = 7;
            launch.Physical.LaunchFlags = 1;
            yield return launch;

            var generator = new LogicFunctionGeneratorDynamicAsset();
            generator.Physical.MiddleCycleWidth = 0.1f;
            generator.Physical.EndTime = 36;
            generator.Physical.EndEnabled = 1;
            yield return generator;
        }

        if (game is GameVersion.TSSM or GameVersion.ROTU or GameVersion.Ratatouille)
        {
            yield return new VentTypeDynamicAsset
            {
                IdleEmitterId = new AssetId(0x113),
                WarnSoundId = new AssetId(0x114),
                DamageEmitterId = new AssetId(0x115),
            };
        }

        if (game is GameVersion.BFBB or GameVersion.TSSM)
        {
            var model = new HUDModelDynamicAsset { ModelId = new AssetId(0x116) };
            model.Physical.Location = new(335, 38, 0.5f);
            model.Physical.Size = new(35, 32, 0);
            yield return model;
        }

        if (game is GameVersion.ROTU or GameVersion.Ratatouille)
        {
            var flicker = new EffectLightEffectFlickerDynamicAsset();
            flicker.Physical.MaxColorVariation = new(0.3f, 0.5f, 0.75f, 1);
            flicker.Physical.RandomFlickerRate = 0.2f;
            flicker.Physical.FlickerFlags = 1;
            yield return flicker;
        }
    }

    private static IEnumerable<DynamicAsset> GroupTenOf(GameVersion game)
    {
        if (game == GameVersion.Incredibles)
        {
            var splash = new EffectSplashDynamicAsset { SoundGroupId = new AssetId(0x121) };
            splash.Physical.Position = new(-1.5f, 3.15f, -399);
            splash.Physical.MotionType = 0x063CFD72;
            yield return splash;

            var element = new EffectLensFlareElementDynamicAsset { TextureId = new AssetId(0x122) };
            element.Physical.Width = 0.3f;
            element.Physical.U1 = 1;
            element.Physical.Color = new(1, 0.5f, 0.25f, 1);
            element.Physical.Mode = 2;
            yield return element;
        }

        if (game is GameVersion.BFBB or GameVersion.TSSM)
        {
            var drop = new BungeeDropDynamicAsset { MarkerId = new AssetId(0x123) };
            drop.Physical.SetViewAngle = 1;
            drop.Physical.ViewAngle = 110;
            yield return drop;

            var hook = new BungeeHookDynamicAsset { EntityId = new AssetId(0x124) };
            hook.Physical.Center = new(1, 2, 3);
            hook.Physical.DetachAcceleration = 25;
            hook.Physical.CameraUnused1 = new(4, 5, 6);
            hook.Physical.CollisionHitVelocity = 0.2f;
            yield return hook;

            var meter = new HUDMeterFontDynamicAsset
            {
                IncrementSoundId = new AssetId(0x125),
                DecrementSoundId = new AssetId(0x126),
                Font = new() { FontId = 2, Height = 18, DropColor = new(0, 0.5f, 0.25f, 1) },
            };
            meter.Physical.Location = new(260, 52, 0);
            meter.Physical.MaxValue = 10;
            if (game == GameVersion.TSSM)
                meter.Physical.Version = 2;
            else
                meter.Physical.CounterMode = 1;
            yield return meter;
        }
    }

    private static IEnumerable<DynamicAsset> GroupElevenOf(GameVersion game)
    {
        if (game != GameVersion.Incredibles)
            yield break;

        var turret = new TurretDynamicAsset
        {
            BaseObjectId = new AssetId(0x131),
            GunObjectId = new AssetId(0x132),
            FinalPointerId = new AssetId(0x133),
            TargetTextureId = new AssetId(0x134),
        };
        turret.Physical.HitPoints = 25;
        turret.Physical.Damage = 100;
        turret.Physical.LaserColor = new(1, 0, 0, 1);
        turret.Physical.Offset1 = new(-1, 1.75f, 3);
        turret.Physical.TargetTextureSize = new(64, 32);
        yield return turret;

        var laser = new EffectUberLaserDynamicAsset { StartMarkerId = new AssetId(0x135), EndMarkerId = new AssetId(0x136) };
        laser.Physical.Time = 5;
        yield return laser;

        var junction = new TrainJunctionDynamicAsset { InSplineId = new AssetId(0x137), OutSpline1Id = new AssetId(0x138) };
        junction.Physical.Out1IsForward = 1;
        junction.Physical.OutSpline2Id = new AssetId(0x139);
        yield return junction;

        var rband = new RbandCameraAssetDynamicAsset();
        rband.Physical.SpringConstant = 3.5f;
        rband.Physical.VerticalOffset = 2;
        yield return rband;

        var source = new EffectLensFlareSourceDynamicAsset();
        source.Physical.ElementId = new AssetId(0x13A);
        source.Physical.ElementCount = 4;
        source.Physical.ConeAngle = 90;
        yield return source;
    }

    private static IEnumerable<DynamicAsset> GroupTwelveOf(GameVersion game)
    {
        if (game is GameVersion.Incredibles or GameVersion.ROTU)
        {
            var time = new BulletTimeDynamicAsset();
            time.Physical.OriginalScale = 4;
            time.Physical.GlobalFlag = 1;
            yield return time;

            var mark = new BulletMarkDynamicAsset { TextureId = new AssetId(0x141) };
            mark.Physical.Lifetime = 30;
            yield return mark;
        }

        if (game == GameVersion.ROTU)
        {
            var strobe = new EffectLightEffectStrobeDynamicAsset();
            strobe.Physical.MinColor = new(1, 0.5f, 0.25f, 1);
            strobe.Physical.RandomTimeMin = 4;
            yield return strobe;
        }

        if (game == GameVersion.Ratatouille)
        {
            var task = new LogicTaskDynamicAsset();
            task.Physical.CheckpointId = new AssetId(0x142);
            task.Physical.Required = 1;
            task.Physical.InitialAvailability = LogicTaskDynamicAsset.TaskAvailability.Available;
            task.Physical.RequiredTaskIds = task.Physical.RequiredTaskIds.SetItem(3, new AssetId(0x143));
            yield return task;
        }

        if (game is GameVersion.BFBB or GameVersion.TSSM)
        {
            var meter = new HUDMeterUnitDynamicAsset { IncrementSoundId = new AssetId(0x144) };
            meter.Physical.MaxValue = 3;
            meter.Physical.Model1Id = new AssetId(0x145);
            meter.Physical.Model1Size = new(500, 128, 0);
            meter.Physical.FillForward = 1;
            yield return meter;
        }
    }

    private static IEnumerable<DynamicAsset> GroupThirteenOf(GameVersion game)
    {
        if (game != GameVersion.Ratatouille)
            yield break;

        var mission = new LogicMissionDynamicAsset();
        mission.TaskIds = mission.TaskIds.SetItem(2, new AssetId(0x151));
        mission.Physical.RequiredMissionIds = mission.Physical.RequiredMissionIds.SetItem(1, new AssetId(0x152));
        mission.Physical.InitialLockStatus = LogicMissionDynamicAsset.MissionStatus.Unlocked;
        mission.Physical.LoadInSlot = 1;
        yield return mission;

        var compassObject = new HUDCompassObjectDynamicAsset { ObjectId = new AssetId(0x153), CompassSystemId = new AssetId(0x154) };
        compassObject.Physical.Location = new(44.5f, 0.25f, 139);
        yield return compassObject;

        var compassSystem = new HUDCompassSystemDynamicAsset { TextureId = new AssetId(0x155) };
        compassSystem.Physical.MaxDistance = 150;
        compassSystem.Physical.BeadOpacity = 255;
        yield return compassSystem;

        var carryable = new CarryingCarryableObjectDynamicAsset { Position = new(1, 2, 3), PropertyId = new AssetId(0x156) };
        carryable.Physical.EntityBaseFlags = (BaseAssetFlags)0x1D;
        carryable.Physical.ModelId = new AssetId(0x157);
        carryable.Physical.AnimationSpeed = 1;
        carryable.Physical.Collision = SimpleObjectAsset.CollisionKind.Static;
        yield return carryable;

        var generic = new CarryingCarryablePropertyGenericUsePropertyDynamicAsset();
        generic.Physical.AnimCode = 0x6B2CBBF5;
        generic.Physical.UseAnimCode = 0x0B53B316;
        yield return generic;

        var swipe = new CarryingCarryablePropertyUsePropertySwipeDynamicAsset();
        swipe.Physical.DestroyDrop = 1;
        swipe.Physical.UseAnimCode = 0x9FA5B359;
        yield return swipe;

        var repel = new CarryingCarryablePropertyUsePropertyRepelDynamicAsset();
        repel.Physical.ShrapnelId = new AssetId(0x158);
        yield return repel;

        var attract = new CarryingCarryablePropertyUsePropertyAttractDynamicAsset();
        attract.Physical.AnimCode = 0x6B2CBBF5;
        yield return attract;
    }

    private static IEnumerable<DynamicAsset> GroupFourteenOf(GameVersion game)
    {
        if (game != GameVersion.Ratatouille)
            yield break;

        var tightrope = new ContextObjectTightropeDynamicAsset { CurveId = new AssetId(0x161) };
        tightrope.Physical.TightropeFlags = 1;
        yield return tightrope;

        var pole = new ContextObjectPoleSwingDynamicAsset { PoleId = new AssetId(0x162) };
        pole.Physical.Length = 3;
        yield return pole;

        var twiddler = new TwiddlerDynamicAsset { TwiddleeId = new AssetId(0x163) };
        twiddler.Physical.Axis = 2;
        twiddler.Physical.OutputMax = -120;
        yield return twiddler;

        var pour = new PourWidgetDynamicAsset { FillInputId = new AssetId(0x164), ScoreCounterId = new AssetId(0x165) };
        pour.Physical.Volume = 10;
        pour.Physical.TiltInputId = new AssetId(0x166);
        pour.Physical.FoamWeight = -1;
        yield return pour;

        var direction = new AnalogDirectionDynamicAsset { OutputIds = [new AssetId(0x167), new AssetId(0x168)] };
        direction.Physical.Stick = 1;
        yield return direction;

        var deflection = new AnalogDeflectionDynamicAsset { OutputIds = [new AssetId(0x169), AssetId.None] };
        deflection.Physical.Axis = 1;
        yield return deflection;
    }

    // BFBB isn't in Archives: the groups above add kinds to every game they don't exclude, BFBB among them.
    private static IEnumerable<DynamicAsset> BFBBOnly()
    {
        yield return new TaxiDynamicAsset
        {
            MarkerId = new AssetId(0x16A),
            CameraId = new AssetId(0x16B),
            PortalId = new AssetId(0x16C),
            TalkBoxId = new AssetId(0x16D),
            TextId = new AssetId(0x16E),
            TaxiId = new AssetId(0x16F),
            InvisibleDelay = 1,
            PortalDelay = 2.5f,
        };
    }

    public static TheoryData<GameVersion, Platform> Archives => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.ROTU, Platform.Xbox },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Archives))]
    public void FieldMap_EveryKindTypedForTheGame_NamesEveryFieldForItsMember(GameVersion game, Platform platform)
    {
        var kinds = KindsOf(game).Concat(EffectsOf(game)).Concat(UIOf(game)).Concat(GroupTwoOf(game)).Concat(GroupThreeOf(game)).Concat(GroupFourOf(game)).Concat(GroupFiveOf(game)).Concat(GroupSixOf(game)).Concat(GroupSevenOf(game)).Concat(GroupEightOf(game)).Concat(GroupNineOf(game)).Concat(GroupTenOf(game)).Concat(GroupElevenOf(game)).Concat(GroupTwelveOf(game)).Concat(GroupThirteenOf(game)).Concat(GroupFourteenOf(game)).ToArray();
        AssertRoundTripNamesEveryField(game, platform, kinds);
    }

    [Fact]
    public void FieldMap_BFBBOnlyKinds_NamesEveryFieldForItsMember() =>
        AssertRoundTripNamesEveryField(GameVersion.BFBB, Platform.GameCube, [.. BFBBOnly()]);

    private static void AssertRoundTripNamesEveryField(GameVersion game, Platform platform, DynamicAsset[] kinds)
    {
        var archive = Archive.Create(Serializer.Create(game, platform));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            uint id = 100;
            foreach (var asset in kinds)
            {
                asset.Id = new AssetId(id);
                asset.Name = $"dynamic{id++}";
                layer.Add(asset);
            }
        }
        using var stream = new MemoryStream();
        archive.Save(stream);

        var view = Archive.Load(new MemoryStream(stream.ToArray()), game, platform).ReadAssets();

        Assert.Equal(kinds.Select(asset => asset.GetType()), view.Layers.SelectMany(l => l.Assets).Select(asset => asset.GetType()));
        FieldMapTests.AssertNoneMisnamed(view);
    }
}
