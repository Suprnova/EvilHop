using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a train car that rides a spline, as an entity embedded in the dynamic
/// followed by the car's own fields.
/// </summary>
public sealed class TrainCarDynamicAsset()
    : DynamicAsset(DynamicKind.TrainCar, version: 7), IEntity, IHasModel, Physical.ITrainCarDynamicAsset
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

    /// <summary>The <see cref="AssetId"/> of the train car dynamic this car is hitched behind, if any.</summary>
    public AssetId ParentCarId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Spline"/> the car starts on.</summary>
    public AssetId StartSplineId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITrainCarDynamicAsset Physical => this;

    Physical.IEntity IEntity.Physical => this;

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    private AssetId _entityBaseId;
    AssetId Physical.ITrainCarDynamicAsset.EntityBaseId { get => _entityBaseId; set => _entityBaseId = value; }

    private byte _entityBaseType;
    byte Physical.ITrainCarDynamicAsset.EntityBaseType { get => _entityBaseType; set => _entityBaseType = value; }

    private byte _entityLinkCount;
    byte Physical.ITrainCarDynamicAsset.EntityLinkCount { get => _entityLinkCount; set => _entityLinkCount = value; }

    private BaseAssetFlags _entityBaseFlags;
    BaseAssetFlags Physical.ITrainCarDynamicAsset.EntityBaseFlags { get => _entityBaseFlags; set => _entityBaseFlags = value; }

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

    private float _initialU;
    float Physical.ITrainCarDynamicAsset.InitialU { get => _initialU; set => _initialU = value; }

    private float _frontAxleDistance;
    float Physical.ITrainCarDynamicAsset.FrontAxleDistance { get => _frontAxleDistance; set => _frontAxleDistance = value; }

    private float _rearAxleDistance;
    float Physical.ITrainCarDynamicAsset.RearAxleDistance { get => _rearAxleDistance; set => _rearAxleDistance = value; }

    private float _frontHitchDistance;
    float Physical.ITrainCarDynamicAsset.FrontHitchDistance { get => _frontHitchDistance; set => _frontHitchDistance = value; }

    private float _rearHitchDistance;
    float Physical.ITrainCarDynamicAsset.RearHitchDistance { get => _rearHitchDistance; set => _rearHitchDistance = value; }

    private float _axleWidth;
    float Physical.ITrainCarDynamicAsset.AxleWidth { get => _axleWidth; set => _axleWidth = value; }

    private byte _haveSparks;
    byte Physical.ITrainCarDynamicAsset.HaveSparks { get => _haveSparks; set => _haveSparks = value; }

    private byte _destructible;
    byte Physical.ITrainCarDynamicAsset.Destructible { get => _destructible; set => _destructible = value; }

    private AssetId _navigationMeshId;
    AssetId Physical.ITrainCarDynamicAsset.NavigationMeshId { get => _navigationMeshId; set => _navigationMeshId = value; }

    private byte _navigationMeshGroupIndex;
    byte Physical.ITrainCarDynamicAsset.NavigationMeshGroupIndex { get => _navigationMeshGroupIndex; set => _navigationMeshGroupIndex = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.TrainCar"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 7),
    };

    internal static void Read(TrainCarDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.EntityBaseId = v);
        reader.ReadBaseType(asset, static (o, v) => o.Physical.EntityBaseType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EntityLinkCount = v);
        reader.ReadInt16(asset, static (TrainCarDynamicAsset o, BaseAssetFlags v) => o.Physical.EntityBaseFlags = v);
        EntityAssetPrefix.Read(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.ParentCarId = v);
        reader.ReadAssetId(asset, static (o, v) => o.StartSplineId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InitialU = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FrontAxleDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RearAxleDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FrontHitchDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RearHitchDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AxleWidth = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.HaveSparks = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Destructible = v);
        reader.SkipPadding(2); // always zero
        reader.ReadAssetId(asset, static (o, v) => o.Physical.NavigationMeshId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.NavigationMeshGroupIndex = v);
        reader.SkipPadding(3); // always zero
    }

    internal static void Write(TrainCarDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.EntityBaseId);
        writer.Write(asset.Physical.EntityBaseType);
        writer.Write(asset.Physical.EntityLinkCount);
        writer.Write((short)asset.Physical.EntityBaseFlags);
        EntityAssetPrefix.Write(asset, writer, profile);
        writer.Write(asset.ParentCarId);
        writer.Write(asset.StartSplineId);
        writer.Write(asset.Physical.InitialU);
        writer.Write(asset.Physical.FrontAxleDistance);
        writer.Write(asset.Physical.RearAxleDistance);
        writer.Write(asset.Physical.FrontHitchDistance);
        writer.Write(asset.Physical.RearHitchDistance);
        writer.Write(asset.Physical.AxleWidth);
        writer.Write(asset.Physical.HaveSparks);
        writer.Write(asset.Physical.Destructible);
        writer.WriteZeros(2); // padding
        writer.Write(asset.Physical.NavigationMeshId);
        writer.Write(asset.Physical.NavigationMeshGroupIndex);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TrainCarDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ITrainCarDynamicAsset : IDynamicAsset, IEntity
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

        /// <summary>Unknown. Named <c>initial_u</c> in the game's source.</summary>
        float InitialU { get; set; }

        /// <summary>Unknown. Named <c>front_axle_dist</c> in the game's source.</summary>
        float FrontAxleDistance { get; set; }

        /// <summary>Unknown. Named <c>rear_axle_dist</c> in the game's source.</summary>
        float RearAxleDistance { get; set; }

        /// <summary>Unknown. Named <c>front_hitch_dist</c> in the game's source.</summary>
        float FrontHitchDistance { get; set; }

        /// <summary>Unknown. Named <c>rear_hitch_dist</c> in the game's source.</summary>
        float RearHitchDistance { get; set; }

        /// <summary>Unknown. Named <c>axle_width</c> in the game's source.</summary>
        float AxleWidth { get; set; }

        /// <summary>Unknown. Named <c>have_sparks</c> in the game's source.</summary>
        byte HaveSparks { get; set; }

        /// <summary>Unknown. Named <c>destructible</c> in the game's source.</summary>
        byte Destructible { get; set; }

        /// <summary>Unknown. Named <c>nav_mesh</c> in the game's source.</summary>
        AssetId NavigationMeshId { get; set; }

        /// <summary>Unknown. Named <c>nav_mesh_group_index</c> in the game's source.</summary>
        byte NavigationMeshGroupIndex { get; set; }
    }
}
