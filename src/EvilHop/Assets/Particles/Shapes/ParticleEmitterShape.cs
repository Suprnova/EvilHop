using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="ParticleEmitterAsset.Kind"/>-specific description of the shape particles are emitted
/// from or along, stored in a fixed-size block regardless of which shape is active.
/// </summary>
public abstract partial class ParticleEmitterShape
{
    private protected ParticleEmitterShape() { }

    /// <summary>
    /// The size, in bytes, of a <see cref="ParticleEmitterAsset"/>'s shape block, regardless of
    /// <see cref="ParticleEmitterAsset.Kind"/> or game.
    /// </summary>
    internal const int BlockSize = 0x1C;

    /// <summary>
    /// Reads one shape block for <paramref name="kind"/>.
    /// </summary>
    /// <exception cref="InvalidDataException"><paramref name="kind"/> has no known shape.</exception>
    internal static ParticleEmitterShape Read(EndianReader reader, FormatProfile profile, ParticleEmitterAsset.ShapeKind kind)
    {
        long start = reader.BaseStream.Position;
        ParticleEmitterShape shape = kind switch
        {
            ParticleEmitterAsset.ShapeKind.Point => Point.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.CircleEdge or ParticleEmitterAsset.ShapeKind.Circle
                or ParticleEmitterAsset.ShapeKind.OCircleEdge or ParticleEmitterAsset.ShapeKind.OCircle => Circle.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.RectEdge or ParticleEmitterAsset.ShapeKind.Rect => Rectangle.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.Line => Line.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.Volume => Volume.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.SphereEdge1 or ParticleEmitterAsset.ShapeKind.Sphere
                or ParticleEmitterAsset.ShapeKind.SphereEdge2 or ParticleEmitterAsset.ShapeKind.SphereEdge3 => Sphere.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.OffsetPoint => OffsetPoint.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.VCylEdge => Cylinder.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.EntityBone => EntityBone.Read(reader, profile),
            ParticleEmitterAsset.ShapeKind.EntityBound => EntityBound.Read(reader, profile),
            _ => throw new InvalidDataException($"Particle emitter kind 0x{(byte)kind:X2} has no {nameof(ParticleEmitterShape)}."),
        };
        reader.EndBlock(start, BlockSize);
        return shape;
    }

    /// <summary>
    /// Writes <paramref name="value"/> as one shape block.
    /// </summary>
    /// <exception cref="InvalidOperationException">The shape's fields run past its block.</exception>
    internal static void Write(ParticleEmitterShape value, EndianWriter writer, FormatProfile profile)
    {
        long start = writer.Position;
        switch (value)
        {
            case Point s: Point.Write(s, writer, profile); break;
            case Circle s: Circle.Write(s, writer, profile); break;
            case Rectangle s: Rectangle.Write(s, writer, profile); break;
            case Line s: Line.Write(s, writer, profile); break;
            case Volume s: Volume.Write(s, writer, profile); break;
            case Sphere s: Sphere.Write(s, writer, profile); break;
            case OffsetPoint s: OffsetPoint.Write(s, writer, profile); break;
            case Cylinder s: Cylinder.Write(s, writer, profile); break;
            case EntityBone s: EntityBone.Write(s, writer, profile); break;
            case EntityBound s: EntityBound.Write(s, writer, profile); break;
        }
        writer.EndBlock(start, BlockSize);
    }
}
