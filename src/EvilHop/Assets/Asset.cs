using EvilHop.Blocks;
using EvilHop.Common;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

/// <summary>
/// An individual resource or object located in a level's archive.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/EvilEngine/Assets">Heavy Iron Modding documentation</seealso>
/// </remarks>
public abstract class Asset(AssetType type) : Physical.IAsset
{
    /// <summary>
    /// The <see cref="Asset"/>'s ID.
    /// </summary>
    public AssetId Id { get; set; }

    /// <summary>
    /// The <see cref="Asset"/>'s type. Fixed by the concrete class that declares it, except on the
    /// shape-generic classes, which take it as a constructor argument.
    /// </summary>
    public AssetType Type { get; internal set; } = type;

    /// <summary>
    /// The <see cref="Asset"/>'s name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The <see cref="Asset"/>'s filename.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// The <see cref="Assets.Layer"/> that this <see cref="Asset"/> belongs to.
    /// </summary>
    public Layer? Layer { get; internal set; }

    /// <summary>
    /// The furthest into <see cref="Layer"/>'s assets that this <see cref="Asset"/> can be: where it was
    /// put, which removing an asset before it only ever moves it back from. Meaningless without a layer.
    /// </summary>
    internal int LastPossibleIndex { get; set; }

    /// <summary>
    /// This <see cref="Asset"/>'s underlying on-disk values, including those with no logical
    /// equivalent on the <see cref="Asset"/> itself.
    /// </summary>
    /// <remarks>
    /// Most consumers never need this. It exists for reproducing an archive's exact bytes,
    /// authoring deliberately malformed data, and the library's own codecs - anything that has to
    /// address the format as stored rather than as modelled.
    /// </remarks>
    public virtual Physical.IAsset Physical => this;

    /// <summary>
    /// How much of this <see cref="Asset"/> EvilHop models. An asset of a typed type reports
    /// <see cref="SupportState.Untyped"/> when its codec doesn't cover the game it was read under, or
    /// when its parse failed and degraded it.
    /// </summary>
    public virtual SupportState Support => SupportState.Typed;

    internal byte[] UnparsedTail { get; set; } = [];

    private AssetType? _overriddenType;
    AssetType Physical.IAsset.Type
    {
        get => _overriddenType ?? Type;
        set => _overriddenType = value == Type ? null : value;
    }

    private int _alignment;
    int Physical.IAsset.Alignment
    {
        get => _alignment;
        set => _alignment = value;
    }

    /// <summary>
    /// The flags read from an archive or assigned, or <see langword="null"/> for a new asset that was
    /// never given any, which takes <see cref="AssetDefaults.FlagsOf"/> once its game is known.
    /// </summary>
    internal AssetFlags? AssignedFlags { get; private set; }
    AssetFlags Physical.IAsset.Flags
    {
        get => AssignedFlags ?? AssetFlags.None;
        set => AssignedFlags = value;
    }

    /// <summary>
    /// The CRC-32/MPEG-2 of this <see cref="Asset"/>'s data as last read or serialized - the value
    /// <see cref="Physical.IAsset.Checksum"/> reports when nothing overrides it.
    /// </summary>
    /// <remarks>
    /// When overridden with <see cref="Physical.IAsset.Checksum"/>, that value will have priority,
    /// even when the <see cref="Asset"/> has been modified.
    /// </remarks>
    internal uint ComputedChecksum
    {
        get
        {
            HashDeferredChecksum();
            return _computedChecksum;
        }
        set
        {
            HashDeferredChecksum();
            _computedChecksum = value;
        }
    }
    private uint _computedChecksum;

    private uint? _overriddenChecksum;
    uint Physical.IAsset.Checksum
    {
        // While the hash is deferred the stored checksum stands as the override, which is the value this
        // reports either way: it is the data's hash too unless the archive shipped a wrong one.
        get => _overriddenChecksum ?? ComputedChecksum;
        set
        {
            HashDeferredChecksum();
            _overriddenChecksum = value == _computedChecksum ? null : value;
        }
    }

    /// <summary>The bytes this asset was read from while their hash is deferred, otherwise empty.</summary>
    private ReadOnlyMemory<byte> _unhashed;

    /// <summary>
    /// Takes <paramref name="stored"/> as this asset's checksum, leaving <paramref name="bytes"/>, the
    /// data it was read from, to be hashed only once something needs <see cref="ComputedChecksum"/>:
    /// assigning <see cref="Physical.IAsset.Checksum"/>, or committing the asset in a session.
    /// </summary>
    /// <remarks>
    /// Until then <paramref name="bytes"/> stays referenced, so it must not change: a view's own copy
    /// of the data, never an archive's. Empty bytes are hashed at once, being nothing to hash.
    /// </remarks>
    internal void DeferChecksum(uint stored, ReadOnlyMemory<byte> bytes)
    {
        _overriddenChecksum = stored;
        _unhashed = bytes;
        if (bytes.IsEmpty) HashDeferredChecksum(Crc32Mpeg2.Compute([]));
    }

    /// <summary>
    /// Hashes the bytes <see cref="DeferChecksum"/> left, keeping the stored checksum as an override
    /// only when they don't hash to it: what reading the asset would have recorded.
    /// </summary>
    private void HashDeferredChecksum()
    {
        if (!_unhashed.IsEmpty) HashDeferredChecksum(Crc32Mpeg2.Compute(_unhashed.Span));
    }

    private void HashDeferredChecksum(uint computed)
    {
        _unhashed = default;
        _computedChecksum = computed;
        if (_overriddenChecksum == computed) _overriddenChecksum = null;
    }

    /// <summary>
    /// How many bytes this asset was last read from or serialized to, or 0 before either: what a
    /// commit expects it to serialize to, so it can size the buffer it writes into once.
    /// </summary>
    internal int LastSize { get; set; }

    /// <summary>
    /// Returns the bytes that this <see cref="Asset"/> was unable to parse from its
    /// slice of <see cref="StreamData"/>.
    /// </summary>
    /// <returns>The unparsed bytes for this <see cref="Asset"/>.</returns>
    [SuppressMessage("Design", "CA1024:Use properties where appropriate", Justification = "Span<byte> is deliberate and can't be a field.")]
    public Span<byte> GetUnparsedTail() => UnparsedTail;

    /// <summary>
    /// Overwrites the existing <see cref="UnparsedTail"/>, if any, with the provided bytes.
    /// </summary>
    /// <param name="bytes">The bytes to append at the end of this <see cref="Asset"/>'s data.</param>
    /// <exception cref="NotSupportedException">
    /// If this <see cref="Asset"/> has no unparsed region for the bytes to go in, such as <see cref="PayloadAsset"/>.
    /// </exception>
    public virtual void SetUnparsedTail(byte[] bytes) => UnparsedTail = bytes;

    /// <summary>
    /// Recalculates and assigns <see cref="Id"/> from this <see cref="Asset"/>'s <see cref="Name"/>
    /// and <see cref="Type"/>.
    /// </summary>
    /// <remarks>
    /// Does not modify fields under <see cref="Physical"/>, such as
    /// <see cref="Physical.IBaseAsset.BaseId"/>.
    /// </remarks>
    public void CalculateId() => Id = AssetId.FromName(Name, Type);
}

/// <summary>
/// Gathers every <see cref="Asset"/> subclass's on-disk physical surface into one container.
/// </summary>
public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="Asset"/>'s underlying values.
    /// </summary>
    public interface IAsset
    {
        /// <summary>
        /// The <see cref="Asset"/>'s type, retrieved from <see cref="AssetHeader.Type"/>.
        /// </summary>
        AssetType Type { get; set; }
        /// <summary>
        /// The <see cref="Asset"/>'s alignment, retrieved from <see cref="AssetDebug.Alignment"/>.
        /// </summary>
        int Alignment { get; set; }
        /// <summary>
        /// The <see cref="Asset"/>'s <see cref="AssetFlags"/>, retrieved from <see cref="AssetHeader.Flags"/>.
        /// </summary>
        /// <remarks>
        /// A new asset's are <see cref="AssetFlags.None"/> until assigned, and an <see cref="AssetSession"/>
        /// then writes its type's <see cref="AssetDefaults.FlagsOf"/> instead. Any value assigned is written
        /// as it is, <see cref="AssetFlags.None"/> included, so to add to the defaults, start from them.
        /// </remarks>
        AssetFlags Flags { get; set; }
        /// <summary>
        /// The <see cref="Asset"/>'s CRC-32/MPEG-2 checksum, retrieved from
        /// <see cref="AssetDebug.Checksum"/> and derived from the asset's own data unless overridden.
        /// </summary>
        /// <remarks>
        /// When disagreements with the <see cref="Asset"/>'s data exist, this field wins during
        /// serialization. 
        /// </remarks>
        uint Checksum { get; set; }
    }
}
