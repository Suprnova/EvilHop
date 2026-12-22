using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

public partial class ShrapnelAsset
{
    /// <summary>
    /// A single fragment entry within a <see cref="ShrapnelAsset"/>.
    /// </summary>
    public sealed class Fragment
    {
        /// <summary>The type of effect or object spawned by this fragment.</summary>
        public FragmentKind Kind { get; set; }

        /// <summary>This fragment's asset ID.</summary>
        public AssetId Id { get; set; }

        /// <summary>The asset ID of this fragment's first parent, if any.</summary>
        public AssetId ParentId0 { get; set; }

        /// <summary>The asset ID of this fragment's second parent, if any.</summary>
        public AssetId ParentId1 { get; set; }

        /// <summary>The lifetime of this fragment, in seconds.</summary>
        public float Lifetime { get; set; }

        /// <summary>The delay before this fragment spawns, in seconds.</summary>
        public float Delay { get; set; }

        /// <summary>
        /// The type-specific raw data payload following the 24-byte fragment header.
        /// </summary>
        [SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "Raw fragment data payload; a byte[] is the natural representation.")]
        public byte[] Data { get; set; } = [];

        internal static Fragment Read(EndianReader reader, FormatProfile profile)
        {
            var value = new Fragment();
            reader.ReadUInt32(value, static (Fragment o, FragmentKind v) => o.Kind = v);
            reader.ReadAssetId(value, static (o, v) => o.Id = v);
            reader.ReadAssetId(value, static (o, v) => o.ParentId0 = v);
            reader.ReadAssetId(value, static (o, v) => o.ParentId1 = v);
            reader.ReadSingle(value, static (o, v) => o.Lifetime = v);
            reader.ReadSingle(value, static (o, v) => o.Delay = v);

            int totalFragSize = value.Kind == FragmentKind.Inactive
                ? GetInactiveFragSize(profile.Game, value.Id.Value)
                : GetFragSize(profile.Game, value.Kind, profile.ShrapnelHasExtendedFragFields, profile.ShrapnelSoundHasExtendedFields, profile.ShrapnelProjectileHasIntermediateFields);
            if (totalFragSize < 24)
            {
                throw new InvalidDataException($"Unknown or unsupported fragment type {(uint)value.Kind} under {profile.Game}.");
            }

            reader.ReadBytes(totalFragSize - 24, value, static (o, v) => o.Data = v);
            return value;
        }

        internal static void Write(Fragment frag, EndianWriter writer, FormatProfile _)
        {
            writer.Write((uint)frag.Kind);
            writer.Write(frag.Id);
            writer.Write(frag.ParentId0);
            writer.Write(frag.ParentId1);
            writer.Write(frag.Lifetime);
            writer.Write(frag.Delay);
            if (frag.Data is not null)
                writer.Write(frag.Data);
        }
    }
}
