using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that launches the player from an object toward a target.
/// </summary>
public sealed class InteractionLaunchDynamicAsset()
    : DynamicAsset(DynamicKind.InteractionLaunch, version: 2), Physical.IInteractionLaunchDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SimpleObject"/> the player launches from.</summary>
    public AssetId LaunchObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the player is launched to.</summary>
    public AssetId TargetId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IInteractionLaunchDynamicAsset Physical => this;

    private uint _launchType;
    uint Physical.IInteractionLaunchDynamicAsset.LaunchType { get => _launchType; set => _launchType = value; }

    private float _gravity;
    float Physical.IInteractionLaunchDynamicAsset.Gravity { get => _gravity; set => _gravity = value; }

    private float _height;
    float Physical.IInteractionLaunchDynamicAsset.Height { get => _height; set => _height = value; }

    private uint _leavesBone;
    uint Physical.IInteractionLaunchDynamicAsset.LeavesBone { get => _leavesBone; set => _leavesBone = value; }

    private uint _launchFlags;
    uint Physical.IInteractionLaunchDynamicAsset.LaunchFlags { get => _launchFlags; set => _launchFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InteractionLaunch"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
    };

    internal static void Read(InteractionLaunchDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LaunchType = v);
        reader.ReadAssetId(asset, static (o, v) => o.LaunchObjectId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Gravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Height = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LeavesBone = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LaunchFlags = v);
    }

    internal static void Write(InteractionLaunchDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.LaunchType);
        writer.Write(asset.LaunchObjectId);
        writer.Write(asset.TargetId);
        writer.Write(asset.Physical.Gravity);
        writer.Write(asset.Physical.Height);
        writer.Write(asset.Physical.LeavesBone);
        writer.Write(asset.Physical.LaunchFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="InteractionLaunchDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IInteractionLaunchDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>launchType</c> in the game's source.</summary>
        uint LaunchType { get; set; }

        /// <summary>Unknown. Named <c>gravity</c> in the game's source.</summary>
        float Gravity { get; set; }

        /// <summary>Unknown. Named <c>height</c> in the game's source.</summary>
        float Height { get; set; }

        /// <summary>Unknown. Named <c>leaves_bone</c> in the game's source.</summary>
        uint LeavesBone { get; set; }

        /// <summary>Unknown. Named <c>launchFlags</c> in the game's source.</summary>
        uint LaunchFlags { get; set; }
    }
}
