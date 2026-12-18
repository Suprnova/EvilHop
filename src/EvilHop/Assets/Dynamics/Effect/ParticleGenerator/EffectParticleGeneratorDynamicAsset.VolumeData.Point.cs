using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from a point (<c>volume_point</c> in the game's source).
        /// </summary>
        public sealed class Point : VolumeData
        {
            internal override byte Type => 0;

            internal static Point Read(EndianReader _, FormatProfile __) => new();

            internal static void Write(Point _, EndianWriter __, FormatProfile ___) { }
        }
    }
}
