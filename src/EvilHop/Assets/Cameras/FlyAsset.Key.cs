using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public partial class FlyAsset
{
    /// <summary>
    /// One frame of a <see cref="FlyAsset"/>: the camera's transform, aperture, and focal length at a
    /// given frame.
    /// </summary>
    public sealed class Key
    {
        /// <summary>The frame number this key applies at, at 30 FPS.</summary>
        public int Frame { get; set; }

        /// <summary>The camera's normalized right vector.</summary>
        public Vector3 Right { get; set; }

        /// <summary>The camera's normalized up vector.</summary>
        public Vector3 Up { get; set; }

        /// <summary>The camera's normalized forward vector.</summary>
        public Vector3 At { get; set; }

        /// <summary>The camera's position.</summary>
        public Vector3 Position { get; set; }

        /// <summary>The camera's aperture (view window half-extents).</summary>
        public Vector2 Aperture { get; set; }

        /// <summary>The camera's focal length.</summary>
        public float FocalLength { get; set; }

        internal static Key Read(EndianReader reader, FormatProfile _)
        {
            var value = new Key();
            reader.ReadInt32(value, static (o, v) => o.Frame = v);
            reader.ReadVector3(value, static (o, v) => o.Right = v);
            reader.ReadVector3(value, static (o, v) => o.Up = v);
            reader.ReadVector3(value, static (o, v) => o.At = v);
            reader.ReadVector3(value, static (o, v) => o.Position = v);
            reader.ReadVector2(value, static (o, v) => o.Aperture = v);
            reader.ReadSingle(value, static (o, v) => o.FocalLength = v);
            return value;
        }

        internal static void Write(Key value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Frame);
            writer.Write(value.Right);
            writer.Write(value.Up);
            writer.Write(value.At);
            writer.Write(value.Position);
            writer.Write(value.Aperture);
            writer.Write(value.FocalLength);
        }
    }
}
