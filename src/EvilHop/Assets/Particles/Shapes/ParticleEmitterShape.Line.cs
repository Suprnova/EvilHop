using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class ParticleEmitterShape
{
    /// <summary>
    /// A <see cref="ParticleEmitterShape"/> for <see cref="ParticleEmitterAsset.ShapeKind.Line"/>.
    /// </summary>
    public sealed class Line : ParticleEmitterShape
    {
        /// <summary>One end of the line.</summary>
        public Vector3 Position1 { get; set; }

        /// <summary>The other end of the line.</summary>
        public Vector3 Position2 { get; set; }

        /// <summary>The line's thickness.</summary>
        public float Radius { get; set; }

        internal static Line Read(EndianReader reader, FormatProfile _)
        {
            var value = new Line();
            reader.ReadVector3(value, static (o, v) => o.Position1 = v);
            reader.ReadVector3(value, static (o, v) => o.Position2 = v);
            reader.ReadSingle(value, static (o, v) => o.Radius = v);
            return value;
        }

        internal static void Write(Line value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Position1);
            writer.Write(value.Position2);
            writer.Write(value.Radius);
        }
    }
}
