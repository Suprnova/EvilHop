using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the waterfall system (<c>zParticleSystemWaterfall</c> in the game's source).
        /// </summary>
        public sealed class Waterfall : SystemSettings
        {
            /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
            public uint WaterfallFlags { get; set; }

            /// <summary>Unknown. Named <c>width_min</c> in the game's source.</summary>
            public float WidthMin { get; set; }

            /// <summary>Unknown. Named <c>width_max</c> in the game's source.</summary>
            public float WidthMax { get; set; }

            /// <summary>Unknown. Named <c>vel_min</c> in the game's source.</summary>
            public float VelocityMin { get; set; }

            /// <summary>Unknown. Named <c>vel_max</c> in the game's source.</summary>
            public float VelocityMax { get; set; }

            /// <summary>Unknown. Named <c>vel_dir</c> in the game's source.</summary>
            public Vector3 VelocityDirection { get; set; }

            /// <summary>Unknown. Named <c>vel_dir_vary</c> in the game's source.</summary>
            public float VelocityDirectionVary { get; set; }

            /// <summary>Unknown. Named <c>height_start_min</c> in the game's source.</summary>
            public float HeightStartMin { get; set; }

            /// <summary>Unknown. Named <c>height_start_max</c> in the game's source.</summary>
            public float HeightStartMax { get; set; }

            /// <summary>Unknown. Named <c>height_vel</c> in the game's source.</summary>
            public float HeightVelocity { get; set; }

            /// <summary>Unknown. Named <c>height_accel</c> in the game's source.</summary>
            public float HeightAcceleration { get; set; }

            /// <summary>Unknown. Named <c>height_max</c> in the game's source.</summary>
            public float HeightMax { get; set; }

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

            internal override byte Type => 1;

            internal static Waterfall Read(EndianReader reader, FormatProfile _)
            {
                var value = new Waterfall();
                reader.ReadUInt32(value, static (o, v) => o.WaterfallFlags = v);
                reader.ReadSingle(value, static (o, v) => o.WidthMin = v);
                reader.ReadSingle(value, static (o, v) => o.WidthMax = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMin = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityMax = v);
                reader.ReadVector3(value, static (o, v) => o.VelocityDirection = v);
                reader.ReadSingle(value, static (o, v) => o.VelocityDirectionVary = v);
                reader.ReadSingle(value, static (o, v) => o.HeightStartMin = v);
                reader.ReadSingle(value, static (o, v) => o.HeightStartMax = v);
                reader.ReadSingle(value, static (o, v) => o.HeightVelocity = v);
                reader.ReadSingle(value, static (o, v) => o.HeightAcceleration = v);
                reader.ReadSingle(value, static (o, v) => o.HeightMax = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMin = v);
                reader.ReadSingle(value, static (o, v) => o.IntensityMax = v);
                reader.ReadRgba32(value, static (o, v) => o.Color = v);
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.KillYOffset = v);
                return value;
            }

            internal static void Write(Waterfall value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.WaterfallFlags);
                writer.Write(value.WidthMin);
                writer.Write(value.WidthMax);
                writer.Write(value.VelocityMin);
                writer.Write(value.VelocityMax);
                writer.Write(value.VelocityDirection);
                writer.Write(value.VelocityDirectionVary);
                writer.Write(value.HeightStartMin);
                writer.Write(value.HeightStartMax);
                writer.Write(value.HeightVelocity);
                writer.Write(value.HeightAcceleration);
                writer.Write(value.HeightMax);
                writer.Write(value.IntensityMin);
                writer.Write(value.IntensityMax);
                writer.WriteRgba32(value.Color);
                writer.Write(value.Gravity);
                writer.Write(value.KillYOffset);
            }
        }
    }
}
