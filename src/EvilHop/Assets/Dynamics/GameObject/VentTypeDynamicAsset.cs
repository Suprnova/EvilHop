using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets the particles and sounds a <see cref="VentDynamicAsset"/> uses in each of
/// its states.
/// </summary>
public sealed class VentTypeDynamicAsset() : DynamicAsset(DynamicKind.VentType, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ParticleEmitter"/> the vent uses while idle.</summary>
    public AssetId IdleEmitterId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the vent plays while idle, if any.</summary>
    public AssetId IdleSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ParticleEmitter"/> the vent uses as a warning.</summary>
    public AssetId WarnEmitterId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the vent plays as a warning, if any.</summary>
    public AssetId WarnSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ParticleEmitter"/> the vent uses while it damages.</summary>
    public AssetId DamageEmitterId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the vent plays while it damages, if any.</summary>
    public AssetId DamageSoundId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.VentType"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(VentTypeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.IdleEmitterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.IdleSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.WarnEmitterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.WarnSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.DamageEmitterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.DamageSoundId = v);
    }

    internal static void Write(VentTypeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.IdleEmitterId);
        writer.Write(asset.IdleSoundId);
        writer.Write(asset.WarnEmitterId);
        writer.Write(asset.WarnSoundId);
        writer.Write(asset.DamageEmitterId);
        writer.Write(asset.DamageSoundId);
    }
}
