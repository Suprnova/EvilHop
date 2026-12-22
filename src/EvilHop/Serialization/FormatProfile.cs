using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Globalization;
using System.Text;

namespace EvilHop.Serialization;

/// <summary>
/// The format quirks a serializer reads a HIP archive with, beyond the shared block envelope every
/// game agrees on.
/// </summary>
/// <param name="Game">
/// The game this profile belongs to.
/// </param>
/// <param name="Platform">
/// The console this build targets, or <see langword="null"/> when none is stated. Every archive
/// observed agrees with its console's hardware byte order and disc sector size, so
/// <see cref="Platform"/> alone determines both rather than letting them vary independently. The
/// block layer never reads it; the asset layer needs it, and refuses to open assets without it.
/// </param>
/// <param name="PlatformFieldOrder">
/// Which fields a <see cref="PackagePlatform"/>'s strings maps to.
/// </param>
/// <param name="StreamDataHasPaddingField">
/// Whether a <see cref="StreamData"/> content leads with a padding-amount field before its data.
/// </param>
/// <param name="EntityHasPadding">
/// Whether a <see cref="EntityAsset"/> on-disk layout inserts four bytes of padding after its four
/// flag bytes. True for <see cref="GameVersion.BFBB"/> release builds, false for every other game,
/// including beta builds - and false, via a <c>BuildProfiles.json</c> override, for BFBB's leftover
/// <c>gl/Working</c>/<c>gl/New Folder</c> archives, which predate the padding: the four bytes there
/// are the entity's <c>SurfaceId</c>, which the padding later displaced.
/// </param>
/// <param name="EntityHasExtendedFields">
/// Whether an <see cref="EntityAsset"/> on-disk layout includes <c>SurfaceId</c>, <c>ColorMultiplier</c>,
/// <c>SeeThroughSpeed</c>, and <c>AnimListId</c> after <c>Scale</c>/before <c>ModelId</c>. False only for
/// <see cref="GameVersion.N100F"/>'s 2001-06-11 prototype, whose entities are just flags, angle,
/// position, scale, and a model ID; true everywhere else, including every later N100F build.
/// </param>
/// <param name="PickupTypesHasPulseFields">
/// Whether a <see cref="PickupTypesAsset.Entry"/> carries <see cref="PickupTypesAsset.Entry.PulseModelId"/>,
/// <see cref="PickupTypesAsset.Entry.PulseTime"/>, <see cref="PickupTypesAsset.Entry.PulseAddScale"/>,
/// <see cref="PickupTypesAsset.Entry.PulseMoveDown"/>, and <see cref="PickupTypesAsset.Entry.ColorMultiplier"/>.
/// True everywhere except Incredibles' <c>prototype_2004-07-19</c> build, whose pickup pulse effect
/// and tint hadn't been added yet.
/// </param>
/// <param name="LinkHasExtendedFields">
/// Whether a <see cref="Link"/> is followed by <see cref="Link.ParamWidgetAssetId"/> and
/// <see cref="Link.CheckAssetId"/> - 32 bytes per link rather than 24. False only for
/// <see cref="GameVersion.N100F"/>'s 2001-06-11 prototype; true everywhere else.
/// </param>
/// <param name="TriggerHasDirectionAndFlags">
/// Whether a <see cref="TriggerAsset"/> carries a <see cref="TriggerAsset.Direction"/> and
/// <see cref="TriggerAsset.Flags"/> after its four trigger positions. False only for
/// <see cref="GameVersion.N100F"/>'s 2001-06-11 prototype, whose triggers are just the four
/// positions; true everywhere else.
/// </param>
/// <param name="CameraHasExtendedFields">
/// Whether a <see cref="CameraAsset"/> carries <see cref="CameraAsset.ViewOffset"/>,
/// <see cref="CameraAsset.OffsetStartFrames"/>, <see cref="CameraAsset.OffsetEndFrames"/>,
/// <see cref="CameraAsset.MarkerId1"/>, and <see cref="CameraAsset.MarkerId2"/>, and a 24-byte
/// rather than 16-byte type-specific region. False only for <see cref="GameVersion.N100F"/>'s
/// 2001-06-11 prototype; true everywhere else.
/// </param>
/// <param name="AnimationTableHasStateSpeed">
/// Whether an <see cref="AnimationTableAsset.State"/> carries <see cref="AnimationTableAsset.State.Speed"/>
/// after <see cref="Physical.IAnimationTableState.EffectOffset"/>. False only for
/// <see cref="GameVersion.N100F"/>'s 2001-06-11 prototype, whose states are just the first four
/// fields; true everywhere else.
/// </param>
/// <param name="EnvironmentHasExtendedFields">
/// Whether an <see cref="EnvironmentAsset"/> carries anything beyond <see cref="EnvironmentAsset.BspId"/>
/// and <see cref="EnvironmentAsset.StartCameraId"/> - climate, lighting, and the secondary BSP/mapper
/// IDs. False only for <see cref="GameVersion.N100F"/>'s 2001-06-11 prototype, whose environments are
/// just those two IDs; true everywhere else.
/// </param>
/// <param name="NPCHasExtendedFields">
/// Whether an <see cref="NPCAsset"/> carries its combat/AI stat block (<see cref="NPCAsset.ActivateRadius"/>
/// through <see cref="NPCAsset.MinGameDifficulty"/>). False only for <see cref="GameVersion.N100F"/>'s
/// 2001-06-11 prototype: real archives from that build carry a fixed 72-byte region there whose field
/// boundaries can't be determined from the identical placeholder data every observed instance has, so
/// it's preserved as <see cref="Asset.GetUnparsedTail"/> instead of being decoded. True everywhere else.
/// </param>
/// <param name="SurfaceHasDamageFields">
/// Whether a <see cref="SurfaceAsset"/> carries <see cref="SurfaceAsset.DamageTimer"/> and
/// <see cref="SurfaceAsset.DamageBounce"/> after <see cref="SurfaceAsset.WallJumpScaleY"/>. True for
/// every real build; false only via a <c>BuildProfiles.json</c> override for BFBB's unused <c>b301</c>
/// level and its leftover <c>gl/Working</c>/<c>gl/New Folder</c> archives, whose <c>SURF</c>s are
/// frozen at a layout that predates those two fields.
/// </param>
/// <param name="VillainHasTaskWidgetSecondId">
/// Whether a <see cref="VillainAsset"/> carries <see cref="VillainAsset.TaskWidgetSecondId"/> after
/// <see cref="VillainAsset.TaskWidgetPrimeId"/>. True for every real build; false only via a
/// <c>BuildProfiles.json</c> override for BFBB's leftover <c>gl/Working</c>/<c>gl/New Folder</c>
/// archives, whose <c>VILN</c>s are frozen at a layout that predates the field.
/// </param>
/// <param name="TimerHasRandomRange">
/// Whether a <see cref="TimerAsset"/> carries <see cref="TimerAsset.RandomRange"/> after
/// <see cref="TimerAsset.Seconds"/>. Independent of <see cref="GameVersion.N100F"/>, which never has
/// it regardless of this switch. True for every real build; false only via a
/// <c>BuildProfiles.json</c> override for BFBB's leftover <c>gl/Working</c>/<c>gl/New Folder</c>
/// archives, whose <c>TIMR</c>s are frozen at a layout that predates the field.
/// </param>
/// <param name="DestructibleObjectHasSwapEffects">
/// Whether a <see cref="DestructibleObjectAsset"/> carries <see cref="DestructibleObjectAsset.HitSfxId"/>,
/// <see cref="DestructibleObjectAsset.HitModelId"/>, and <see cref="DestructibleObjectAsset.DestroyModelId"/>
/// after <see cref="DestructibleObjectAsset.DestroySfxId"/> - independent of
/// <see cref="GameVersion.BFBB"/>, which must be the active game for any of the six BFBB-only fields
/// to be read at all. True for every real build; false only via a <c>BuildProfiles.json</c> override
/// for BFBB's leftover <c>gl/Working</c>/<c>gl/New Folder</c> archives, whose <c>DSTR</c>s are frozen
/// at a layout that predates the three fields.
/// </param>
/// <param name="BoulderHasSoundFalloff">
/// Whether a <see cref="BoulderAsset"/> carries <see cref="BoulderAsset.MaxSoundVelocity"/>,
/// <see cref="BoulderAsset.InnerRadius"/>, and <see cref="BoulderAsset.OuterRadius"/> after
/// <see cref="BoulderAsset.MinSoundVelocity"/> - independent of <see cref="GameVersion.BFBB"/>, which
/// must be the active game for <see cref="BoulderAsset.InnerRadius"/>/<see cref="BoulderAsset.OuterRadius"/>
/// to be read at all. True for every real build; false only via a <c>BuildProfiles.json</c> override
/// for BFBB's leftover <c>gl/Working</c>/<c>gl/New Folder</c> archives, whose <c>BOUL</c>s are frozen
/// at a layout that predates the three fields.
/// </param>
/// <param name="ShrapnelHasExtendedFragFields">
/// Whether a <see cref="ShrapnelAsset"/>'s BFBB <see cref="ShrapnelAsset.FragmentKind.Particle"/> and
/// <see cref="ShrapnelAsset.FragmentKind.Projectile"/> fragments are their full on-disk size (0x1D4/0x90). True
/// for every real build; false only via a <c>BuildProfiles.json</c> override for BFBB's leftover
/// <c>gl/Working</c>/<c>gl/New Folder</c> and Xbox <c>db05</c> archives, whose <c>SHRP</c>s are frozen at a layout that
/// predates several fields both types later grew - 0x1D0/0x58 (or 0x1D0/0x6C when
/// <see cref="ShrapnelProjectileHasIntermediateFields"/> is set) there instead. The fragment payload is
/// stored opaquely (<see cref="ShrapnelAsset.Fragment.Data"/>), so only the smaller total size needs to be
/// known, not which specific fields the size difference corresponds to.
/// </param>
/// <param name="ShrapnelSoundHasExtendedFields">
/// Whether a <see cref="ShrapnelAsset"/>'s BFBB <see cref="ShrapnelAsset.FragmentKind.Sound"/> fragment is
/// 0x4C rather than 0x40. True for every real build; false only via a <c>BuildProfiles.json</c>
/// override for BFBB's <c>db05</c> and its leftover <c>gl/Working</c>/<c>gl/New Folder</c> archives.
/// Tracked separately from <see cref="ShrapnelHasExtendedFragFields"/> because the two do not move
/// together: GameCube <c>db05</c> carries full-size 0x90 projectiles alongside 0x40 sounds, while <c>db01</c>
/// and <c>db02</c> carry 0x4C sounds - so 0x4C is right by default and GameCube <c>db05</c> is the exception.
/// </param>
/// <param name="ShrapnelProjectileHasIntermediateFields">
/// Whether a <see cref="ShrapnelAsset"/>'s BFBB <see cref="ShrapnelAsset.FragmentKind.Projectile"/> fragment is
/// its intermediate on-disk size (0x6C / 108 bytes) when <see cref="ShrapnelHasExtendedFragFields"/> is
/// <see langword="false"/>, rather than its earliest prototype size (0x58 / 88 bytes). False by default;
/// true only via a <c>BuildProfiles.json</c> override for BFBB's leftover Xbox <c>db05</c> archive, whose
/// projectiles were authored after the initial fields were added but before the final extended layout
/// (0x90 / 144 bytes) was introduced.
/// </param>
/// <param name="UIHasForceAlphaWrite">
/// Whether a <see cref="UIBoxDynamicAsset"/> and a <see cref="UIImageDynamicAsset"/> end with
/// <see cref="Physical.IUIBoxDynamicAsset.ForceAlphaWrite"/> and <see cref="Physical.IUIImageDynamicAsset.ForceAlphaWrite"/>
/// and three bytes of padding - independent of <see cref="GameVersion.TSSM"/>, whose images never have it. True everywhere
/// except Incredibles' <c>prototype_2004-07-19</c> build, which predates the field.
/// </param>
/// <param name="FlameEmitterHasSound">
/// Whether an <see cref="GameVersion.Incredibles"/> <see cref="FlameEmitterDynamicAsset"/> of version 4 ends with
/// <see cref="FlameEmitterDynamicAsset.SoundId"/>. True everywhere except Incredibles' <c>prototype_2004-07-19</c> build,
/// which predates the field; other games' version 4 emitters never have it, and version 5 emitters always do.
/// </param>
/// <remarks>
/// Constructed exactly once per game as a <c>DefaultProfile</c> and adjusted everywhere else with
/// the <see langword="with"/> keyword. Every <c>DefaultProfile</c> states no platform.
/// </remarks>
public sealed record FormatProfile(
    GameVersion Game,
    Platform? Platform,
    PlatformFieldOrder PlatformFieldOrder,
    bool StreamDataHasPaddingField,
    bool EntityHasPadding = false,
    bool EntityHasExtendedFields = true,
    bool PickupTypesHasPulseFields = true,
    bool LinkHasExtendedFields = true,
    bool TriggerHasDirectionAndFlags = true,
    bool CameraHasExtendedFields = true,
    bool AnimationTableHasStateSpeed = true,
    bool EnvironmentHasExtendedFields = true,
    bool NPCHasExtendedFields = true,
    bool SurfaceHasDamageFields = true,
    bool VillainHasTaskWidgetSecondId = true,
    bool TimerHasRandomRange = true,
    bool DestructibleObjectHasSwapEffects = true,
    bool BoulderHasSoundFalloff = true,
    bool ShrapnelHasExtendedFragFields = true,
    bool ShrapnelSoundHasExtendedFields = true,
    bool ShrapnelProjectileHasIntermediateFields = false,
    bool UIHasForceAlphaWrite = true,
    bool FlameEmitterHasSound = true)
{
    /// <summary>
    /// The byte order of an asset's own fields, as opposed to the block envelope's, which is always
    /// big-endian regardless of platform.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="Platform"/> is <see langword="null"/>.</exception>
    public Endianness Endianness => Platform switch
    {
        Common.Platform.GameCube => Endianness.Big,
        null => throw new InvalidOperationException($"A {nameof(FormatProfile)} with no {nameof(Platform)} has no asset byte order."),
        _ => Endianness.Little
    };

    /// <summary>
    /// Prints every member, as the generated method would, but leaves <see cref="Endianness"/> blank when no
    /// <see cref="Platform"/> is stated, where reading it throws.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        Endianness? endianness = Platform is null ? null : Endianness;
        builder.Append(CultureInfo.InvariantCulture,
            $"Game = {Game}, " +
            $"Platform = {Platform}, " +
            $"PlatformFieldOrder = {PlatformFieldOrder}, " +
            $"StreamDataHasPaddingField = {StreamDataHasPaddingField}, " +
            $"EntityHasPadding = {EntityHasPadding}, " +
            $"EntityHasExtendedFields = {EntityHasExtendedFields}, " +
            $"PickupTypesHasPulseFields = {PickupTypesHasPulseFields}, " +
            $"LinkHasExtendedFields = {LinkHasExtendedFields}, " +
            $"TriggerHasDirectionAndFlags = {TriggerHasDirectionAndFlags}, " +
            $"CameraHasExtendedFields = {CameraHasExtendedFields}, " +
            $"AnimationTableHasStateSpeed = {AnimationTableHasStateSpeed}, " +
            $"EnvironmentHasExtendedFields = {EnvironmentHasExtendedFields}, " +
            $"NPCHasExtendedFields = {NPCHasExtendedFields}, " +
            $"SurfaceHasDamageFields = {SurfaceHasDamageFields}, " +
            $"VillainHasTaskWidgetSecondId = {VillainHasTaskWidgetSecondId}, " +
            $"TimerHasRandomRange = {TimerHasRandomRange}, " +
            $"DestructibleObjectHasSwapEffects = {DestructibleObjectHasSwapEffects}, " +
            $"BoulderHasSoundFalloff = {BoulderHasSoundFalloff}, " +
            $"ShrapnelHasExtendedFragFields = {ShrapnelHasExtendedFragFields}, " +
            $"ShrapnelSoundHasExtendedFields = {ShrapnelSoundHasExtendedFields}, " +
            $"ShrapnelProjectileHasIntermediateFields = {ShrapnelProjectileHasIntermediateFields}, " +
            $"UIHasForceAlphaWrite = {UIHasForceAlphaWrite}, " +
            $"FlameEmitterHasSound = {FlameEmitterHasSound}, " +
            $"Endianness = {endianness}");
        return true;
    }
}

/// <summary>
/// Which field a <see cref="PackagePlatform"/> block's run of strings maps to.
/// </summary>
public enum PlatformFieldOrder
{
    /// <summary>
    /// <c>PlatformId, PlatformName, Region, Language, GameName</c>.
    /// </summary>
    PlatformNameRegionLanguage,

    /// <summary>
    /// <c>PlatformId, Language, Region, GameName</c>.
    /// </summary>
    LanguageRegion
}
