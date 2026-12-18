using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the pop system.
        /// </summary>
        public sealed class Pop : SystemSettings
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Gravity; validate against the game.
            public float Gravity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Drift; validate against the game.
            public float Drift { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it OutVelocity; validate against the game.
            public float OutVelocity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Size; validate against the game.
            public float Size { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it RotSpeed; validate against the game.
            public float RotationSpeed { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Lifetime; validate against the game.
            public float Lifetime { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxAlpha; validate against the game.
            public float MaxAlpha { get; set; }

            internal override byte Type => 7;

            internal static Pop Read(EndianReader reader, FormatProfile _)
            {
                var value = new Pop();
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.Drift = v);
                reader.ReadSingle(value, static (o, v) => o.OutVelocity = v);
                reader.ReadSingle(value, static (o, v) => o.Size = v);
                reader.ReadSingle(value, static (o, v) => o.RotationSpeed = v);
                reader.ReadSingle(value, static (o, v) => o.Lifetime = v);
                reader.ReadSingle(value, static (o, v) => o.MaxAlpha = v);
                return value;
            }

            internal static void Write(Pop value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Gravity);
                writer.Write(value.Drift);
                writer.Write(value.OutVelocity);
                writer.Write(value.Size);
                writer.Write(value.RotationSpeed);
                writer.Write(value.Lifetime);
                writer.Write(value.MaxAlpha);
            }
        }
    }
}
