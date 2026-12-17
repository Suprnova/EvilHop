using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Assets;

/// <summary>
/// What the games' own archives store for an asset of a given type where its data doesn't decide it, for
/// authoring a new one.
/// </summary>
public static class AssetDefaults
{
    /// <summary>
    /// A bit no <see cref="AssetFlags"/> member names, as its meaning is unknown. Only N100F sets it: on
    /// GameCube for every <see cref="AssetType.BSP"/>, <see cref="AssetType.Sound"/> and
    /// <see cref="AssetType.StreamingSound"/>, and on PlayStation 2 for some PAL assets alone.
    /// </summary>
    private const AssetFlags N100FGameCubeFlag = (AssetFlags)0x80000000;

    /// <summary>
    /// The <see cref="AssetFlags"/> an asset of <paramref name="type"/> has in <paramref name="game"/>'s
    /// archives on <paramref name="platform"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Nearly every type has the same flags in every official archive of every game. Where builds
    /// disagree, this gives what the platform's NTSC-U US release has, which is always one value for a type.
    /// </para>
    /// <para>
    /// <see cref="AssetSession.Commit"/> writes these for an asset whose
    /// <see cref="Physical.IAsset.Flags"/> were never set.
    /// </para>
    /// </remarks>
    /// <param name="type">The asset type.</param>
    /// <param name="game">The game the archive is built for.</param>
    /// <param name="platform">The console the archive is built for.</param>
    /// <returns>
    /// The flags, or <see cref="AssetFlags.None"/> for a type no official archive has, which no asset in
    /// one ever carries. A type the other games have but <paramref name="game"/> doesn't gets theirs.
    /// </returns>
    public static AssetFlags FlagsOf(AssetType type, GameVersion game, Platform platform) => (game, platform, type) switch
    {
        (GameVersion.N100F, Platform.GameCube, AssetType.BSP)
            => N100FGameCubeFlag | AssetFlags.SourceFile | AssetFlags.ReadTransform,
        (GameVersion.N100F, Platform.GameCube, AssetType.Sound or AssetType.StreamingSound)
            => N100FGameCubeFlag | AssetFlags.SourceFile,
        (GameVersion.N100F, Platform.PlayStation2, AssetType.Sound or AssetType.StreamingSound)
            => AssetFlags.SourceFile,
        (GameVersion.N100F, Platform.GameCube, AssetType.SoundInfo) or (GameVersion.TSSM, _, AssetType.SoundInfo)
            => AssetFlags.SourceVirtual | AssetFlags.ReadTransform,
        _ => CommonFlagsOf(type)
    };

    /// <summary>The flags <paramref name="type"/> has wherever <see cref="FlagsOf"/> has no exception for it.</summary>
    private static AssetFlags CommonFlagsOf(AssetType type) => type switch
    {
        AssetType.AnimationList or AssetType.AttackTable or AssetType.Boulder or AssetType.Button or
            AssetType.Camera or AssetType.CameraCurve or AssetType.CollisionTable or AssetType.Conditional or
            AssetType.Counter or AssetType.CutsceneManager or AssetType.CutsceneTable or AssetType.DashTrack or
            AssetType.DestructibleAsset or AssetType.DestructibleObject or AssetType.DiscoFloor or
            AssetType.Dispatcher or AssetType.Duplicator or AssetType.Dynamic or AssetType.ElectricArcGenerator or
            AssetType.Environment or AssetType.Fog or AssetType.GrassMesh or AssetType.Group or AssetType.Gust or
            AssetType.Hangable or AssetType.JawDataTable or AssetType.LODTable or AssetType.Light or
            AssetType.LobMaster or AssetType.Marker or AssetType.ModelInfo or AssetType.MovePoint or AssetType.NPC or
            AssetType.NPCSettings or AssetType.NavigationMesh or AssetType.OneLiner or AssetType.ParticleEmitter or
            AssetType.ParticleEmitterProperty or AssetType.ParticleSystem or AssetType.Pendulum or
            AssetType.Pickup or AssetType.PickupTable or AssetType.PickupTypes or AssetType.PipeInfoTable or
            AssetType.Platform or AssetType.Player or AssetType.Portal or AssetType.ProgressScript or
            AssetType.Projectile or AssetType.ReactiveAnimation or AssetType.SceneSettings or AssetType.Script or
            AssetType.Shrapnel or AssetType.SimpleObject or AssetType.SimpleShadowTable or AssetType.SlideProperty or
            AssetType.SoundEffect or AssetType.SoundFX or AssetType.SoundGroup or AssetType.SoundInfo or
            AssetType.Spline or AssetType.SplinePath or AssetType.Surface or AssetType.SurfaceMapper or
            AssetType.Text or AssetType.ThrowableTable or AssetType.Timer or AssetType.Trigger or AssetType.UI or
            AssetType.UIFont or AssetType.UIMotion or AssetType.Villain or AssetType.VillainProperties or
            AssetType.Volume or AssetType.Wireframe or AssetType.ZipLine
            => AssetFlags.SourceVirtual,

        AssetType.AnimationTable or AssetType.JSP or AssetType.StreamingTexture or AssetType.Subtitles or
            AssetType.Texture
            => AssetFlags.SourceVirtual | AssetFlags.ReadTransform,

        AssetType.BinkVideo or AssetType.Cutscene or AssetType.Fly or AssetType.RawImage
            => AssetFlags.SourceFile,

        AssetType.BSP or AssetType.Model
            => AssetFlags.SourceFile | AssetFlags.ReadTransform,

        AssetType.Animation or AssetType.Credits or AssetType.CutsceneStreamingSound or AssetType.MorphTarget or
            AssetType.Sound or AssetType.StreamingSound
            => AssetFlags.SourceFile | AssetFlags.WriteTransform,

        AssetType.LightKit
            => AssetFlags.SourceFile | AssetFlags.ReadTransform | AssetFlags.WriteTransform,

        _ => AssetFlags.None
    };
}
