using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    /// <summary>
    /// How a <see cref="LaserBeamDynamicAsset"/>'s beam is drawn (<c>beam</c> in the game's source).
    /// </summary>
    public sealed class BeamData
    {
        /// <summary>The <see cref="AssetId"/> of the beam's <see cref="AssetType.Texture"/>.</summary>
        public AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>thickness</c> in the game's source.</summary>
        public float Thickness { get; set; }

        /// <summary>Unknown. Named <c>fade_dist</c> in the game's source.</summary>
        public float FadeDist { get; set; }

        /// <summary>Unknown. Named <c>max_dist</c> in the game's source.</summary>
        public float MaxDist { get; set; }

        /// <summary>Unknown. Named <c>taper</c> in the game's source.</summary>
        public float Taper { get; set; }

        /// <summary>Unknown. Named <c>volume</c> in the game's source.</summary>
        public byte Volume { get; set; }

        /// <summary>Unknown. Named <c>blend_mode</c> in the game's source.</summary>
        public byte BlendMode { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        public Rgba Color { get; set; }

        internal static BeamData Read(EndianReader reader, FormatProfile _)
        {
            var value = new BeamData();
            reader.ReadAssetId(value, static (o, v) => o.TextureId = v);
            reader.ReadSingle(value, static (o, v) => o.Thickness = v);
            reader.ReadSingle(value, static (o, v) => o.FadeDist = v);
            reader.ReadSingle(value, static (o, v) => o.MaxDist = v);
            reader.ReadSingle(value, static (o, v) => o.Taper = v);
            reader.ReadByte(value, static (o, v) => o.Volume = v);
            reader.ReadByte(value, static (o, v) => o.BlendMode = v);
            reader.SkipPadding(2); // always zero
            reader.ReadRgba32(value, static (o, v) => o.Color = v);
            return value;
        }

        internal static void Write(BeamData value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.TextureId);
            writer.Write(value.Thickness);
            writer.Write(value.FadeDist);
            writer.Write(value.MaxDist);
            writer.Write(value.Taper);
            writer.Write(value.Volume);
            writer.Write(value.BlendMode);
            writer.WriteZeros(2); // padding
            writer.WriteRgba32(value.Color);
        }
    }
}
