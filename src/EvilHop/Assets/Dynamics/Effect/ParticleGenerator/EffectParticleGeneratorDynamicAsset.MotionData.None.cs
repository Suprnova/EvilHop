using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class MotionData
    {
        /// <summary>
        /// A <see cref="MotionData"/> that does not move (<c>motion_none</c> in the game's source).
        /// </summary>
        public sealed class None : MotionData
        {
            internal override byte Type => 0;

            internal static None Read(EndianReader _, FormatProfile __) => new();

            internal static void Write(None _, EndianWriter __, FormatProfile ___) { }
        }
    }
}
