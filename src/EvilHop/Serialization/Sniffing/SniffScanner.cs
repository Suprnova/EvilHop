using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Serialization.Sniffing;

/// <summary>
/// Walks a HIP/HOP stream's block envelope structure to gather <see cref="SniffSignals"/>, without
/// needing to know which game or <see cref="FormatProfile"/> it belongs to yet.
/// </summary>
internal static class SniffScanner
{
    /// <summary>
    /// Scans <paramref name="stream"/>: verifies the <c>HIPA</c>/<c>PACK</c> gate, then - if it
    /// passes - walks <c>PACK</c>, <c>DICT</c>, and <c>STRM</c> for whatever signals can be gathered.
    /// Never throws; a truncated or malformed structure past the gate simply stops early and returns
    /// whatever was gathered before the failure.
    /// </summary>
    /// <returns>
    /// The gathered <see cref="SniffSignals"/>, and whether the <c>HIPA</c>/<c>PACK</c> gate passed
    /// at all. <see langword="false"/> means the stream isn't recognizable as a HIP archive at all,
    /// and should be treated as <see cref="SniffConfidence.Unrecognized"/> rather than scored.
    /// </returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Sniffing is best-effort over untrusted bytes; any malformed structure must degrade to partial signals rather than throw.")]
    public static (SniffSignals Signals, bool GatePassed) Scan(Stream stream)
    {
        // A stream that can't seek is counted, so a block's end can be found; one that can is read
        // as it is, so skipping a block seeks past it rather than reading it.
        using var counting = stream.CanSeek ? null : new CountingStream(stream);
        using var reader = new EndianReader(counting ?? stream, Endianness.Big, leaveOpen: true);

        bool hasHipaMagic = false;
        try
        {
            var hipa = ReadEnvelope(reader);
            if (hipa.Tag != Tag.HIPA || hipa.Size != 0)
                return (Empty(hasHipaMagic: false), false);
            hasHipaMagic = true;

            var pack = ReadEnvelope(reader);
            if (pack.Tag != Tag.PACK)
                return (Empty(hasHipaMagic: true), false);

            var signals = new SniffSignalsBuilder { HasHipaMagic = true };
            try
            {
                WalkPack(reader, pack, signals);
                WalkDict(reader, signals);
                WalkStrm(reader, signals);
            }
            catch
            {
                // Truncated or malformed past the HIPA/PACK gate - score whatever signals were
                // gathered before the failure, rather than throwing.
            }

            return (signals.Build(), true);
        }
        catch
        {
            return (Empty(hasHipaMagic), false);
        }
    }

    private static SniffSignals Empty(bool hasHipaMagic) =>
        new(hasHipaMagic, null, null, [], null, [], [], new HashSet<string>(), null);

    private static void WalkPack(EndianReader reader, BlockEnvelope pack, SniffSignalsBuilder signals)
    {
        while (reader.BaseStream.Position < pack.ContentEnd)
        {
            var child = ReadEnvelope(reader);
            switch (child.Tag)
            {
                case Tag.PVER:
                    reader.ReadUInt32(); // SubVersion, unused
                    signals.ClientVersion = (ClientVersion)reader.ReadUInt32();
                    break;
                case Tag.PFLG:
                    signals.Flags = (PackFlags)reader.ReadUInt32();
                    break;
                case Tag.PCRT:
                    signals.Created = DateTimeOffset.FromUnixTimeSeconds(reader.ReadUInt32());
                    break;
                case Tag.PLAT:
                    // Slot 0 is PlatformId under both PlatformFieldOrder values, so the strings can
                    // be read positionally without knowing which order this archive uses yet.
                    while (reader.BaseStream.Position < child.ContentEnd)
                        signals.PlatformStrings.Add(reader.ReadEvilString());
                    break;
            }
            SkipToEnd(reader, child);
        }
    }

    private static void WalkDict(EndianReader reader, SniffSignalsBuilder signals)
    {
        var dict = ReadEnvelope(reader);
        if (dict.Tag != Tag.DICT)
            throw new FormatException($"Expected 'DICT', found '{dict.Tag}'.");

        while (reader.BaseStream.Position < dict.ContentEnd)
        {
            var child = ReadEnvelope(reader);
            switch (child.Tag)
            {
                case Tag.ATOC:
                    WalkAtoc(reader, child, signals);
                    break;
                case Tag.LTOC:
                    WalkLtoc(reader, child, signals);
                    break;
            }
            SkipToEnd(reader, child);
        }
    }

    private static void WalkAtoc(EndianReader reader, BlockEnvelope atoc, SniffSignalsBuilder signals)
    {
        while (reader.BaseStream.Position < atoc.ContentEnd)
        {
            var child = ReadEnvelope(reader);
            if (child.Tag == Tag.AHDR)
            {
                // Id, unused, then Type, kept as a number - ADBG is never entered.
                signals.AssetTypes.Add((AssetType)(uint)reader.ReadUInt64());
                signals.AssetHeaderCount++;
            }
            SkipToEnd(reader, child);
        }
    }

    private static void WalkLtoc(EndianReader reader, BlockEnvelope ltoc, SniffSignalsBuilder signals)
    {
        while (reader.BaseStream.Position < ltoc.ContentEnd)
        {
            var child = ReadEnvelope(reader);
            if (child.Tag == Tag.LHDR)
            {
                // Read apart from the count, so a stream that ends between them still gives the type.
                signals.LayerTypeRawValues.Add(reader.ReadUInt32());
                uint assetCount = reader.ReadUInt32();
                Skip(reader, assetCount * 4L); // the asset ids

                var ldbg = ReadEnvelope(reader);
                if (ldbg.Tag == Tag.LDBG)
                    signals.LayerDebugValues.Add(reader.ReadUInt32());
                SkipToEnd(reader, ldbg);
            }
            SkipToEnd(reader, child);
        }
    }

    private static void WalkStrm(EndianReader reader, SniffSignalsBuilder signals)
    {
        var strm = ReadEnvelope(reader);
        if (strm.Tag != Tag.STRM)
            throw new FormatException($"Expected 'STRM', found '{strm.Tag}'.");

        while (reader.BaseStream.Position < strm.ContentEnd)
        {
            var child = ReadEnvelope(reader);
            if (child.Tag == Tag.DPAK)
            {
                // Never reads the asset payload itself - just enough to see whether the padding
                // fill run is present. Nothing after it is a signal, so the scan ends here.
                if (signals.AssetHeaderCount != 0 && child.Size >= 8)
                {
                    Span<byte> peek = stackalloc byte[8];
                    reader.BaseStream.ReadExactly(peek);
                    bool allPaddingFill = peek[4] == 0x33 && peek[5] == 0x33 && peek[6] == 0x33 && peek[7] == 0x33;
                    signals.DpakPaddingObserved = allPaddingFill ? true : null; // not a positive "false" - see SniffScorer
                }
                return;
            }
            SkipToEnd(reader, child);
        }
    }

    /// <summary>The tags of the blocks a scan looks into, as the big-endian number their four bytes make.</summary>
    private enum Tag : uint
    {
        HIPA = 0x48495041,
        PACK = 0x5041434B,
        PVER = 0x50564552,
        PFLG = 0x50464C47,
        PCRT = 0x50435254,
        PLAT = 0x504C4154,
        DICT = 0x44494354,
        ATOC = 0x41544F43,
        AHDR = 0x41484452,
        LTOC = 0x4C544F43,
        LHDR = 0x4C484452,
        LDBG = 0x4C444247,
        STRM = 0x5354524D,
        DPAK = 0x4450414B,
    }

    /// <summary>Reads a block's tag and size in one read: a scan reads one for every asset.</summary>
    /// <exception cref="EndOfStreamException">The stream ends inside them.</exception>
    private static BlockEnvelope ReadEnvelope(EndianReader reader)
    {
        ulong envelope = reader.ReadUInt64();
        return new BlockEnvelope((Tag)(envelope >> 32), (uint)envelope, reader.BaseStream.Position);
    }

    private static void SkipToEnd(EndianReader reader, BlockEnvelope envelope)
    {
        long remaining = envelope.ContentEnd - reader.BaseStream.Position;
        if (remaining < 0)
            throw new FormatException($"Block '{envelope.Tag}' overran its declared size.");
        if (remaining > 0) Skip(reader, remaining);
    }

    /// <summary>Moves past <paramref name="count"/> bytes, or past the stream's end, where the next read throws.</summary>
    /// <remarks>
    /// <see cref="EndianReader.SkipBytes"/> checks a seekable stream's length first. A <see cref="FileStream"/> can
    /// ask the system for that every time, and a scan skips a block for every asset.
    /// </remarks>
    private static void Skip(EndianReader reader, long count)
    {
        if (reader.BaseStream.CanSeek) reader.BaseStream.Seek(count, SeekOrigin.Current);
        else reader.SkipBytes(count);
    }

    private readonly record struct BlockEnvelope(Tag Tag, uint Size, long ContentStart)
    {
        public long ContentEnd => ContentStart + Size;
    }

    /// <summary>
    /// Accumulates <see cref="SniffSignals"/> while scanning, plus the AHDR count used only to
    /// decide whether <see cref="WalkStrm"/> should peek the DPAK block at all.
    /// </summary>
    private sealed class SniffSignalsBuilder
    {
        public bool HasHipaMagic { get; init; }
        public ClientVersion? ClientVersion { get; set; }
        public PackFlags? Flags { get; set; }
        public List<string> PlatformStrings { get; } = [];
        public DateTimeOffset? Created { get; set; }
        public List<uint> LayerTypeRawValues { get; } = [];
        public List<uint> LayerDebugValues { get; } = [];
        public HashSet<AssetType> AssetTypes { get; } = [];
        public bool? DpakPaddingObserved { get; set; }
        public int AssetHeaderCount { get; set; }

        public SniffSignals Build() => new(
            HasHipaMagic, ClientVersion, Flags, PlatformStrings, Created,
            LayerTypeRawValues, LayerDebugValues,
            AssetTypes.Select(GameSignatures.FourCC).ToHashSet(StringComparer.Ordinal), DpakPaddingObserved);
    }
}
