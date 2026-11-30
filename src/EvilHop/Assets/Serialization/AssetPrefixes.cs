using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Reads and writes the fixed 8-byte header every <see cref="BaseAsset"/> begins with.
/// </summary>
/// <remarks>
/// Deliberately does not touch <see cref="BaseAsset.Links"/>. Links do not sit at a fixed offset -
/// a concrete type's own fields can precede and follow them - so locating them is a codec's job,
/// not this helper's.
/// </remarks>
internal static class BaseAssetPrefix
{
    /// <summary>
    /// Reads the prefix from <paramref name="reader"/>'s current position into <paramref name="asset"/>.
    /// </summary>
    public static void Read(BaseAsset asset, EndianReader reader)
    {
        reader.ReadAssetId(v => asset.Physical.BaseId = v);
        reader.ReadByte(v => asset.Physical.BaseType = v);
        reader.ReadByte(v => asset.Physical.LinkCount = v);
        reader.ReadInt16(v => asset.Physical.BaseFlags = (BaseAssetFlags)v);
    }

    /// <summary>
    /// Writes <paramref name="asset"/>'s prefix to <paramref name="writer"/>.
    /// </summary>
    public static void Write(BaseAsset asset, EndianWriter writer)
    {
        writer.Write(asset.Physical.BaseId);
        writer.Write(asset.Physical.BaseType);
        writer.Write(asset.Physical.LinkCount);
        writer.Write((short)asset.Physical.BaseFlags);
    }
}

/// <summary>
/// Reads and writes the shared prefix every <see cref="IEntity"/> carries after its
/// <see cref="BaseAssetPrefix"/>.
/// </summary>
internal static class EntityAssetPrefix
{
    /// <summary>
    /// Reads the prefix from <paramref name="reader"/>'s current position into <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="IEntity"/> to populate.</param>
    /// <param name="reader">The reader to read from.</param>
    /// <param name="profile">
    /// The active <see cref="FormatProfile"/>, whose <see cref="FormatProfile.EntityHasPadding"/> and
    /// <see cref="FormatProfile.EntityHasExtendedFields"/> control this build's exact layout.
    /// </param>
    public static void Read(IEntity entity, EndianReader reader, FormatProfile profile)
    {
        reader.ReadByte(v => entity.EntityFlags = (EntityFlags)v);
        reader.ReadByte(v => entity.Physical.Subtype = v);
        reader.ReadByte(v => entity.Physical.PFlags = v);
        reader.ReadByte(v => entity.Physical.CollisionFlags = (CollisionFlags)v);

        // Read and discarded, never modelled - it is always zero where it exists.
        if (profile.EntityHasPadding) reader.SkipPadding(4);

        if (profile.EntityHasExtendedFields) reader.ReadAssetId(v => entity.Physical.SurfaceId = v);
        reader.ReadVector3(v => entity.Angle = v);
        reader.ReadVector3(v => entity.Position = v);
        reader.ReadVector3(v => entity.Scale = v);
        if (profile.EntityHasExtendedFields)
        {
            reader.ReadRgba(v => entity.ColorMultiplier = v);
            reader.ReadSingle(v => entity.Physical.SeeThroughSpeed = v);
        }
        reader.ReadAssetId(v => entity.Physical.ModelId = v);
        if (profile.EntityHasExtendedFields) reader.ReadAssetId(v => entity.Physical.AnimListId = v);
    }

    /// <summary>
    /// Writes <paramref name="entity"/>'s prefix to <paramref name="writer"/>.
    /// </summary>
    /// <param name="entity">The <see cref="IEntity"/> to read from.</param>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="profile">
    /// The active <see cref="FormatProfile"/>, whose <see cref="FormatProfile.EntityHasPadding"/> and
    /// <see cref="FormatProfile.EntityHasExtendedFields"/> control this build's exact layout. Padding
    /// is written as zero where it applies.
    /// </param>
    public static void Write(IEntity entity, EndianWriter writer, FormatProfile profile)
    {
        writer.Write((byte)entity.EntityFlags);
        writer.Write(entity.Physical.Subtype);
        writer.Write(entity.Physical.PFlags);
        writer.Write((byte)entity.Physical.CollisionFlags);

        if (profile.EntityHasPadding) writer.Write(new byte[4]);

        if (profile.EntityHasExtendedFields) writer.Write(entity.Physical.SurfaceId);
        writer.Write(entity.Angle);
        writer.Write(entity.Position);
        writer.Write(entity.Scale);
        if (profile.EntityHasExtendedFields)
        {
            writer.Write(entity.ColorMultiplier);
            writer.Write(entity.Physical.SeeThroughSpeed);
        }
        writer.Write(entity.Physical.ModelId);
        if (profile.EntityHasExtendedFields) writer.Write(entity.Physical.AnimListId);
    }
}

/// <summary>
/// Reads and writes the prefix every <see cref="DynamicAsset"/> carries after its
/// <see cref="BaseAssetPrefix"/>.
/// </summary>
internal static class DynamicAssetPrefix
{
    private const int BaseAssetPrefixSize = 8;

    /// <summary>
    /// Returns the <see cref="DynamicKind"/> and version of the <see cref="DynamicAsset"/> starting at
    /// <paramref name="reader"/>'s current position, without advancing it.
    /// </summary>
    /// <remarks>
    /// Needed ahead of the rest of the prefix, since together with the game they decide which
    /// <see cref="DynamicAsset"/> subclass to read into.
    /// </remarks>
    public static (DynamicKind Kind, short Version) Peek(EndianReader reader)
    {
        var start = reader.BaseStream.Position;
        reader.BaseStream.Position = start + BaseAssetPrefixSize;
        var kind = (DynamicKind)reader.ReadUInt32();
        var version = reader.ReadInt16();
        reader.BaseStream.Position = start;
        return (kind, version);
    }

    /// <summary>
    /// Reads the prefix from <paramref name="reader"/>'s current position into <paramref name="asset"/>.
    /// </summary>
    public static void Read(DynamicAsset asset, EndianReader reader)
    {
        reader.ReadUInt32(v => asset.Physical.Kind = (DynamicKind)v);
        reader.ReadInt16(v => asset.Physical.Version = v);
        reader.ReadInt16(v => asset.Physical.Handle = v);
    }

    /// <summary>
    /// Writes <paramref name="asset"/>'s prefix to <paramref name="writer"/>.
    /// </summary>
    public static void Write(DynamicAsset asset, EndianWriter writer)
    {
        writer.Write((uint)asset.Physical.Kind);
        writer.Write(asset.Physical.Version);
        writer.Write(asset.Physical.Handle);
    }
}
