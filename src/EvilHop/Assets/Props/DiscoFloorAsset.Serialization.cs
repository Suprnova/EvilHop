using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Text;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public sealed partial class DiscoFloorAsset
{
    /// <summary>
    /// The size, in bytes, of the fixed <c>z_disco_floor_asset</c> struct from <c>flags</c> through
    /// <c>states_size</c> - i.e. everything between <see cref="BaseAssetPrefix"/> and
    /// <see cref="BaseAsset.Links"/>.
    /// </summary>
    private const int HeaderSize = 36;

    // Each prefix string is stored null-terminated and padded to a 4-byte alignment, and real
    // archives leave that trailing padding as whatever the authoring tool's buffer already held
    // rather than zeroing it. These cache the exact bytes read so a codec can replay them verbatim
    // as long as the corresponding prefix hasn't changed since Read, instead of always zeroing them.
    private byte[]? _rawOffPrefix;
    private byte[]? _rawTransitionPrefix;
    private byte[]? _rawOnPrefix;

    // The state bitmask array, as a whole, is padded to a 4-byte alignment at its very end - and,
    // like every other padding region in this format, real archives leave those bytes as whatever
    // the authoring tool's buffer already held rather than zeroing them.
    private byte[]? _rawTrailingPadding;

    internal static DiscoFloorAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new DiscoFloorAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        long bodyStart = reader.BaseStream.Position;

        reader.ReadUInt32(asset, static (DiscoFloorAsset o, Behavior v) => o.Flags = v);
        reader.ReadSingle(asset, static (o, v) => o.TransitionDuration = v);
        reader.ReadSingle(asset, static (o, v) => o.StateDuration = v);
        uint offPrefixOffset = reader.ReadUInt32(PhysicalPrefix + "OffPrefixOffset");
        uint transitionPrefixOffset = reader.ReadUInt32(PhysicalPrefix + "TransitionPrefixOffset");
        uint onPrefixOffset = reader.ReadUInt32(PhysicalPrefix + "OnPrefixOffset");
        uint tileCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.TileCount));
        uint statesOffset = reader.ReadUInt32(PhysicalPrefix + "StatesOffset");
        uint stateCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.StateCount));

        // Placed immediately after the fixed struct above, not addressed by any offset field of its
        // own - mirrors every other BaseAsset's link placement.
        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;

        // Each prefix's slice runs up to the next prefix's offset (or states_offset, for the last
        // one) - reading the whole slice, rather than stopping at the null terminator, is what lets
        // its trailing padding be captured for a byte-exact rewrite.
        reader.BaseStream.Position = bodyStart + offPrefixOffset;
        asset._rawOffPrefix = reader.ReadBytes((long)transitionPrefixOffset - offPrefixOffset, nameof(asset.OffPrefix));
        asset.OffPrefix = DecodeNullTerminated(asset._rawOffPrefix);

        asset._rawTransitionPrefix = reader.ReadBytes((long)onPrefixOffset - transitionPrefixOffset, nameof(asset.TransitionPrefix));
        asset.TransitionPrefix = DecodeNullTerminated(asset._rawTransitionPrefix);

        asset._rawOnPrefix = reader.ReadBytes((long)statesOffset - onPrefixOffset, nameof(asset.OnPrefix));
        asset.OnPrefix = DecodeNullTerminated(asset._rawOnPrefix);

        int maskByteSize = State.MaskByteSize(tileCount);
        long maxOffsetTouched = statesOffset + 4L * stateCount;

        reader.BaseStream.Position = bodyStart + statesOffset;
        // grown per offset read, not sized from stateCount, so a count the asset can't back runs out
        // of stream instead of allocating
        var stateOffsets = new List<uint>();
        for (uint i = 0; i < stateCount; i++)
            stateOffsets.Add(reader.Element(PhysicalPrefix + "StateOffsets", stateOffsets.Count).ReadUInt32());
        ThrowIfMasksOverlap(stateOffsets, maskByteSize);

        for (int i = 0; i < stateOffsets.Count; i++)
        {
            reader.BaseStream.Position = bodyStart + stateOffsets[i];
            using (reader.Field(nameof(asset.States), asset.States.Count)) asset.States.Add(State.Read(reader, profile, tileCount));

            maxOffsetTouched = Math.Max(maxOffsetTouched, stateOffsets[i] + maskByteSize);
        }

        asset.Physical.TileCount = asset.ComputedTileCount;
        asset.Physical.StateCount = (uint)asset.States.Count;

        reader.BaseStream.Position = bodyStart + maxOffsetTouched;
        long alignedEnd = (maxOffsetTouched + 3) & ~3L;
        asset._rawTrailingPadding = reader.ReadPadding(alignedEnd - maxOffsetTouched);

        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    /// <summary>
    /// Throws when two states' masks share bytes. Every official disco floor (186 across the corpus) lays
    /// its masks out back to back, one per state, and <see cref="Write"/> does the same, so a shared mask
    /// couldn't be written back. It would also let a small asset build a full tile list per state from
    /// one large mask, costing its size squared.
    /// </summary>
    /// <exception cref="InvalidDataException">Two states' masks overlap.</exception>
    private static void ThrowIfMasksOverlap(List<uint> stateOffsets, int maskByteSize)
    {
        if (maskByteSize == 0) return; // no tiles: every mask is empty, and empty masks can't overlap

        var sorted = stateOffsets.Order().ToList();
        for (int i = 1; i < sorted.Count; i++)
        {
            if (sorted[i] < (long)sorted[i - 1] + maskByteSize)
                throw new InvalidDataException(
                    $"State masks at {sorted[i - 1]} and {sorted[i]} overlap: each is {maskByteSize} bytes.");
        }
    }

    internal static void Write(DiscoFloorAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        uint linkCount = asset.Physical.LinkCount;
        uint tileCount = asset.Physical.TileCount;
        uint stateCount = asset.Physical.StateCount;
        int maskByteSize = State.MaskByteSize(tileCount);

        byte[] offPrefixBytes = EncodePrefix(asset.OffPrefix, asset._rawOffPrefix);
        byte[] transitionPrefixBytes = EncodePrefix(asset.TransitionPrefix, asset._rawTransitionPrefix);
        byte[] onPrefixBytes = EncodePrefix(asset.OnPrefix, asset._rawOnPrefix);

        uint offPrefixOffset = HeaderSize + linkCount * 32;
        uint transitionPrefixOffset = offPrefixOffset + (uint)offPrefixBytes.Length;
        uint onPrefixOffset = transitionPrefixOffset + (uint)transitionPrefixBytes.Length;
        uint statesOffset = onPrefixOffset + (uint)onPrefixBytes.Length;
        uint bitmaskRegionStart = statesOffset + stateCount * 4;

        writer.Write((uint)asset.Flags);
        writer.Write(asset.TransitionDuration);
        writer.Write(asset.StateDuration);
        writer.Write(offPrefixOffset);
        writer.Write(transitionPrefixOffset);
        writer.Write(onPrefixOffset);
        writer.Write(tileCount);
        writer.Write(statesOffset);
        writer.Write(stateCount);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);

        writer.Write(offPrefixBytes);
        writer.Write(transitionPrefixBytes);
        writer.Write(onPrefixBytes);

        for (int i = 0; i < stateCount; i++)
            writer.Write(bitmaskRegionStart + (uint)(i * maskByteSize));

        int totalMaskBytes = 0;
        for (int i = 0; i < stateCount; i++)
        {
            var state = i < asset.States.Count ? asset.States[i] : new State();
            State.Write(state, writer, profile, tileCount);
            totalMaskBytes += maskByteSize;
        }

        int trailingPaddingLength = (4 - totalMaskBytes % 4) % 4;
        byte[]? rawTrailingPadding = asset._rawTrailingPadding;
        writer.Write(rawTrailingPadding is not null && rawTrailingPadding.Length == trailingPaddingLength
            ? rawTrailingPadding
            : new byte[trailingPaddingLength]);

        writer.Write(asset.GetUnparsedTail());
    }

    private static string DecodeNullTerminated(byte[] bytes)
    {
        int nullIndex = Array.IndexOf(bytes, (byte)0);
        return Encoding.Latin1.GetString(bytes, 0, nullIndex >= 0 ? nullIndex : bytes.Length);
    }

    /// <summary>
    /// Encodes <paramref name="text"/> null-terminated and padded to a 4-byte alignment, replaying
    /// <paramref name="raw"/> verbatim - including its trailing padding garbage - when it still
    /// decodes to <paramref name="text"/>. Falls back to a freshly zero-padded encoding once
    /// <paramref name="text"/> no longer matches (or nothing was ever captured).
    /// </summary>
    private static byte[] EncodePrefix(string text, byte[]? raw)
    {
        if (raw is not null && DecodeNullTerminated(raw) == text)
            return raw;

        byte[] bytes = Encoding.Latin1.GetBytes(text);
        var padded = new byte[(bytes.Length + 1 + 3) & ~3];
        bytes.CopyTo(padded, 0);
        return padded;
    }
}
