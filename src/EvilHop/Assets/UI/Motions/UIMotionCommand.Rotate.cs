using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class UIMotionCommand
{
    /// <summary>
    /// Rotates the UI by <see cref="Rotation"/> degrees, relative to its last rotation.
    /// </summary>
    public sealed class Rotate : UIMotionCommand
    {
        /// <summary>How far to rotate, in degrees. Positive is clockwise, negative is counter-clockwise.</summary>
        public float Rotation { get; set; }

        /// <summary>The rotation pivot's X axis offset, in pixels.</summary>
        public float CenterOffsetX { get; set; }

        /// <summary>The rotation pivot's Y axis offset, in pixels.</summary>
        public float CenterOffsetY { get; set; }

        /// <inheritdoc/>
        public override Command Type => Command.Rotate;

        private protected override int FieldsSize => 12;

        internal static new Rotate Read(EndianReader reader, FormatProfile _)
        {
            var value = new Rotate();
            reader.ReadSingle(value, static (o, v) => o.Rotation = v);
            reader.ReadSingle(value, static (o, v) => o.CenterOffsetX = v);
            reader.ReadSingle(value, static (o, v) => o.CenterOffsetY = v);
            return value;
        }

        internal static void Write(Rotate value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Rotation);
            writer.Write(value.CenterOffsetX);
            writer.Write(value.CenterOffsetY);
        }
    }
}
