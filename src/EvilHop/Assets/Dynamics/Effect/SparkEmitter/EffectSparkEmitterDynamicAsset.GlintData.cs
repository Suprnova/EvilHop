using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectSparkEmitterDynamicAsset
{
    /// <summary>
    /// The glint an <see cref="EffectSparkEmitterDynamicAsset"/> draws with its sparks (<c>glintInfo</c> in the game's
    /// source).
    /// </summary>
    public sealed class GlintData
    {
        /// <summary>Unknown. Named <c>texture</c> in the game's source.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>length_min</c> in the game's source.</summary>
        public float LengthMin { get; set; }

        /// <summary>Unknown. Named <c>length_rand</c> in the game's source.</summary>
        public float LengthRand { get; set; }

        /// <summary>Unknown. Named <c>length_max</c> in the game's source.</summary>
        public float LengthMax { get; set; }

        internal static GlintData Read(EndianReader reader, FormatProfile _)
        {
            var value = new GlintData();
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            reader.ReadSingle(value, static (o, v) => o.LengthMin = v);
            reader.ReadSingle(value, static (o, v) => o.LengthRand = v);
            reader.ReadSingle(value, static (o, v) => o.LengthMax = v);
            return value;
        }

        internal static void Write(GlintData value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TextureId);
            writer.Write(value.LengthMin);
            writer.Write(value.LengthRand);
            writer.Write(value.LengthMax);
        }
    }
}
