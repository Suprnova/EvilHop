using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places one of ROTU's enemies or characters, as an entity embedded in the dynamic
/// followed by the fields every such enemy has, then its kind's own.
/// </summary>
/// <remarks>
/// <see cref="IHasModel.ModelId"/> picks the enemy's variant, and no asset in the archives has that ID.
/// </remarks>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the enemy.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class EnemyIN2DynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), IEntity, IHasModel, Physical.IEnemyIN2DynamicAsset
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

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.NavigationMesh"/> the enemy moves on, if any.</summary>
    public AssetId NavigationMeshId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the enemy's respawn <see cref="AssetType.Counter"/>, if any.</summary>
    public AssetId RespawnCounterId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.NPCSettings"/> the enemy uses, if any.</summary>
    public AssetId SettingsId { get; set; }

    /// <summary>The <see cref="AssetId"/> of a <see cref="AssetType.Group"/> of interest pointers the enemy uses, if any.</summary>
    public AssetId InterestPointerGroupId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.LightKit"/> the enemy is lit by, if any.</summary>
    public AssetId LightKitId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyIN2DynamicAsset Physical => this;

    Physical.IEntity IEntity.Physical => this;

    private AssetId _entityBaseId;
    AssetId Physical.IEnemyIN2DynamicAsset.EntityBaseId { get => _entityBaseId; set => _entityBaseId = value; }

    private byte _entityBaseType;
    byte Physical.IEnemyIN2DynamicAsset.EntityBaseType { get => _entityBaseType; set => _entityBaseType = value; }

    private byte _entityLinkCount;
    byte Physical.IEnemyIN2DynamicAsset.EntityLinkCount { get => _entityLinkCount; set => _entityLinkCount = value; }

    private BaseAssetFlags _entityBaseFlags;
    BaseAssetFlags Physical.IEnemyIN2DynamicAsset.EntityBaseFlags { get => _entityBaseFlags; set => _entityBaseFlags = value; }

    private uint _npcFlags;
    uint Physical.IEnemyIN2DynamicAsset.NPCFlags { get => _npcFlags; set => _npcFlags = value; }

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

    /// <summary>Reads the embedded entity and the fields every enemy of the family has.</summary>
    internal static void ReadEnemy(EnemyIN2DynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.EntityBaseId = v);
        reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EntityLinkCount = v);
        reader.ReadInt16(asset, static (EnemyIN2DynamicAsset o, BaseAssetFlags v) => o.Physical.EntityBaseFlags = v);
        EntityAssetPrefix.Read(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.NavigationMeshId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.NPCFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.RespawnCounterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.SettingsId = v);
        reader.ReadAssetId(asset, static (o, v) => o.InterestPointerGroupId = v);
        reader.ReadAssetId(asset, static (o, v) => o.LightKitId = v);
    }

    /// <summary>Writes what <see cref="ReadEnemy"/> reads.</summary>
    internal static void WriteEnemy(EnemyIN2DynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.EntityBaseId);
        writer.Write(asset.Physical.EntityBaseType);
        writer.Write(asset.Physical.EntityLinkCount);
        writer.Write((short)asset.Physical.EntityBaseFlags);
        EntityAssetPrefix.Write(asset, writer, profile);
        writer.Write(asset.NavigationMeshId);
        writer.Write(asset.Physical.NPCFlags);
        writer.Write(asset.RespawnCounterId);
        writer.Write(asset.SettingsId);
        writer.Write(asset.InterestPointerGroupId);
        writer.Write(asset.LightKitId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyIN2DynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyIN2DynamicAsset : IDynamicAsset, IEntity
    {
        /// <inheritdoc cref="IEnemySBDynamicAsset.EntityBaseId"/>
        AssetId EntityBaseId { get; set; }

        /// <inheritdoc cref="IEnemySBDynamicAsset.EntityBaseType"/>
        byte EntityBaseType { get; set; }

        /// <inheritdoc cref="IEnemySBDynamicAsset.EntityLinkCount"/>
        byte EntityLinkCount { get; set; }

        /// <summary>
        /// The flags in the embedded entity's own base header, independent of
        /// <see cref="IBaseAsset.BaseFlags"/>.
        /// </summary>
        /// TODO: find which of the two flags fields the game reads for the enemy.
        BaseAssetFlags EntityBaseFlags { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: the game names it npcFlags (zNPCAssetIN2 in Ratatouille's source); find what its bits do.
        uint NPCFlags { get; set; }
    }
}
