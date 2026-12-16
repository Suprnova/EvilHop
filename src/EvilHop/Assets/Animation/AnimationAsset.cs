using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using System.Numerics;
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

        asset._keys.EnsureCapacity(reader.CapacityFor(keyCount, Key.Size));
        for (uint i = 0; i < keyCount; i++) using (reader.Field(nameof(asset.Keys), asset._keys.Count)) asset._keys.Add(Key.Read(reader, profile));

        asset._times.EnsureCapacity(reader.CapacityFor(timeCount, sizeof(float)));
        for (int i = 0; i < timeCount; i++) asset._times.Add(reader.Element(nameof(asset.Times), asset._times.Count).ReadSingle());

        int offsetCount = Math.Max(timeCount - 1, 0) * asset.Physical.BoneCount;
        asset._offsets.EnsureCapacity(reader.CapacityFor(offsetCount, sizeof(ushort)));
        for (int i = 0; i < offsetCount; i++) asset._offsets.Add(reader.Element(nameof(asset.Offsets), asset._offsets.Count).ReadUInt16());

        asset.Physical.KeyCount = keyCount;
        asset.Physical.TimeCount = timeCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(AnimationAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.Magic);
        writer.Write(asset.Physical.AnimationFlags);
        writer.Write(asset.Physical.BoneCount);
        writer.Write(asset.Physical.TimeCount);
        writer.Write(asset.Physical.KeyCount);
        writer.Write(asset.Scale);

        foreach (var key in asset._keys) Key.Write(key, writer, profile);

        foreach (float time in asset._times) writer.Write(time);
        foreach (ushort offset in asset._offsets) writer.Write(offset);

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

        internal static Key Read(EndianReader reader, FormatProfile _)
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

        internal static void Write(Key value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TimeIndex);
            writer.Write(value.Quat.X); writer.Write(value.Quat.Y); writer.Write(value.Quat.Z); writer.Write(value.Quat.W);
            writer.Write(value.Tran.X); writer.Write(value.Tran.Y); writer.Write(value.Tran.Z);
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
