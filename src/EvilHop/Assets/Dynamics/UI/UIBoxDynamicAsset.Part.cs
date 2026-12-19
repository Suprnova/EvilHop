using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class UIBoxDynamicAsset
{
    /// <summary>
    /// One of the nine images a <see cref="UIBoxDynamicAsset"/> is drawn from.
    /// </summary>
    public sealed class Part
    {
        /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> the part shows, if any.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>u1</c> and <c>v1</c> in the game's source.</summary>
        public Vector2 UV1 { get; set; }

        /// <summary>Unknown. Named <c>u2</c> and <c>v2</c> in the game's source.</summary>
        public Vector2 UV2 { get; set; }

        /// <summary>Unknown. Named <c>u3</c> and <c>v3</c> in the game's source.</summary>
        public Vector2 UV3 { get; set; }

        /// <summary>Unknown. Named <c>u4</c> and <c>v4</c> in the game's source.</summary>
        public Vector2 UV4 { get; set; }

        /// <summary>Unknown. Named <c>rotation</c> in the game's source.</summary>
        public int Rotation { get; set; }

        /// <summary>Unknown. Named <c>enabled</c> in the game's source.</summary>
        public byte Enabled { get; set; }

        internal static Part Read(EndianReader reader, FormatProfile _)
        {
            var value = new Part();
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            reader.ReadRgba32(value, static (o, v) => o.Color = v);
            reader.ReadVector2(value, static (o, v) => o.UV1 = v);
            reader.ReadVector2(value, static (o, v) => o.UV2 = v);
            reader.ReadVector2(value, static (o, v) => o.UV3 = v);
            reader.ReadVector2(value, static (o, v) => o.UV4 = v);
            reader.ReadInt32(value, static (o, v) => o.Rotation = v);
            reader.ReadByte(value, static (o, v) => o.Enabled = v);
            reader.SkipPadding(3); // always zero
            return value;
        }

        internal static void Write(Part value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TextureId);
            writer.WriteRgba32(value.Color);
            writer.Write(value.UV1);
            writer.Write(value.UV2);
            writer.Write(value.UV3);
            writer.Write(value.UV4);
            writer.Write(value.Rotation);
            writer.Write(value.Enabled);
            writer.Write((byte)0); // padding
            writer.Write((byte)0);
            writer.Write((byte)0);
        }
    }
}
