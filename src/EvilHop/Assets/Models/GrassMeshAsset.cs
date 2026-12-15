using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using System.Numerics;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A small mesh of grass blade geometry, instanced repeatedly across a level's grass knolls to fill
/// them with individually swaying blades.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/GRSM">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class GrassMeshAsset() : BaseAsset(AssetType.GrassMesh, baseType: 0xCD), Physical.IGrassMeshAsset
{
    /// <summary>The mesh's vertices, indexed by <see cref="Face"/>.</summary>
    public Collection<Vertex> Vertices { get; } = [];

    /// <summary>The mesh's triangular faces.</summary>
    public Collection<Face> Faces { get; } = [];

    /// <summary>The minimum corner of the mesh's bounding box.</summary>
    public Vector3 MinBounds { get; set; }

    /// <summary>The maximum corner of the mesh's bounding box.</summary>
    public Vector3 MaxBounds { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IGrassMeshAsset Physical => this;

    private int? _overriddenVertexCount;
    int Physical.IGrassMeshAsset.VertexCount
    {
        get => _overriddenVertexCount ?? Vertices.Count;
        set => _overriddenVertexCount = value == Vertices.Count ? null : value;
    }

    private int? _overriddenFaceCount;
    int Physical.IGrassMeshAsset.FaceCount
    {
        get => _overriddenFaceCount ?? Faces.Count;
        set => _overriddenFaceCount = value == Faces.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.GrassMesh"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.Incredibles,
    };

    internal static GrassMeshAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new GrassMeshAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        int vertexCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.VertexCount));
        int faceCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.FaceCount));
        reader.ReadVector3(asset, static (o, v) => o.MinBounds = v);
        reader.ReadVector3(asset, static (o, v) => o.MaxBounds = v);

        for (int i = 0; i < vertexCount; i++)
            using (reader.Field(nameof(asset.Vertices), asset.Vertices.Count)) asset.Vertices.Add(Vertex.Read(reader, profile));

        for (int i = 0; i < faceCount; i++)
            using (reader.Field(nameof(asset.Faces), asset.Faces.Count)) asset.Faces.Add(Face.Read(reader, profile));

        asset.Physical.VertexCount = vertexCount;
        asset.Physical.FaceCount = faceCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(GrassMeshAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        writer.Write(asset.Physical.VertexCount);
        writer.Write(asset.Physical.FaceCount);
        writer.Write(asset.MinBounds);
        writer.Write(asset.MaxBounds);

        foreach (var vertex in asset.Vertices)
            Vertex.Write(vertex, writer, profile);

        foreach (var face in asset.Faces)
            Face.Write(face, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>One <see cref="GrassMeshAsset"/> vertex.</summary>
    public record struct Vertex
    {
        /// <summary>The vertex's position, relative to the mesh's origin.</summary>
        public Vector3 Position { get; set; }

        /// <summary>The vertex's height along the blade, used to weight how much wind sway displaces it.</summary>
        public float Height { get; set; }

        /// <summary>The vertex's normal, used for lighting.</summary>
        public Vector3 Normal { get; set; }

        /// <summary>The vertex's color.</summary>
        public Rgba Color { get; set; }

        internal static Vertex Read(EndianReader reader, FormatProfile _)
        {
            var value = new Vertex();
            reader.ReadVector3(ref value, static (ref o, v) => o.Position = v);
            reader.ReadSingle(ref value, static (ref o, v) => o.Height = v);
            reader.ReadVector3(ref value, static (ref o, v) => o.Normal = v);
            reader.ReadRgba32(ref value, static (ref o, v) => o.Color = v);
            return value;
        }

        internal static void Write(Vertex value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Position);
            writer.Write(value.Height);
            writer.Write(value.Normal);
            writer.WriteRgba32(value.Color);
        }
    }

    /// <summary>
    /// One <see cref="GrassMeshAsset"/> face: three <see cref="Vertices"/> indices forming
    /// a triangle.
    /// </summary>
    public record struct Face
    {
        /// <summary>The first of the face's three <see cref="Vertices"/> indices.</summary>
        public ushort VertexA { get; set; }

        /// <summary>The second of the face's three <see cref="Vertices"/> indices.</summary>
        public ushort VertexB { get; set; }

        /// <summary>The third of the face's three <see cref="Vertices"/> indices.</summary>
        public ushort VertexC { get; set; }

        internal static Face Read(EndianReader reader, FormatProfile _)
        {
            var value = new Face();
            reader.ReadUInt16(ref value, static (ref o, v) => o.VertexA = v);
            reader.ReadUInt16(ref value, static (ref o, v) => o.VertexB = v);
            reader.ReadUInt16(ref value, static (ref o, v) => o.VertexC = v);
            return value;
        }

        internal static void Write(Face value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.VertexA);
            writer.Write(value.VertexB);
            writer.Write(value.VertexC);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="GrassMeshAsset"/>'s underlying values.
    /// </summary>
    public interface IGrassMeshAsset : IBaseAsset
    {
        /// <summary>
        /// The number of <see cref="GrassMeshAsset.Vertices"/> stored for this asset, read directly from
        /// its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="GrassMeshAsset.Vertices"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        int VertexCount { get; set; }

        /// <summary>
        /// The number of <see cref="GrassMeshAsset.Faces"/> stored for this asset, read directly from its
        /// leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="GrassMeshAsset.Faces"/>.Count exist, this field wins during
        /// serialization.
        /// </remarks>
        int FaceCount { get; set; }
    }
}
