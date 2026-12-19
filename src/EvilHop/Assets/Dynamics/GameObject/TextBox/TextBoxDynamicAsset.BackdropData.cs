using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class TextBoxDynamicAsset
{
    /// <summary>
    /// What a <see cref="TextBoxDynamicAsset"/> draws behind its text (<c>backdrop</c> in the game's source).
    /// </summary>
    public sealed class BackdropData
    {
        /// <summary>Unknown. Named <c>type</c> in the game's source.</summary>
        public uint Type { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        /// <summary>The <see cref="AssetId"/> of the backdrop's <see cref="AssetType.Texture"/>, if any.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>borderU</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        public float BorderU { get; set; }

        /// <summary>Unknown. Named <c>borderV</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        public float BorderV { get; set; }

        /// <summary>Unknown. Named <c>borderWidth</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        public float BorderWidth { get; set; }

        /// <summary>Unknown. Named <c>borderHeight</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        public float BorderHeight { get; set; }

        internal static BackdropData Read(EndianReader reader, FormatProfile _, short version)
        {
            var value = new BackdropData();
            reader.ReadUInt32(value, static (o, v) => o.Type = v);
            reader.ReadRgba32(value, static (o, v) => o.Color = v);
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            if (version >= 3)
            {
                reader.ReadSingle(value, static (o, v) => o.BorderU = v);
                reader.ReadSingle(value, static (o, v) => o.BorderV = v);
                reader.ReadSingle(value, static (o, v) => o.BorderWidth = v);
                reader.ReadSingle(value, static (o, v) => o.BorderHeight = v);
            }
            return value;
        }

        internal static void Write(BackdropData value, EndianWriter writer, FormatProfile _, short version)
        {
            writer.Write(value.Type);
            writer.WriteRgba32(value.Color);
            writer.Write(value.TextureId);
            if (version >= 3)
            {
                writer.Write(value.BorderU);
                writer.Write(value.BorderV);
                writer.Write(value.BorderWidth);
                writer.Write(value.BorderHeight);
            }
        }
    }
}
