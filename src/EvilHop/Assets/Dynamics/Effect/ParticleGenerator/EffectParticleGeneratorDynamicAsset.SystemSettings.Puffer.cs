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
        /// A <see cref="SystemSettings"/> for the puffer system.
        /// </summary>
        public sealed class Puffer : SystemSettings
        {
            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MinTimeOn; validate against the game.
            public float MinTimeOn { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxTimeOn; validate against the game.
            public float MaxTimeOn { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MinTimeOff; validate against the game.
            public float MinTimeOff { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it MaxTimeOff; validate against the game.
            public float MaxTimeOff { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it Gravity; validate against the game.
            public float Gravity { get; set; }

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

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it InitUpVelocity; validate against the game.
            public float InitialUpVelocity { get; set; }

            /// <summary>Unknown.</summary>
            /// TODO: IndustrialPark names it RandOutVelocity; validate against the game.
            public float RandomOutVelocity { get; set; }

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

            internal override byte Type => 9;

            internal static Puffer Read(EndianReader reader, FormatProfile _)
            {
                var value = new Puffer();
                reader.ReadSingle(value, static (o, v) => o.MinTimeOn = v);
                reader.ReadSingle(value, static (o, v) => o.MaxTimeOn = v);
                reader.ReadSingle(value, static (o, v) => o.MinTimeOff = v);
                reader.ReadSingle(value, static (o, v) => o.MaxTimeOff = v);
                reader.ReadSingle(value, static (o, v) => o.Gravity = v);
                reader.ReadSingle(value, static (o, v) => o.Size = v);
                reader.ReadSingle(value, static (o, v) => o.RotationSpeed = v);
                reader.ReadSingle(value, static (o, v) => o.Lifetime = v);
                reader.ReadSingle(value, static (o, v) => o.MaxAlpha = v);
                reader.ReadSingle(value, static (o, v) => o.InitialUpVelocity = v);
                reader.ReadSingle(value, static (o, v) => o.RandomOutVelocity = v);
                reader.ReadAssetId(value, static (o, v) => o.ShrapnelId = v);
                reader.ReadSingle(value, static (o, v) => o.ShrapnelEmitRate = v);
                reader.ReadSingle(value, static (o, v) => o.InitialDownVelocity = v);
                reader.ReadSingle(value, static (o, v) => o.RandomVelocity = v);
                return value;
            }

            internal static void Write(Puffer value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.MinTimeOn);
                writer.Write(value.MaxTimeOn);
                writer.Write(value.MinTimeOff);
                writer.Write(value.MaxTimeOff);
                writer.Write(value.Gravity);
                writer.Write(value.Size);
                writer.Write(value.RotationSpeed);
                writer.Write(value.Lifetime);
                writer.Write(value.MaxAlpha);
                writer.Write(value.InitialUpVelocity);
                writer.Write(value.RandomOutVelocity);
                writer.Write(value.ShrapnelId);
                writer.Write(value.ShrapnelEmitRate);
                writer.Write(value.InitialDownVelocity);
                writer.Write(value.RandomVelocity);
            }
        }
    }
}
