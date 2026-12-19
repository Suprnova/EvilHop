using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    public partial class ColorAnimationData
    {
        /// <summary>
        /// A <see cref="ColorAnimationData"/> that pulses the beam (<c>color_anim_pulse_data</c> in the game's source).
        /// </summary>
        public sealed class Pulse : ColorAnimationData
        {
            /// <summary>Unknown. Named <c>frequency</c> in the game's source.</summary>
            public float Frequency { get; set; }

            /// <summary>Unknown. Named <c>intensity_min</c> in the game's source.</summary>
            public float IntensityMin { get; set; }

            /// <summary>Unknown. Named <c>intensity_max</c> in the game's source.</summary>
            public float IntensityMax { get; set; }

            /// <summary>Unknown. Named <c>glow_min</c> in the game's source.</summary>
            public float GlowMin { get; set; }

            /// <summary>Unknown. Named <c>glow_max</c> in the game's source.</summary>
            public float GlowMax { get; set; }

            internal override byte Type => 1;

            internal static Pulse Read(EndianReader reader, FormatProfile _)
            {
                var value = new Pulse();
                reader.ReadSingle(value, static (o, v) => o.Frequency = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMin = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMax = v);
                reader.ReadSingle(value, static (o, v) => o.GlowMin = v);
                reader.ReadSingle(value, static (o, v) => o.GlowMax = v);
                return value;
            }

            internal static void Write(Pulse value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Frequency);
                writer.Write(value.IntensityMin);
                writer.Write(value.IntensityMax);
                writer.Write(value.GlowMin);
                writer.Write(value.GlowMax);
            }
        }
    }
}
