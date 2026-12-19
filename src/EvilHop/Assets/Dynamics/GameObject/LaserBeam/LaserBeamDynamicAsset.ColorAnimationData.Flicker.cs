using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class LaserBeamDynamicAsset
{
    public partial class ColorAnimationData
    {
        /// <summary>
        /// A <see cref="ColorAnimationData"/> that flickers the beam (<c>color_anim_flicker_data</c> in the game's source).
        /// </summary>
        public sealed class Flicker : ColorAnimationData
        {
            /// <summary>Unknown. Named <c>dummy</c> in the game's source.</summary>
            public float Dummy { get; set; }

            internal override byte Type => 2;

            internal static Flicker Read(EndianReader reader, FormatProfile _)
            {
                var value = new Flicker();
                reader.ReadSingle(value, static (o, v) => o.Dummy = v);
                return value;
            }

            internal static void Write(Flicker value, EndianWriter writer, FormatProfile _) => writer.Write(value.Dummy);
        }
    }
}
