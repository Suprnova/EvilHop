using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a pickup.
/// </summary>
public sealed class INPickupDynamicAsset() : DynamicAsset(DynamicKind.INPickup, version: 1), Physical.IINPickupDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IINPickupDynamicAsset Physical => this;

    private uint _typeHash;
    uint Physical.IINPickupDynamicAsset.TypeHash { get => _typeHash; set => _typeHash = value; }

    private Vector3 _position;
    Vector3 Physical.IINPickupDynamicAsset.Position { get => _position; set => _position = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.INPickup"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(INPickupDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TypeHash = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
    }

    internal static void Write(INPickupDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.TypeHash);
        writer.Write(asset.Physical.Position);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="INPickupDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IINPickupDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>typeHash</c> in the game's source.</summary>
        uint TypeHash { get; set; }

        /// <summary>Unknown. Named <c>pos</c> in the game's source.</summary>
        Vector3 Position { get; set; }
    }
}
