using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places one of TSSM's enemies or characters, as an entity
/// embedded in the dynamic followed by its kind's own fields.
/// </summary>
/// <remarks>
/// <see cref="IHasModel.ModelId"/> picks the enemy's variant: it is the hash of the variant's
/// model name (such as <c>crate_wood_bind</c> for a wooden supply crate, or <c>fogger_v1_bind</c>
/// for a Fogger), and no asset in the archives has that ID, so it does not resolve to a
/// <see cref="AssetType.Model"/> or <see cref="AssetType.ModelInfo"/> asset.
/// </remarks>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the enemy.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class EnemySBDynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), IEntity, IHasModel, Physical.IEnemySBDynamicAsset
{
    /// <inheritdoc cref="EntityAsset.EntityFlags"/>
    public EntityFlags EntityFlags { get; set; }

    /// <inheritdoc cref="EntityAsset.Angle"/>
    public Vector3 Angle { get; set; }

    /// <inheritdoc cref="EntityAsset.Position"/>
    public Vector3 Position { get; set; }

    /// <inheritdoc cref="EntityAsset.Scale"/>
    public Vector3 Scale { get; set; }

    /// <inheritdoc cref="EntityAsset.ColorMultiplier"/>
    public Rgba ColorMultiplier { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBDynamicAsset Physical => this;

    Physical.IEntity IEntity.Physical => this;

    private AssetId _entityBaseId;
    AssetId Physical.IEnemySBDynamicAsset.EntityBaseId { get => _entityBaseId; set => _entityBaseId = value; }

    private byte _entityBaseType;
    byte Physical.IEnemySBDynamicAsset.EntityBaseType { get => _entityBaseType; set => _entityBaseType = value; }

    private byte _entityLinkCount;
    byte Physical.IEnemySBDynamicAsset.EntityLinkCount { get => _entityLinkCount; set => _entityLinkCount = value; }

    private BaseAssetFlags _entityBaseFlags;
    BaseAssetFlags Physical.IEnemySBDynamicAsset.EntityBaseFlags { get => _entityBaseFlags; set => _entityBaseFlags = value; }

    private byte _subtype;
    byte Physical.IEntity.Subtype { get => _subtype; set => _subtype = value; }

    private byte _pFlags;
    byte Physical.IEntity.PFlags { get => _pFlags; set => _pFlags = value; }

    private CollisionFlags _collisionFlags;
    CollisionFlags Physical.IEntity.CollisionFlags { get => _collisionFlags; set => _collisionFlags = value; }

    private AssetId _surfaceId;
    AssetId Physical.IEntity.SurfaceId { get => _surfaceId; set => _surfaceId = value; }

    private AssetId _modelId;
    AssetId Physical.IEntity.ModelId { get => _modelId; set => _modelId = value; }

    private AssetId _animListId;
    AssetId Physical.IEntity.AnimListId { get => _animListId; set => _animListId = value; }

    private float _seeThroughSpeed;
    float Physical.IEntity.SeeThroughSpeed { get => _seeThroughSpeed; set => _seeThroughSpeed = value; }

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    internal static void ReadEntity(EnemySBDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.EntityBaseId = v);
        reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EntityLinkCount = v);
        reader.ReadInt16(asset, static (EnemySBDynamicAsset o, BaseAssetFlags v) => o.Physical.EntityBaseFlags = v);
        EntityAssetPrefix.Read(asset, reader, profile);
    }

    internal static void WriteEntity(EnemySBDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.EntityBaseId);
        writer.Write(asset.Physical.EntityBaseType);
        writer.Write(asset.Physical.EntityLinkCount);
        writer.Write((short)asset.Physical.EntityBaseFlags);
        EntityAssetPrefix.Write(asset, writer, profile);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IEnemySBDynamicAsset : IDynamicAsset, IEntity
    {
        /// <summary>The <see cref="AssetId"/> in the embedded entity's own base header.</summary>
        AssetId EntityBaseId { get; set; }

        /// <summary>The base type byte in the embedded entity's own base header.</summary>
        byte EntityBaseType { get; set; }

        /// <summary>The link count in the embedded entity's own base header.</summary>
        byte EntityLinkCount { get; set; }

        /// <summary>
        /// The flags in the embedded entity's own base header, independent of
        /// <see cref="IBaseAsset.BaseFlags"/>.
        /// </summary>
        /// TODO: find which of the two flags fields the game reads for the enemy.
        BaseAssetFlags EntityBaseFlags { get; set; }
    }
}
