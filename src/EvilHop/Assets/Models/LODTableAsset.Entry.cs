using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class LODTableAsset
{
    /// <summary>
    /// One <see cref="LODTableAsset"/> entry: a base model plus up to three lower-detail replacements
    /// for it, each swapped in once the camera passes its associated distance.
    /// </summary>
    public sealed class Entry
    {
        /// <summary>
        /// The <see cref="AssetType.Model"/> used while nearer than <see cref="Lod1Distance"/>, or for
        /// the entry's entire range if no LOD levels are set.
        /// </summary>
        public AssetId BaseModelId { get; set; }

        /// <summary>
        /// The distance from the camera beyond which the model fades out of view entirely.
        /// </summary>
        public float NoRenderDistance { get; set; }

        /// <summary>
        /// Unknown. Not present in <see cref="GameVersion.BFBB"/>.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used once farther than <see cref="Lod1Distance"/>, if any.
        /// </summary>
        public AssetId Lod1ModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used once farther than <see cref="Lod2Distance"/>, if any.
        /// </summary>
        public AssetId Lod2ModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used once farther than <see cref="Lod3Distance"/>, if any.
        /// </summary>
        public AssetId Lod3ModelId { get; set; }

        /// <summary>
        /// The distance from the camera beyond which <see cref="Lod1ModelId"/> replaces
        /// <see cref="BaseModelId"/>.
        /// </summary>
        public float Lod1Distance { get; set; }

        /// <summary>
        /// The distance from the camera beyond which <see cref="Lod2ModelId"/> replaces
        /// <see cref="Lod1ModelId"/>.
        /// </summary>
        public float Lod2Distance { get; set; }

        /// <summary>
        /// The distance from the camera beyond which <see cref="Lod3ModelId"/> replaces
        /// <see cref="Lod2ModelId"/>.
        /// </summary>
        public float Lod3Distance { get; set; }

        internal static Entry Read(EndianReader reader, FormatProfile profile)
        {
            var entry = new Entry();
            reader.ReadAssetId(entry, static (o, v) => o.BaseModelId = v);
            reader.ReadSingle(entry, static (o, v) => o.NoRenderDistance = v);
            if (profile.Game is not GameVersion.BFBB)
                reader.ReadUInt32(entry, static (o, v) => o.Flags = v);
            reader.ReadAssetId(entry, static (o, v) => o.Lod1ModelId = v);
            reader.ReadAssetId(entry, static (o, v) => o.Lod2ModelId = v);
            reader.ReadAssetId(entry, static (o, v) => o.Lod3ModelId = v);
            reader.ReadSingle(entry, static (o, v) => o.Lod1Distance = v);
            reader.ReadSingle(entry, static (o, v) => o.Lod2Distance = v);
            reader.ReadSingle(entry, static (o, v) => o.Lod3Distance = v);
            return entry;
        }

        internal static void Write(Entry value, EndianWriter writer, FormatProfile profile)
        {
            writer.Write(value.BaseModelId);
            writer.Write(value.NoRenderDistance);
            if (profile.Game is not GameVersion.BFBB) writer.Write(value.Flags);
            writer.Write(value.Lod1ModelId);
            writer.Write(value.Lod2ModelId);
            writer.Write(value.Lod3ModelId);
            writer.Write(value.Lod1Distance);
            writer.Write(value.Lod2Distance);
            writer.Write(value.Lod3Distance);
        }
    }
}
