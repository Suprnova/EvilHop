using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class AttachData
    {
        /// <summary>
        /// A <see cref="AttachData"/> that is attached to nothing, emitting from the generator's own location (<c>attach_fixed</c> in the game's source).
        /// </summary>
        public sealed class Fixed : AttachData
        {
            internal override byte Type => 0;

            internal static Fixed Read(EndianReader _, FormatProfile __) => new();

            internal static void Write(Fixed _, EndianWriter __, FormatProfile ___) { }
        }
    }
}
