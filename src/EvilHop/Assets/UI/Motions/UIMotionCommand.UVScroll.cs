using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class UIMotionCommand
{
    /// <summary>
    /// Scrolls the UI's UV offset by <see cref="AmountU"/>/<see cref="AmountV"/>, relative to the
    /// original UV set on its <see cref="AssetType.UI"/>.
    /// </summary>
    public sealed class UVScroll : UIMotionCommand
    {
        /// <summary>How much to scroll the U (horizontal) coordinate (1.0 = full texture width).</summary>
        public float AmountU { get; set; }

        /// <summary>How much to scroll the V (vertical) coordinate (1.0 = full texture height).</summary>
        public float AmountV { get; set; }

        /// <inheritdoc/>
        public override Command Type => Command.UVScroll;

        private protected override int FieldsSize => 8;

        internal static new UVScroll Read(EndianReader reader, FormatProfile _)
        {
            var value = new UVScroll();
            reader.ReadSingle(value, static (o, v) => o.AmountU = v);
            reader.ReadSingle(value, static (o, v) => o.AmountV = v);
            return value;
        }

        internal static void Write(UVScroll value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.AmountU);
            writer.Write(value.AmountV);
        }
    }
}
