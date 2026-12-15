using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;

namespace EvilHop.Assets;

/// <summary>
/// Owns and drives playback of a single <see cref="CutsceneAsset"/> instance placed in the level,
/// cueing particle emitters on and off as it plays and forwarding player control and camera state
/// around the transition.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/CSNM">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class CutsceneManagerAsset() : BaseAsset(AssetType.CutsceneManager, baseType: 0x28), Physical.ICutsceneManagerAsset
{
    private const int EmitterCueSlotCount = 15;

    /// <summary>
    /// The <see cref="CutsceneAsset"/> this manager plays.
    /// </summary>
    public AssetId CutsceneId { get; set; }

    /// <summary>
    /// The interpolation speed used during this cutscene's playback.
    /// </summary>
    public float InterpSpeed { get; set; }

    /// <summary>
    /// The subtitles shown during this cutscene's playback. Only present in
    /// <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/>.
    /// </summary>
    public AssetId SubtitlesId { get; set; }

    /// <summary>
    /// Always exactly 15 <see cref="EmitterCue"/> slots.
    /// </summary>
    /// <exception cref="ArgumentException">The assigned value's length isn't 15.</exception>
    public ImmutableArray<EmitterCue> EmitterCues
    {
        get;
        set => field = value.Length == EmitterCueSlotCount
            ? value
            : throw new ArgumentException($"{nameof(EmitterCues)} must contain exactly {EmitterCueSlotCount} elements.", nameof(value));
    } = [.. new EmitterCue[EmitterCueSlotCount]];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICutsceneManagerAsset Physical => this;

    private uint _managerFlags;
    uint Physical.ICutsceneManagerAsset.ManagerFlags { get => _managerFlags; set => _managerFlags = value; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.CutsceneManager"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
    };

    internal static CutsceneManagerAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new CutsceneManagerAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadAssetId(asset, static (o, v) => o.CutsceneId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.ManagerFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.InterpSpeed = v);

        if (profile.Game is GameVersion.TSSM or GameVersion.Incredibles)
            reader.ReadAssetId(asset, static (o, v) => o.SubtitlesId = v);

        var startTimes = new float[EmitterCueSlotCount];
        for (int i = 0; i < EmitterCueSlotCount; i++)
            using (reader.Field(nameof(asset.EmitterCues), i))
                startTimes[i] = reader.ReadSingle(nameof(EmitterCue.StartTime));

        var endTimes = new float[EmitterCueSlotCount];
        for (int i = 0; i < EmitterCueSlotCount; i++)
            using (reader.Field(nameof(asset.EmitterCues), i))
                endTimes[i] = reader.ReadSingle(nameof(EmitterCue.EndTime));

        var cues = new EmitterCue[EmitterCueSlotCount];
        for (int i = 0; i < EmitterCueSlotCount; i++)
        {
            using (reader.Field(nameof(asset.EmitterCues), i))
            {
                var cue = new EmitterCue
                {
                    StartTime = startTimes[i],
                    EndTime = endTimes[i],
                };
                reader.ReadAssetId(ref cue, static (ref o, v) => o.EmitterId = v);
                cues[i] = cue;
            }
        }
        asset.EmitterCues = [.. cues];

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(CutsceneManagerAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.CutsceneId);
        writer.Write(asset.Physical.ManagerFlags);
        writer.Write(asset.InterpSpeed);

        if (profile.Game is GameVersion.TSSM or GameVersion.Incredibles)
            writer.Write(asset.SubtitlesId);

        foreach (var cue in asset.EmitterCues)
            writer.Write(cue.StartTime);
        foreach (var cue in asset.EmitterCues)
            writer.Write(cue.EndTime);
        foreach (var cue in asset.EmitterCues)
            writer.Write(cue.EmitterId);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// One particle emitter cue in a <see cref="CutsceneManagerAsset"/>, enabling <see cref="EmitterId"/>
    /// between <see cref="StartTime"/> and <see cref="EndTime"/> while the cutscene plays.
    /// </summary>
    public record struct EmitterCue
    {
        /// <summary>
        /// The particle emitter this cue targets, or <see cref="AssetId.None"/> if this slot is unused.
        /// </summary>
        public AssetId EmitterId { get; set; }

        /// <summary>
        /// The cutscene time, in seconds, at which <see cref="EmitterId"/> is enabled.
        /// </summary>
        public float StartTime { get; set; }

        /// <summary>
        /// The cutscene time, in seconds, at which <see cref="EmitterId"/> is disabled.
        /// </summary>
        public float EndTime { get; set; }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CutsceneManagerAsset"/>'s underlying values.
    /// </summary>
    public interface ICutsceneManagerAsset : IBaseAsset
    {
        /// <summary>
        /// Unknown.
        /// </summary>
        uint ManagerFlags { get; set; }
    }
}
