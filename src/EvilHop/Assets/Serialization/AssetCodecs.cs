using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Maps each <see cref="AssetType"/> to the codec that reads and writes it.
/// </summary>
/// <remarks>
/// Every known type is seeded at static construction with a generic handler for its shape. Registering
/// a concrete codec overwrites that entry, mirroring
/// <see cref="Serializer.RegisterBlock{T}(Func{T}, Action{EndianReader, T, uint}?, Action{EndianWriter, T}?)"/>.
/// </remarks>
internal static class AssetCodecs
{
    /// <summary>
    /// Reads one asset from a reader scoped to its slice of the asset stream.
    /// </summary>
    internal delegate Asset ReadFunc(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile);

    /// <summary>
    /// Writes one asset's data.
    /// </summary>
    internal delegate void WriteFunc(Asset asset, EndianWriter writer, FormatProfile profile);

    /// <summary>
    /// Reads one asset of type <typeparamref name="T"/> from a reader scoped to its slice of the
    /// asset stream.
    /// </summary>
    internal delegate T ReadFunc<out T>(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
        where T : Asset;

    /// <summary>
    /// Writes one asset of type <typeparamref name="T"/>'s data.
    /// </summary>
    internal delegate void WriteFunc<in T>(T asset, EndianWriter writer, FormatProfile profile)
        where T : Asset;

    private readonly record struct CodecHandler(ReadFunc Read, WriteFunc Write, SupportState Support, IReadOnlySet<GameVersion>? Games = null);

    private static readonly Dictionary<AssetType, CodecHandler> Handlers = [];

    /// <summary>
    /// Used for any <see cref="AssetType"/> with no entry at all.
    /// </summary>
    private static readonly CodecHandler Fallback = new(ReadPlain, WritePlain, SupportState.Untyped);

    // One handler per shape, built once: a type whose codec doesn't read the game resolves to its
    // shape's handler at every read, and wrapping the shape's functions again would allocate each time.
    private static readonly CodecHandler BaseShape = new(ZeroSizeAware(ReadBase), Guarded<BaseAsset>(WriteBase), SupportState.Untyped);
    private static readonly CodecHandler EntityShape = new(ZeroSizeAware(ReadEntity), Guarded<EntityAsset>(WriteEntity), SupportState.Untyped);
    private static readonly CodecHandler DynamicShape = new(ZeroSizeAware(ReadDynamic), Guarded<DynamicAsset>(DynamicAsset.Write), SupportState.Untyped);
    private static readonly CodecHandler PayloadShape = new(ReadPayload, Guarded<PayloadAsset>(WritePayload), SupportState.Payload);

    static AssetCodecs()
    {
        RegisterGenericShapes();
        RegisterConcreteCodecs();
    }

    /// <summary>
    /// Registers every asset type with a real, hand-written codec. Each entry just points at its
    /// type's own <c>Read</c>/<c>Write</c> pair - the logic, including any per-game branching,
    /// lives with the asset class itself, not here.
    /// </summary>
    private static void RegisterConcreteCodecs()
    {
        Register(AssetType.Animation, AnimationAsset.Read, AnimationAsset.Write, AnimationAsset.SupportedGames, AnimationAsset.IsAnimation);
        Register(AssetType.AnimationList, AnimationListAsset.Read, AnimationListAsset.Write, AnimationListAsset.SupportedGames);
        Register(AssetType.AnimationTable, AnimationTableAsset.Read, AnimationTableAsset.Write, AnimationTableAsset.SupportedGames);
        Register(AssetType.AttackTable, AttackTableAsset.Read, AttackTableAsset.Write, AttackTableAsset.SupportedGames);
        Register(AssetType.Boulder, BoulderAsset.Read, BoulderAsset.Write, BoulderAsset.SupportedGames);
        Register(AssetType.Button, ButtonAsset.Read, ButtonAsset.Write, ButtonAsset.SupportedGames);
        Register(AssetType.Camera, CameraAsset.Read, CameraAsset.Write, CameraAsset.SupportedGames);
        Register(AssetType.CameraCurve, CameraCurveAsset.Read, CameraCurveAsset.Write, CameraCurveAsset.SupportedGames);
        Register(AssetType.CollisionTable, CollisionTableAsset.Read, CollisionTableAsset.Write, CollisionTableAsset.SupportedGames);
        Register(AssetType.Conditional, ConditionalAsset.Read, ConditionalAsset.Write, ConditionalAsset.SupportedGames);
        Register(AssetType.Counter, CounterAsset.Read, CounterAsset.Write, CounterAsset.SupportedGames);
        Register(AssetType.Credits, CreditsAsset.Read, CreditsAsset.Write, CreditsAsset.SupportedGames);
        Register(AssetType.Cutscene, CutsceneAsset.Read, CutsceneAsset.Write, CutsceneAsset.SupportedGames);
        Register(AssetType.CutsceneManager, CutsceneManagerAsset.Read, CutsceneManagerAsset.Write, CutsceneManagerAsset.SupportedGames);
        Register(AssetType.CutsceneTable, CutsceneTableAsset.Read, CutsceneTableAsset.Write, CutsceneTableAsset.SupportedGames);
        Register(AssetType.DashTrack, DashTrackAsset.Read, DashTrackAsset.Write, DashTrackAsset.SupportedGames);
        Register(AssetType.DestructibleAsset, DestructibleAsset.Read, DestructibleAsset.Write, DestructibleAsset.SupportedGames);
        Register(AssetType.DestructibleObject, DestructibleObjectAsset.Read, DestructibleObjectAsset.Write, DestructibleObjectAsset.SupportedGames);
        Register(AssetType.DiscoFloor, DiscoFloorAsset.Read, DiscoFloorAsset.Write, DiscoFloorAsset.SupportedGames);
        Register(AssetType.Dispatcher, DispatcherAsset.Read, DispatcherAsset.Write, DispatcherAsset.SupportedGames);
        Register(AssetType.Duplicator, DuplicatorAsset.Read, DuplicatorAsset.Write, DuplicatorAsset.SupportedGames);
        Register(AssetType.Dynamic, DynamicAsset.Read, DynamicAsset.Write, DynamicAsset.SupportedGames);
        Register(AssetType.ElectricArcGenerator, ElectricArcGeneratorAsset.Read, ElectricArcGeneratorAsset.Write, ElectricArcGeneratorAsset.SupportedGames);
        Register(AssetType.Environment, EnvironmentAsset.Read, EnvironmentAsset.Write, EnvironmentAsset.SupportedGames);
        Register(AssetType.Fly, FlyAsset.Read, FlyAsset.Write, FlyAsset.SupportedGames);
        Register(AssetType.Fog, FogAsset.Read, FogAsset.Write, FogAsset.SupportedGames);
        Register(AssetType.GrassMesh, GrassMeshAsset.Read, GrassMeshAsset.Write, GrassMeshAsset.SupportedGames);
        Register(AssetType.Group, GroupAsset.Read, GroupAsset.Write, GroupAsset.SupportedGames);
        Register(AssetType.Gust, GustAsset.Read, GustAsset.Write, GustAsset.SupportedGames);
        Register(AssetType.Hangable, HangableAsset.Read, HangableAsset.Write, HangableAsset.SupportedGames);
        Register(AssetType.JawDataTable, JawDataTableAsset.Read, JawDataTableAsset.Write, JawDataTableAsset.SupportedGames);
        Register(AssetType.Light, LightAsset.Read, LightAsset.Write, LightAsset.SupportedGames);
        Register(AssetType.LightKit, LightKitAsset.Read, LightKitAsset.Write, LightKitAsset.SupportedGames);
        Register(AssetType.LobMaster, LobMasterAsset.Read, LobMasterAsset.Write, LobMasterAsset.SupportedGames);
        Register(AssetType.LODTable, LODTableAsset.Read, LODTableAsset.Write, LODTableAsset.SupportedGames);
        Register(AssetType.Marker, MarkerAsset.Read, MarkerAsset.Write, MarkerAsset.SupportedGames);
        Register(AssetType.ModelInfo, ModelInfoAsset.Read, ModelInfoAsset.Write, ModelInfoAsset.SupportedGames);
        Register(AssetType.MorphTarget, MorphTargetAsset.Read, MorphTargetAsset.Write, MorphTargetAsset.SupportedGames);
        Register(AssetType.MovePoint, MovePointAsset.Read, MovePointAsset.Write, MovePointAsset.SupportedGames);
        Register(AssetType.NavigationMesh, NavigationMeshAsset.Read, NavigationMeshAsset.Write, NavigationMeshAsset.SupportedGames);
        Register(AssetType.NPC, NPCAsset.Read, NPCAsset.Write, NPCAsset.SupportedGames);
        Register(AssetType.NPCSettings, NPCSettingsAsset.Read, NPCSettingsAsset.Write, NPCSettingsAsset.SupportedGames);
        Register(AssetType.OneLiner, OneLinerAsset.Read, OneLinerAsset.Write, OneLinerAsset.SupportedGames);
        Register(AssetType.ParticleEmitter, ParticleEmitterAsset.Read, ParticleEmitterAsset.Write, ParticleEmitterAsset.SupportedGames);
        Register(AssetType.ParticleEmitterProperty, ParticleEmitterPropertyAsset.Read, ParticleEmitterPropertyAsset.Write, ParticleEmitterPropertyAsset.SupportedGames);
        Register(AssetType.ParticleSystem, ParticleSystemAsset.Read, ParticleSystemAsset.Write, ParticleSystemAsset.SupportedGames);
        Register(AssetType.Pendulum, PendulumAsset.Read, PendulumAsset.Write, PendulumAsset.SupportedGames);
        Register(AssetType.Pickup, PickupAsset.Read, PickupAsset.Write, PickupAsset.SupportedGames);
        Register(AssetType.PickupTable, PickupTableAsset.Read, PickupTableAsset.Write, PickupTableAsset.SupportedGames);
        Register(AssetType.PickupTypes, PickupTypesAsset.Read, PickupTypesAsset.Write, PickupTypesAsset.SupportedGames);
        Register(AssetType.PipeInfoTable, PipeInfoTableAsset.Read, PipeInfoTableAsset.Write, PipeInfoTableAsset.SupportedGames);
        Register(AssetType.Platform, PlatformAsset.Read, PlatformAsset.Write, PlatformAsset.SupportedGames);
        Register(AssetType.Player, PlayerAsset.Read, PlayerAsset.Write, PlayerAsset.SupportedGames);
        Register(AssetType.Portal, PortalAsset.Read, PortalAsset.Write, PortalAsset.SupportedGames);
        Register(AssetType.ProgressScript, ProgressScriptAsset.Read, ProgressScriptAsset.Write, ProgressScriptAsset.SupportedGames);
        Register(AssetType.Projectile, ProjectileAsset.Read, ProjectileAsset.Write, ProjectileAsset.SupportedGames);
        Register(AssetType.ReactiveAnimation, ReactiveAnimationAsset.Read, ReactiveAnimationAsset.Write, ReactiveAnimationAsset.SupportedGames);
        Register(AssetType.SceneSettings, SceneSettingsAsset.Read, SceneSettingsAsset.Write, SceneSettingsAsset.SupportedGames);
        Register(AssetType.Script, ScriptAsset.Read, ScriptAsset.Write, ScriptAsset.SupportedGames);
        Register(AssetType.Shrapnel, ShrapnelAsset.Read, ShrapnelAsset.Write, ShrapnelAsset.SupportedGames);
        Register(AssetType.SimpleObject, SimpleObjectAsset.Read, SimpleObjectAsset.Write, SimpleObjectAsset.SupportedGames);
        Register(AssetType.SimpleShadowTable, SimpleShadowTableAsset.Read, SimpleShadowTableAsset.Write, SimpleShadowTableAsset.SupportedGames);
        Register(AssetType.SlideProperty, SlidePropertyAsset.Read, SlidePropertyAsset.Write, SlidePropertyAsset.SupportedGames);
        Register(AssetType.SoundEffect, SoundEffectAsset.Read, SoundEffectAsset.Write, SoundEffectAsset.SupportedGames);
        Register(AssetType.SoundFX, SoundFXAsset.Read, SoundFXAsset.Write, SoundFXAsset.SupportedGames);
        Register(AssetType.SoundGroup, SoundGroupAsset.Read, SoundGroupAsset.Write, SoundGroupAsset.SupportedGames);
        Register(AssetType.SoundInfo, SoundInfoAsset.Read, SoundInfoAsset.Write, SoundInfoAsset.SupportedGames);
        Register(AssetType.Spline, SplineAsset.Read, SplineAsset.Write, SplineAsset.SupportedGames);
        Register(AssetType.SplinePath, SplinePathAsset.Read, SplinePathAsset.Write, SplinePathAsset.SupportedGames);
        Register(AssetType.Subtitles, SubtitlesAsset.Read, SubtitlesAsset.Write, SubtitlesAsset.SupportedGames);
        Register(AssetType.Surface, SurfaceAsset.Read, SurfaceAsset.Write, SurfaceAsset.SupportedGames);
        Register(AssetType.SurfaceMapper, SurfaceMapperAsset.Read, SurfaceMapperAsset.Write, SurfaceMapperAsset.SupportedGames);
        Register(AssetType.Text, TextAsset.Read, TextAsset.Write, TextAsset.SupportedGames);
        Register(AssetType.ThrowableTable, ThrowableTableAsset.Read, ThrowableTableAsset.Write, ThrowableTableAsset.SupportedGames);
        Register(AssetType.Timer, TimerAsset.Read, TimerAsset.Write, TimerAsset.SupportedGames);
        Register(AssetType.Trigger, TriggerAsset.Read, TriggerAsset.Write, TriggerAsset.SupportedGames);
        Register(AssetType.UI, UIAsset.Read, UIAsset.Write, UIAsset.SupportedGames);
        Register(AssetType.UIFont, UIFontAsset.Read, UIFontAsset.Write, UIFontAsset.SupportedGames);
        Register(AssetType.UIMotion, UIMotionAsset.Read, UIMotionAsset.Write, UIMotionAsset.SupportedGames);
        Register(AssetType.Villain, VillainAsset.Read, VillainAsset.Write, VillainAsset.SupportedGames);
        Register(AssetType.VillainProperties, VillainPropertiesAsset.Read, VillainPropertiesAsset.Write, VillainPropertiesAsset.SupportedGames);
        Register(AssetType.Volume, VolumeAsset.Read, VolumeAsset.Write, VolumeAsset.SupportedGames);
        Register(AssetType.Wireframe, WireframeAsset.Read, WireframeAsset.Write, WireframeAsset.SupportedGames);
        Register(AssetType.ZipLine, ZipLineAsset.Read, ZipLineAsset.Write, ZipLineAsset.SupportedGames);
    }

    /// <summary>
    /// Registers <typeparamref name="T"/>'s codec for <paramref name="type"/>, replacing whatever
    /// was there.
    /// </summary>
    /// <typeparam name="T">The <see cref="Asset"/> type this codec produces.</typeparam>
    /// <param name="type">The <see cref="AssetType"/> to register against.</param>
    /// <param name="read">Reads an asset of this type.</param>
    /// <param name="write">Writes an asset of this type.</param>
    /// <param name="games">
    /// Which <see cref="GameVersion"/>s <paramref name="read"/> applies to, or <see langword="null"/>
    /// if every game does.
    /// </param>
    /// <param name="applies">
    /// Whether <paramref name="read"/> applies to the asset a reader is at the start of, leaving the reader there, or
    /// <see langword="null"/> if it does to every one. Another is read as its type's shape, as in a game
    /// <paramref name="read"/> doesn't apply to.
    /// </param>
    public static void Register<T>(
        AssetType type, ReadFunc<T> read, WriteFunc<T> write, IReadOnlySet<GameVersion>? games = null, Func<EndianReader, bool>? applies = null) where T : Asset =>
        Handlers[type] = new CodecHandler(
            applies is null
                ? (data, header, debug, profile) => read(data, header, debug, profile)
                : (data, header, debug, profile) => applies(data) ? read(data, header, debug, profile) : ShapeHandlerFor(type).Read(data, header, debug, profile),
            Guarded(write),
            SupportState.Typed,
            games);

    /// <summary>
    /// Reads one asset, dispatching based on <see cref="AssetHeader.Type"/> and
    /// <see cref="FormatProfile.Game"/>.
    /// </summary>
    public static Asset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile) =>
        ResolveRead(header.Type, profile.Game)(reader, header, debug, profile);

    /// <summary>
    /// Writes one asset's data, dispatching based on its <see cref="Asset.Type"/>.
    /// </summary>
    /// <remarks>
    /// Dispatches on the logical <see cref="Asset.Type"/>, not <c>Physical.Type</c>.
    /// </remarks>
    public static void Write(Asset asset, EndianWriter writer, FormatProfile profile) =>
        Resolve(asset.Type).Write(asset, writer, profile);

    private static CodecHandler Resolve(AssetType type) =>
        Handlers.TryGetValue(type, out var handler) ? handler : Fallback;

    /// <summary>
    /// Resolves the read function for <paramref name="type"/> under <paramref name="game"/>, falling
    /// back to <paramref name="type"/>'s shape-generic reader - or <see cref="Fallback"/> - when its
    /// registered codec declares <paramref name="game"/> unsupported.
    /// </summary>
    private static ReadFunc ResolveRead(AssetType type, GameVersion game) => ResolveFor(type, game).Read;

    /// <summary>
    /// How much of an asset of <paramref name="type"/> read under <paramref name="game"/> is modeled:
    /// the state of the handler a read resolves to.
    /// </summary>
    public static SupportState SupportOf(AssetType type, GameVersion game) => ResolveFor(type, game).Support;

    /// <summary>Every <see cref="AssetType"/> with a handler, typed or not.</summary>
    public static IEnumerable<AssetType> Types => Handlers.Keys;

    private static CodecHandler ResolveFor(AssetType type, GameVersion game)
    {
        var handler = Resolve(type);
        return handler.Games is null || handler.Games.Contains(game) ? handler : ShapeHandlerFor(type);
    }

    private static void RegisterGenericShapes()
    {
        foreach (var (type, shape) in ShapesByType)
            Handlers[type] = ShapeHandler(shape);
    }

    private static CodecHandler ShapeHandlerFor(AssetType type) =>
        ShapesByType.TryGetValue(type, out var shape) ? ShapeHandler(shape) : Fallback;

    private static CodecHandler ShapeHandler(AssetShape shape) => shape switch
    {
        AssetShape.BaseAsset => BaseShape,
        AssetShape.EntityAsset => EntityShape,
        AssetShape.DynamicAsset => DynamicShape,
        AssetShape.Payload => PayloadShape,
        _ => Fallback
    };

    /// <summary>
    /// Wraps a shape-specific reader so an asset with no bytes at all - not even for the shape's
    /// fixed-size prefix - reads as an empty <see cref="GenericAsset"/> instead of throwing.
    /// </summary>
    /// <remarks>
    /// <c>header.Size</c> itself is never zero here - <see cref="AssetSession"/> degrades that case to
    /// an <see cref="EmptyAsset"/> before any codec runs. This instead covers a header whose declared
    /// size falls outside the <c>DPAK</c>'s bounds, which <see cref="AssetSession"/> bounds to an empty
    /// slice.
    /// </remarks>
    private static ReadFunc ZeroSizeAware(ReadFunc read) => (reader, header, debug, profile) =>
        reader.BaseStream.Length - reader.BaseStream.Position == 0
            ? ReadPlain(reader, header, debug, profile)
            : read(reader, header, debug, profile);

    /// <summary>
    /// Wraps a shape-specific writer so a shape mismatch degrades to writing by the asset's own
    /// runtime shape.
    /// </summary>
    private static WriteFunc Guarded<T>(WriteFunc<T> write) where T : Asset =>
        (asset, writer, profile) =>
        {
            if (asset is T typed) write(typed, writer, profile);
            else WriteByShape(asset, writer, profile);
        };

    /// <summary>
    /// Writes <paramref name="asset"/> using the generic writer for its own runtime shape, ignoring
    /// whichever <see cref="AssetType"/>-keyed handler would otherwise apply.
    /// </summary>
    private static void WriteByShape(Asset asset, EndianWriter writer, FormatProfile profile)
    {
        switch (asset)
        {
            case EntityAsset entity: WriteEntity(entity, writer, profile); break;
            case DynamicAsset dynamic: DynamicAsset.Write(dynamic, writer, profile); break;
            case BaseAsset baseAsset: WriteBase(baseAsset, writer, profile); break;
            case PayloadAsset payload: WritePayload(payload, writer, profile); break;
            default: WritePlain(asset, writer, profile); break;
        }
    }

    /// <summary>
    /// Populates <paramref name="asset"/>'s header-sourced fields and reads its
    /// <see cref="BaseAssetPrefix"/> - the two steps every <see cref="BaseAsset"/>-shaped codec
    /// starts with, regardless of what follows.
    /// </summary>
    /// <remarks>
    /// <see cref="BaseAssetPrefix.Read"/> always sets <see cref="Physical.IBaseAsset.LinkCount"/> as
    /// an override, since none of the shapes below parse links into <see cref="BaseAsset.Links"/> - a
    /// future codec that does must not treat this helper's LinkCount as final.
    /// </remarks>
    private static T PopulateBase<T>(T asset, AssetHeader header, AssetDebug debug, EndianReader reader)
        where T : BaseAsset
    {
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        return asset;
    }

    private static GenericAsset ReadPlain(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new GenericAsset(header.Type);
        AssetFields.Populate(asset, header, debug);
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    private static void WritePlain(Asset asset, EndianWriter writer, FormatProfile profile) =>
        writer.Write(asset.GetUnparsedTail());

    private static GenericBaseAsset ReadBase(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = PopulateBase(new GenericBaseAsset(header.Type), header, debug, reader);
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    private static void WriteBase(BaseAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        writer.Write(asset.GetUnparsedTail());
    }

    private static GenericEntityAsset ReadEntity(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = PopulateBase(new GenericEntityAsset(header.Type), header, debug, reader);
        EntityAssetPrefix.Read(asset, reader, profile);
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    private static void WriteEntity(EntityAsset entity, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(entity, writer);
        EntityAssetPrefix.Write(entity, writer, profile);
        writer.Write(entity.GetUnparsedTail());
    }

    private static GenericDynamicAsset ReadDynamic(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = PopulateBase(new GenericDynamicAsset(DynamicAssetPrefix.Peek(reader).Kind), header, debug, reader);
        DynamicAssetPrefix.Read(asset, reader);
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    private static GenericPayloadAsset ReadPayload(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new GenericPayloadAsset(header.Type);
        AssetFields.Populate(asset, header, debug);
        asset.Data = reader.ReadUnmodeledMemory(nameof(PayloadAsset.Data));
        return asset;
    }

    private static void WritePayload(PayloadAsset asset, EndianWriter writer, FormatProfile profile) =>
        writer.Write(asset.Data.Span);

    /// <summary>
    /// The bytes <see cref="Write"/> would write for <paramref name="asset"/>, when they are its payload
    /// verbatim: it is a <see cref="PayloadAsset"/> and its type resolves to the payload handler, the only
    /// one that reports <see cref="SupportState.Payload"/>. Otherwise <see langword="null"/>, and it must
    /// be written. The bytes are the asset's own, not a copy.
    /// </summary>
    internal static ReadOnlyMemory<byte>? VerbatimPayloadOf(Asset asset) =>
        asset is PayloadAsset payload && Resolve(asset.Type).Support == SupportState.Payload ? payload.Data : (ReadOnlyMemory<byte>?)null;

    private enum AssetShape { BaseAsset, EntityAsset, DynamicAsset, Payload }

    /// <summary>
    /// Which shape each known <see cref="AssetType"/> follows.
    /// </summary>
    /// <remarks>
    /// A type absent from this table has no known shape and falls through to <see cref="Fallback"/>.
    /// </remarks>
    private static readonly Dictionary<AssetType, AssetShape> ShapesByType = new()
    {
        [AssetType.Boulder] = AssetShape.EntityAsset,
        [AssetType.Button] = AssetShape.EntityAsset,
        [AssetType.DestructibleObject] = AssetShape.EntityAsset,
        [AssetType.ElectricArcGenerator] = AssetShape.EntityAsset,
        [AssetType.Hangable] = AssetShape.EntityAsset,
        [AssetType.NPC] = AssetShape.EntityAsset,
        [AssetType.Pendulum] = AssetShape.EntityAsset,
        [AssetType.Pickup] = AssetShape.EntityAsset,
        [AssetType.Platform] = AssetShape.EntityAsset,
        [AssetType.Player] = AssetShape.EntityAsset,
        [AssetType.SimpleObject] = AssetShape.EntityAsset,
        [AssetType.Trigger] = AssetShape.EntityAsset,
        [AssetType.UI] = AssetShape.EntityAsset,
        [AssetType.UIFont] = AssetShape.EntityAsset,
        [AssetType.Villain] = AssetShape.EntityAsset,

        [AssetType.Dynamic] = AssetShape.DynamicAsset,

        [AssetType.BSP] = AssetShape.Payload,
        [AssetType.BinkVideo] = AssetShape.Payload,
        [AssetType.JSP] = AssetShape.Payload,
        [AssetType.Model] = AssetShape.Payload,
        [AssetType.RawImage] = AssetShape.Payload,
        [AssetType.Sound] = AssetShape.Payload,
        [AssetType.StreamingSound] = AssetShape.Payload,
        [AssetType.StreamingTexture] = AssetShape.Payload,
        [AssetType.Texture] = AssetShape.Payload,

        [AssetType.Camera] = AssetShape.BaseAsset,
        [AssetType.CameraCurve] = AssetShape.BaseAsset,
        [AssetType.Conditional] = AssetShape.BaseAsset,
        [AssetType.Counter] = AssetShape.BaseAsset,
        [AssetType.CutsceneManager] = AssetShape.BaseAsset,
        [AssetType.DashTrack] = AssetShape.BaseAsset,
        [AssetType.DiscoFloor] = AssetShape.BaseAsset,
        [AssetType.Dispatcher] = AssetShape.BaseAsset,
        [AssetType.Duplicator] = AssetShape.BaseAsset,
        [AssetType.Environment] = AssetShape.BaseAsset,
        [AssetType.Fog] = AssetShape.BaseAsset,
        [AssetType.GrassMesh] = AssetShape.BaseAsset,
        [AssetType.Group] = AssetShape.BaseAsset,
        [AssetType.Gust] = AssetShape.BaseAsset,
        [AssetType.Light] = AssetShape.BaseAsset,
        [AssetType.LobMaster] = AssetShape.BaseAsset,
        [AssetType.MovePoint] = AssetShape.BaseAsset,
        [AssetType.NavigationMesh] = AssetShape.BaseAsset,
        [AssetType.ParticleEmitter] = AssetShape.BaseAsset,
        [AssetType.ParticleEmitterProperty] = AssetShape.BaseAsset,
        [AssetType.ParticleSystem] = AssetShape.BaseAsset,
        [AssetType.PickupTypes] = AssetShape.BaseAsset,
        [AssetType.Portal] = AssetShape.BaseAsset,
        [AssetType.ProgressScript] = AssetShape.BaseAsset,
        [AssetType.Projectile] = AssetShape.BaseAsset,
        [AssetType.ReactiveAnimation] = AssetShape.BaseAsset,
        [AssetType.SceneSettings] = AssetShape.BaseAsset,
        [AssetType.Script] = AssetShape.BaseAsset,
        [AssetType.SlideProperty] = AssetShape.BaseAsset,
        [AssetType.SoundEffect] = AssetShape.BaseAsset,
        [AssetType.SoundFX] = AssetShape.BaseAsset,
        [AssetType.SoundGroup] = AssetShape.BaseAsset,
        [AssetType.Spline] = AssetShape.BaseAsset,
        [AssetType.SplinePath] = AssetShape.BaseAsset,
        [AssetType.Subtitles] = AssetShape.BaseAsset,
        [AssetType.Surface] = AssetShape.BaseAsset,
        [AssetType.ThrowableTable] = AssetShape.BaseAsset,
        [AssetType.Timer] = AssetShape.BaseAsset,
        [AssetType.UIMotion] = AssetShape.BaseAsset,
        [AssetType.Volume] = AssetShape.BaseAsset,
        [AssetType.ZipLine] = AssetShape.BaseAsset,
    };
}
