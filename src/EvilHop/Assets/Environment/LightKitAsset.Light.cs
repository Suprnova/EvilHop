using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class LightKitAsset
{
    /// <summary>
    /// One light in a <see cref="LightKitAsset"/>.
    /// </summary>
    /// <remarks>
    /// In decompiled source, <see cref="Right"/>, <see cref="Up"/>, and <see cref="At"/> are individually
    /// normalized and assembled into the light's orientation, with <see cref="Right"/> and <see cref="At"/>
    /// negated in the process; <see cref="Position"/> becomes its world position. For an
    /// <see cref="Shape.Ambient"/> light, all four are <see cref="Vector3.Zero"/>.
    /// </remarks>
    public sealed class Light
    {
        /// <summary>
        /// This light's type, determining which of this light's other fields apply.
        /// </summary>
        public Shape Type { get; set; }

        /// <summary>
        /// This light's color.
        /// </summary>
        public Rgba Color { get; set; }

        /// <summary>
        /// The right vector of this light's orientation.
        /// </summary>
        public Vector3 Right { get; set; }

        /// <summary>
        /// The up vector of this light's orientation.
        /// </summary>
        public Vector3 Up { get; set; }

        /// <summary>
        /// The direction a <see cref="Shape.Directional"/> light points towards, as an angle
        /// throughout the level rather than a position.
        /// </summary>
        public Vector3 At { get; set; }

        /// <summary>
        /// This light's world position, for <see cref="Shape.Point"/> and
        /// <see cref="Shape.Spot"/> lights.
        /// </summary>
        public Vector3 Position { get; set; }

        /// <summary>
        /// Unknown. The fourth component alongside <see cref="Position"/>, forming a complete
        /// homogeneous 4-vector with <see cref="Right"/>/<see cref="Up"/>/<see cref="At"/> (each of whose
        /// own fourth components are always 0 and not modelled). Always 1 for every
        /// non-<see cref="Shape.Ambient"/> light type.
        /// </summary>
        public float PositionW { get; set; }

        /// <summary>
        /// The radius of a <see cref="Shape.Point"/> or <see cref="Shape.Spot"/>
        /// light.
        /// </summary>
        public float Radius { get; set; }

        /// <summary>
        /// The cone angle of a <see cref="Shape.Spot"/> light.
        /// </summary>
        public float Angle { get; set; }

        internal static Light Read(EndianReader reader, FormatProfile _)
        {
            var light = new Light();
            reader.ReadUInt32(light, static (Light o, Shape v) => o.Type = v);
            reader.ReadRgba(light, static (o, v) => o.Color = v);
            reader.ReadVector3(light, static (o, v) => o.Right = v);

            reader.SkipPadding(4); // Right's homogeneous component; always 0
            reader.ReadVector3(light, static (o, v) => o.Up = v);
            reader.SkipPadding(4); // Up's homogeneous component; always 0
            reader.ReadVector3(light, static (o, v) => o.At = v);
            reader.SkipPadding(4); // At's homogeneous component; always 0
            reader.ReadVector3(light, static (o, v) => o.Position = v);
            reader.ReadSingle(light, static (o, v) => o.PositionW = v);
            reader.ReadSingle(light, static (o, v) => o.Radius = v);
            reader.ReadSingle(light, static (o, v) => o.Angle = v);
            reader.SkipRuntime(4, "PlatLight");

            return light;
        }

        internal static void Write(Light value, EndianWriter writer, FormatProfile _)
        {
            writer.Write((uint)value.Type);
            writer.Write(value.Color);
            writer.Write(value.Right);
            writer.Write(0f); // Right's homogeneous component
            writer.Write(value.Up);
            writer.Write(0f); // Up's homogeneous component
            writer.Write(value.At);
            writer.Write(0f); // At's homogeneous component
            writer.Write(value.Position);
            writer.Write(value.PositionW);
            writer.Write(value.Radius);
            writer.Write(value.Angle);
            writer.Write(0u); // runtime-resolved
        }

        /// <summary>
        /// Defines the lighting type of a <see cref="Light"/>.
        /// </summary>
        public enum Shape : uint
        {
            /// <summary>
            /// A uniform light with no direction or position, illuminating everything equally.
            /// </summary>
            Ambient = 1,
            /// <summary>
            /// A light shining uniformly along <see cref="At"/> from everywhere, with no
            /// position of its own.
            /// </summary>
            Directional = 2,
            /// <summary>
            /// A light radiating from <see cref="Position"/> in every direction, out to
            /// <see cref="Radius"/>.
            /// </summary>
            Point = 3,
            /// <summary>
            /// A light radiating from <see cref="Position"/> in a cone along
            /// <see cref="At"/>, out to <see cref="Radius"/> and
            /// <see cref="Angle"/>.
            /// </summary>
            Spot = 4,
        }
    }
}
