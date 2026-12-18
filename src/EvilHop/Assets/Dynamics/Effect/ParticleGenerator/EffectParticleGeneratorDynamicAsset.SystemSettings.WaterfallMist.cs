using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the waterfall mist system (<c>zParticleSystemWaterfallMist</c> in the game's source).
        /// </summary>
        public sealed class WaterfallMist : SystemSettings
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

            /// <summary>Unknown. Named <c>vel_pitch_max</c> in the game's source.</summary>
            public float VelocityPitchMax { get; set; }

            /// <summary>Unknown. Named <c>rot_vel_min</c> in the game's source.</summary>
            public float RotationVelocityMin { get; set; }

            /// <summary>Unknown. Named <c>rot_vel_max</c> in the game's source.</summary>
            public float RotationVelocityMax { get; set; }

            /// <summary>Unknown. Named <c>intensity_min</c> in the game's source.</summary>
            public float IntensityMin { get; set; }

            /// <summary>Unknown. Named <c>intensity_max</c> in the game's source.</summary>
            public float IntensityMax { get; set; }

            /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
            public Rgba Color { get; set; }

            internal override byte Type => 2;

            internal static WaterfallMist Read(EndianReader reader, FormatProfile _)
            {
                var value = new WaterfallMist();
                reader.ReadSingle(value, static (o, v) => o.LifeMin = v);
                reader.ReadSingle(value, static (o, v) => o.LifeMax = v);
                reader.ReadSingle(value, static (o, v) => o.SizeBirth = v);
                reader.ReadSingle(value, static (o, v) => o.SizeDeath = v);
                reader.ReadSingle(value, static (o, v) => o.SizeVary = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMin = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMax = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityPitchMax = v);
                reader.ReadSingle(value, static (o, v) => o.RotationVelocityMin = v);
                reader.ReadSingle(value, static (o, v) => o.RotationVelocityMax = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMin = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMax = v);
                reader.ReadRgba32(value, static (o, v) => o.Color = v);
                return value;
            }

            internal static void Write(WaterfallMist value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.LifeMin);
                writer.Write(value.LifeMax);
                writer.Write(value.SizeBirth);
                writer.Write(value.SizeDeath);
                writer.Write(value.SizeVary);
                writer.Write(value.VelocityMin);
                writer.Write(value.VelocityMax);
                writer.Write(value.VelocityPitchMax);
                writer.Write(value.RotationVelocityMin);
                writer.Write(value.RotationVelocityMax);
                writer.Write(value.IntensityMin);
                writer.Write(value.IntensityMax);
                writer.WriteRgba32(value.Color);
            }
        }
    }
}
