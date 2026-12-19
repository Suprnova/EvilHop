using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a flame emitter.
/// </summary>
/// <remarks>
/// <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store version 4, and <see cref="GameVersion.ROTU"/>
/// and <see cref="GameVersion.Ratatouille"/> version 5, which adds
/// <see cref="Physical.IFlameEmitterDynamicAsset.DamageBoxHeightRatio"/> and <see cref="DriverId"/>. A new instance is
/// version 4: set <see cref="Physical.IDynamicAsset.Version"/> to 5 for ROTU and Ratatouille.
/// </remarks>
public sealed class FlameEmitterDynamicAsset()
    : DynamicAsset(DynamicKind.FlameEmitter, version: 4), Physical.IFlameEmitterDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the emitter plays, if any.</summary>
    /// <remarks>
    /// Only present in version 5, which <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store,
    /// and in <see cref="GameVersion.Incredibles"/> builds whose <see cref="FormatProfile.FlameEmitterHasSound"/> is
    /// <see langword="true"/>.
    /// </remarks>
    public AssetId SoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity that carries the emitter, if any.</summary>
    /// <remarks>Only present in version 5, which <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store.</remarks>
    public AssetId DriverId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IFlameEmitterDynamicAsset Physical => this;

    private uint _emitterFlags;
    uint Physical.IFlameEmitterDynamicAsset.EmitterFlags { get => _emitterFlags; set => _emitterFlags = value; }

    private Vector3 _location;
    Vector3 Physical.IFlameEmitterDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _direction;
    Vector3 Physical.IFlameEmitterDynamicAsset.Direction { get => _direction; set => _direction = value; }

    private Vector3 _scale;
    Vector3 Physical.IFlameEmitterDynamicAsset.Scale { get => _scale; set => _scale = value; }

    private float _heatRandom;
    float Physical.IFlameEmitterDynamicAsset.HeatRandom { get => _heatRandom; set => _heatRandom = value; }

    private float _damage;
    float Physical.IFlameEmitterDynamicAsset.Damage { get => _damage; set => _damage = value; }

    private float _damageBoxHeightRatio;
    float Physical.IFlameEmitterDynamicAsset.DamageBoxHeightRatio { get => _damageBoxHeightRatio; set => _damageBoxHeightRatio = value; }

    private float _knockback;
    float Physical.IFlameEmitterDynamicAsset.Knockback { get => _knockback; set => _knockback = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.FlameEmitter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 4),
        (GameVersion.Incredibles, 4),
        (GameVersion.ROTU, 5),
        (GameVersion.Ratatouille, 5),
    };

    /// <summary>Whether <paramref name="version"/> lays the emitter out as ROTU and Ratatouille do.</summary>
    private static bool IsRevised(short version) => version >= 5;

    /// <summary>Whether an emitter of <paramref name="version"/> stores <see cref="SoundId"/> under <paramref name="profile"/>.</summary>
    private static bool HasSound(short version, FormatProfile profile) =>
        IsRevised(version) || (profile.Game == GameVersion.Incredibles && profile.FlameEmitterHasSound);

    internal static void Read(FlameEmitterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        short version = asset.Physical.Version;
        reader.ReadUInt32(asset, static (o, v) => o.Physical.EmitterFlags = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Direction = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Scale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.HeatRandom = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Damage = v);
        if (IsRevised(version))
            reader.ReadSingle(asset, static (o, v) => o.Physical.DamageBoxHeightRatio = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Knockback = v);
        if (HasSound(version, profile))
            reader.ReadAssetId(asset, static (o, v) => o.SoundId = v);
        if (IsRevised(version))
            reader.ReadAssetId(asset, static (o, v) => o.DriverId = v);
    }

    internal static void Write(FlameEmitterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        short version = asset.Physical.Version;
        writer.Write(asset.Physical.EmitterFlags);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Direction);
        writer.Write(asset.Physical.Scale);
        writer.Write(asset.Physical.HeatRandom);
        writer.Write(asset.Physical.Damage);
        if (IsRevised(version))
            writer.Write(asset.Physical.DamageBoxHeightRatio);
        writer.Write(asset.Physical.Knockback);
        if (HasSound(version, profile))
            writer.Write(asset.SoundId);
        if (IsRevised(version))
            writer.Write(asset.DriverId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="FlameEmitterDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IFlameEmitterDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint EmitterFlags { get; set; }

        /// <summary>Unknown. Named <c>loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>dir</c> in the game's source.</summary>
        Vector3 Direction { get; set; }

        /// <summary>Unknown. Named <c>scale</c> in the game's source.</summary>
        Vector3 Scale { get; set; }

        /// <summary>Unknown. Named <c>heat_random</c> in the game's source.</summary>
        float HeatRandom { get; set; }

        /// <summary>Unknown. Named <c>damage</c> in the game's source.</summary>
        float Damage { get; set; }

        /// <summary>Unknown. Named <c>damageBoxHeightRatio</c> in the game's source.</summary>
        /// <remarks>Only present in version 5, which <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store.</remarks>
        float DamageBoxHeightRatio { get; set; }

        /// <summary>Unknown. Named <c>knockback</c> in the game's source.</summary>
        float Knockback { get; set; }
    }
}
