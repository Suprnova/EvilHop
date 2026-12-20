using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that marks a place NPCs take cover.
/// </summary>
public sealed class NPCCoverPointDynamicAsset()
    : DynamicAsset(DynamicKind.NPCCoverPoint, version: 1), Physical.INPCCoverPointDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SimpleObject"/> the cover point uses, if any.</summary>
    public AssetId ObjectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.INPCCoverPointDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.INPCCoverPointDynamicAsset.Location { get => _location; set => _location = value; }

    private float _directionYaw;
    float Physical.INPCCoverPointDynamicAsset.DirectionYaw { get => _directionYaw; set => _directionYaw = value; }

    private float _directionPitch;
    float Physical.INPCCoverPointDynamicAsset.DirectionPitch { get => _directionPitch; set => _directionPitch = value; }

    private float _directionRoll;
    float Physical.INPCCoverPointDynamicAsset.DirectionRoll { get => _directionRoll; set => _directionRoll = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.NPCCoverPoint"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(NPCCoverPointDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DirectionYaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DirectionPitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DirectionRoll = v);
        reader.ReadAssetId(asset, static (o, v) => o.ObjectId = v);
    }

    internal static void Write(NPCCoverPointDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.DirectionYaw);
        writer.Write(asset.Physical.DirectionPitch);
        writer.Write(asset.Physical.DirectionRoll);
        writer.Write(asset.ObjectId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="NPCCoverPointDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface INPCCoverPointDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>location</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>directionYaw</c> in the game's source.</summary>
        float DirectionYaw { get; set; }

        /// <summary>Unknown. Named <c>directionPitch</c> in the game's source.</summary>
        float DirectionPitch { get; set; }

        /// <summary>Unknown. Named <c>directionRoll</c> in the game's source.</summary>
        float DirectionRoll { get; set; }
    }
}
