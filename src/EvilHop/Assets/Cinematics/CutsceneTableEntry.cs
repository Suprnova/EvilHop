using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Collections.ObjectModel;

namespace EvilHop.Assets;

/// <summary>
/// One <see cref="CutsceneTableAsset.Cutscenes"/> entry: a <see cref="CutsceneAsset"/>'s xCutsceneInfo
/// header, duplicated verbatim from its standalone file.
/// </summary>
/// <remarks>
/// Unlike <see cref="CutsceneAsset"/>, this is not an <see cref="Asset"/> - it has no AHDR/ADBG block
/// of its own, and (since it is never followed by the chunked media a header's
/// <see cref="Physical.ICutsceneHeader.HeaderSize"/> and <c>xCutsceneData</c> offsets describe) never
/// will.
/// <para>
/// <see cref="TimeChunkOffsets"/>, <see cref="Visibility"/> and <see cref="Breaks"/> are all empty, and their bytes in
/// <see cref="GetUnparsedTail"/>, when the header doesn't have room for as many as it counts.
/// </para>
/// </remarks>
public sealed partial class CutsceneTableEntry : ICutsceneHeader, Physical.ICutsceneHeader
{
    /// <inheritdoc cref="CutsceneAsset.Data"/>
    public Collection<CutsceneAsset.Entry> Data { get; } = [];

    /// <inheritdoc cref="CutsceneAsset.SoundLeft"/>
    public string SoundLeft { get; set; } = string.Empty;

    /// <inheritdoc cref="CutsceneAsset.SoundRight"/>
    public string SoundRight { get; set; } = string.Empty;

    /// <inheritdoc cref="CutsceneAsset.AudioTracks"/>
    public Collection<CutsceneAsset.AudioTrack> AudioTracks { get; } = [];

    /// <summary>
    /// The byte offset in the <see cref="CutsceneAsset"/> of each of its TimeChunks, and then of its end.
    /// </summary>
    public Collection<uint> TimeChunkOffsets { get; } = [];

    /// <summary>When parts of the cutscene's models are drawn. A part with no track always is.</summary>
    public Collection<VisibilityTrack> Visibility { get; } = [];

    /// <summary>The times the camera or an animation jumps at.</summary>
    public Collection<TimeBreak> Breaks { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public Physical.ICutsceneHeader Physical => this;

    private AssetId _assetId;
    AssetId Physical.ICutsceneHeader.AssetId { get => _assetId; set => _assetId = value; }

    private uint? _overriddenNumData;
    uint Physical.ICutsceneHeader.NumData
    {
        get => _overriddenNumData ?? (uint)Data.Count;
        set => _overriddenNumData = value == (uint)Data.Count ? null : value;
    }

    private uint? _overriddenNumTime;
    uint Physical.ICutsceneHeader.NumTime
    {
        get => _overriddenNumTime ?? DerivedNumTime;
        set => _overriddenNumTime = value == DerivedNumTime ? null : value;
    }

    private uint DerivedNumTime => (uint)Math.Max(TimeChunkOffsets.Count - 1, 0);

    private uint _maxModel;
    uint Physical.ICutsceneHeader.MaxModel { get => _maxModel; set => _maxModel = value; }

    private uint _maxBufEven;
    uint Physical.ICutsceneHeader.MaxBufEven { get => _maxBufEven; set => _maxBufEven = value; }

    private uint _maxBufOdd;
    uint Physical.ICutsceneHeader.MaxBufOdd { get => _maxBufOdd; set => _maxBufOdd = value; }

    /// <summary>The header size but for what the lists take, so that it follows them as they change.</summary>
    private uint _headerSizeWithoutLists;
    uint Physical.ICutsceneHeader.HeaderSize
    {
        get => unchecked(_headerSizeWithoutLists + ListsSize);
        set => _headerSizeWithoutLists = unchecked(value - ListsSize);
    }

    private uint ListsSize => (uint)(Data.Count * CutsceneAsset.Entry.Size + TimeChunkOffsets.Count * sizeof(uint)
        + Breaks.Count * TimeBreak.Size) + DerivedVisSize * sizeof(uint);

    private uint? _overriddenVisCount;
    uint Physical.ICutsceneHeader.VisCount
    {
        get => _overriddenVisCount ?? (uint)Visibility.Count;
        set => _overriddenVisCount = value == (uint)Visibility.Count ? null : value;
    }

    private uint? _overriddenVisSize;
    uint Physical.ICutsceneHeader.VisSize
    {
        get => _overriddenVisSize ?? DerivedVisSize;
        set => _overriddenVisSize = value == DerivedVisSize ? null : value;
    }

    private uint DerivedVisSize
    {
        get
        {
            uint size = 0;
            foreach (var track in Visibility) size += (uint)(VisibilityTrack.HeaderWords + track.Frames.Count);
            return size;
        }
    }

    private uint? _overriddenBreakCount;
    uint Physical.ICutsceneHeader.BreakCount
    {
        get => _overriddenBreakCount ?? (uint)Breaks.Count;
        set => _overriddenBreakCount = value == (uint)Breaks.Count ? null : value;
    }

    private byte[] _unparsedTail = [];

    /// <inheritdoc cref="Asset.GetUnparsedTail"/>
    public Span<byte> GetUnparsedTail() => _unparsedTail;

    /// <inheritdoc cref="Asset.SetUnparsedTail"/>
    public void SetUnparsedTail(byte[] bytes) => _unparsedTail = bytes;

    internal static CutsceneTableEntry Read(EndianReader reader, FormatProfile profile, int index)
    {
        var value = new CutsceneTableEntry();
        var physical = value.Physical;
        long start = reader.BaseStream.Position;
        ICutsceneHeader.ReadHeader(value, reader, profile);

        // The size was set before the data entries it now also counts were read, and setting it again takes them off.
        uint headerSize = value._headerSizeWithoutLists;
        long end = start + headerSize;
        long left = end - reader.BaseStream.Position;
        if (left < 0) throw new InvalidDataException($"Cutscene {index}'s fields run {-left} bytes past its {headerSize}-byte header.");

        if (HasRoomForLists(physical, reader, left))
        {
            uint times = physical.NumTime, tracks = physical.VisCount, visSize = physical.VisSize, breaks = physical.BreakCount;
            for (uint i = 0; i <= times; i++) value.TimeChunkOffsets.Add(reader.Element(nameof(TimeChunkOffsets), value.TimeChunkOffsets.Count).ReadUInt32());
            for (uint i = 0; i < tracks; i++) using (reader.Field(nameof(Visibility), value.Visibility.Count)) value.Visibility.Add(VisibilityTrack.Read(reader));
            for (uint i = 0; i < breaks; i++) using (reader.Field(nameof(Breaks), value.Breaks.Count)) value.Breaks.Add(TimeBreak.Read(reader));
            (physical.NumTime, physical.VisCount, physical.VisSize, physical.BreakCount) = (times, tracks, visSize, breaks);
        }
        physical.HeaderSize = headerSize;
        value.SetUnparsedTail(reader.ReadUnparsedTail(end - reader.BaseStream.Position));
        return value;
    }

    /// <summary>
    /// Whether the <paramref name="left"/> bytes from where <paramref name="reader"/> is hold as many offsets, tracks and
    /// breaks as <paramref name="header"/> counts, the tracks taking as much as it says. Leaves <paramref name="reader"/>
    /// there.
    /// </summary>
    private static bool HasRoomForLists(Physical.ICutsceneHeader header, EndianReader reader, long left)
    {
        long tracksStart = ((long)header.NumTime + 1) * sizeof(uint), tracksEnd = tracksStart + (long)header.VisSize * sizeof(uint);
        var stream = reader.BaseStream;
        long lists = stream.Position;
        if (tracksEnd + (long)header.BreakCount * TimeBreak.Size > left || lists + left > stream.Length) return false;

        Span<byte> frames = stackalloc byte[sizeof(uint)];
        long next = tracksStart;
        for (uint i = 0; i < header.VisCount; i++)
        {
            if (next + VisibilityTrack.HeaderWords * sizeof(uint) > tracksEnd) return false;
            stream.Position = lists + next + sizeof(uint);
            stream.ReadExactly(frames);
            stream.Position = lists;
            uint both = reader.Endianness is Endianness.Big ? BinaryPrimitives.ReadUInt32BigEndian(frames) : BinaryPrimitives.ReadUInt32LittleEndian(frames);
            int from = (ushort)both, to = (int)(both >> 16);
            if (to < from) return false;
            next += (VisibilityTrack.HeaderWords + VisibilityTrack.FrameWordsOf(from, to)) * sizeof(uint);
        }
        return next == tracksEnd;
    }

    internal static void Write(CutsceneTableEntry value, EndianWriter writer, FormatProfile profile)
    {
        ICutsceneHeader.WriteHeader(value, writer, profile);
        foreach (uint offset in value.TimeChunkOffsets) writer.Write(offset);
        foreach (var track in value.Visibility) VisibilityTrack.Write(track, writer);
        foreach (var timeBreak in value.Breaks) TimeBreak.Write(timeBreak, writer);
        writer.Write(value.GetUnparsedTail());
    }
}
