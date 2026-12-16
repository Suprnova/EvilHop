using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Runtime.InteropServices;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A skeletal animation, storing a sparse set of keyframes per bone in the SKB format.
/// </summary>
/// <remarks>
/// <para>
/// An animation plays back over a series of <see cref="Times"/> (in seconds). At each time except the
/// last, <see cref="Offsets"/> maps every bone to the index within <see cref="Keys"/> its next
/// keyframe starts at - the run of keys for a bone at a given time ends where the next time's offset
/// for that bone begins.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/ANIM">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class AnimationAsset : Asset, Physical.IAnimationAsset
{
    // Behind Keys, Times and Offsets, for Read to reserve the counts the header declares. Animations hold
    // most of an archive's elements, and growing these from empty discarded about 3% of what reading
    // every official archive allocates.
    private readonly List<Key> _keys = [];
    private readonly List<float> _times = [];
    private readonly List<ushort> _offsets = [];

    /// <summary>
    /// The bytes of keys, times or offsets read or written at a time, when each needn't be named. Animations
    /// hold most of an archive's elements, and reading and writing each through its own stream call made
    /// them about half the time of reading every official archive's assets.
    /// </summary>
    private const int ChunkSize = 4 * 1024;

    /// <summary>Initializes an empty <see cref="AnimationAsset"/>.</summary>
    public AnimationAsset() : base(AssetType.Animation)
    {
        Keys = new(_keys);
        Times = new(_times);
        Offsets = new(_offsets);
    }

    /// <summary>
    /// The per-axis scale of <see cref="Key.Tran"/>: each stored component times its axis's scale is the
    /// translation in world units.
    /// </summary>
    public Vector3 Scale { get; set; }

    /// <summary>
    /// The animation's keyframes, indexed into by <see cref="Offsets"/>.
    /// </summary>
    public Collection<Key> Keys { get; }

    /// <summary>
    /// The times (in seconds) this animation has a frame at. The last entry is the animation's
    /// duration.
    /// </summary>
    public Collection<float> Times { get; }

    /// <summary>
    /// For every time except the last, one <see cref="Keys"/> start index per bone - row-major, one
    /// row of <see cref="Physical.IAnimationAsset.BoneCount"/> entries per time. Index as
    /// <c>Offsets[timeIndex * BoneCount + boneIndex]</c>.
    /// </summary>
    /// TODO: indexing this is weird, probably an indication that we should extract it into another
    /// format
    public Collection<ushort> Offsets { get; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IAnimationAsset Physical => this;

    private uint _magic = 0x31424B53;
    uint Physical.IAnimationAsset.Magic { get => _magic; set => _magic = value; }

    private uint _flags;
    uint Physical.IAnimationAsset.AnimationFlags { get => _flags; set => _flags = value; }

    private ushort _boneCount;
    ushort Physical.IAnimationAsset.BoneCount { get => _boneCount; set => _boneCount = value; }

    private uint? _overriddenKeyCount;
    uint Physical.IAnimationAsset.KeyCount
    {
        get => _overriddenKeyCount ?? (uint)Keys.Count;
        set => _overriddenKeyCount = value == (uint)Keys.Count ? null : value;
    }

    private ushort? _overriddenTimeCount;
    ushort Physical.IAnimationAsset.TimeCount
    {
        get => _overriddenTimeCount ?? (ushort)Times.Count;
        set => _overriddenTimeCount = value == (ushort)Times.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Animation"/> is known to be read by.
    /// </summary>
    /// <remarks>
    /// <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> use a revised SKB
    /// layout not modeled here; both degrade to the generic shape.
    /// </remarks>
    // TODO: Partial implementation - ROTU and Ratatouille use a revised SKB layout not modeled here.
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
    };

    internal static AnimationAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new AnimationAsset();
        AssetFields.Populate(asset, header, debug);

        reader.ReadUInt32(asset, static (o, v) => o.Physical.Magic = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.AnimationFlags = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.BoneCount = v);
        ushort timeCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.TimeCount));
        uint keyCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.KeyCount));
        reader.ReadVector3(asset, static (o, v) => o.Scale = v);

        int offsetCount = Math.Max(timeCount - 1, 0) * asset.Physical.BoneCount;
        asset._keys.EnsureCapacity(reader.CapacityFor(keyCount, Key.Size));
        asset._times.EnsureCapacity(reader.CapacityFor(timeCount, sizeof(float)));
        asset._offsets.EnsureCapacity(reader.CapacityFor(offsetCount, sizeof(ushort)));

        if (reader.Recorder is null)
            ReadElementsInChunks(asset, reader, keyCount, timeCount, offsetCount);
        else
            ReadElementsNamed(asset, reader, keyCount, timeCount, offsetCount);

        asset.Physical.KeyCount = keyCount;
        asset.Physical.TimeCount = timeCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    /// <summary>Reads each key, time and offset through its own read, named for <see cref="FieldMap"/>.</summary>
    private static void ReadElementsNamed(AnimationAsset asset, EndianReader reader, uint keyCount, int timeCount, int offsetCount)
    {
        for (uint i = 0; i < keyCount; i++) using (reader.Field(nameof(asset.Keys), asset._keys.Count)) asset._keys.Add(Key.Read(reader));
        for (int i = 0; i < timeCount; i++) asset._times.Add(reader.Element(nameof(asset.Times), asset._times.Count).ReadSingle());
        for (int i = 0; i < offsetCount; i++) asset._offsets.Add(reader.Element(nameof(asset.Offsets), asset._offsets.Count).ReadUInt16());
    }

    /// <summary>
    /// Reads the keys, times and offsets <see cref="ChunkSize"/> bytes at a time, the same values
    /// <see cref="ReadElementsNamed"/> reads.
    /// </summary>
    private static void ReadElementsInChunks(AnimationAsset asset, EndianReader reader, uint keyCount, int timeCount, int offsetCount)
    {
        bool bigEndian = reader.Endianness == Endianness.Big;
        Span<byte> buffer = stackalloc byte[ChunkSize];

        for (uint left = keyCount; left > 0;)
        {
            var chunk = buffer[..((int)Math.Min(left, ChunkSize / Key.Size) * Key.Size)];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += Key.Size) asset._keys.Add(Key.Decode(chunk[i..], bigEndian));
            left -= (uint)(chunk.Length / Key.Size);
        }

        for (int left = timeCount; left > 0;)
        {
            var chunk = buffer[..(Math.Min(left, ChunkSize / sizeof(float)) * sizeof(float))];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += sizeof(float))
                asset._times.Add(bigEndian ? BinaryPrimitives.ReadSingleBigEndian(chunk[i..]) : BinaryPrimitives.ReadSingleLittleEndian(chunk[i..]));
            left -= chunk.Length / sizeof(float);
        }

        for (int left = offsetCount; left > 0;)
        {
            var chunk = buffer[..(Math.Min(left, ChunkSize / sizeof(ushort)) * sizeof(ushort))];
            reader.ReadBytes(chunk);
            for (int i = 0; i < chunk.Length; i += sizeof(ushort))
                asset._offsets.Add(bigEndian ? BinaryPrimitives.ReadUInt16BigEndian(chunk[i..]) : BinaryPrimitives.ReadUInt16LittleEndian(chunk[i..]));
            left -= chunk.Length / sizeof(ushort);
        }
    }

    internal static void Write(AnimationAsset asset, EndianWriter writer, FormatProfile profile)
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

        var offsets = CollectionsMarshal.AsSpan(asset._offsets);
        for (int start = 0; start < offsets.Length; start += ChunkSize / sizeof(ushort))
        {
            var batch = offsets.Slice(start, Math.Min(offsets.Length - start, ChunkSize / sizeof(ushort)));
            for (int i = 0; i < batch.Length; i++)
            {
                if (bigEndian) BinaryPrimitives.WriteUInt16BigEndian(buffer[(i * sizeof(ushort))..], batch[i]);
                else BinaryPrimitives.WriteUInt16LittleEndian(buffer[(i * sizeof(ushort))..], batch[i]);
            }
            writer.Write(buffer[..(batch.Length * sizeof(ushort))]);
        }

        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// One <see cref="AnimationAsset"/> keyframe: a bone's rotation and translation at a given time.
    /// </summary>
    public sealed class Key
    {
        /// <summary>
        /// The index into the owning <see cref="Times"/> this keyframe applies at.
        /// </summary>
        public ushort TimeIndex { get; set; }

        /// <summary>
        /// The bone's rotation at <see cref="TimeIndex"/>, as the format stores it.
        /// </summary>
        public FixedQuaternion Quat { get; set; }

        /// <summary>
        /// The bone's translation offset at <see cref="TimeIndex"/>, as the format stores it.
        /// </summary>
        public FixedVector3 Tran { get; set; }

        /// <summary>The bytes a key takes on disk: <see cref="TimeIndex"/>, then <see cref="Quat"/> and <see cref="Tran"/> as 16-bit components.</summary>
        internal const int Size = sizeof(ushort) + 4 * sizeof(short) + 3 * sizeof(short);

        internal static Key Read(EndianReader reader)
        {
            var key = new Key();
            reader.ReadUInt16(key, static (o, v) => o.TimeIndex = v);
            using (reader.Field(nameof(Quat)))
            {
                key.Quat = new FixedQuaternion(
                    reader.ReadInt16(nameof(FixedQuaternion.X)), reader.ReadInt16(nameof(FixedQuaternion.Y)),
                    reader.ReadInt16(nameof(FixedQuaternion.Z)), reader.ReadInt16(nameof(FixedQuaternion.W)));
            }
            using (reader.Field(nameof(Tran)))
            {
                key.Tran = new FixedVector3(
                    reader.ReadInt16(nameof(FixedVector3.X)), reader.ReadInt16(nameof(FixedVector3.Y)), reader.ReadInt16(nameof(FixedVector3.Z)));
            }
            return key;
        }

        /// <summary>The key in the first <see cref="Size"/> bytes of <paramref name="bytes"/>, as <see cref="Read"/> reads it.</summary>
        internal static Key Decode(ReadOnlySpan<byte> bytes, bool bigEndian) => new()
        {
            TimeIndex = (ushort)Int16At(bytes, 0, bigEndian),
            Quat = new FixedQuaternion(Int16At(bytes, 2, bigEndian), Int16At(bytes, 4, bigEndian), Int16At(bytes, 6, bigEndian), Int16At(bytes, 8, bigEndian)),
            Tran = new FixedVector3(Int16At(bytes, 10, bigEndian), Int16At(bytes, 12, bigEndian), Int16At(bytes, 14, bigEndian)),
        };

        /// <summary>Writes this key into the first <see cref="Size"/> bytes of <paramref name="bytes"/>.</summary>
        internal void Encode(Span<byte> bytes, bool bigEndian)
        {
            Int16To(bytes, 0, (short)TimeIndex, bigEndian);
            Int16To(bytes, 2, Quat.X, bigEndian); Int16To(bytes, 4, Quat.Y, bigEndian); Int16To(bytes, 6, Quat.Z, bigEndian); Int16To(bytes, 8, Quat.W, bigEndian);
            Int16To(bytes, 10, Tran.X, bigEndian); Int16To(bytes, 12, Tran.Y, bigEndian); Int16To(bytes, 14, Tran.Z, bigEndian);
        }

        private static short Int16At(ReadOnlySpan<byte> bytes, int offset, bool bigEndian) => bigEndian
            ? BinaryPrimitives.ReadInt16BigEndian(bytes[offset..])
            : BinaryPrimitives.ReadInt16LittleEndian(bytes[offset..]);

        private static void Int16To(Span<byte> bytes, int offset, short value, bool bigEndian)
        {
            if (bigEndian) BinaryPrimitives.WriteInt16BigEndian(bytes[offset..], value);
            else BinaryPrimitives.WriteInt16LittleEndian(bytes[offset..], value);
        }
    }

    /// <summary>
    /// A keyframe rotation as the format stores it: a quaternion whose components are fixed-point, each the real
    /// component times <see cref="short.MaxValue"/>.
    /// </summary>
    /// <param name="X">The X component of the quaternion's vector part.</param>
    /// <param name="Y">The Y component of the quaternion's vector part.</param>
    /// <param name="Z">The Z component of the quaternion's vector part.</param>
    /// <param name="W">The quaternion's scalar part.</param>
    public readonly record struct FixedQuaternion(short X, short Y, short Z, short W);

    /// <summary>
    /// A keyframe translation as the format stores it: each component is the real offset divided by the
    /// animation's <see cref="Scale"/> on that axis.
    /// </summary>
    /// <param name="X">The X component.</param>
    /// <param name="Y">The Y component.</param>
    /// <param name="Z">The Z component.</param>
    public readonly record struct FixedVector3(short X, short Y, short Z);
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="AnimationAsset"/>'s underlying values.
    /// </summary>
    public interface IAnimationAsset : IAsset
    {
        /// <summary>
        /// A four-character magic number.
        /// </summary>
        uint Magic { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        uint AnimationFlags { get; set; }

        /// <summary>
        /// The number of bones this animation drives, and the row length of <see cref="AnimationAsset.Offsets"/>.
        /// </summary>
        ushort BoneCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationAsset.Keys"/> stored for this asset, read directly from its
        /// header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationAsset.Keys"/>.Count exist, this field wins during
        /// serialization.
        /// </remarks>
        uint KeyCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationAsset.Times"/> stored for this asset, read directly from its
        /// header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationAsset.Times"/>.Count exist, this field wins during
        /// serialization.
        /// </remarks>
        ushort TimeCount { get; set; }
    }
}
