using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Maps each <see cref="DynamicKind"/> with a typed model to the <see cref="DynamicAsset"/> subclass
/// and codec that read and write its fields.
/// </summary>
/// <remarks>
/// The second level of <see cref="AssetType.Dynamic"/>'s dispatch, after <see cref="AssetCodecs"/>.
/// A codec only reads and writes its kind's own fields - the region between the
/// <see cref="DynamicAssetPrefix"/> and the links - so a reader is always scoped to exactly that
/// region. Any kind, game, or version with no registered layout reads as a
/// <see cref="GenericDynamicAsset"/>.
/// </remarks>
internal static class DynamicCodecs
{
    /// <summary>
    /// Reads a <typeparamref name="T"/>'s own fields into <c>asset</c>, whose prefix has already been
    /// read.
    /// </summary>
    internal delegate void ReadFunc<in T>(T asset, EndianReader reader, FormatProfile profile) where T : DynamicAsset;

    /// <summary>
    /// Writes a <typeparamref name="T"/>'s own fields.
    /// </summary>
    internal delegate void WriteFunc<in T>(T asset, EndianWriter writer, FormatProfile profile) where T : DynamicAsset;

    private sealed record Handler(
        Func<DynamicAsset> Create,
        ReadFunc<DynamicAsset> Read,
        WriteFunc<DynamicAsset> Write,
        IReadOnlySet<(GameVersion Game, short Version)> Layouts);

    private static readonly Dictionary<DynamicKind, Handler> Handlers = [];

    static DynamicCodecs() => RegisterConcreteCodecs();

    /// <summary>
    /// Registers every <see cref="DynamicKind"/> with a typed model. Each entry just points at its
    /// subclass's own <c>Read</c>/<c>Write</c> pair.
    /// </summary>
    private static void RegisterConcreteCodecs()
    {
        Register<AnalogDeflectionDynamicAsset>(DynamicKind.AnalogDeflection, AnalogDeflectionDynamicAsset.Read, AnalogDeflectionDynamicAsset.Write, AnalogDeflectionDynamicAsset.SupportedLayouts);
        Register<AnalogDirectionDynamicAsset>(DynamicKind.AnalogDirection, AnalogDirectionDynamicAsset.Read, AnalogDirectionDynamicAsset.Write, AnalogDirectionDynamicAsset.SupportedLayouts);
        Register<AudioConversationDynamicAsset>(DynamicKind.AudioConversation, AudioConversationDynamicAsset.Read, AudioConversationDynamicAsset.Write, AudioConversationDynamicAsset.SupportedLayouts);
        Register<BoulderGeneratorDynamicAsset>(DynamicKind.BoulderGenerator, BoulderGeneratorDynamicAsset.Read, BoulderGeneratorDynamicAsset.Write, BoulderGeneratorDynamicAsset.SupportedLayouts);
        Register<BulletMarkDynamicAsset>(DynamicKind.BulletMark, BulletMarkDynamicAsset.Read, BulletMarkDynamicAsset.Write, BulletMarkDynamicAsset.SupportedLayouts);
        Register<BulletTimeDynamicAsset>(DynamicKind.BulletTime, BulletTimeDynamicAsset.Read, BulletTimeDynamicAsset.Write, BulletTimeDynamicAsset.SupportedLayouts);
        Register<BungeeDropDynamicAsset>(DynamicKind.BungeeDrop, BungeeDropDynamicAsset.Read, BungeeDropDynamicAsset.Write, BungeeDropDynamicAsset.SupportedLayouts);
        Register<BungeeHookDynamicAsset>(DynamicKind.BungeeHook, BungeeHookDynamicAsset.Read, BungeeHookDynamicAsset.Write, BungeeHookDynamicAsset.SupportedLayouts);
        Register<BusStopDynamicAsset>(DynamicKind.BusStop, BusStopDynamicAsset.Read, BusStopDynamicAsset.Write, BusStopDynamicAsset.SupportedLayouts);
        Register<CameraBinaryPOIDynamicAsset>(DynamicKind.CameraBinaryPOI, CameraBinaryPOIDynamicAsset.Read, CameraBinaryPOIDynamicAsset.Write, CameraBinaryPOIDynamicAsset.SupportedLayouts);
        Register<CameraParamAssetDynamicAsset>(DynamicKind.CameraParamAsset, CameraParamAssetDynamicAsset.Read, CameraParamAssetDynamicAsset.Write, CameraParamAssetDynamicAsset.SupportedLayouts);
        Register<CameraPresetDynamicAsset>(DynamicKind.CameraPreset, CameraPresetDynamicAsset.Read, CameraPresetDynamicAsset.Write, CameraPresetDynamicAsset.SupportedLayouts);
        Register<CameraTransitionTimeDynamicAsset>(DynamicKind.CameraTransitionTime, CameraTransitionTimeDynamicAsset.Read, CameraTransitionTimeDynamicAsset.Write, CameraTransitionTimeDynamicAsset.SupportedLayouts);
        Register<CameraTweakDynamicAsset>(DynamicKind.CameraTweak, CameraTweakDynamicAsset.Read, CameraTweakDynamicAsset.Write, CameraTweakDynamicAsset.SupportedLayouts);
        Register<CarryingCarryableObjectDynamicAsset>(DynamicKind.CarryingCarryableObject, CarryingCarryableObjectDynamicAsset.Read, CarryingCarryableObjectDynamicAsset.Write, CarryingCarryableObjectDynamicAsset.SupportedLayouts);
        Register<CarryingCarryablePropertyGenericUsePropertyDynamicAsset>(DynamicKind.CarryingCarryablePropertyGenericUseProperty, CarryingCarryablePropertyGenericUsePropertyDynamicAsset.Read, CarryingCarryablePropertyGenericUsePropertyDynamicAsset.Write, CarryingCarryablePropertyGenericUsePropertyDynamicAsset.SupportedLayouts);
        Register<CarryingCarryablePropertyUsePropertyAttractDynamicAsset>(DynamicKind.CarryingCarryablePropertyUsePropertyAttract, CarryingCarryablePropertyUsePropertyAttractDynamicAsset.Read, CarryingCarryablePropertyUsePropertyAttractDynamicAsset.Write, CarryingCarryablePropertyUsePropertyAttractDynamicAsset.SupportedLayouts);
        Register<CarryingCarryablePropertyUsePropertyRepelDynamicAsset>(DynamicKind.CarryingCarryablePropertyUsePropertyRepel, CarryingCarryablePropertyUsePropertyRepelDynamicAsset.Read, CarryingCarryablePropertyUsePropertyRepelDynamicAsset.Write, CarryingCarryablePropertyUsePropertyRepelDynamicAsset.SupportedLayouts);
        Register<CarryingCarryablePropertyUsePropertySwipeDynamicAsset>(DynamicKind.CarryingCarryablePropertyUsePropertySwipe, CarryingCarryablePropertyUsePropertySwipeDynamicAsset.Read, CarryingCarryablePropertyUsePropertySwipeDynamicAsset.Write, CarryingCarryablePropertyUsePropertySwipeDynamicAsset.SupportedLayouts);
        Register<CheckpointDynamicAsset>(DynamicKind.Checkpoint, CheckpointDynamicAsset.Read, CheckpointDynamicAsset.Write, CheckpointDynamicAsset.SupportedLayouts);
        Register<ContextObjectPoleSwingDynamicAsset>(DynamicKind.ContextObjectPoleSwing, ContextObjectPoleSwingDynamicAsset.Read, ContextObjectPoleSwingDynamicAsset.Write, ContextObjectPoleSwingDynamicAsset.SupportedLayouts);
        Register<ContextObjectSpringboardDynamicAsset>(DynamicKind.ContextObjectSpringboard, ContextObjectSpringboardDynamicAsset.Read, ContextObjectSpringboardDynamicAsset.Write, ContextObjectSpringboardDynamicAsset.SupportedLayouts);
        Register<ContextObjectTightropeDynamicAsset>(DynamicKind.ContextObjectTightrope, ContextObjectTightropeDynamicAsset.Read, ContextObjectTightropeDynamicAsset.Write, ContextObjectTightropeDynamicAsset.SupportedLayouts);
        Register<DashCameraSplineDynamicAsset>(DynamicKind.DashCameraSpline, DashCameraSplineDynamicAsset.Read, DashCameraSplineDynamicAsset.Write, DashCameraSplineDynamicAsset.SupportedLayouts);
        Register<EffectFlamethrowerDynamicAsset>(DynamicKind.EffectFlamethrower, EffectFlamethrowerDynamicAsset.Read, EffectFlamethrowerDynamicAsset.Write, EffectFlamethrowerDynamicAsset.SupportedLayouts);
        Register<EffectGrassDynamicAsset>(DynamicKind.EffectGrass, EffectGrassDynamicAsset.Read, EffectGrassDynamicAsset.Write, EffectGrassDynamicAsset.SupportedLayouts);
        Register<EffectLensFlareElementDynamicAsset>(DynamicKind.EffectLensFlareElement, EffectLensFlareElementDynamicAsset.Read, EffectLensFlareElementDynamicAsset.Write, EffectLensFlareElementDynamicAsset.SupportedLayouts);
        Register<EffectLensFlareSourceDynamicAsset>(DynamicKind.EffectLensFlareSource, EffectLensFlareSourceDynamicAsset.Read, EffectLensFlareSourceDynamicAsset.Write, EffectLensFlareSourceDynamicAsset.SupportedLayouts);
        Register<EffectLightDynamicAsset>(DynamicKind.EffectLight, EffectLightDynamicAsset.Read, EffectLightDynamicAsset.Write, EffectLightDynamicAsset.SupportedLayouts);
        Register<EffectLightEffectFlickerDynamicAsset>(DynamicKind.EffectLightEffectFlicker, EffectLightEffectFlickerDynamicAsset.Read, EffectLightEffectFlickerDynamicAsset.Write, EffectLightEffectFlickerDynamicAsset.SupportedLayouts);
        Register<EffectLightEffectStrobeDynamicAsset>(DynamicKind.EffectLightEffectStrobe, EffectLightEffectStrobeDynamicAsset.Read, EffectLightEffectStrobeDynamicAsset.Write, EffectLightEffectStrobeDynamicAsset.SupportedLayouts);
        Register<EffectLightningDynamicAsset>(DynamicKind.EffectLightning, EffectLightningDynamicAsset.Read, EffectLightningDynamicAsset.Write, EffectLightningDynamicAsset.SupportedLayouts);
        Register<EffectParticleGeneratorDynamicAsset>(DynamicKind.EffectParticleGenerator, EffectParticleGeneratorDynamicAsset.Read, EffectParticleGeneratorDynamicAsset.Write, EffectParticleGeneratorDynamicAsset.SupportedLayouts);
        Register<EffectRumbleDynamicAsset>(DynamicKind.EffectRumble, EffectRumbleDynamicAsset.Read, EffectRumbleDynamicAsset.Write, EffectRumbleDynamicAsset.SupportedLayouts);
        Register<EffectRumbleSphericalEmitterDynamicAsset>(DynamicKind.EffectRumbleSphericalEmitter, EffectRumbleSphericalEmitterDynamicAsset.Read, EffectRumbleSphericalEmitterDynamicAsset.Write, EffectRumbleSphericalEmitterDynamicAsset.SupportedLayouts);
        Register<EffectScreenFadeDynamicAsset>(DynamicKind.EffectScreenFade, EffectScreenFadeDynamicAsset.Read, EffectScreenFadeDynamicAsset.Write, EffectScreenFadeDynamicAsset.SupportedLayouts);
        Register<EffectScreenWarpDynamicAsset>(DynamicKind.EffectScreenWarp, EffectScreenWarpDynamicAsset.Read, EffectScreenWarpDynamicAsset.Write, EffectScreenWarpDynamicAsset.SupportedLayouts);
        Register<EffectSmokeEmitterDynamicAsset>(DynamicKind.EffectSmokeEmitter, EffectSmokeEmitterDynamicAsset.Read, EffectSmokeEmitterDynamicAsset.Write, EffectSmokeEmitterDynamicAsset.SupportedLayouts);
        Register<EffectSparkEmitterDynamicAsset>(DynamicKind.EffectSparkEmitter, EffectSparkEmitterDynamicAsset.Read, EffectSparkEmitterDynamicAsset.Write, EffectSparkEmitterDynamicAsset.SupportedLayouts);
        Register<EffectSplashDynamicAsset>(DynamicKind.EffectSplash, EffectSplashDynamicAsset.Read, EffectSplashDynamicAsset.Write, EffectSplashDynamicAsset.SupportedLayouts);
        Register<EffectSpotlightDynamicAsset>(DynamicKind.EffectSpotlight, EffectSpotlightDynamicAsset.Read, EffectSpotlightDynamicAsset.Write, EffectSpotlightDynamicAsset.SupportedLayouts);
        Register<EffectUberLaserDynamicAsset>(DynamicKind.EffectUberLaser, EffectUberLaserDynamicAsset.Read, EffectUberLaserDynamicAsset.Write, EffectUberLaserDynamicAsset.SupportedLayouts);
        Register<EffectWaterBodyDynamicAsset>(DynamicKind.EffectWaterBody, EffectWaterBodyDynamicAsset.Read, EffectWaterBodyDynamicAsset.Write, EffectWaterBodyDynamicAsset.SupportedLayouts);
        Register<EnemyIN2BomberDynamicAsset>(DynamicKind.EnemyIN2Bomber, EnemyIN2BomberDynamicAsset.Read, EnemyIN2BomberDynamicAsset.Write, EnemyIN2BomberDynamicAsset.SupportedLayouts);
        Register<EnemyIN2BossUnderminerDrillDynamicAsset>(DynamicKind.EnemyIN2BossUnderminerDrill, EnemyIN2BossUnderminerDrillDynamicAsset.Read, EnemyIN2BossUnderminerDrillDynamicAsset.Write, EnemyIN2BossUnderminerDrillDynamicAsset.SupportedLayouts);
        Register<EnemyIN2BossUnderminerUMDynamicAsset>(DynamicKind.EnemyIN2BossUnderminerUM, EnemyIN2BossUnderminerUMDynamicAsset.Read, EnemyIN2BossUnderminerUMDynamicAsset.Write, EnemyIN2BossUnderminerUMDynamicAsset.SupportedLayouts);
        Register<EnemyIN2ChickenDynamicAsset>(DynamicKind.EnemyIN2Chicken, EnemyIN2ChickenDynamicAsset.Read, EnemyIN2ChickenDynamicAsset.Write, EnemyIN2ChickenDynamicAsset.SupportedLayouts);
        Register<EnemyIN2DrillerDynamicAsset>(DynamicKind.EnemyIN2Driller, EnemyIN2DrillerDynamicAsset.Read, EnemyIN2DrillerDynamicAsset.Write, EnemyIN2DrillerDynamicAsset.SupportedLayouts);
        Register<EnemyIN2EnforcerDynamicAsset>(DynamicKind.EnemyIN2Enforcer, EnemyIN2EnforcerDynamicAsset.Read, EnemyIN2EnforcerDynamicAsset.Write, EnemyIN2EnforcerDynamicAsset.SupportedLayouts);
        Register<EnemyIN2HumanoidDynamicAsset>(DynamicKind.EnemyIN2Humanoid, EnemyIN2HumanoidDynamicAsset.Read, EnemyIN2HumanoidDynamicAsset.Write, EnemyIN2HumanoidDynamicAsset.SupportedLayouts);
        Register<EnemyIN2RobotTankDynamicAsset>(DynamicKind.EnemyIN2RobotTank, EnemyIN2RobotTankDynamicAsset.Read, EnemyIN2RobotTankDynamicAsset.Write, EnemyIN2RobotTankDynamicAsset.SupportedLayouts);
        Register<EnemyIN2ScientistDynamicAsset>(DynamicKind.EnemyIN2Scientist, EnemyIN2ScientistDynamicAsset.Read, EnemyIN2ScientistDynamicAsset.Write, EnemyIN2ScientistDynamicAsset.SupportedLayouts);
        Register<EnemyIN2ShooterDynamicAsset>(DynamicKind.EnemyIN2Shooter, EnemyIN2ShooterDynamicAsset.Read, EnemyIN2ShooterDynamicAsset.Write, EnemyIN2ShooterDynamicAsset.SupportedLayouts);
        Register<EnemyNPCGateDynamicAsset>(DynamicKind.EnemyNPCGate, EnemyNPCGateDynamicAsset.Read, EnemyNPCGateDynamicAsset.Write, EnemyNPCGateDynamicAsset.SupportedLayouts);
        Register<EnemyNPCWallsDynamicAsset>(DynamicKind.EnemyNPCWalls, EnemyNPCWallsDynamicAsset.Read, EnemyNPCWallsDynamicAsset.Write, EnemyNPCWallsDynamicAsset.SupportedLayouts);
        Register<EnemyRATSLeftArmDynamicAsset>(DynamicKind.EnemyRATSLeftArm, EnemyRATSLeftArmDynamicAsset.Read, EnemyRATSLeftArmDynamicAsset.Write, EnemyRATSLeftArmDynamicAsset.SupportedLayouts);
        Register<EnemyRATSRightArmDynamicAsset>(DynamicKind.EnemyRATSRightArm, EnemyRATSRightArmDynamicAsset.Read, EnemyRATSRightArmDynamicAsset.Write, EnemyRATSRightArmDynamicAsset.SupportedLayouts);
        Register<EnemyRATSSwarmBugDynamicAsset>(DynamicKind.EnemyRATSSwarmBug, EnemyRATSSwarmBugDynamicAsset.Read, EnemyRATSSwarmBugDynamicAsset.Write, EnemyRATSSwarmBugDynamicAsset.SupportedLayouts);
        Register<EnemyRATSSwarmOwlDynamicAsset>(DynamicKind.EnemyRATSSwarmOwl, EnemyRATSSwarmOwlDynamicAsset.Read, EnemyRATSSwarmOwlDynamicAsset.Write, EnemyRATSSwarmOwlDynamicAsset.SupportedLayouts);
        Register<EnemyRATSThiefDynamicAsset>(DynamicKind.EnemyRATSThief, EnemyRATSThiefDynamicAsset.Read, EnemyRATSThiefDynamicAsset.Write, EnemyRATSThiefDynamicAsset.SupportedLayouts);
        Register<EnemyRATSWaiterDynamicAsset>(DynamicKind.EnemyRATSWaiter, EnemyRATSWaiterDynamicAsset.Read, EnemyRATSWaiterDynamicAsset.Write, EnemyRATSWaiterDynamicAsset.SupportedLayouts);
        Register<EnemySBBucketOTronDynamicAsset>(DynamicKind.EnemySBBucketOTron, EnemySBBucketOTronDynamicAsset.Read, EnemySBBucketOTronDynamicAsset.Write, EnemySBBucketOTronDynamicAsset.SupportedLayouts);
        Register<EnemySBCastNCrewDynamicAsset>(DynamicKind.EnemySBCastNCrew, EnemySBCastNCrewDynamicAsset.Read, EnemySBCastNCrewDynamicAsset.Write, EnemySBCastNCrewDynamicAsset.SupportedLayouts);
        Register<EnemySBCritterDynamicAsset>(DynamicKind.EnemySBCritter, EnemySBCritterDynamicAsset.Read, EnemySBCritterDynamicAsset.Write, EnemySBCritterDynamicAsset.SupportedLayouts);
        Register<EnemySBDennisDynamicAsset>(DynamicKind.EnemySBDennis, EnemySBDennisDynamicAsset.Read, EnemySBDennisDynamicAsset.Write, EnemySBDennisDynamicAsset.SupportedLayouts);
        Register<EnemySBFrogFishDynamicAsset>(DynamicKind.EnemySBFrogFish, EnemySBFrogFishDynamicAsset.Read, EnemySBFrogFishDynamicAsset.Write, EnemySBFrogFishDynamicAsset.SupportedLayouts);
        Register<EnemySBMindyDynamicAsset>(DynamicKind.EnemySBMindy, EnemySBMindyDynamicAsset.Read, EnemySBMindyDynamicAsset.Write, EnemySBMindyDynamicAsset.SupportedLayouts);
        Register<EnemySBNeptuneDynamicAsset>(DynamicKind.EnemySBNeptune, EnemySBNeptuneDynamicAsset.Read, EnemySBNeptuneDynamicAsset.Write, EnemySBNeptuneDynamicAsset.SupportedLayouts);
        Register<EnemySBStandardDynamicAsset>(DynamicKind.EnemySBStandard, EnemySBStandardDynamicAsset.Read, EnemySBStandardDynamicAsset.Write, EnemySBStandardDynamicAsset.SupportedLayouts);
        Register<EnemySBSupplyCrateDynamicAsset>(DynamicKind.EnemySBSupplyCrate, EnemySBSupplyCrateDynamicAsset.Read, EnemySBSupplyCrateDynamicAsset.Write, EnemySBSupplyCrateDynamicAsset.SupportedLayouts);
        Register<EnemySBTurretDynamicAsset>(DynamicKind.EnemySBTurret, EnemySBTurretDynamicAsset.Read, EnemySBTurretDynamicAsset.Write, EnemySBTurretDynamicAsset.SupportedLayouts);
        Register<FlameEmitterDynamicAsset>(DynamicKind.FlameEmitter, FlameEmitterDynamicAsset.Read, FlameEmitterDynamicAsset.Write, FlameEmitterDynamicAsset.SupportedLayouts);
        Register<FlythroughDynamicAsset>(DynamicKind.Flythrough, FlythroughDynamicAsset.Read, FlythroughDynamicAsset.Write, FlythroughDynamicAsset.SupportedLayouts);
        Register<FreezableObjectDynamicAsset>(DynamicKind.FreezableObject, FreezableObjectDynamicAsset.Read, FreezableObjectDynamicAsset.Write, FreezableObjectDynamicAsset.SupportedLayouts);
        Register<GrappleDynamicAsset>(DynamicKind.Grapple, GrappleDynamicAsset.Read, GrappleDynamicAsset.Write, GrappleDynamicAsset.SupportedLayouts);
        Register<HUDCompassObjectDynamicAsset>(DynamicKind.HUDCompassObject, HUDCompassObjectDynamicAsset.Read, HUDCompassObjectDynamicAsset.Write, HUDCompassObjectDynamicAsset.SupportedLayouts);
        Register<HUDCompassSystemDynamicAsset>(DynamicKind.HUDCompassSystem, HUDCompassSystemDynamicAsset.Read, HUDCompassSystemDynamicAsset.Write, HUDCompassSystemDynamicAsset.SupportedLayouts);
        Register<HUDImageDynamicAsset>(DynamicKind.HUDImage, HUDImageDynamicAsset.Read, HUDImageDynamicAsset.Write, HUDImageDynamicAsset.SupportedLayouts);
        Register<HUDMeterFontDynamicAsset>(DynamicKind.HUDMeterFont, HUDMeterFontDynamicAsset.Read, HUDMeterFontDynamicAsset.Write, HUDMeterFontDynamicAsset.SupportedLayouts);
        Register<HUDMeterUnitDynamicAsset>(DynamicKind.HUDMeterUnit, HUDMeterUnitDynamicAsset.Read, HUDMeterUnitDynamicAsset.Write, HUDMeterUnitDynamicAsset.SupportedLayouts);
        Register<HUDModelDynamicAsset>(DynamicKind.HUDModel, HUDModelDynamicAsset.Read, HUDModelDynamicAsset.Write, HUDModelDynamicAsset.SupportedLayouts);
        Register<HUDTextDynamicAsset>(DynamicKind.HUDText, HUDTextDynamicAsset.Read, HUDTextDynamicAsset.Write, HUDTextDynamicAsset.SupportedLayouts);
        Register<HangableDynamicAsset>(DynamicKind.Hangable, HangableDynamicAsset.Read, HangableDynamicAsset.Write, HangableDynamicAsset.SupportedLayouts);
        Register<INPickupDynamicAsset>(DynamicKind.INPickup, INPickupDynamicAsset.Read, INPickupDynamicAsset.Write, INPickupDynamicAsset.SupportedLayouts);
        Register<IncrediblesIconDynamicAsset>(DynamicKind.IncrediblesIcon, IncrediblesIconDynamicAsset.Read, IncrediblesIconDynamicAsset.Write, IncrediblesIconDynamicAsset.SupportedLayouts);
        Register<InteractionLaunchDynamicAsset>(DynamicKind.InteractionLaunch, InteractionLaunchDynamicAsset.Read, InteractionLaunchDynamicAsset.Write, InteractionLaunchDynamicAsset.SupportedLayouts);
        Register<InteractionLiftDynamicAsset>(DynamicKind.InteractionLift, InteractionLiftDynamicAsset.Read, InteractionLiftDynamicAsset.Write, InteractionLiftDynamicAsset.SupportedLayouts);
        Register<InteractionSwitchLeverDynamicAsset>(DynamicKind.InteractionSwitchLever, InteractionSwitchLeverDynamicAsset.Read, InteractionSwitchLeverDynamicAsset.Write, InteractionSwitchLeverDynamicAsset.SupportedLayouts);
        Register<InteractionTurnDynamicAsset>(DynamicKind.InteractionTurn, InteractionTurnDynamicAsset.Read, InteractionTurnDynamicAsset.Write, InteractionTurnDynamicAsset.SupportedLayouts);
        Register<InterestPointerDynamicAsset>(DynamicKind.InterestPointer, InterestPointerDynamicAsset.Read, InterestPointerDynamicAsset.Write, InterestPointerDynamicAsset.SupportedLayouts);
        Register<JSPExtraDataDynamicAsset>(DynamicKind.JSPExtraData, JSPExtraDataDynamicAsset.Read, JSPExtraDataDynamicAsset.Write, JSPExtraDataDynamicAsset.SupportedLayouts);
        Register<LaserBeamDynamicAsset>(DynamicKind.LaserBeam, LaserBeamDynamicAsset.Read, LaserBeamDynamicAsset.Write, LaserBeamDynamicAsset.SupportedLayouts);
        Register<LogicFunctionGeneratorDynamicAsset>(DynamicKind.LogicFunctionGenerator, LogicFunctionGeneratorDynamicAsset.Read, LogicFunctionGeneratorDynamicAsset.Write, LogicFunctionGeneratorDynamicAsset.SupportedLayouts);
        Register<LogicMissionDynamicAsset>(DynamicKind.LogicMission, LogicMissionDynamicAsset.Read, LogicMissionDynamicAsset.Write, LogicMissionDynamicAsset.SupportedLayouts);
        Register<LogicReferenceDynamicAsset>(DynamicKind.LogicReference, LogicReferenceDynamicAsset.Read, LogicReferenceDynamicAsset.Write, LogicReferenceDynamicAsset.SupportedLayouts);
        Register<LogicTaskDynamicAsset>(DynamicKind.LogicTask, LogicTaskDynamicAsset.Read, LogicTaskDynamicAsset.Write, LogicTaskDynamicAsset.SupportedLayouts);
        Register<NPCCoverPointDynamicAsset>(DynamicKind.NPCCoverPoint, NPCCoverPointDynamicAsset.Read, NPCCoverPointDynamicAsset.Write, NPCCoverPointDynamicAsset.SupportedLayouts);
        Register<NPCGroupDynamicAsset>(DynamicKind.NPCGroup, NPCGroupDynamicAsset.Read, NPCGroupDynamicAsset.Write, NPCGroupDynamicAsset.SupportedLayouts);
        Register<NPCNPCCustomAVDynamicAsset>(DynamicKind.NPCNPCCustomAV, NPCNPCCustomAVDynamicAsset.Read, NPCNPCCustomAVDynamicAsset.Write, NPCNPCCustomAVDynamicAsset.SupportedLayouts);
        Register<NPCSettingsDynamicAsset>(DynamicKind.NPCSettings, NPCSettingsDynamicAsset.Read, NPCSettingsDynamicAsset.Write, NPCSettingsDynamicAsset.SupportedLayouts);
        Register<PointerDynamicAsset>(DynamicKind.Pointer, PointerDynamicAsset.Read, PointerDynamicAsset.Write, PointerDynamicAsset.SupportedLayouts);
        Register<PourWidgetDynamicAsset>(DynamicKind.PourWidget, PourWidgetDynamicAsset.Read, PourWidgetDynamicAsset.Write, PourWidgetDynamicAsset.SupportedLayouts);
        Register<RaceTimerDynamicAsset>(DynamicKind.RaceTimer, RaceTimerDynamicAsset.Read, RaceTimerDynamicAsset.Write, RaceTimerDynamicAsset.SupportedLayouts);
        Register<RbandCameraAssetDynamicAsset>(DynamicKind.RbandCameraAsset, RbandCameraAssetDynamicAsset.Read, RbandCameraAssetDynamicAsset.Write, RbandCameraAssetDynamicAsset.SupportedLayouts);
        Register<RingDynamicAsset>(DynamicKind.Ring, RingDynamicAsset.Read, RingDynamicAsset.Write, RingDynamicAsset.SupportedLayouts);
        Register<RingControlDynamicAsset>(DynamicKind.RingControl, RingControlDynamicAsset.Read, RingControlDynamicAsset.Write, RingControlDynamicAsset.SupportedLayouts);
        Register<RubbleGeneratorDynamicAsset>(DynamicKind.RubbleGenerator, RubbleGeneratorDynamicAsset.Read, RubbleGeneratorDynamicAsset.Write, RubbleGeneratorDynamicAsset.SupportedLayouts);
        Register<TalkBoxDynamicAsset>(DynamicKind.TalkBox, TalkBoxDynamicAsset.Read, TalkBoxDynamicAsset.Write, TalkBoxDynamicAsset.SupportedLayouts);
        Register<TaskBoxDynamicAsset>(DynamicKind.TaskBox, TaskBoxDynamicAsset.Read, TaskBoxDynamicAsset.Write, TaskBoxDynamicAsset.SupportedLayouts);
        Register<TaxiDynamicAsset>(DynamicKind.Taxi, TaxiDynamicAsset.Read, TaxiDynamicAsset.Write, TaxiDynamicAsset.SupportedLayouts);
        Register<TeleportDynamicAsset>(DynamicKind.Teleport, TeleportDynamicAsset.Read, TeleportDynamicAsset.Write, TeleportDynamicAsset.SupportedLayouts);
        Register<TextBoxDynamicAsset>(DynamicKind.TextBox, TextBoxDynamicAsset.Read, TextBoxDynamicAsset.Write, TextBoxDynamicAsset.SupportedLayouts);
        Register<TrainCarDynamicAsset>(DynamicKind.TrainCar, TrainCarDynamicAsset.Read, TrainCarDynamicAsset.Write, TrainCarDynamicAsset.SupportedLayouts);
        Register<TrainJunctionDynamicAsset>(DynamicKind.TrainJunction, TrainJunctionDynamicAsset.Read, TrainJunctionDynamicAsset.Write, TrainJunctionDynamicAsset.SupportedLayouts);
        Register<TurretDynamicAsset>(DynamicKind.Turret, TurretDynamicAsset.Read, TurretDynamicAsset.Write, TurretDynamicAsset.SupportedLayouts);
        Register<TwiddlerDynamicAsset>(DynamicKind.Twiddler, TwiddlerDynamicAsset.Read, TwiddlerDynamicAsset.Write, TwiddlerDynamicAsset.SupportedLayouts);
        Register<UIBoxDynamicAsset>(DynamicKind.UIBox, UIBoxDynamicAsset.Read, UIBoxDynamicAsset.Write, UIBoxDynamicAsset.SupportedLayouts);
        Register<UIControllerDynamicAsset>(DynamicKind.UIController, UIControllerDynamicAsset.Read, UIControllerDynamicAsset.Write, UIControllerDynamicAsset.SupportedLayouts);
        Register<UIImageDynamicAsset>(DynamicKind.UIImage, UIImageDynamicAsset.Read, UIImageDynamicAsset.Write, UIImageDynamicAsset.SupportedLayouts);
        Register<UIModelDynamicAsset>(DynamicKind.UIModel, UIModelDynamicAsset.Read, UIModelDynamicAsset.Write, UIModelDynamicAsset.SupportedLayouts);
        Register<UITextDynamicAsset>(DynamicKind.UIText, UITextDynamicAsset.Read, UITextDynamicAsset.Write, UITextDynamicAsset.SupportedLayouts);
        Register<UITextUserStringDynamicAsset>(DynamicKind.UITextUserString, UITextUserStringDynamicAsset.Read, UITextUserStringDynamicAsset.Write, UITextUserStringDynamicAsset.SupportedLayouts);
        Register<VentDynamicAsset>(DynamicKind.Vent, VentDynamicAsset.Read, VentDynamicAsset.Write, VentDynamicAsset.SupportedLayouts);
        Register<VentTypeDynamicAsset>(DynamicKind.VentType, VentTypeDynamicAsset.Read, VentTypeDynamicAsset.Write, VentTypeDynamicAsset.SupportedLayouts);
    }

    /// <summary>
    /// Registers <typeparamref name="T"/> as <paramref name="kind"/>'s typed model, replacing
    /// whatever was there.
    /// </summary>
    /// <param name="kind">The <see cref="DynamicKind"/> to register against.</param>
    /// <param name="read">Reads <typeparamref name="T"/>'s own fields.</param>
    /// <param name="write">Writes <typeparamref name="T"/>'s own fields.</param>
    /// <param name="layouts">
    /// Every game and <see cref="Physical.IDynamicAsset.Version"/> pair <paramref name="read"/>
    /// understands. The same version can be laid out differently in different games.
    /// </param>
    public static void Register<T>(DynamicKind kind, ReadFunc<T> read, WriteFunc<T> write, IReadOnlySet<(GameVersion Game, short Version)> layouts)
        where T : DynamicAsset, new() =>
        Handlers[kind] = new Handler(
            () => new T(),
            (asset, reader, profile) => read((T)asset, reader, profile),
            (asset, writer, profile) => write((T)asset, writer, profile),
            layouts);

    /// <summary>
    /// Creates the <see cref="DynamicAsset"/> a dynamic of <paramref name="kind"/> and
    /// <paramref name="version"/> reads into under <paramref name="game"/>.
    /// </summary>
    public static DynamicAsset Create(DynamicKind kind, short version, GameVersion game) =>
        IsModeled(kind, version, game) ? Handlers[kind].Create() : new GenericDynamicAsset(kind);

    /// <summary>
    /// Whether a dynamic of <paramref name="kind"/> and <paramref name="version"/> has a typed model
    /// under <paramref name="game"/>.
    /// </summary>
    public static bool IsModeled(DynamicKind kind, short version, GameVersion game) =>
        Handlers.TryGetValue(kind, out var handler) && handler.Layouts.Contains((game, version));

    /// <summary>Every kind and version with a typed model under <paramref name="game"/>.</summary>
    public static IEnumerable<(DynamicKind Kind, short Version)> LayoutsOf(GameVersion game) =>
        from handler in Handlers
        from layout in handler.Value.Layouts
        where layout.Game == game
        select (handler.Key, layout.Version);

    /// <summary>
    /// Reads <paramref name="asset"/>'s own fields, if it has a typed model.
    /// </summary>
    public static void ReadBody(DynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        HandlerFor(asset)?.Read(asset, reader, profile);

    /// <summary>
    /// Writes <paramref name="asset"/>'s own fields, if it has a typed model.
    /// </summary>
    public static void WriteBody(DynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        HandlerFor(asset)?.Write(asset, writer, profile);

    private static Handler? HandlerFor(DynamicAsset asset) =>
        asset is not GenericDynamicAsset && Handlers.TryGetValue(asset.Kind, out var handler) ? handler : null;
}
