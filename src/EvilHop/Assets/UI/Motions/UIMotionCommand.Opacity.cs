using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class UIMotionCommand
{
    /// <summary>
    /// Changes the UI's opacity from <see cref="StartOpacity"/> to <see cref="EndOpacity"/>,
    /// overwriting its previous opacity.
    /// </summary>
    public sealed class Opacity : UIMotionCommand
    {
        /// <summary>The starting opacity/alpha (0-255).</summary>
        public byte StartOpacity { get; set; }

        /// <summary>The ending opacity/alpha (0-255).</summary>
        public byte EndOpacity { get; set; }

        /// <inheritdoc/>
        public override Command Type => Command.Opacity;

        private protected override int FieldsSize => 4;

        internal static new Opacity Read(EndianReader reader, FormatProfile _)
        {
            var value = new Opacity();
            reader.ReadByte(value, static (o, v) => o.StartOpacity = v);
            reader.ReadByte(value, static (o, v) => o.EndOpacity = v);
            reader.SkipPadding(2); // padding, always zero
            return value;
        }

        internal static void Write(Opacity value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.StartOpacity);
            writer.Write(value.EndOpacity);
            writer.Write(new byte[2]); // padding
        }
    }
}
