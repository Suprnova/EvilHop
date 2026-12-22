using EvilHop.Common;
using System.Collections.ObjectModel;
using System.Numerics;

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
/// <para>
/// <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> use a revised layout: a key stores
/// three of its rotation's four components and indexes a shared table of <see cref="Translations"/>
/// rather than holding its own, and times are whole frames.
/// </para>
/// <para>
/// <see cref="GameVersion.N100F"/> also has morph sequences, another format, with the type
/// <see cref="AssetType.Animation"/>. One isn't read as an <see cref="AnimationAsset"/>: it is
/// <see cref="SupportState.Untyped"/>, with its bytes in <see cref="Asset.GetUnparsedTail"/>.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/ANIM">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class AnimationAsset : Asset, Physical.IAnimationAsset
{
    // Behind Keys, Times, Offsets and Translations, for Read to reserve the counts the header declares. Animations
    // hold most of an archive's elements, and growing these from empty discarded about 3% of what reading every
    // official archive allocates.
    private readonly List<Key> _keys = [];
    private readonly List<float> _times = [];
    private readonly List<ushort> _offsets = [];
    private readonly List<FixedVector3> _translations = [];

    /// <summary>Initializes an empty <see cref="AnimationAsset"/>.</summary>
    public AnimationAsset() : base(AssetType.Animation)
    {
        Keys = new(_keys);
        Times = new(_times);
        Offsets = new(_offsets);
        Translations = new(_translations);
    }

    /// <summary>
    /// The per-axis scale of a key's translation: each stored component times its axis's scale is the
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
    /// <remarks>
    /// <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store each time as a whole frame, at
    /// <see cref="FramesPerSecond"/>: a time between two frames is written as the nearest one.
    /// </remarks>
    public Collection<float> Times { get; }

    /// <summary>
    /// For every time except the last, one <see cref="Keys"/> start index per bone - row-major, one
    /// row of <see cref="Physical.IAnimationAsset.BoneCount"/> entries per time. Index as
    /// <c>Offsets[timeIndex * BoneCount + boneIndex]</c>.
    /// </summary>
    /// TODO: indexing this is weird, probably an indication that we should extract it into another
    /// format
    public Collection<ushort> Offsets { get; }

    /// <summary>
    /// The translations the keys share, each indexed by <see cref="Key.TranslationIndex"/>.
    /// </summary>
    /// <remarks>
    /// Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.
    /// </remarks>
    public Collection<FixedVector3> Translations { get; }

    /// <summary>
    /// The frames per second <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store
    /// <see cref="Times"/> at.
    /// </summary>
    public const float FramesPerSecond = 30f;

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IAnimationAsset Physical => this;

    private uint _magic = 0x31424B53; // "SKB1"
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

    private ushort? _overriddenTranslationCount;
    ushort Physical.IAnimationAsset.TranslationCount
    {
        get => _overriddenTranslationCount ?? (ushort)Translations.Count;
        set => _overriddenTranslationCount = value == (ushort)Translations.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Animation"/> is known to be read by.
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
        /// <remarks>
        /// Not present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>, whose header
        /// holds a pointer the game sets at load time in its place.
        /// </remarks>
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
        /// serialization. <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store it in 16
        /// bits, so writing more than <see cref="ushort.MaxValue"/> keys there throws.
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

        /// <summary>
        /// The number of <see cref="AnimationAsset.Translations"/> stored for this asset, read directly from its
        /// header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationAsset.Translations"/>.Count exist, this field wins during
        /// serialization. Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.
        /// </remarks>
        ushort TranslationCount { get; set; }
    }
}
