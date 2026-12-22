using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using System.Text;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="BaseAsset"/> defining timed subtitle text lines displayed during cutscenes or gameplay.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/SUBT">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class SubtitlesAsset() : BaseAsset(AssetType.Subtitles, baseType: 0x00), Physical.ISubtitlesAsset
{
    /// <summary>
    /// The subtitle lines in this asset, displayed in sequence.
    /// </summary>
    public Collection<Line> Lines { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ISubtitlesAsset Physical => this;

    private ushort? _overriddenNumLines;
    ushort Physical.ISubtitlesAsset.NumLines
    {
        get => _overriddenNumLines ?? (ushort)Lines.Count;
        set => _overriddenNumLines = value == (ushort)Lines.Count ? null : value;
    }

    private ushort? _overriddenByteCount;
    ushort Physical.ISubtitlesAsset.ByteCount
    {
        get => _overriddenByteCount ?? CalculateByteCount();
        set => _overriddenByteCount = value == CalculateByteCount() ? null : value;
    }

    internal ushort CalculateByteCount()
    {
        int total = Lines.Count * 12;
        foreach (var line in Lines)
            total += Encoding.Latin1.GetByteCount(line.Text ?? string.Empty) + 1;
        total += (4 - total % 4) % 4;
        return (ushort)total;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Subtitles"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.Incredibles,
        GameVersion.ROTU,
    };

    internal static SubtitlesAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new SubtitlesAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        ushort numLines = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.NumLines));
        ushort byteCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.ByteCount));

        // grown per line read, not sized from numLines, so a count the asset can't back runs out of
        // stream instead of allocating
        var descriptors = new List<(float StartTime, float StopTime, uint StringOffset)>();
        for (int i = 0; i < numLines; i++)
        {
            using (reader.Field(nameof(asset.Lines), i))
                descriptors.Add((reader.ReadSingle(nameof(Line.StartTime)), reader.ReadSingle(nameof(Line.StopTime)), reader.ReadUInt32(PhysicalPrefix + "TextOffset")));
        }

        int descriptorSize = numLines * 12;
        int stringPoolSize = byteCount >= descriptorSize ? byteCount - descriptorSize : 0;
        byte[] stringPool = reader.ReadBytes(stringPoolSize);

        // Each line's text starts just after the one before it, terminated, as Write lays them out and
        // as every official subtitles asset (1,413 across the corpus) does. A pool laid out any other way
        // couldn't be written back, and lines sharing its bytes would each decode them again: 2,730 lines
        // of one 32 KiB string made 180 MB of text from a 65 KiB asset. Read this way, each byte of the
        // pool is decoded once at most.
        int next = 0;
        for (int i = 0; i < descriptors.Count; i++)
        {
            var (startTime, stopTime, stringOffset) = descriptors[i];
            if (stringOffset != next)
            {
                throw new InvalidDataException(
                    $"Line {i}'s text starts at {stringOffset} of the string pool, not at {next}, " +
                    (i == 0 ? "the pool's start." : $"just after line {i - 1}'s."));
            }

            int length = Array.IndexOf(stringPool, (byte)0, next) - next;
            if (length < 0)
            {
                throw new InvalidDataException(
                    $"Line {i}'s text at {next} of the {stringPool.Length}-byte string pool has no terminator.");
            }

            asset.Lines.Add(new Line
            {
                StartTime = startTime,
                StopTime = stopTime,
                Text = Encoding.Latin1.GetString(stringPool, next, length),
            });
            next += length + 1;
        }

        asset.Physical.NumLines = numLines;
        asset.Physical.ByteCount = byteCount;

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(SubtitlesAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.Physical.NumLines);
        writer.Write(asset.Physical.ByteCount);

        int currentOffset = 0;
        foreach (var line in asset.Lines)
        {
            writer.Write(line.StartTime);
            writer.Write(line.StopTime);
            writer.Write((uint)currentOffset);
            currentOffset += Encoding.Latin1.GetByteCount(line.Text ?? string.Empty) + 1;
        }

        foreach (var line in asset.Lines)
        {
            byte[] textBytes = Encoding.Latin1.GetBytes(line.Text ?? string.Empty);
            writer.Write(textBytes);
            writer.Write((byte)0);
        }

        int poolPadding = asset.Physical.ByteCount - (asset.Lines.Count * 12) - currentOffset;
        if (poolPadding > 0) writer.WriteZeros(poolPadding);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// A single timed subtitle line within a <see cref="SubtitlesAsset"/>.
    /// </summary>
    public sealed class Line
    {
        /// <summary>The time, in seconds, when this subtitle line begins displaying.</summary>
        public float StartTime { get; set; }

        /// <summary>The time, in seconds, when this subtitle line stops displaying.</summary>
        public float StopTime { get; set; }

        /// <summary>The text displayed for this subtitle line.</summary>
        public string Text { get; set; } = string.Empty;
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="SubtitlesAsset"/>'s underlying values.
    /// </summary>
    public interface ISubtitlesAsset : IBaseAsset
    {
        /// <summary>
        /// The number of subtitle lines stored in this asset.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="SubtitlesAsset.Lines"/>.Count exist, this field wins during serialization.
        /// </remarks>
        ushort NumLines { get; set; }

        /// <summary>
        /// The byte count of this asset following the 12-byte header (line descriptors and string pool).
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="SubtitlesAsset.Lines"/> exist, this field wins during serialization.
        /// </remarks>
        ushort ByteCount { get; set; }
    }
}
