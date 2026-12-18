using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a vent.
/// </summary>
public sealed class VentDynamicAsset() : DynamicAsset(DynamicKind.Vent, version: 1), Physical.IVentDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="DynamicKind.VentType"/> dynamic the vent is one of.</summary>
    public AssetId VentTypeId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IVentDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.IVentDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _direction;
    Vector3 Physical.IVentDynamicAsset.Direction { get => _direction; set => _direction = value; }

    private Vector3 _lowerLeft;
    Vector3 Physical.IVentDynamicAsset.LowerLeft { get => _lowerLeft; set => _lowerLeft = value; }

    private Vector3 _upperRight;
    Vector3 Physical.IVentDynamicAsset.UpperRight { get => _upperRight; set => _upperRight = value; }

    private float _boulderInfluence;
    float Physical.IVentDynamicAsset.BoulderInfluence { get => _boulderInfluence; set => _boulderInfluence = value; }

    private uint _ventFlags;
    uint Physical.IVentDynamicAsset.VentFlags { get => _ventFlags; set => _ventFlags = value; }

    private float _idleTime;
    float Physical.IVentDynamicAsset.IdleTime { get => _idleTime; set => _idleTime = value; }

    private float _warnTime;
    float Physical.IVentDynamicAsset.WarnTime { get => _warnTime; set => _warnTime = value; }

    private float _damageTime;
    float Physical.IVentDynamicAsset.DamageTime { get => _damageTime; set => _damageTime = value; }

    private int _damagePoints;
    int Physical.IVentDynamicAsset.DamagePoints { get => _damagePoints; set => _damagePoints = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Vent"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    /// <summary>Whether <paramref name="profile"/>'s game stores <see cref="Physical.IVentDynamicAsset.DamagePoints"/>.</summary>
    private static bool HasDamagePoints(FormatProfile profile) => profile.Game is GameVersion.ROTU or GameVersion.Ratatouille;

    internal static void Read(VentDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.VentTypeId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Direction = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.LowerLeft = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.UpperRight = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.BoulderInfluence = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.VentFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.IdleTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WarnTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DamageTime = v);
        if (HasDamagePoints(profile))
            reader.ReadInt32(asset, static (o, v) => o.Physical.DamagePoints = v);
    }

    internal static void Write(VentDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.VentTypeId);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Direction);
        writer.Write(asset.Physical.LowerLeft);
        writer.Write(asset.Physical.UpperRight);
        writer.Write(asset.Physical.BoulderInfluence);
        writer.Write(asset.Physical.VentFlags);
        writer.Write(asset.Physical.IdleTime);
        writer.Write(asset.Physical.WarnTime);
        writer.Write(asset.Physical.DamageTime);
        if (HasDamagePoints(profile))
            writer.Write(asset.Physical.DamagePoints);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="VentDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IVentDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>dir</c> in the game's source.</summary>
        Vector3 Direction { get; set; }

        /// <summary>Unknown. Named <c>lowerLeftX</c>, <c>lowerLeftY</c> and <c>lowerLeftZ</c> in the game's source.</summary>
        Vector3 LowerLeft { get; set; }

        /// <summary>Unknown. Named <c>upperRight</c> in the game's source.</summary>
        Vector3 UpperRight { get; set; }

        /// <summary>Unknown. Named <c>boulderInfluence</c> in the game's source.</summary>
        float BoulderInfluence { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint VentFlags { get; set; }

        /// <summary>Unknown. Named <c>idleTime</c> in the game's source.</summary>
        float IdleTime { get; set; }

        /// <summary>Unknown. Named <c>warnTime</c> in the game's source.</summary>
        float WarnTime { get; set; }

        /// <summary>Unknown. Named <c>damageTime</c> in the game's source.</summary>
        float DamageTime { get; set; }

        /// <summary>Unknown.</summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.
        /// </remarks>
        /// TODO: IndustrialPark names it DamagePoints; validate against the game.
        int DamagePoints { get; set; }
    }
}
