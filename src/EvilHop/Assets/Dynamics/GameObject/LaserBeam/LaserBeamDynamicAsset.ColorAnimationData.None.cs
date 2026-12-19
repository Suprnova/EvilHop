using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    public partial class ColorAnimationData
    {
        /// <summary>
        /// A <see cref="ColorAnimationData"/> that keeps the beam's color (<c>color_anim_none_data</c> in the game's source).
        /// </summary>
        public sealed class None : ColorAnimationData
        {
            internal override byte Type => 0;

            internal static None Read(EndianReader _, FormatProfile __) => new();

            internal static void Write(None _, EndianWriter __, FormatProfile ___) { }
        }
    }
}
