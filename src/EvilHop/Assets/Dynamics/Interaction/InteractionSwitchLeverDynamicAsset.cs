using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a switch lever.
/// </summary>
public sealed class InteractionSwitchLeverDynamicAsset()
    : DynamicAsset(DynamicKind.InteractionSwitchLever, version: 2), IHasModel, Physical.IInteractionSwitchLeverDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Trigger"/> the lever uses.</summary>
    public AssetId TriggerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of a dynamic the lever uses as its light, if any.</summary>
    /// TODO: the name is IndustrialPark's (Light); validate against the game.
    public AssetId LightId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the sparks the lever shows when switched off, if any.</summary>
    /// TODO: the name is IndustrialPark's (SparkOff); validate against the game.
    public AssetId SparkOffId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the sparks the lever shows when switched on, if any.</summary>
    /// TODO: the name is IndustrialPark's (SparkOn); validate against the game.
    public AssetId SparkOnId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IInteractionSwitchLeverDynamicAsset Physical => this;

    private byte _initiallyActive;
    byte Physical.IInteractionSwitchLeverDynamicAsset.InitiallyActive { get => _initiallyActive; set => _initiallyActive = value; }

    private Vector3 _position;
    Vector3 Physical.IInteractionSwitchLeverDynamicAsset.Position { get => _position; set => _position = value; }

    private float _yaw;
    float Physical.IInteractionSwitchLeverDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private AssetId _modelId;
    AssetId Physical.IInteractionSwitchLeverDynamicAsset.ModelId { get => _modelId; set => _modelId = value; }

    private uint _offIdleAnimation;
    uint Physical.IInteractionSwitchLeverDynamicAsset.OffIdleAnimation { get => _offIdleAnimation; set => _offIdleAnimation = value; }

    private uint _onIdleAnimation;
    uint Physical.IInteractionSwitchLeverDynamicAsset.OnIdleAnimation { get => _onIdleAnimation; set => _onIdleAnimation = value; }

    private uint _switchOffAnimation;
    uint Physical.IInteractionSwitchLeverDynamicAsset.SwitchOffAnimation { get => _switchOffAnimation; set => _switchOffAnimation = value; }

    private uint _switchOnAnimation;
    uint Physical.IInteractionSwitchLeverDynamicAsset.SwitchOnAnimation { get => _switchOnAnimation; set => _switchOnAnimation = value; }

    private byte _initiallyOn;
    byte Physical.IInteractionSwitchLeverDynamicAsset.InitiallyOn { get => _initiallyOn; set => _initiallyOn = value; }

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InteractionSwitchLever"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 2),
    };

    internal static void Read(InteractionSwitchLeverDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.TriggerId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.InitiallyActive = v);
        reader.SkipPadding(3);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ModelId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.OffIdleAnimation = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.OnIdleAnimation = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SwitchOffAnimation = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SwitchOnAnimation = v);
        reader.ReadAssetId(asset, static (o, v) => o.LightId = v);
        reader.ReadAssetId(asset, static (o, v) => o.SparkOffId = v);
        reader.ReadAssetId(asset, static (o, v) => o.SparkOnId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.InitiallyOn = v);
        reader.SkipPadding(3);
    }

    internal static void Write(InteractionSwitchLeverDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.TriggerId);
        writer.Write(asset.Physical.InitiallyActive);
        writer.Write((byte)0); // padding
        writer.Write((short)0);
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.ModelId);
        writer.Write(asset.Physical.OffIdleAnimation);
        writer.Write(asset.Physical.OnIdleAnimation);
        writer.Write(asset.Physical.SwitchOffAnimation);
        writer.Write(asset.Physical.SwitchOnAnimation);
        writer.Write(asset.LightId);
        writer.Write(asset.SparkOffId);
        writer.Write(asset.SparkOnId);
        writer.Write(asset.Physical.InitiallyOn);
        writer.Write((byte)0); // padding
        writer.Write((short)0);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="InteractionSwitchLeverDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IInteractionSwitchLeverDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it initiallyActive; validate against the game.
        byte InitiallyActive { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the lever's position; validate against the game.
        Vector3 Position { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the lever's yaw; validate against the game.
        float Yaw { get; set; }

        /// <summary>The <see cref="AssetId"/> of the lever's <see cref="AssetType.Model"/>.</summary>
        AssetId ModelId { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it OffIdleAnimation; validate against the game.
        uint OffIdleAnimation { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it OnIdleAnimation; validate against the game.
        uint OnIdleAnimation { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it SwitchOffAnimation; validate against the game.
        uint SwitchOffAnimation { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it SwitchOnAnimation; validate against the game.
        uint SwitchOnAnimation { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it initiallyOn; validate against the game.
        byte InitiallyOn { get; set; }
    }
}
