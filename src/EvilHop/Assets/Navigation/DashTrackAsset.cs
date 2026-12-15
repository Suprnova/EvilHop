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
/// A triangle mesh used by the Dash minigame's traversal logic. <see cref="Vertices"/> and
/// <see cref="Triangles"/> describe the walkable surface, <see cref="Portals"/> links each
/// triangle to its neighbors across each edge for walking the mesh, and
/// <see cref="LandableStart"/>/<see cref="LeavableStart"/> mark where the player may land onto
/// or leave the track.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/DTRK">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class DashTrackAsset() : BaseAsset(AssetType.DashTrack, baseType: 0xCD), Physical.IDashTrackAsset
{
    /// <summary>
    /// The mesh's vertices, indexed by <see cref="Triangle.VertexA"/>/<see cref="Triangle.VertexB"/>/<see cref="Triangle.VertexC"/>.
    /// </summary>
    public Collection<Vector3> Vertices { get; } = [];

    /// <summary>The mesh's triangles.</summary>
    public Collection<Triangle> Triangles { get; } = [];

    /// <summary>
    /// One entry per <see cref="Triangles"/> entry, giving the neighboring triangle across each of
    /// its three edges.
    /// </summary>
    public Collection<Portal> Portals { get; } = [];

    /// <summary>The index into <see cref="Triangles"/> where the player may land onto the track.</summary>
    public int LandableStart { get; set; }

    /// <summary>The index into <see cref="Triangles"/> where the player may leave the track.</summary>
    public int LeavableStart { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IDashTrackAsset Physical => this;

    private int? _overriddenVertexCount;
    int Physical.IDashTrackAsset.VertexCount
    {
        get => _overriddenVertexCount ?? Vertices.Count;
        set => _overriddenVertexCount = value == Vertices.Count ? null : value;
    }

    private int? _overriddenTriangleCount;
    int Physical.IDashTrackAsset.TriangleCount
    {
        get => _overriddenTriangleCount ?? Triangles.Count;
        set => _overriddenTriangleCount = value == Triangles.Count ? null : value;
    }

    private uint _unknown1;
    uint Physical.IDashTrackAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    private uint _unknown2;
    uint Physical.IDashTrackAsset.Unknown2 { get => _unknown2; set => _unknown2 = value; }

    private uint _unknown3;
    uint Physical.IDashTrackAsset.Unknown3 { get => _unknown3; set => _unknown3 = value; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.DashTrack"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.Incredibles,
    };

    internal static DashTrackAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new DashTrackAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        int vertexCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.VertexCount));
        int triangleCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.TriangleCount));
        reader.ReadInt32(asset, static (o, v) => o.LandableStart = v);
        reader.ReadInt32(asset, static (o, v) => o.LeavableStart = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown2 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown3 = v);

        for (int i = 0; i < vertexCount; i++)
            asset.Vertices.Add(reader.Element(nameof(asset.Vertices), asset.Vertices.Count).ReadVector3());

        for (int i = 0; i < triangleCount; i++)
            using (reader.Field(nameof(asset.Triangles), asset.Triangles.Count)) asset.Triangles.Add(Triangle.Read(reader, profile));

        // Portals have no leading count of their own - they fill whatever's left of the payload.
        while (reader.BaseStream.Length - reader.BaseStream.Position >= Portal.Size)
            using (reader.Field(nameof(asset.Portals), asset.Portals.Count)) asset.Portals.Add(Portal.Read(reader, profile));

        asset.Physical.VertexCount = vertexCount;
        asset.Physical.TriangleCount = triangleCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(DashTrackAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        writer.Write(asset.Physical.VertexCount);
        writer.Write(asset.Physical.TriangleCount);
        writer.Write(asset.LandableStart);
        writer.Write(asset.LeavableStart);
        writer.Write(asset.Physical.Unknown1);
        writer.Write(asset.Physical.Unknown2);
        writer.Write(asset.Physical.Unknown3);

        foreach (var vertex in asset.Vertices)
            writer.Write(vertex);

        foreach (var triangle in asset.Triangles)
            Triangle.Write(triangle, writer, profile);

        foreach (var portal in asset.Portals)
            Portal.Write(portal, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// The triangles neighboring one <see cref="DashTrackAsset"/> triangle across each of its three
    /// edges, used to walk from one triangle to the next as the player crosses it. A value of
    /// <c>0xFFFF</c> marks an edge with no neighbor.
    /// </summary>
    public record struct Portal
    {
        /// <summary>The neighboring triangle across the edge opposite <see cref="Triangle.VertexA"/>, or <c>0xFFFF</c> if none.</summary>
        public ushort Neighbor0 { get; set; }

        /// <summary>The neighboring triangle across the edge opposite <see cref="Triangle.VertexB"/>, or <c>0xFFFF</c> if none.</summary>
        public ushort Neighbor1 { get; set; }

        /// <summary>The neighboring triangle across the edge opposite <see cref="Triangle.VertexC"/>, or <c>0xFFFF</c> if none.</summary>
        public ushort Neighbor2 { get; set; }

        /// <summary>The size, in bytes, of one <see cref="Portal"/> on disk.</summary>
        internal const int Size = 6;

        internal static Portal Read(EndianReader reader, FormatProfile _)
        {
            var value = new Portal();
            reader.ReadUInt16(ref value, static (ref o, v) => o.Neighbor0 = v);
            reader.ReadUInt16(ref value, static (ref o, v) => o.Neighbor1 = v);
            reader.ReadUInt16(ref value, static (ref o, v) => o.Neighbor2 = v);
            return value;
        }

        internal static void Write(Portal value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.Neighbor0);
            writer.Write(value.Neighbor1);
            writer.Write(value.Neighbor2);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="DashTrackAsset"/>'s underlying values.
    /// </summary>
    public interface IDashTrackAsset : IBaseAsset
    {
        /// <summary>
        /// The number of <see cref="DashTrackAsset.Vertices"/> stored for this asset, read directly
        /// from its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="DashTrackAsset.Vertices"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        int VertexCount { get; set; }

        /// <summary>
        /// The number of <see cref="DashTrackAsset.Triangles"/> stored for this asset, read directly
        /// from its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="DashTrackAsset.Triangles"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        int TriangleCount { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown2 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown3 { get; set; }
    }
}
