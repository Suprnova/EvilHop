using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// Builds an <see cref="AssetType.NPC"/> (or similar entity)'s runtime animation table: a set of
/// named states, each mapping to one or more raw <see cref="AssetType.Animation"/> files.
/// </summary>
/// <remarks>
/// <para>
/// The games' tables hold every state's <see cref="State.Effects"/> and then every file's
/// <see cref="File.RawIndices"/>, in order, after the states. A table with those bytes laid out in any other way keeps
/// them in its <see cref="Asset.GetUnparsedTail"/>, with the offsets into them as they were read and both lists empty.
/// Once any state has effects or any file has indices, writing works every offset out.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/ATBL">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class AnimationTableAsset() : Asset(AssetType.AnimationTable), Physical.IAnimationTableAsset
{
    /// <summary>
    /// Selects which game-specific "constructor" function builds this table's runtime
    /// <c>xAnimTable</c> - effectively which entity type this table belongs to.
    /// </summary>
    public uint ConstructFunc { get; set; }

    /// <summary>
    /// The raw <see cref="AssetType.Animation"/> ids <see cref="Files"/>' entries are built from.
    /// </summary>
    public Collection<AssetId> Raw { get; } = [];

    /// <summary>
    /// The table's animation files, each wrapping one or more of <see cref="Raw"/>'s entries.
    /// </summary>
    public Collection<File> Files { get; } = [];

    /// <summary>
    /// The table's named states, each playing one of <see cref="Files"/>' entries.
    /// </summary>
    public Collection<State> States { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IAnimationTableAsset Physical => this;

    private uint? _overriddenRawCount;
    uint Physical.IAnimationTableAsset.RawCount
    {
        get => _overriddenRawCount ?? (uint)Raw.Count;
        set => _overriddenRawCount = value == (uint)Raw.Count ? null : value;
    }

    private uint? _overriddenFileCount;
    uint Physical.IAnimationTableAsset.FileCount
    {
        get => _overriddenFileCount ?? (uint)Files.Count;
        set => _overriddenFileCount = value == (uint)Files.Count ? null : value;
    }

    private uint? _overriddenStateCount;
    uint Physical.IAnimationTableAsset.StateCount
    {
        get => _overriddenStateCount ?? (uint)States.Count;
        set => _overriddenStateCount = value == (uint)States.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.AnimationTable"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };

    /// <summary>The bytes before <see cref="Raw"/>.</summary>
    private const int HeaderSize = 20;

    internal static AnimationTableAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new AnimationTableAsset();
        AssetFields.Populate(asset, header, debug);
        long start = reader.BaseStream.Position;

        reader.ReadUInt32(PhysicalPrefix + "Magic");
        uint rawCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.RawCount));
        uint fileCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.FileCount));
        uint stateCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.StateCount));
        reader.ReadUInt32(asset, static (o, v) => o.ConstructFunc = v);

        for (uint i = 0; i < rawCount; i++) asset.Raw.Add(reader.Element(nameof(asset.Raw), asset.Raw.Count).ReadAssetId());

        for (uint i = 0; i < fileCount; i++) using (reader.Field(nameof(asset.Files), asset.Files.Count)) asset.Files.Add(File.Read(reader));

        for (uint i = 0; i < stateCount; i++) using (reader.Field(nameof(asset.States), asset.States.Count)) asset.States.Add(State.Read(reader, profile));

        if (HasPoolInOrder(asset, reader, start, profile))
        {
            for (int i = 0; i < asset.States.Count; i++) using (reader.Field(nameof(asset.States), i)) State.ReadEffects(asset.States[i], reader, profile);
            for (int i = 0; i < asset.Files.Count; i++) using (reader.Field(nameof(asset.Files), i)) File.ReadRawIndices(asset.Files[i], reader);
        }

        asset.Physical.RawCount = rawCount;
        asset.Physical.FileCount = fileCount;
        asset.Physical.StateCount = stateCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    /// <summary>
    /// Whether every offset of <paramref name="asset"/>'s states and files is where <see cref="Write"/> would put it: the
    /// effects of each state and then the indices of each file, from where <paramref name="reader"/> is. Leaves
    /// <paramref name="reader"/> there.
    /// </summary>
    private static bool HasPoolInOrder(AnimationTableAsset asset, EndianReader reader, long start, FormatProfile profile)
    {
        var stream = reader.BaseStream;
        long pool = stream.Position, next = pool - start, end = stream.Length - start;
        int lengthOffset = Effect.DataLengthOffsetOf(profile);
        Span<byte> effect = stackalloc byte[Effect.HeaderSizeOf(profile)];
        try
        {
            foreach (var state in asset.States)
            {
                if (state.Physical.EffectOffset != next && state.Physical is not { EffectCount: 0, EffectOffset: 0 }) return false;
                for (uint i = 0; i < state.Physical.EffectCount; i++)
                {
                    if (next + effect.Length > end) return false;
                    stream.Position = start + next;
                    stream.ReadExactly(effect);
                    if (UInt32At(effect) != state.StateId) return false;
                    next += effect.Length + UInt32At(effect[lengthOffset..]);
                }
            }
            foreach (var file in asset.Files)
            {
                if (file.Physical.RawDataOffset != next) return false;
                next += (long)file.NumAnimsX * file.NumAnimsY * sizeof(uint);
            }
            return next <= end;
        }
        finally
        {
            stream.Position = pool;
        }

        uint UInt32At(ReadOnlySpan<byte> bytes) => reader.Endianness is Endianness.Big
            ? BinaryPrimitives.ReadUInt32BigEndian(bytes)
            : BinaryPrimitives.ReadUInt32LittleEndian(bytes);
    }

    internal static void Write(AnimationTableAsset asset, EndianWriter writer, FormatProfile profile)
    {
        long nextEffect = HeaderSize + (long)asset.Raw.Count * sizeof(uint) + (long)asset.Files.Count * File.Size
            + (long)asset.States.Count * State.SizeOf(profile);
        long nextIndex = nextEffect + asset.States.Sum(state => state.Effects.Sum(effect => (long)Effect.SizeOf(effect, profile)));
        bool hasPool = asset.States.Any(state => state.Effects.Count > 0) || asset.Files.Any(file => file.RawIndices.Count > 0);

        writer.Write(0x4C425441u); // Magic
        writer.Write(asset.Physical.RawCount);
        writer.Write(asset.Physical.FileCount);
        writer.Write(asset.Physical.StateCount);
        writer.Write(asset.ConstructFunc);

        foreach (var id in asset.Raw) writer.Write(id);

        foreach (var file in asset.Files)
        {
            File.Write(file, writer, hasPool ? checked((uint)nextIndex) : file.Physical.RawDataOffset);
            nextIndex += (long)file.RawIndices.Count * sizeof(uint);
        }

        foreach (var state in asset.States)
        {
            // Zero for a state without effects is as good as the offset its effects would be at, and some tables have it.
            bool keepsOffset = !hasPool || state is { Effects.Count: 0, Physical.EffectOffset: 0 };
            State.Write(state, writer, profile, keepsOffset ? state.Physical.EffectOffset : checked((uint)nextEffect));
            foreach (var effect in state.Effects) nextEffect += Effect.SizeOf(effect, profile);
        }

        foreach (var state in asset.States)
            foreach (var effect in state.Effects) Effect.Write(effect, writer, profile, state.StateId);

        foreach (var file in asset.Files)
            foreach (uint index in file.RawIndices) writer.Write(index);

        writer.Write(asset.GetUnparsedTail());
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="AnimationTableAsset"/>'s underlying values.
    /// </summary>
    public interface IAnimationTableAsset : IAsset
    {
        /// <summary>
        /// The number of <see cref="AnimationTableAsset.Raw"/> ids stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.Raw"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint RawCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationTableAsset.Files"/> stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.Files"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint FileCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationTableAsset.States"/> stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.States"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint StateCount { get; set; }
    }
}
