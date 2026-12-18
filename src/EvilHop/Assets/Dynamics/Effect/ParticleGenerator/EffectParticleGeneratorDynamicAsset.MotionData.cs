using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    /// <summary>
    /// A description of how a particle generator moves, stored in a fixed-size block whichever kind is active.
    /// </summary>
    public abstract partial class MotionData
    {
        private protected MotionData() { }

        /// <summary>The size, in bytes, of the block, whichever kind is active.</summary>
        internal const int BlockSize = 20;

        /// <summary>The <c>motion_type</c> that selects this kind.</summary>
        internal abstract byte Type { get; }

        /// <summary>
        /// Reads one block of the kind <paramref name="type"/> selects.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="type"/> selects no known kind.</exception>
        internal static MotionData Read(EndianReader reader, FormatProfile profile, byte type)
        {
            long start = reader.BaseStream.Position;
            MotionData value = type switch
            {
                0 => None.Read(reader, profile),
                1 => Spiral.Read(reader, profile),
                _ => throw new InvalidDataException($"Particle generator motion_type 0x{type:X2} has no {nameof(MotionData)}."),
            };
            reader.EndBlock(start, BlockSize);
            return value;
        }

        /// <summary>
        /// Writes <paramref name="value"/> as one block.
        /// </summary>
        internal static void Write(MotionData value, EndianWriter writer, FormatProfile profile)
        {
            long start = writer.Position;
            switch (value)
            {
                case None v: None.Write(v, writer, profile); break;
                case Spiral v: Spiral.Write(v, writer, profile); break;
            }
            writer.EndBlock(start, BlockSize);
        }
    }
}
