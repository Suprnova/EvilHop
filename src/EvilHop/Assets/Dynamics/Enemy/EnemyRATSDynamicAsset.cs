using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places one of Ratatouille's enemies or characters, as an entity embedded in the
/// dynamic followed by the fields every such enemy has, then its kind's own.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the enemy.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class EnemyRATSDynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), IEntity, IHasModel, Physical.IEnemyRATSDynamicAsset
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

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.LightKit"/> the enemy is lit by, if any.</summary>
    public AssetId LightKitId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="DynamicKind.EnemyNPCWalls"/> dynamic the enemy keeps within, if any.
    /// </summary>
    public AssetId NPCWallsId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyRATSDynamicAsset Physical => this;

    Physical.IEntity IEntity.Physical => this;

    private AssetId _entityBaseId;
    AssetId Physical.IEnemyRATSDynamicAsset.EntityBaseId { get => _entityBaseId; set => _entityBaseId = value; }

    private byte _entityBaseType;
    byte Physical.IEnemyRATSDynamicAsset.EntityBaseType { get => _entityBaseType; set => _entityBaseType = value; }

    private byte _entityLinkCount;
    byte Physical.IEnemyRATSDynamicAsset.EntityLinkCount { get => _entityLinkCount; set => _entityLinkCount = value; }

    private BaseAssetFlags _entityBaseFlags;
    BaseAssetFlags Physical.IEnemyRATSDynamicAsset.EntityBaseFlags { get => _entityBaseFlags; set => _entityBaseFlags = value; }

    private uint _npcPerception;
    uint Physical.IEnemyRATSDynamicAsset.NPCPerception { get => _npcPerception; set => _npcPerception = value; }

    private float _updateDistance;
    float Physical.IEnemyRATSDynamicAsset.UpdateDistance { get => _updateDistance; set => _updateDistance = value; }

    private uint _npcFlags;
    uint Physical.IEnemyRATSDynamicAsset.NPCFlags { get => _npcFlags; set => _npcFlags = value; }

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
    internal static void ReadEnemy(EnemyRATSDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.EntityBaseId = v);
        reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EntityLinkCount = v);
        reader.ReadInt16(asset, static (EnemyRATSDynamicAsset o, BaseAssetFlags v) => o.Physical.EntityBaseFlags = v);
        EntityAssetPrefix.Read(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.LightKitId = v);
        reader.ReadAssetId(asset, static (o, v) => o.NPCWallsId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.NPCPerception = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.UpdateDistance = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.NPCFlags = v);
    }

    /// <summary>Writes what <see cref="ReadEnemy"/> reads.</summary>
    internal static void WriteEnemy(EnemyRATSDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.EntityBaseId);
        writer.Write(asset.Physical.EntityBaseType);
        writer.Write(asset.Physical.EntityLinkCount);
        writer.Write((short)asset.Physical.EntityBaseFlags);
        EntityAssetPrefix.Write(asset, writer, profile);
        writer.Write(asset.LightKitId);
        writer.Write(asset.NPCWallsId);
        writer.Write(asset.Physical.NPCPerception);
        writer.Write(asset.Physical.UpdateDistance);
        writer.Write(asset.Physical.NPCFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyRATSDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyRATSDynamicAsset : IDynamicAsset, IEntity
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
        /// TODO: the game names it npcPerception (zNPCAssetRATS); find whether it names an asset.
        uint NPCPerception { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: the game names it updateDistance (zNPCAssetRATS); find what it does.
        float UpdateDistance { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: the game names it flags (zNPCAssetRATS); find what its bits do.
        uint NPCFlags { get; set; }
    }
}
