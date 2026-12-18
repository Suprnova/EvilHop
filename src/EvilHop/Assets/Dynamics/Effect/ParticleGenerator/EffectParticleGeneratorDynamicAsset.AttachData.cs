using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    /// <summary>
    /// A description of what a particle generator is attached to, stored in a fixed-size block whichever kind is active.
    /// </summary>
    public abstract partial class AttachData
    {
        private protected AttachData() { }

        /// <summary>The size, in bytes, of the block, whichever kind is active.</summary>
        internal const int BlockSize = 16;

        /// <summary>The <c>attach_type</c> that selects this kind.</summary>
        internal abstract byte Type { get; }

        /// <summary>
        /// Reads one block of the kind <paramref name="type"/> selects.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="type"/> selects no known kind.</exception>
        internal static AttachData Read(EndianReader reader, FormatProfile profile, byte type)
        {
            long start = reader.BaseStream.Position;
            AttachData value = type switch
            {
                0 => Fixed.Read(reader, profile),
                1 => Entity.Read(reader, profile),
                2 => EntityTag.Read(reader, profile),
                _ => throw new InvalidDataException($"Particle generator attach_type 0x{type:X2} has no {nameof(AttachData)}."),
            };
            reader.EndBlock(start, BlockSize);
            return value;
        }

        /// <summary>
        /// Writes <paramref name="value"/> as one block.
        /// </summary>
        internal static void Write(AttachData value, EndianWriter writer, FormatProfile profile)
        {
            long start = writer.Position;
            switch (value)
            {
                case Fixed v: Fixed.Write(v, writer, profile); break;
                case Entity v: Entity.Write(v, writer, profile); break;
                case EntityTag v: EntityTag.Write(v, writer, profile); break;
            }
            writer.EndBlock(start, BlockSize);
        }
    }
}
