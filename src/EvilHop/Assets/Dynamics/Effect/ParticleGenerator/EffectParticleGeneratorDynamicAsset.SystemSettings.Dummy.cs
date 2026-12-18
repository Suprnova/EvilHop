using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the dummy system, which has no settings (<c>zParticleSystemDummy</c> in the game's source).
        /// </summary>
        public sealed class Dummy : SystemSettings
        {
            internal override byte Type => 0;

            internal static Dummy Read(EndianReader _, FormatProfile __) => new();

            internal static void Write(Dummy _, EndianWriter __, FormatProfile ___) { }
        }
    }
}
