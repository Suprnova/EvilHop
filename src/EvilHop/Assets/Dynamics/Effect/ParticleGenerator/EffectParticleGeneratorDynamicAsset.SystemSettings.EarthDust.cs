using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class SystemSettings
    {
        /// <summary>
        /// A <see cref="SystemSettings"/> for the earth dust system.
        /// </summary>
        public sealed class EarthDust : SystemSettings
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Gravity; validate against the game.
            public float Gravity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Drift; validate against the game.
            public float Drift { get; set; }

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
            /// TODO: IndustrialPark names it BirthAlpha; validate against the game.
            public float BirthAlpha { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it DeathAlpha; validate against the game.
            public float DeathAlpha { get; set; }

            /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Shrapnel"/> the system emits, if any.</summary>
            public AssetId ShrapnelId { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it ShrapEmitRate; validate against the game.
            public float ShrapnelEmitRate { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it InitDownVelocity; validate against the game.
            public float InitialDownVelocity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it RandVelocity; validate against the game.
            public float RandomVelocity { get; set; }

            internal override byte Type => 6;

            internal static EarthDust Read(EndianReader reader, FormatProfile _)
            {
                var value = new EarthDust();
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.Drift = v);
                reader.ReadSingle(value, static (o, v) => o.Size = v);
                reader.ReadSingle(value, static (o, v) => o.RotationSpeed = v);
                reader.ReadSingle(value, static (o, v) => o.Lifetime = v);
                reader.ReadSingle(value, static (o, v) => o.BirthAlpha = v);
                reader.ReadSingle(value, static (o, v) => o.DeathAlpha = v);
                reader.ReadAssetId(value, static (o, v) => o.ShrapnelId = v);
                reader.ReadSingle(value, static (o, v) => o.ShrapnelEmitRate = v);
                reader.ReadSingle(value, static (o, v) => o.InitialDownVelocity = v);
                reader.ReadSingle(value, static (o, v) => o.RandomVelocity = v);
                return value;
            }

            internal static void Write(EarthDust value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.Gravity);
                writer.Write(value.Drift);
                writer.Write(value.Size);
                writer.Write(value.RotationSpeed);
                writer.Write(value.Lifetime);
                writer.Write(value.BirthAlpha);
                writer.Write(value.DeathAlpha);
                writer.Write(value.ShrapnelId);
                writer.Write(value.ShrapnelEmitRate);
                writer.Write(value.InitialDownVelocity);
                writer.Write(value.RandomVelocity);
            }
        }
    }
}
