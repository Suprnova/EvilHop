using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from a sphere (<c>volume_sphere</c> in the game's source).
        /// </summary>
        public sealed class Sphere : VolumeData
        {
            /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
            public float Radius { get; set; }

            internal override byte Type => 1;

            internal static Sphere Read(EndianReader reader, FormatProfile _)
            {
                var value = new Sphere();
                reader.ReadSingle(value, static (o, v) => o.Radius = v);
                return value;
            }

            internal static void Write(Sphere value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Radius);
            }
        }
    }
}
