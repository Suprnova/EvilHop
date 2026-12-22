using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an object the player can carry, as a simple object embedded in the dynamic
/// followed by the <see cref="CarryingCarryablePropertyDynamicAsset"/> that sets how it's used.
/// </summary>
public sealed class CarryingCarryableObjectDynamicAsset()
    : DynamicAsset(DynamicKind.CarryingCarryableObject, version: 1), IEntity, IHasModel, Physical.ICarryingCarryableObjectDynamicAsset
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

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="CarryingCarryablePropertyDynamicAsset"/> that sets how the object is
    /// used.
    /// </summary>
    public AssetId PropertyId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICarryingCarryableObjectDynamicAsset Physical => this;

    Physical.IEntity IEntity.Physical => this;

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    private AssetId _entityBaseId;
    AssetId Physical.ICarryingCarryableObjectDynamicAsset.EntityBaseId { get => _entityBaseId; set => _entityBaseId = value; }

    private byte _entityBaseType;
    byte Physical.ICarryingCarryableObjectDynamicAsset.EntityBaseType { get => _entityBaseType; set => _entityBaseType = value; }

    private byte _entityLinkCount;
    byte Physical.ICarryingCarryableObjectDynamicAsset.EntityLinkCount { get => _entityLinkCount; set => _entityLinkCount = value; }

    private BaseAssetFlags _entityBaseFlags;
    BaseAssetFlags Physical.ICarryingCarryableObjectDynamicAsset.EntityBaseFlags { get => _entityBaseFlags; set => _entityBaseFlags = value; }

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

    private float _animationSpeed;
    float Physical.ICarryingCarryableObjectDynamicAsset.AnimationSpeed { get => _animationSpeed; set => _animationSpeed = value; }

    private uint _initialAnimationState;
    uint Physical.ICarryingCarryableObjectDynamicAsset.InitialAnimationState { get => _initialAnimationState; set => _initialAnimationState = value; }

    private SimpleObjectAsset.CollisionKind _collision;
    SimpleObjectAsset.CollisionKind Physical.ICarryingCarryableObjectDynamicAsset.Collision { get => _collision; set => _collision = value; }

    private SimpleObjectAsset.Behavior _simpleFlags;
    SimpleObjectAsset.Behavior Physical.ICarryingCarryableObjectDynamicAsset.SimpleFlags { get => _simpleFlags; set => _simpleFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CarryingCarryableObject"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(CarryingCarryableObjectDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.EntityBaseId = v);
        reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EntityLinkCount = v);
        reader.ReadInt16(asset, static (CarryingCarryableObjectDynamicAsset o, BaseAssetFlags v) => o.Physical.EntityBaseFlags = v);
        EntityAssetPrefix.Read(asset, reader, profile);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AnimationSpeed = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.InitialAnimationState = v);
        reader.ReadByte(asset, static (CarryingCarryableObjectDynamicAsset o, SimpleObjectAsset.CollisionKind v) => o.Physical.Collision = v);
        reader.ReadByte(asset, static (CarryingCarryableObjectDynamicAsset o, SimpleObjectAsset.Behavior v) => o.Physical.SimpleFlags = v);
        reader.SkipPadding(2); // always zero
        reader.ReadAssetId(asset, static (o, v) => o.PropertyId = v);
    }

    internal static void Write(CarryingCarryableObjectDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.EntityBaseId);
        writer.Write(asset.Physical.EntityBaseType);
        writer.Write(asset.Physical.EntityLinkCount);
        writer.Write((short)asset.Physical.EntityBaseFlags);
        EntityAssetPrefix.Write(asset, writer, profile);
        writer.Write(asset.Physical.AnimationSpeed);
        writer.Write(asset.Physical.InitialAnimationState);
        writer.Write((byte)asset.Physical.Collision);
        writer.Write((byte)asset.Physical.SimpleFlags);
        writer.WriteZeros(2); // padding
        writer.Write(asset.PropertyId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CarryingCarryableObjectDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICarryingCarryableObjectDynamicAsset : IDynamicAsset, IEntity
    {
        /// <summary>The <see cref="AssetId"/> in the embedded entity's own base header.</summary>
        AssetId EntityBaseId { get; set; }

        /// <summary>The base type byte in the embedded entity's own base header.</summary>
        byte EntityBaseType { get; set; }

        /// <summary>The link count in the embedded entity's own base header.</summary>
        byte EntityLinkCount { get; set; }

        /// <summary>
        /// The flags in the embedded entity's own base header, independent of <see cref="IBaseAsset.BaseFlags"/>.
        /// </summary>
        BaseAssetFlags EntityBaseFlags { get; set; }

        /// <inheritdoc cref="ISimpleObjectAsset.AnimationSpeed"/>
        float AnimationSpeed { get; set; }

        /// <inheritdoc cref="ISimpleObjectAsset.InitialAnimationState"/>
        uint InitialAnimationState { get; set; }

        /// <inheritdoc cref="ISimpleObjectAsset.Collision"/>
        SimpleObjectAsset.CollisionKind Collision { get; set; }

        /// <inheritdoc cref="ISimpleObjectAsset.SimpleFlags"/>
        SimpleObjectAsset.Behavior SimpleFlags { get; set; }
    }
}
