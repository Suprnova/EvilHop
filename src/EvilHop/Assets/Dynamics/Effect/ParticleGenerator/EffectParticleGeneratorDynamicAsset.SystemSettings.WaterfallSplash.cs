using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the waterfall splash system (<c>zParticleSystemWaterfallSplash</c> in the game's source).
        /// </summary>
        public sealed class WaterfallSplash : SystemSettings
        {
            /// <summary>Unknown. Named <c>life_min</c> in the game's source.</summary>
            public float LifeMin { get; set; }

            /// <summary>Unknown. Named <c>life_max</c> in the game's source.</summary>
            public float LifeMax { get; set; }

            /// <summary>Unknown. Named <c>size_birth</c> in the game's source.</summary>
            public float SizeBirth { get; set; }

            /// <summary>Unknown. Named <c>size_death</c> in the game's source.</summary>
            public float SizeDeath { get; set; }

            /// <summary>Unknown. Named <c>size_vary</c> in the game's source.</summary>
            public float SizeVary { get; set; }

            /// <summary>Unknown. Named <c>vel_min</c> in the game's source.</summary>
            public float VelocityMin { get; set; }

            /// <summary>Unknown. Named <c>vel_max</c> in the game's source.</summary>
            public float VelocityMax { get; set; }

            /// <summary>Unknown. Named <c>vel_pitch_min</c> in the game's source.</summary>
            public float VelocityPitchMin { get; set; }

            /// <summary>Unknown. Named <c>vel_pitch_max</c> in the game's source.</summary>
            public float VelocityPitchMax { get; set; }

            /// <summary>Unknown. Named <c>intensity_min</c> in the game's source.</summary>
            public float IntensityMin { get; set; }

            /// <summary>Unknown. Named <c>intensity_max</c> in the game's source.</summary>
            public float IntensityMax { get; set; }

            /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
            public Rgba Color { get; set; }

            /// <summary>Unknown. Named <c>gravity</c> in the game's source.</summary>
            public float Gravity { get; set; }

            /// <summary>Unknown. Named <c>kill_yoffset</c> in the game's source.</summary>
            public float KillYOffset { get; set; }

            internal override byte Type => 3;

            internal static WaterfallSplash Read(EndianReader reader, FormatProfile _)
            {
                var value = new WaterfallSplash();
                reader.ReadSingle(value, static (o, v) => o.LifeMin = v);
                reader.ReadSingle(value, static (o, v) => o.LifeMax = v);
                reader.ReadSingle(value, static (o, v) => o.SizeBirth = v);
                reader.ReadSingle(value, static (o, v) => o.SizeDeath = v);
                reader.ReadSingle(value, static (o, v) => o.SizeVary = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMin = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMax = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityPitchMin = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityPitchMax = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMin = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMax = v);
                reader.ReadRgba32(value, static (o, v) => o.Color = v);
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.KillYOffset = v);
                return value;
            }

            internal static void Write(WaterfallSplash value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.LifeMin);
                writer.Write(value.LifeMax);
                writer.Write(value.SizeBirth);
                writer.Write(value.SizeDeath);
                writer.Write(value.SizeVary);
                writer.Write(value.VelocityMin);
                writer.Write(value.VelocityMax);
                writer.Write(value.VelocityPitchMin);
                writer.Write(value.VelocityPitchMax);
                writer.Write(value.IntensityMin);
                writer.Write(value.IntensityMax);
                writer.WriteRgba32(value.Color);
                writer.Write(value.Gravity);
                writer.Write(value.KillYOffset);
            }
        }
    }
}
