using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    /// <summary>
    /// A description of the settings of the particle system a particle generator feeds, stored in a fixed-size block whichever kind is active.
    /// </summary>
    public abstract partial class SystemSettings
    {
        private protected SystemSettings() { }

        /// <summary>The size, in bytes, of the block, whichever kind is active.</summary>
        internal const int BlockSize = 76;

        /// <summary>The <c>system_type</c> that selects this kind.</summary>
        internal abstract byte Type { get; }

        /// <summary>
        /// Reads one block of the kind <paramref name="type"/> selects.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="type"/> selects no known kind.</exception>
        internal static SystemSettings Read(EndianReader reader, FormatProfile profile, byte type)
        {
            long start = reader.BaseStream.Position;
            SystemSettings value = type switch
            {
                0 => Dummy.Read(reader, profile),
                1 => Waterfall.Read(reader, profile),
                2 => WaterfallMist.Read(reader, profile),
                3 => WaterfallSplash.Read(reader, profile),
                4 => Snow.Read(reader, profile),
                5 => Rain.Read(reader, profile),
                6 => EarthDust.Read(reader, profile),
                7 => Pop.Read(reader, profile),
                8 => BurrowKickup.Read(reader, profile),
                9 => Puffer.Read(reader, profile),
                _ => throw new InvalidDataException($"Particle generator system_type 0x{type:X2} has no {nameof(SystemSettings)}."),
            };
            reader.EndBlock(start, BlockSize);
            return value;
        }

        /// <summary>
        /// Writes <paramref name="value"/> as one block.
        /// </summary>
        internal static void Write(SystemSettings value, EndianWriter writer, FormatProfile profile)
        {
            long start = writer.Position;
            switch (value)
            {
                case Dummy v: Dummy.Write(v, writer, profile); break;
                case Waterfall v: Waterfall.Write(v, writer, profile); break;
                case WaterfallMist v: WaterfallMist.Write(v, writer, profile); break;
                case WaterfallSplash v: WaterfallSplash.Write(v, writer, profile); break;
                case Snow v: Snow.Write(v, writer, profile); break;
                case Rain v: Rain.Write(v, writer, profile); break;
                case EarthDust v: EarthDust.Write(v, writer, profile); break;
                case Pop v: Pop.Write(v, writer, profile); break;
                case BurrowKickup v: BurrowKickup.Write(v, writer, profile); break;
                case Puffer v: Puffer.Write(v, writer, profile); break;
            }
            writer.EndBlock(start, BlockSize);
        }
    }
}
