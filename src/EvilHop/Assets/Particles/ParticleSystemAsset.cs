using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Diagnostics.CodeAnalysis;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A source of particles - sprites, streaks, or other small rendered shapes - spawned from a
/// <see cref="AssetType.Texture"/> and shaped over their lifetime by a packed list of particle
/// commands.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/PARS">Heavy Iron Modding documentation</seealso>
/// </remarks>
// TODO: Partial implementation - particle commands are undecoded and stored as raw bytes
public sealed partial class ParticleSystemAsset() : BaseAsset(AssetType.ParticleSystem, baseType: 0x27), Physical.IParticleSystemAsset
{
    /// <summary>
    /// The <see cref="AssetType.ParticleSystem"/> this one inherits unset fields from, usually
    /// <see cref="AssetId.None"/>.
    /// </summary>
    public AssetId ParentId { get; set; }

    /// <summary>The <see cref="AssetType.Texture"/> particles are rendered with.</summary>
    public AssetId TextureId { get; set; }

    /// <summary>This system's flags.</summary>
    /// <remarks>
    /// Stored in one byte in <see cref="GameVersion.N100F"/> and <see cref="GameVersion.BFBB"/>, which can't hold a
    /// flag past the first eight, and in four from <see cref="GameVersion.TSSM"/> on. TSSM's GameCube archives store
    /// those four in the wrong byte order: <c>0x81000000</c> where the other platforms have <c>0x81</c>. The game reads
    /// that number too, so this gives it as it is.
    /// </remarks>
    public Behavior Flags { get; set; }

    /// <summary>This system's rendering and update priority relative to other particle systems.</summary>
    public byte Priority { get; set; }

    /// <summary>The maximum number of particles alive at once.</summary>
    public ushort MaxParticles { get; set; }

    /// <summary>How this system's particles are rendered.</summary>
    public RenderingFunction RenderFunction { get; set; }

    /// <summary>The source <see cref="RwBlendFunction"/> used when blending particles.</summary>
    /// <remarks>Stored on disk as one less than its <see cref="RwBlendFunction"/> value.</remarks>
    public RwBlendFunction SourceBlend { get; set; }

    /// <summary>The destination <see cref="RwBlendFunction"/> used when blending particles.</summary>
    /// <remarks>Stored on disk as one less than its <see cref="RwBlendFunction"/> value.</remarks>
    public RwBlendFunction DestinationBlend { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IParticleSystemAsset Physical => this;

    private int _systemType;
    int Physical.IParticleSystemAsset.SystemType { get => _systemType; set => _systemType = value; }

    private byte _commandCount;
    byte Physical.IParticleSystemAsset.CommandCount { get => _commandCount; set => _commandCount = value; }

    private byte[] _commandData = [];
    byte[] Physical.IParticleSystemAsset.CommandData { get => _commandData; set => _commandData = value; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.ParticleSystem"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };

    /// <summary>
    /// Whether <paramref name="profile"/>'s game stores <see cref="Flags"/> in four bytes before the commands, with
    /// padding in the byte where the earlier games store them.
    /// </summary>
    private static bool HasWideFlags(FormatProfile profile) => profile.Game is not (GameVersion.N100F or GameVersion.BFBB);

    internal static ParticleSystemAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new ParticleSystemAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadInt32(asset, static (o, v) => o.Physical.SystemType = v);
        reader.ReadAssetId(asset, static (o, v) => o.ParentId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        if (HasWideFlags(profile)) reader.SkipPadding(1); // padding, always zero
        else reader.ReadByte(asset, static (ParticleSystemAsset o, Behavior v) => o.Flags = v);
        reader.ReadByte(asset, static (o, v) => o.Priority = v);
        reader.ReadUInt16(asset, static (o, v) => o.MaxParticles = v);
        reader.ReadByte(asset, static (ParticleSystemAsset o, RenderingFunction v) => o.RenderFunction = v);
        reader.ReadByte(asset, static (o, v) => o.SourceBlend = (RwBlendFunction)(byte)(v + 1));
        reader.ReadByte(asset, static (o, v) => o.DestinationBlend = (RwBlendFunction)(byte)(v + 1));
        reader.ReadByte(asset, static (o, v) => o.Physical.CommandCount = v);

        int commandDataSize = reader.ReadInt32($"{PhysicalPrefix}{nameof(asset.Physical.CommandData)}.Length");
        if (HasWideFlags(profile)) reader.ReadUInt32(asset, static (ParticleSystemAsset o, Behavior v) => o.Flags = v);
        reader.ReadBytes(commandDataSize, asset, static (o, v) => o.Physical.CommandData = v);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(ParticleSystemAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.Physical.SystemType);
        writer.Write(asset.ParentId);
        writer.Write(asset.TextureId);
        writer.Write(HasWideFlags(profile) ? (byte)0 : checked((byte)asset.Flags));
        writer.Write(asset.Priority);
        writer.Write(asset.MaxParticles);
        writer.Write((byte)asset.RenderFunction);
        writer.Write((byte)(asset.SourceBlend - 1));
        writer.Write((byte)(asset.DestinationBlend - 1));
        writer.Write(asset.Physical.CommandCount);

        writer.Write(asset.Physical.CommandData.Length);
        if (HasWideFlags(profile)) writer.Write((uint)asset.Flags);
        writer.Write(asset.Physical.CommandData);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// Identifies the rendering pipeline function used to draw the particle system.
    /// </summary>
    public enum RenderingFunction : byte
    {
        /// <summary>Renders particles as camera-facing sprites.</summary>
        Sprite = 0,

        /// <summary>Renders particles as streaks.</summary>
        Streak = 1,

        /// <summary>Renders particles as flat, unbillboarded quads.</summary>
        Flat = 2,

        /// <summary>Renders particles statically.</summary>
        Static = 3,

        /// <summary>Renders particles projected onto the ground.</summary>
        Ground = 4,

        /// <summary>Renders particles as quad streaks.</summary>
        QuadStreak = 5,

        /// <summary>Renders particles as inverted streaks.</summary>
        InvStreak = 6,
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="ParticleSystemAsset"/>'s underlying values.
    /// </summary>
    public interface IParticleSystemAsset : IBaseAsset
    {
        /// <summary>
        /// Unknown.
        /// </summary>
        int SystemType { get; set; }

        /// <summary>
        /// The number of particle commands packed in <see cref="CommandData"/>, read directly from its
        /// leading count field.
        /// </summary>
        /// <remarks>
        /// <see cref="CommandData"/> is stored raw rather than decoded into individual commands, so
        /// unlike most counts elsewhere in this library, this one cannot be derived and does not
        /// override-clear against anything.
        /// </remarks>
        byte CommandCount { get; set; }

        /// <summary>
        /// This system's particle commands - move, accelerate, fade, and similar per-particle behaviors -
        /// packed back-to-back as raw, undecoded bytes. Each command starts with a shared 4-byte type,
        /// 1-byte enabled flag, 1-byte mode, and 2 bytes of padding, followed by a type-specific payload
        /// whose size is not stored on disk and is not yet modelled here.
        /// </summary>
        [SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "Packed, variable-length, and not yet decoded into individual particle commands; a byte[] is the natural representation.")]
        byte[] CommandData { get; set; }
    }
}
