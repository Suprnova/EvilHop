using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// Maps models to the meshes used in their place for collision detection by other objects and the
/// camera.
/// </summary>
/// <remarks>
/// <para>
/// A model with no entry here uses itself as its own collision mesh against other objects, and has no
/// collision mesh against the camera.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/COLL">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class CollisionTableAsset() : Asset(AssetType.CollisionTable), Physical.ICollisionTableAsset
{
    /// <summary>
    /// The table's entries.
    /// </summary>
    public Collection<Entry> Entries { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICollisionTableAsset Physical => this;

    private uint? _overriddenCount;
    uint Physical.ICollisionTableAsset.Count
    {
        get => _overriddenCount ?? (uint)Entries.Count;
        set => _overriddenCount = value == (uint)Entries.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.CollisionTable"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };

    internal static CollisionTableAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new CollisionTableAsset();
        AssetFields.Populate(asset, header, debug);

        var count = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.Count));
        for (var i = 0; i < count; i++)
            using (reader.Field(nameof(asset.Entries), asset.Entries.Count)) asset.Entries.Add(Entry.Read(reader, profile));

        asset.Physical.Count = count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(CollisionTableAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.Count);
        foreach (var entry in asset.Entries)
            Entry.Write(entry, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// One <see cref="CollisionTableAsset"/> entry, overriding the collision meshes used against a single
    /// <see cref="AssetType.Model"/>.
    /// </summary>
    public record struct Entry
    {
        /// <summary>
        /// The <see cref="AssetId"/> of the <see cref="AssetType.Model"/> this entry applies to.
        /// </summary>
        public AssetId ModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetId"/> of the <see cref="AssetType.Model"/> used for collision detection by
        /// other objects. If <see cref="AssetId.None"/>, <see cref="ModelId"/> is used instead.
        /// </summary>
        public AssetId CollisionModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetId"/> of the <see cref="AssetType.Model"/> used for collision detection by
        /// the camera. If <see cref="AssetId.None"/>, the camera has no collision mesh against
        /// <see cref="ModelId"/> and can pass through it.
        /// </summary>
        public AssetId CameraCollisionModelId { get; set; }

        internal static Entry Read(EndianReader reader, FormatProfile _)
        {
            var value = new Entry();
            reader.ReadAssetId(ref value, static (ref o, v) => o.ModelId = v);
            reader.ReadAssetId(ref value, static (ref o, v) => o.CollisionModelId = v);
            reader.ReadAssetId(ref value, static (ref o, v) => o.CameraCollisionModelId = v);
            return value;
        }

        internal static void Write(Entry value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.ModelId);
            writer.Write(value.CollisionModelId);
            writer.Write(value.CameraCollisionModelId);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CollisionTableAsset"/>'s underlying values.
    /// </summary>
    public interface ICollisionTableAsset : IAsset
    {
        /// <summary>
        /// The number of <see cref="CollisionTableAsset.Entries"/> stored for this asset, read directly from
        /// its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="CollisionTableAsset.Entries"/>.Count exist, this field wins during serialization.
        /// </remarks>
        uint Count { get; set; }
    }
}
