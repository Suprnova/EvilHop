using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    /// <summary>
    /// A description of the volume a particle generator emits from, stored in a fixed-size block whichever kind is active.
    /// </summary>
    public abstract partial class VolumeData
    {
        private protected VolumeData() { }

        /// <summary>The size, in bytes, of the block, whichever kind is active.</summary>
        internal const int BlockSize = 12;

        /// <summary>The <c>volume_type</c> that selects this kind.</summary>
        internal abstract byte Type { get; }

        /// <summary>
        /// Reads one block of the kind <paramref name="type"/> selects.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="type"/> selects no known kind.</exception>
        internal static VolumeData Read(EndianReader reader, FormatProfile profile, byte type)
        {
            long start = reader.BaseStream.Position;
            VolumeData value = type switch
            {
                0 => Point.Read(reader, profile),
                1 => Sphere.Read(reader, profile),
                2 => Circle.Read(reader, profile),
                3 => Line.Read(reader, profile),
                4 => Model.Read(reader, profile),
                5 => Box.Read(reader, profile),
                _ => throw new InvalidDataException($"Particle generator volume_type 0x{type:X2} has no {nameof(VolumeData)}."),
            };
            reader.EndBlock(start, BlockSize);
            return value;
        }

        /// <summary>
        /// Writes <paramref name="value"/> as one block.
        /// </summary>
        internal static void Write(VolumeData value, EndianWriter writer, FormatProfile profile)
        {
            long start = writer.Position;
            switch (value)
            {
                case Point v: Point.Write(v, writer, profile); break;
                case Sphere v: Sphere.Write(v, writer, profile); break;
                case Circle v: Circle.Write(v, writer, profile); break;
                case Line v: Line.Write(v, writer, profile); break;
                case Model v: Model.Write(v, writer, profile); break;
                case Box v: Box.Write(v, writer, profile); break;
            }
            writer.EndBlock(start, BlockSize);
        }
    }
}
