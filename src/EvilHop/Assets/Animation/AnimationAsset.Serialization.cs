using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public sealed partial class AnimationAsset
{
    /// <summary>
    /// The bytes of keys, times, translations or offsets read or written at a time, when each needn't be named.
    /// Animations hold most of an archive's elements, and reading and writing each through its own stream call made
    /// them about half the time of reading every official archive's assets.
    /// </summary>
    private const int ChunkSize = 4 * 1024;

    /// <summary>
    /// The bytes an array is padded to a multiple of: each of the revised layout's, and the original's offsets.
    /// </summary>
    private const int ArrayAlignment = 4;

    /// <summary>The padding after an array, as every shipped animation has it.</summary>
    private const ushort ArrayPadding = 0xCDCD;

    /// <summary>
    /// The padding after the offsets in the original layout, when they need any. Empty for an animation read without it.
    /// </summary>
    private byte[] _offsetsPadding = [0xCD, 0xCD];

    /// <summary>Whether <paramref name="profile"/>'s game uses the revised layout.</summary>
    private static bool IsRevised(FormatProfile profile) => profile.Game is GameVersion.ROTU or GameVersion.Ratatouille;

    /// <summary>The magic, "MPSQ", of a morph sequence, which the games store as an animation and tell apart by it.</summary>
    private const uint MorphSequenceMagic = 0x5153504D;

    /// <summary>
    /// Whether the asset <paramref name="reader"/> is at the start of is an animation, not a morph sequence. Leaves
    /// <paramref name="reader"/> there.
    /// </summary>
    internal static bool IsAnimation(EndianReader reader)
    {
        var stream = reader.BaseStream;
        long start = stream.Position;
        if (stream.Length - start < sizeof(uint)) return true;

        Span<byte> magic = stackalloc byte[sizeof(uint)];
        stream.ReadExactly(magic);
        stream.Position = start;
        return (reader.Endianness is Endianness.Big ? BinaryPrimitives.ReadUInt32BigEndian(magic) : BinaryPrimitives.ReadUInt32LittleEndian(magic)) != MorphSequenceMagic;
    }

    internal static AnimationAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new AnimationAsset();
        AssetFields.Populate(asset, header, debug);

        if (IsRevised(profile)) ReadRevised(asset, reader);
        else ReadOriginal(asset, reader);

        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(AnimationAsset asset, EndianWriter writer, FormatProfile profile)
    {
        if (IsRevised(profile)) WriteRevised(asset, writer);
        else WriteOriginal(asset, writer);

        writer.Write(asset.GetUnparsedTail());
    }

    private static void ReadOriginal(AnimationAsset asset, EndianReader reader)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Magic = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.AnimationFlags = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.BoneCount = v);
        ushort timeCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.TimeCount));
        uint keyCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.KeyCount));
        reader.ReadVector3(asset, static (o, v) => o.Scale = v);

        int offsetCount = OffsetCountOf(timeCount, asset.Physical.BoneCount);
        asset._keys.EnsureCapacity(reader.CapacityFor(keyCount, Key.Size));
        asset._times.EnsureCapacity(reader.CapacityFor(timeCount, sizeof(float)));
        asset._offsets.EnsureCapacity(reader.CapacityFor(offsetCount, sizeof(ushort)));

        if (reader.Recorder is null)
        {
            ReadKeysInChunks(asset, reader, keyCount, Key.Size, Key.Decode);
            ReadTimesInChunks(asset, reader, timeCount);
            ReadOffsetsInChunks(asset, reader, offsetCount);
        }
        else
        {
            for (uint i = 0; i < keyCount; i++) using (reader.Field(nameof(asset.Keys), asset._keys.Count)) asset._keys.Add(Key.Read(reader));
            for (int i = 0; i < timeCount; i++) asset._times.Add(reader.Element(nameof(asset.Times), asset._times.Count).ReadSingle());
            ReadOffsetsNamed(asset, reader, offsetCount);
        }

        int padding = PaddingAfter(offsetCount * sizeof(ushort));
        if (padding > 0)
            asset._offsetsPadding = reader.BaseStream.Length - reader.BaseStream.Position >= padding ? reader.ReadPadding(padding) : [];

        asset.Physical.KeyCount = keyCount;
        asset.Physical.TimeCount = timeCount;
    }

    private static void ReadRevised(AnimationAsset asset, EndianReader reader)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Magic = v);
        reader.SkipRuntime(4, "ExtractedData");
        reader.ReadUInt16(asset, static (o, v) => o.Physical.BoneCount = v);
        ushort timeCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.TimeCount));
        ushort keyCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.KeyCount));
        ushort translationCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.TranslationCount));
        reader.ReadVector3(asset, static (o, v) => o.Scale = v);

        int offsetCount = OffsetCountOf(timeCount, asset.Physical.BoneCount);
        asset._keys.EnsureCapacity(reader.CapacityFor(keyCount, Key.RevisedSize));
        asset._times.EnsureCapacity(reader.CapacityFor(timeCount, sizeof(ushort)));
        asset._translations.EnsureCapacity(reader.CapacityFor(translationCount, 3 * sizeof(short)));
        asset._offsets.EnsureCapacity(reader.CapacityFor(offsetCount, sizeof(ushort)));

        // Each key leaves its frame in TimeIndex until the times are read. Times are frames on disk and seconds here,
        // so neither is named for the member it ends up in.
        var frames = new ushort[timeCount];
        if (reader.Recorder is null)
        {
            ReadKeysInChunks(asset, reader, keyCount, Key.RevisedSize, Key.DecodeRevised);
            ReadUInt16sInChunks(reader, frames);
        }
        else
        {
            for (int i = 0; i < keyCount; i++) using (reader.Field(nameof(asset.Keys), asset._keys.Count)) asset._keys.Add(Key.ReadRevised(reader));
            for (int i = 0; i < frames.Length; i++) frames[i] = reader.ReadUInt16();
        }
        foreach (ushort frame in frames) asset._times.Add(frame / FramesPerSecond);
        SkipRevisedPadding(reader, timeCount * sizeof(ushort));

        if (reader.Recorder is null) ReadTranslationsInChunks(asset, reader, translationCount);
        else
        {
            for (int i = 0; i < translationCount; i++)
            {
                using (reader.Field(nameof(asset.Translations), asset._translations.Count))
                {
                    asset._translations.Add(new FixedVector3(
                        reader.ReadInt16(nameof(FixedVector3.X)), reader.ReadInt16(nameof(FixedVector3.Y)), reader.ReadInt16(nameof(FixedVector3.Z))));
                }
            }
        }
        SkipRevisedPadding(reader, translationCount * 3 * sizeof(short));

        if (reader.Recorder is null) ReadOffsetsInChunks(asset, reader, offsetCount);
        else ReadOffsetsNamed(asset, reader, offsetCount);
        SkipRevisedPadding(reader, offsetCount * sizeof(ushort));

        Dictionary<ushort, ushort>? firstTimeOfFrame = null;
        for (int i = 0; i < asset._keys.Count; i++)
            asset._keys[i].TimeIndex = TimeIndexOf(frames, asset._keys[i].TimeIndex, i, ref firstTimeOfFrame);

        asset.Physical.KeyCount = keyCount;
        asset.Physical.TimeCount = timeCount;
        asset.Physical.TranslationCount = translationCount;
    }

    /// <summary>The index in <paramref name="frames"/> of key <paramref name="key"/>'s <paramref name="frame"/>.</summary>
    /// <param name="frames">The animation's times, as frames.</param>
    /// <param name="frame">The key's frame.</param>
    /// <param name="key">The key's index, for the exception.</param>
    /// <param name="firstTimeOfFrame">
    /// The first time of each frame, built from <paramref name="frames"/> the first time a binary search misses and
    /// kept for the animation's other keys.
    /// </param>
    /// <exception cref="InvalidDataException">No time has that frame.</exception>
    private static ushort TimeIndexOf(ushort[] frames, ushort frame, int key, ref Dictionary<ushort, ushort>? firstTimeOfFrame)
    {
        // Times ascend in every shipped animation, but a frame is found wherever it is. Searching the times for each
        // key a binary search misses would take a time for every pair of keys and times.
        int index = Array.BinarySearch(frames, frame);
        if (index >= 0) return (ushort)index;

        if (firstTimeOfFrame is null)
        {
            firstTimeOfFrame = new Dictionary<ushort, ushort>(frames.Length);
            for (int i = 0; i < frames.Length; i++) firstTimeOfFrame.TryAdd(frames[i], (ushort)i);
        }
        return firstTimeOfFrame.TryGetValue(frame, out ushort first)
            ? first
            : throw new InvalidDataException($"Key {key}'s frame {frame} isn't the frame of any of the animation's {frames.Length} times.");
    }

    private static int OffsetCountOf(int timeCount, int boneCount) => Math.Max(timeCount - 1, 0) * boneCount;

    private static int PaddingAfter(int bytes) => (ArrayAlignment - bytes % ArrayAlignment) % ArrayAlignment;

    private static void SkipRevisedPadding(EndianReader reader, int bytes)
    {
        int padding = PaddingAfter(bytes);
        if (padding > 0) reader.SkipPadding(padding);
    }

    private static void WriteRevisedPadding(EndianWriter writer, int bytes)
    {
        // Every array's length in the revised layout is a multiple of 2, so its padding is one ushort or none.
        if (PaddingAfter(bytes) > 0) writer.Write(ArrayPadding);
    }

    private static void ReadOffsetsNamed(AnimationAsset asset, EndianReader reader, int offsetCount)
    {
        for (int i = 0; i < offsetCount; i++) asset._offsets.Add(reader.Element(nameof(asset.Offsets), asset._offsets.Count).ReadUInt16());
    }

    /// <summary>
    /// Reads <paramref name="keyCount"/> keys of <paramref name="keySize"/> bytes, <see cref="ChunkSize"/> bytes at a
    /// time, the same values a key's named read reads.
    /// </summary>
    private static void ReadKeysInChunks(AnimationAsset asset, EndianReader reader, uint keyCount, int keySize, KeyDecoder decode)
    {
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (uint left = keyCount; left > 0;)
        {
            var chunk = buffer[..((int)Math.Min(left, (uint)(ChunkSize / keySize)) * keySize)];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += keySize) asset._keys.Add(decode(chunk[i..], bigEndian));
            left -= (uint)(chunk.Length / keySize);
        }
    }

    private delegate Key KeyDecoder(ReadOnlySpan<byte> bytes, bool bigEndian);

    private static void ReadTimesInChunks(AnimationAsset asset, EndianReader reader, int timeCount)
    {
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (int left = timeCount; left > 0;)
        {
            var chunk = buffer[..(Math.Min(left, ChunkSize / sizeof(float)) * sizeof(float))];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += sizeof(float))
                asset._times.Add(bigEndian ? BinaryPrimitives.ReadSingleBigEndian(chunk[i..]) : BinaryPrimitives.ReadSingleLittleEndian(chunk[i..]));
            left -= chunk.Length / sizeof(float);
        }
    }

    private static void ReadOffsetsInChunks(AnimationAsset asset, EndianReader reader, int offsetCount)
    {
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (int left = offsetCount; left > 0;)
        {
            var chunk = buffer[..(Math.Min(left, ChunkSize / sizeof(ushort)) * sizeof(ushort))];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += sizeof(ushort))
                asset._offsets.Add(bigEndian ? BinaryPrimitives.ReadUInt16BigEndian(chunk[i..]) : BinaryPrimitives.ReadUInt16LittleEndian(chunk[i..]));
            left -= chunk.Length / sizeof(ushort);
        }
    }

    private static void ReadTranslationsInChunks(AnimationAsset asset, EndianReader reader, int translationCount)
    {
        const int size = 3 * sizeof(short);
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (int left = translationCount; left > 0;)
        {
            var chunk = buffer[..(Math.Min(left, ChunkSize / size) * size)];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += size)
            {
                asset._translations.Add(bigEndian
                    ? new FixedVector3(BinaryPrimitives.ReadInt16BigEndian(chunk[i..]), BinaryPrimitives.ReadInt16BigEndian(chunk[(i + 2)..]), BinaryPrimitives.ReadInt16BigEndian(chunk[(i + 4)..]))
                    : new FixedVector3(BinaryPrimitives.ReadInt16LittleEndian(chunk[i..]), BinaryPrimitives.ReadInt16LittleEndian(chunk[(i + 2)..]), BinaryPrimitives.ReadInt16LittleEndian(chunk[(i + 4)..])));
            }
            left -= chunk.Length / size;
        }
    }

    private static void ReadUInt16sInChunks(EndianReader reader, Span<ushort> values)
    {
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (int start = 0; start < values.Length;)
        {
            var chunk = buffer[..(Math.Min(values.Length - start, ChunkSize / sizeof(ushort)) * sizeof(ushort))];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += sizeof(ushort), start++)
                values[start] = bigEndian ? BinaryPrimitives.ReadUInt16BigEndian(chunk[i..]) : BinaryPrimitives.ReadUInt16LittleEndian(chunk[i..]);
        }
    }

    private static void WriteOriginal(AnimationAsset asset, EndianWriter writer)
    {
        writer.Write(asset.Physical.Magic);
        writer.Write(asset.Physical.AnimationFlags);
        writer.Write(asset.Physical.BoneCount);
        writer.Write(asset.Physical.TimeCount);
        writer.Write(asset.Physical.KeyCount);
        writer.Write(asset.Scale);

        // The keys, times and offsets go out ChunkSize bytes at a time, each encoded into the chunk.
        bool bigEndian = writer.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];

        var keys = CollectionsMarshal.AsSpan(asset._keys);
        for (int start = 0; start < keys.Length; start += ChunkSize / Key.Size)
        {
            var batch = keys.Slice(start, Math.Min(keys.Length - start, ChunkSize / Key.Size));
            for (int i = 0; i < batch.Length; i++) batch[i].Encode(buffer[(i * Key.Size)..], bigEndian);
            writer.Write(buffer[..(batch.Length * Key.Size)]);
        }

        var times = CollectionsMarshal.AsSpan(asset._times);
        for (int start = 0; start < times.Length; start += ChunkSize / sizeof(float))
        {
            var batch = times.Slice(start, Math.Min(times.Length - start, ChunkSize / sizeof(float)));
            for (int i = 0; i < batch.Length; i++)
            {
                if (bigEndian) BinaryPrimitives.WriteSingleBigEndian(buffer[(i * sizeof(float))..], batch[i]);
                else BinaryPrimitives.WriteSingleLittleEndian(buffer[(i * sizeof(float))..], batch[i]);
            }
            writer.Write(buffer[..(batch.Length * sizeof(float))]);
        }

        WriteUInt16sInChunks(writer, CollectionsMarshal.AsSpan(asset._offsets));
        if (PaddingAfter(asset._offsets.Count * sizeof(ushort)) > 0) writer.Write(asset._offsetsPadding);
    }

    private static void WriteRevised(AnimationAsset asset, EndianWriter writer)
    {
        writer.Write(asset.Physical.Magic);
        writer.Write(0u); // ExtractedData, set by the game at load time
        writer.Write(asset.Physical.BoneCount);
        writer.Write(asset.Physical.TimeCount);
        writer.Write(checked((ushort)asset.Physical.KeyCount));
        writer.Write(asset.Physical.TranslationCount);
        writer.Write(asset.Scale);

        var frames = new ushort[asset._times.Count];
        for (int i = 0; i < frames.Length; i++) frames[i] = FrameOf(asset._times[i], i);

        bool bigEndian = writer.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];

        var keys = CollectionsMarshal.AsSpan(asset._keys);
        for (int start = 0; start < keys.Length; start += ChunkSize / Key.RevisedSize)
        {
            var batch = keys.Slice(start, Math.Min(keys.Length - start, ChunkSize / Key.RevisedSize));
            for (int i = 0; i < batch.Length; i++)
                batch[i].EncodeRevised(buffer[(i * Key.RevisedSize)..], bigEndian, KeyFrameOf(batch[i], frames, start + i));
            writer.Write(buffer[..(batch.Length * Key.RevisedSize)]);
        }

        WriteUInt16sInChunks(writer, frames);
        WriteRevisedPadding(writer, frames.Length * sizeof(ushort));

        const int translationSize = 3 * sizeof(short);
        var translations = CollectionsMarshal.AsSpan(asset._translations);
        for (int start = 0; start < translations.Length; start += ChunkSize / translationSize)
        {
            var batch = translations.Slice(start, Math.Min(translations.Length - start, ChunkSize / translationSize));
            for (int i = 0; i < batch.Length; i++)
            {
                var entry = buffer[(i * translationSize)..];
                if (bigEndian)
                {
                    BinaryPrimitives.WriteInt16BigEndian(entry, batch[i].X);
                    BinaryPrimitives.WriteInt16BigEndian(entry[2..], batch[i].Y);
                    BinaryPrimitives.WriteInt16BigEndian(entry[4..], batch[i].Z);
                }
                else
                {
                    BinaryPrimitives.WriteInt16LittleEndian(entry, batch[i].X);
                    BinaryPrimitives.WriteInt16LittleEndian(entry[2..], batch[i].Y);
                    BinaryPrimitives.WriteInt16LittleEndian(entry[4..], batch[i].Z);
                }
            }
            writer.Write(buffer[..(batch.Length * translationSize)]);
        }
        WriteRevisedPadding(writer, asset._translations.Count * 3 * sizeof(short));

        WriteUInt16sInChunks(writer, CollectionsMarshal.AsSpan(asset._offsets));
        WriteRevisedPadding(writer, asset._offsets.Count * sizeof(ushort));
    }

    /// <summary>The whole frame nearest <paramref name="seconds"/>, the time at <paramref name="index"/>.</summary>
    /// <exception cref="InvalidOperationException">The time has no frame a revised animation can store.</exception>
    private static ushort FrameOf(float seconds, int index)
    {
        float frame = MathF.Round(seconds * FramesPerSecond);
        return frame is >= 0 and <= ushort.MaxValue
            ? (ushort)frame
            : throw new InvalidOperationException($"Time {index} ({seconds} s) is outside the 0 to {ushort.MaxValue} frames a time can be.");
    }

    /// <summary>The frame of <paramref name="key"/>'s time, the key at <paramref name="index"/>.</summary>
    /// <exception cref="InvalidOperationException">The key's time doesn't exist, or its frame takes the bit that holds <see cref="Key.NegateW"/>.</exception>
    private static ushort KeyFrameOf(Key key, ushort[] frames, int index)
    {
        if (key.TimeIndex >= frames.Length)
            throw new InvalidOperationException($"Key {index}'s TimeIndex {key.TimeIndex} is past the animation's {frames.Length} times.");
        ushort frame = frames[key.TimeIndex];
        return (frame & Key.NegateWBit) == 0
            ? frame
            : throw new InvalidOperationException($"Key {index}'s time is frame {frame}, past the {Key.NegateWBit - 1} a key can refer to.");
    }

    private static void WriteUInt16sInChunks(EndianWriter writer, ReadOnlySpan<ushort> values)
    {
        bool bigEndian = writer.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];
        for (int start = 0; start < values.Length; start += ChunkSize / sizeof(ushort))
        {
            var batch = values.Slice(start, Math.Min(values.Length - start, ChunkSize / sizeof(ushort)));
            for (int i = 0; i < batch.Length; i++)
            {
                if (bigEndian) BinaryPrimitives.WriteUInt16BigEndian(buffer[(i * sizeof(ushort))..], batch[i]);
                else BinaryPrimitives.WriteUInt16LittleEndian(buffer[(i * sizeof(ushort))..], batch[i]);
            }
            writer.Write(buffer[..(batch.Length * sizeof(ushort))]);
        }
    }
}
