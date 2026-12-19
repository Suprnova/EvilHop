using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    /// <summary>
    /// How the ribbon a <see cref="LaserBeamDynamicAsset"/> leaves behind is drawn (<c>ribbon</c> in the game's source).
    /// </summary>
    public sealed class RibbonData
    {
        /// <summary>The <see cref="AssetId"/> of the ribbon's <see cref="AssetType.Texture"/>, if any.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>life_time</c> in the game's source.</summary>
        public float LifeTime { get; set; }

        /// <summary>Unknown. Named <c>scale</c> in the game's source.</summary>
        public float Scale { get; set; }

        /// <summary>Unknown. Named <c>orient</c> in the game's source.</summary>
        public byte Orient { get; set; }

        /// <summary>Unknown. Named <c>response_curve</c> in the game's source.</summary>
        public byte ResponseCurve { get; set; }

        /// <summary>Unknown. Named <c>blend_mode</c> in the game's source.</summary>
        public byte BlendMode { get; set; }

        /// <summary>Unknown. Named <c>glow</c> in the game's source.</summary>
        public byte Glow { get; set; }

        internal static RibbonData Read(EndianReader reader, FormatProfile _)
        {
            var value = new RibbonData();
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            reader.ReadSingle(value, static (o, v) => o.LifeTime = v);
            reader.ReadSingle(value, static (o, v) => o.Scale = v);
            reader.ReadByte(value, static (o, v) => o.Orient = v);
            reader.ReadByte(value, static (o, v) => o.ResponseCurve = v);
            reader.ReadByte(value, static (o, v) => o.BlendMode = v);
            reader.ReadByte(value, static (o, v) => o.Glow = v);
            return value;
        }

        internal static void Write(RibbonData value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TextureId);
            writer.Write(value.LifeTime);
            writer.Write(value.Scale);
            writer.Write(value.Orient);
            writer.Write(value.ResponseCurve);
            writer.Write(value.BlendMode);
            writer.Write(value.Glow);
        }
    }
}
