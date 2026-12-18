using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the snow system.
        /// </summary>
        public sealed class Snow : SystemSettings
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Gravity; validate against the game.
            public float Gravity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it DriftForce; validate against the game.
            public float DriftForce { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxDriftSpeed; validate against the game.
            public float MaxDriftSpeed { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxDriftDist; validate against the game.
            public float MaxDriftDistance { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MinScale; validate against the game.
            public float MinScale { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxScale; validate against the game.
            public float MaxScale { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxRotSpeed; validate against the game.
            public float MaxRotationSpeed { get; set; }

            internal override byte Type => 4;

            internal static Snow Read(EndianReader reader, FormatProfile _)
            {
                var value = new Snow();
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.DriftForce = v);
                reader.ReadSingle(value, static (o, v) => o.MaxDriftSpeed = v);
                reader.ReadSingle(value, static (o, v) => o.MaxDriftDistance = v);
                reader.ReadSingle(value, static (o, v) => o.MinScale = v);
                reader.ReadSingle(value, static (o, v) => o.MaxScale = v);
                reader.ReadSingle(value, static (o, v) => o.MaxRotationSpeed = v);
                return value;
            }

            internal static void Write(Snow value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Gravity);
                writer.Write(value.DriftForce);
                writer.Write(value.MaxDriftSpeed);
                writer.Write(value.MaxDriftDistance);
                writer.Write(value.MinScale);
                writer.Write(value.MaxScale);
                writer.Write(value.MaxRotationSpeed);
            }
        }
    }
}
