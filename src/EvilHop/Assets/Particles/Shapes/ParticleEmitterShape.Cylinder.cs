using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class ParticleEmitterShape
{
    /// <summary>
    /// A <see cref="ParticleEmitterShape"/> for <see cref="ParticleEmitterAsset.ShapeKind.VCylEdge"/>. Not used in
    /// <see cref="GameVersion.N100F"/>.
    /// </summary>
    public sealed class Cylinder : ParticleEmitterShape
    {
        /// <summary>The cylinder's height.</summary>
        public float Height { get; set; }

        /// <summary>The cylinder's radius.</summary>
        public float Radius { get; set; }

        /// <summary>How much a particle's emitted direction deflects away from the cylinder's edge.</summary>
        public float Deflection { get; set; }

        internal static Cylinder Read(EndianReader reader, FormatProfile _)
        {
            var value = new Cylinder();
            reader.ReadSingle(value, static (o, v) => o.Height = v);
            reader.ReadSingle(value, static (o, v) => o.Radius = v);
            reader.ReadSingle(value, static (o, v) => o.Deflection = v);
            return value;
        }

        internal static void Write(Cylinder value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Height);
            writer.Write(value.Radius);
            writer.Write(value.Deflection);
        }
    }
}
