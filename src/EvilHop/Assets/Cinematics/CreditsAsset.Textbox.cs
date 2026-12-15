using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class CreditsAsset
{
    /// <summary>
    /// One text style: a font plus the color, character size, spacing, and box size text is rendered
    /// with.
    /// </summary>
    public sealed class Textbox
    {
        /// <summary>
        /// Unknown.
        /// </summary>
        public uint Font { get; set; }

        /// <summary>
        /// The text's color.
        /// </summary>
        public Rgba Color { get; set; }

        /// <summary>
        /// The character width and height, in pixels.
        /// </summary>
        public Vector2 CharSize { get; set; }

        /// <summary>
        /// The spacing between characters.
        /// </summary>
        public Vector2 CharSpacing { get; set; }

        /// <summary>
        /// The text box's maximum width and height, as a percentage (0 to 1) of the screen.
        /// </summary>
        public Vector2 Size { get; set; }

        internal static Textbox Read(EndianReader reader, FormatProfile _)
        {
            var textbox = new Textbox();
            reader.ReadUInt32(textbox, static (o, v) => o.Font = v);
            reader.ReadRgba32(textbox, static (o, v) => o.Color = v);
            reader.ReadVector2(textbox, static (o, v) => o.CharSize = v);
            reader.ReadVector2(textbox, static (o, v) => o.CharSpacing = v);
            reader.ReadVector2(textbox, static (o, v) => o.Size = v);
            return textbox;
        }

        internal static void Write(Textbox textbox, EndianWriter writer, FormatProfile _)
        {
            writer.Write(textbox.Font);
            writer.WriteRgba32(textbox.Color);
            writer.Write(textbox.CharSize.X);
            writer.Write(textbox.CharSize.Y);
            writer.Write(textbox.CharSpacing.X);
            writer.Write(textbox.CharSpacing.Y);
            writer.Write(textbox.Size.X);
            writer.Write(textbox.Size.Y);
        }
    }
}
