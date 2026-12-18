using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the rain system.
        /// </summary>
        public sealed class Rain : SystemSettings
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Gravity; validate against the game.
            public float Gravity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it DropWidth; validate against the game.
            public float DropWidth { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it DropLength; validate against the game.
            public float DropLength { get; set; }

            internal override byte Type => 5;

            internal static Rain Read(EndianReader reader, FormatProfile _)
            {
                var value = new Rain();
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.DropWidth = v);
                reader.ReadSingle(value, static (o, v) => o.DropLength = v);
                return value;
            }

            internal static void Write(Rain value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Gravity);
                writer.Write(value.DropWidth);
                writer.Write(value.DropLength);
            }
        }
    }
}
