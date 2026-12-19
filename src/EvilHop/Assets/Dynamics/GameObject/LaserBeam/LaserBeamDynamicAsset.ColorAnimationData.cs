using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    /// <summary>
    /// A description of how a laser beam's color changes, stored in a fixed-size block whichever kind is active
    /// (<c>color_anim</c> in the game's source).
    /// </summary>
    public abstract partial class ColorAnimationData
    {
        private protected ColorAnimationData() { }

        /// <summary>The size, in bytes, of the block, whichever kind is active.</summary>
        internal const int BlockSize = 20;

        /// <summary>The <c>color_anim_type</c> that selects this kind.</summary>
        internal abstract byte Type { get; }

        /// <summary>
        /// Reads one block of the kind <paramref name="type"/> selects.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="type"/> selects no known kind.</exception>
        internal static ColorAnimationData Read(EndianReader reader, FormatProfile profile, byte type)
        {
            long start = reader.BaseStream.Position;
            ColorAnimationData value = type switch
            {
                0 => None.Read(reader, profile),
                1 => Pulse.Read(reader, profile),
                2 => Flicker.Read(reader, profile),
                _ => throw new InvalidDataException($"Laser beam color_anim_type 0x{type:X2} has no {nameof(ColorAnimationData)}."),
            };
            reader.EndBlock(start, BlockSize);
            return value;
        }

        /// <summary>
        /// Writes <paramref name="value"/> as one block.
        /// </summary>
        internal static void Write(ColorAnimationData value, EndianWriter writer, FormatProfile profile)
        {
            long start = writer.Position;
            switch (value)
            {
                case None v: None.Write(v, writer, profile); break;
                case Pulse v: Pulse.Write(v, writer, profile); break;
                case Flicker v: Flicker.Write(v, writer, profile); break;
            }
            writer.EndBlock(start, BlockSize);
        }
    }
}
