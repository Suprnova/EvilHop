using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that marks where the player drops to from a bungee.
/// </summary>
public sealed class BungeeDropDynamicAsset()
    : DynamicAsset(DynamicKind.BungeeDrop, version: 2), Physical.IBungeeDropDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the player drops to.</summary>
    public AssetId MarkerId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBungeeDropDynamicAsset Physical => this;

    private uint _setViewAngle;
    uint Physical.IBungeeDropDynamicAsset.SetViewAngle { get => _setViewAngle; set => _setViewAngle = value; }

    private float _viewAngle;
    float Physical.IBungeeDropDynamicAsset.ViewAngle { get => _viewAngle; set => _viewAngle = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BungeeDrop"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 2),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(BungeeDropDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.MarkerId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SetViewAngle = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ViewAngle = v);
    }

    internal static void Write(BungeeDropDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.MarkerId);
        writer.Write(asset.Physical.SetViewAngle);
        writer.Write(asset.Physical.ViewAngle);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BungeeDropDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IBungeeDropDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>set_view_angle</c> in the game's source.</summary>
        uint SetViewAngle { get; set; }

        /// <summary>Unknown. Named <c>view_angle</c> in the game's source.</summary>
        float ViewAngle { get; set; }
    }
}
