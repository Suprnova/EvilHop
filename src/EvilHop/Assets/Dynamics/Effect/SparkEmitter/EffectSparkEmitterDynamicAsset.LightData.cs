using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectSparkEmitterDynamicAsset
{
    /// <summary>
    /// The light an <see cref="EffectSparkEmitterDynamicAsset"/>'s sparks cast (<c>lightInfo</c> in the game's source).
    /// </summary>
    public sealed class LightData
    {
        /// <summary>Unknown. Named <c>lightColor</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        public float Radius { get; set; }

        /// <summary>Unknown. Named <c>up</c> in the game's source.</summary>
        public float Up { get; set; }

        /// <summary>Unknown. Named <c>max</c> in the game's source.</summary>
        public float Max { get; set; }

        /// <summary>Unknown. Named <c>down</c> in the game's source.</summary>
        public float Down { get; set; }

        internal static LightData Read(EndianReader reader, FormatProfile _)
        {
            var value = new LightData();
            reader.ReadRgba(value, static (o, v) => o.Color = v);
            reader.ReadSingle(value, static (o, v) => o.Radius = v);
            reader.ReadSingle(value, static (o, v) => o.Up = v);
            reader.ReadSingle(value, static (o, v) => o.Max = v);
            reader.ReadSingle(value, static (o, v) => o.Down = v);
            return value;
        }

        internal static void Write(LightData value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Color);
            writer.Write(value.Radius);
            writer.Write(value.Up);
            writer.Write(value.Max);
            writer.Write(value.Down);
        }
    }
}
