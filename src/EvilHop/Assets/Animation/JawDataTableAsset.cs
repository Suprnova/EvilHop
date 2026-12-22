using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// Maps one or more <see cref="AssetType.Sound"/>/<see cref="AssetType.StreamingSound"/> assets to an
/// array of mouth open/close positions, generated from each sound's waveform, driving lip-sync for the
/// player or an NPC while the sound plays.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/JAW">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class JawDataTableAsset() : Asset(AssetType.JawDataTable), Physical.IJawDataTableAsset
{
    /// <summary>
    /// The table's entries, each holding one sound's jaw data.
    /// </summary>
    public Collection<Entry> Entries { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IJawDataTableAsset Physical => this;

    private int? _overriddenCount;
    int Physical.IJawDataTableAsset.Count
    {
        get => _overriddenCount ?? Entries.Count;
        set => _overriddenCount = value == Entries.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.JawDataTable"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.ROTU,
    };

    internal static JawDataTableAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new JawDataTableAsset();
        AssetFields.Populate(asset, header, debug);

        int count = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.Count));
        if (count < 0) throw new InvalidDataException($"The table declares {count} entries.");

        // grown per entry read, not sized from count, so a count the table can't back runs out of
        // stream instead of allocating
        var contents = new List<(AssetId SoundId, int Size)>();
        int expectedStart = 0;
        for (int i = 0; i < count; i++)
        {
            using var entry = reader.Field(nameof(asset.Entries), i);
            AssetId soundId = reader.ReadAssetId(nameof(Entry.SoundId));

            // dataStart: where the game finds the entry. It is derived on write, from every prior entry's
            // aligned size, so one that isn't there can't be kept.
            int start = reader.ReadInt32(PhysicalPrefix + "DataStart");
            if (start != expectedStart)
                throw new InvalidDataException($"Entry {i} starts at {start}, not {expectedStart} where the entries before it end.");

            // dataLength: the entry's size, derived on write from its jaw data.
            int size = reader.ReadInt32(PhysicalPrefix + "DataLength");
            if (size < Entry.HeaderSize(profile))
                throw new InvalidDataException($"Entry {i} is {size} bytes, shorter than its own header.");

            contents.Add((soundId, size));
            expectedStart = Align4(start + size);
        }

        foreach (var (soundId, size) in contents)
            using (reader.Field(nameof(asset.Entries), asset.Entries.Count)) asset.Entries.Add(Entry.Read(reader, profile, soundId, size));

        asset.Physical.Count = asset.Entries.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(JawDataTableAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.Count);
        int dataStart = 0;
        foreach (var entry in asset.Entries)
        {
            int dataLength = entry.Size(profile);
            writer.Write(entry.SoundId);
            writer.Write(dataStart);
            writer.Write(dataLength);
            dataStart = Align4(dataStart + dataLength);
        }

        foreach (var entry in asset.Entries) Entry.Write(entry, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }

    private static int Align4(int value) => (value + 3) & ~3;
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="JawDataTableAsset"/>'s underlying values.
    /// </summary>
    public interface IJawDataTableAsset : IAsset
    {
        /// <summary>
        /// The number of <see cref="JawDataTableAsset.Entries"/> stored for this asset, read directly
        /// from its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="JawDataTableAsset.Entries"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        int Count { get; set; }
    }
}
