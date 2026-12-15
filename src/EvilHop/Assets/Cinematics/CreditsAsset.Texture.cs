using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class CreditsAsset
{
    /// <summary>
    /// One texture drawn at a fixed screen position, in place of scrolling text.
    /// </summary>
    public sealed class Texture
    {
        /// <summary>
        /// The <see cref="AssetType.Texture"/> to draw.
        /// </summary>
        public AssetId TextureId { get; set; }

        /// <summary>
        /// The texture's color.
        /// </summary>
        public Rgba Color { get; set; }

        /// <summary>
        /// The texture's position, as a percentage (0 to 1) of the screen.
        /// </summary>
        public Vector2 Position { get; set; }

        /// <summary>
        /// The texture's width and height, as a percentage (0 to 1) of the screen.
        /// </summary>
        public Vector2 Size { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public uint Handle { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public uint Padding { get; set; }

        internal static Texture Read(EndianReader reader, FormatProfile _)
        {
            var texture = new Texture();
            reader.ReadAssetId(texture, static (o, v) => o.TextureId = v);
            reader.ReadRgba32(texture, static (o, v) => o.Color = v);
            reader.ReadVector2(texture, static (o, v) => o.Position = v);
            reader.ReadVector2(texture, static (o, v) => o.Size = v);
            reader.ReadUInt32(texture, static (o, v) => o.Handle = v);
            reader.ReadUInt32(texture, static (o, v) => o.Padding = v);
            return texture;
        }

        internal static void Write(Texture texture, EndianWriter writer, FormatProfile _)
        {
            writer.Write(texture.TextureId);
            writer.WriteRgba32(texture.Color);
            writer.Write(texture.Position.X);
            writer.Write(texture.Position.Y);
            writer.Write(texture.Size.X);
            writer.Write(texture.Size.Y);
            writer.Write(texture.Handle);
            writer.Write(texture.Padding);
        }
    }
}
