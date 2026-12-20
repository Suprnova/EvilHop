using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class HUDMeterFontDynamicAsset
{
    /// <summary>
    /// The font and colors a <see cref="HUDMeterFontDynamicAsset"/> draws its value with.
    /// </summary>
    public sealed class FontContext
    {
        /// <summary>Unknown. Named <c>id</c> in the game's source.</summary>
        public uint FontId { get; set; }

        /// <summary>Unknown. Named <c>justify</c> in the game's source.</summary>
        public int Justify { get; set; }

        /// <summary>Unknown. Named <c>w</c> in the game's source.</summary>
        public float Width { get; set; }

        /// <summary>Unknown. Named <c>h</c> in the game's source.</summary>
        public float Height { get; set; }

        /// <summary>Unknown. Named <c>space</c> in the game's source.</summary>
        public float Space { get; set; }

        /// <summary>Unknown. Named <c>drop_x</c> in the game's source.</summary>
        public float DropX { get; set; }

        /// <summary>Unknown. Named <c>drop_y</c> in the game's source.</summary>
        public float DropY { get; set; }

        /// <summary>Unknown. Named <c>c</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>drop_c</c> in the game's source.</summary>
        public Rgba DropColor { get; set; }

        internal static FontContext Read(EndianReader reader, FormatProfile _)
        {
            var font = new FontContext();
            reader.ReadUInt32(font, static (o, v) => o.FontId = v);
            reader.ReadInt32(font, static (o, v) => o.Justify = v);
            reader.ReadSingle(font, static (o, v) => o.Width = v);
            reader.ReadSingle(font, static (o, v) => o.Height = v);
            reader.ReadSingle(font, static (o, v) => o.Space = v);
            reader.ReadSingle(font, static (o, v) => o.DropX = v);
            reader.ReadSingle(font, static (o, v) => o.DropY = v);
            reader.ReadRgba32(font, static (o, v) => o.Color = v);
            reader.ReadRgba32(font, static (o, v) => o.DropColor = v);
            return font;
        }

        internal static void Write(FontContext value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.FontId);
            writer.Write(value.Justify);
            writer.Write(value.Width);
            writer.Write(value.Height);
            writer.Write(value.Space);
            writer.Write(value.DropX);
            writer.Write(value.DropY);
            writer.WriteRgba32(value.Color);
            writer.WriteRgba32(value.DropColor);
        }
    }
}
