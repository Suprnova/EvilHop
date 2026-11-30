using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class EntityMotion
{
    /// <summary>
    /// An <see cref="EntityMotion"/> that circles around a center point.
    /// </summary>
    public sealed class Orbit() : EntityMotion
    {
        /// <summary>The point the entity orbits around.</summary>
        public Vector3 Center { get; set; }

        /// <summary>The orbit's scale along the X axis.</summary>
        public float Width { get; set; }

        /// <summary>The orbit's scale along the Z axis.</summary>
        public float Height { get; set; }

        /// <summary>The time, in seconds, one full orbit takes.</summary>
        public float Period { get; set; }

        private protected override Kind Type => Kind.Orbit;

        internal static new Orbit Read(EndianReader reader, FormatProfile _)
        {
            var motion = new Orbit();
            reader.ReadVector3(v => motion.Center = v);
            reader.ReadSingle(v => motion.Width = v);
            reader.ReadSingle(v => motion.Height = v);
            reader.ReadSingle(v => motion.Period = v);
            return motion;
        }

        internal static void Write(Orbit value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Center);
            writer.Write(value.Width);
            writer.Write(value.Height);
            writer.Write(value.Period);
        }
    }
}
