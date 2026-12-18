using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class MotionData
    {
        /// <summary>
        /// A <see cref="MotionData"/> that moves in a spiral (<c>motion_spiral</c> in the game's source).
        /// </summary>
        public sealed class Spiral : MotionData
        {
            /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
            public byte SpiralFlags { get; set; }

            /// <summary>Unknown. Named <c>points</c> in the game's source.</summary>
            public byte Points { get; set; }

            /// <summary>Unknown. Named <c>radius_inner</c> in the game's source.</summary>
            public float RadiusInner { get; set; }

            /// <summary>Unknown. Named <c>radius_outer</c> in the game's source.</summary>
            public float RadiusOuter { get; set; }

            /// <summary>Unknown. Named <c>duration</c> in the game's source.</summary>
            public float Duration { get; set; }

            /// <summary>Unknown. Named <c>frequency</c> in the game's source.</summary>
            public float Frequency { get; set; }

            internal override byte Type => 1;

            internal static Spiral Read(EndianReader reader, FormatProfile _)
            {
                var value = new Spiral();
                reader.ReadByte(value, static (o, v) => o.SpiralFlags = v);
                reader.ReadByte(value, static (o, v) => o.Points = v);
                reader.SkipPadding(2);
                reader.ReadSingle(value, static (o, v) => o.RadiusInner = v);
                reader.ReadSingle(value, static (o, v) => o.RadiusOuter = v);
                reader.ReadSingle(value, static (o, v) => o.Duration = v);
                reader.ReadSingle(value, static (o, v) => o.Frequency = v);
                return value;
            }

            internal static void Write(Spiral value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.SpiralFlags);
                writer.Write(value.Points);
                writer.WriteZeros(2); // padding
                writer.Write(value.RadiusInner);
                writer.Write(value.RadiusOuter);
                writer.Write(value.Duration);
                writer.Write(value.Frequency);
            }
        }
    }
}
