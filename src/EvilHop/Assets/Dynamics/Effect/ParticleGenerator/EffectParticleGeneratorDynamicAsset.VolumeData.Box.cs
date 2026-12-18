using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from a box.
        /// </summary>
        public sealed class Box : VolumeData
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it DimensionsX, DimensionsY and DimensionsZ; validate against the game.
            public Vector3 Dimensions { get; set; }

            internal override byte Type => 5;

            internal static Box Read(EndianReader reader, FormatProfile _)
            {
                var value = new Box();
                reader.ReadVector3(value, static (o, v) => o.Dimensions = v);
                return value;
            }

            internal static void Write(Box value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Dimensions);
            }
        }
    }
}
