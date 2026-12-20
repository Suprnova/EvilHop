using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectSpotlightDynamicAsset
{
    /// <summary>
    /// The flare drawn at an <see cref="EffectSpotlightDynamicAsset"/>'s source (<c>flare</c> in the game's source).
    /// </summary>
    public sealed class FlareData
    {
        /// <summary>The <see cref="AssetId"/> of the flare's <see cref="AssetType.Texture"/>, if any.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>size_min</c> in the game's source.</summary>
        public float SizeMin { get; set; }

        /// <summary>Unknown. Named <c>size_max</c> in the game's source.</summary>
        public float SizeMax { get; set; }

        /// <summary>Unknown. Named <c>glow_min</c> in the game's source.</summary>
        public byte GlowMin { get; set; }

        /// <summary>Unknown. Named <c>glow_max</c> in the game's source.</summary>
        public byte GlowMax { get; set; }

        internal static FlareData Read(EndianReader reader, FormatProfile _)
        {
            var value = new FlareData();
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            reader.ReadRgba32(value, static (o, v) => o.Color = v);
            reader.ReadSingle(value, static (o, v) => o.SizeMin = v);
            reader.ReadSingle(value, static (o, v) => o.SizeMax = v);
            reader.ReadByte(value, static (o, v) => o.GlowMin = v);
            reader.ReadByte(value, static (o, v) => o.GlowMax = v);
            reader.SkipPadding(2); // always zero
            return value;
        }

        internal static void Write(FlareData value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TextureId);
            writer.WriteRgba32(value.Color);
            writer.Write(value.SizeMin);
            writer.Write(value.SizeMax);
            writer.Write(value.GlowMin);
            writer.Write(value.GlowMax);
            writer.WriteZeros(2); // padding
        }
    }
}
