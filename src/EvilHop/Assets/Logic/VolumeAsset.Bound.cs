using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public sealed partial class VolumeAsset
{
    /// <summary>
    /// The shape of a <see cref="VolumeAsset"/>'s region.
    /// </summary>
    public abstract partial class Bound
    {
        private protected Bound() { }

        /// <summary>
        /// The center of the shape.
        /// </summary>
        public Vector3 Center { get; set; }

        /// <summary>
        /// Which kind of shape this is.
        /// </summary>
        public abstract ShapeKind Kind { get; }

        /// <summary>
        /// The size, in bytes, of the region every <see cref="ShapeKind"/> shares after
        /// <see cref="Kind"/> - the largest of them, a <see cref="Box"/>.
        /// </summary>
        private const int UnionSize = 36;

        /// <exception cref="InvalidDataException">The stored <see cref="ShapeKind"/> is unknown.</exception>
        internal static Bound Read(EndianReader reader, FormatProfile profile)
        {
            var kind = reader.ReadByte<ShapeKind>(nameof(Kind));
            reader.SkipPadding(3); // padding, always zero

            long start = reader.BaseStream.Position;
            var center = reader.ReadVector3(nameof(Center));
            Bound value = kind switch
            {
                ShapeKind.Sphere => Sphere.Read(reader, profile),
                ShapeKind.Box => Box.Read(reader, profile),
                ShapeKind.Cylinder => Cylinder.Read(reader, profile),
                _ => throw new InvalidDataException($"Unknown volume shape 0x{(byte)kind:X2}."),
            };
            reader.EndBlock(start, UnionSize);
            value.Center = center;
            return value;
        }

        /// <exception cref="InvalidOperationException">The shape's fields run past its block.</exception>
        internal static void Write(Bound value, EndianWriter writer, FormatProfile profile)
        {
            writer.Write((byte)value.Kind);
            writer.WriteZeros(3); // padding

            long start = writer.Position;
            writer.Write(value.Center);
            switch (value)
            {
                case Sphere sphere: Sphere.Write(sphere, writer, profile); break;
                case Box box: Box.Write(box, writer, profile); break;
                case Cylinder cylinder: Cylinder.Write(cylinder, writer, profile); break;
            }
            writer.EndBlock(start, UnionSize);
        }

        /// <summary>
        /// Every kind of shape a <see cref="Bound"/> can be.
        /// </summary>
        public enum ShapeKind : byte
        {
            /// <summary>A <see cref="Sphere"/>.</summary>
            Sphere = 1,
            /// <summary>A <see cref="Box"/>.</summary>
            Box = 2,
            /// <summary>A <see cref="Cylinder"/>.</summary>
            Cylinder = 3,
        }
    }
}
