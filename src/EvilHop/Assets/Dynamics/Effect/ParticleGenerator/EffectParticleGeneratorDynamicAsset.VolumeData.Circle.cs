using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from a circle (<c>volume_circle</c> in the game's source).
        /// </summary>
        public sealed class Circle : VolumeData
        {
            /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
            public float Radius { get; set; }

            /// <summary>Unknown. Named <c>arc_length</c> in the game's source.</summary>
            public float ArcLength { get; set; }

            /// <summary>Unknown.</summary>
            /// <remarks>Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.</remarks>
            /// TODO: IndustrialPark names it Height; validate against the game.
            public float Height { get; set; }

            internal override byte Type => 2;

            internal static Circle Read(EndianReader reader, FormatProfile profile)
            {
                var value = new Circle();
                reader.ReadSingle(value, static (o, v) => o.Radius = v);
                reader.ReadSingle(value, static (o, v) => o.ArcLength = v);
                if (profile.Game is GameVersion.ROTU or GameVersion.Ratatouille)
                    reader.ReadSingle(value, static (o, v) => o.Height = v);
                return value;
            }

            internal static void Write(Circle value, EndianWriter writer, FormatProfile profile)
            {
                writer.Write(value.Radius);
                writer.Write(value.ArcLength);
                if (profile.Game is GameVersion.ROTU or GameVersion.Ratatouille)
                    writer.Write(value.Height);
            }
        }
    }
}
