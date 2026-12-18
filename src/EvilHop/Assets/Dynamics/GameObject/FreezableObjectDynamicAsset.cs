using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an object that can be frozen.
/// </summary>
public sealed class FreezableObjectDynamicAsset()
    : DynamicAsset(DynamicKind.FreezableObject, version: 4), IHasModel, Physical.IFreezableObjectDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Shrapnel"/> the object uses, if any.</summary>
    public AssetId ShrapnelId { get; set; }

    /// <summary>The <see cref="AssetId"/> of a <see cref="AssetType.Group"/> the object targets when killed, if any.</summary>
    /// TODO: the name is IndustrialPark's (KilledTarget); validate against the game.
    public AssetId KilledTargetId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Platform"/> that drives the object, if any.</summary>
    /// TODO: the name is IndustrialPark's (Driver); validate against the game.
    public AssetId DriverId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IFreezableObjectDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IFreezableObjectDynamicAsset.Position { get => _position; set => _position = value; }

    private AssetId _modelId;
    AssetId Physical.IFreezableObjectDynamicAsset.ModelId { get => _modelId; set => _modelId = value; }

    private uint _freezeFlags;
    uint Physical.IFreezableObjectDynamicAsset.FreezeFlags { get => _freezeFlags; set => _freezeFlags = value; }

    private float _timeToFreeze;
    float Physical.IFreezableObjectDynamicAsset.TimeToFreeze { get => _timeToFreeze; set => _timeToFreeze = value; }

    private float _iceScaleMin;
    float Physical.IFreezableObjectDynamicAsset.IceScaleMin { get => _iceScaleMin; set => _iceScaleMin = value; }

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.FreezableObject"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 4),
    };

    internal static void Read(FreezableObjectDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ModelId = v);
        reader.ReadAssetId(asset, static (o, v) => o.ShrapnelId = v);
        reader.ReadAssetId(asset, static (o, v) => o.KilledTargetId = v);
        reader.ReadAssetId(asset, static (o, v) => o.DriverId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.FreezeFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TimeToFreeze = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.IceScaleMin = v);
    }

    internal static void Write(FreezableObjectDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.ModelId);
        writer.Write(asset.ShrapnelId);
        writer.Write(asset.KilledTargetId);
        writer.Write(asset.DriverId);
        writer.Write(asset.Physical.FreezeFlags);
        writer.Write(asset.Physical.TimeToFreeze);
        writer.Write(asset.Physical.IceScaleMin);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="FreezableObjectDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IFreezableObjectDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the object's position; validate against the game.
        Vector3 Position { get; set; }

        /// <summary>The <see cref="AssetId"/> of the object's <see cref="AssetType.Model"/>.</summary>
        AssetId ModelId { get; set; }

        /// <summary>Unknown.</summary>
        uint FreezeFlags { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it TimeToFreeze; validate against the game.
        float TimeToFreeze { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it IceScaleMin; validate against the game.
        float IceScaleMin { get; set; }
    }
}
