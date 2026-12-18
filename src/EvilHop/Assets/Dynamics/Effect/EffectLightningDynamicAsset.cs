using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a lightning effect.
/// </summary>
public sealed class EffectLightningDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLightning, version: 2), Physical.IEffectLightningDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the bolt's main <see cref="AssetType.Texture"/>.</summary>
    public AssetId MainTextureId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the bolt's branch <see cref="AssetType.Texture"/>.</summary>
    public AssetId BranchTextureId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the bolt's <see cref="AssetType.SoundGroup"/>, if any.</summary>
    public AssetId SoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the first <see cref="AssetType.SoundGroup"/> played on a hit, if any.</summary>
    public AssetId SoundHit1Id { get; set; }

    /// <summary>The <see cref="AssetId"/> of the second <see cref="AssetType.SoundGroup"/> played on a hit, if any.</summary>
    public AssetId SoundHit2Id { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity the bolt's start follows, if any.</summary>
    public AssetId FollowStartId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity the bolt's end follows, if any.</summary>
    public AssetId FollowEndId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLightningDynamicAsset Physical => this;

    private Vector3 _startPosition;
    Vector3 Physical.IEffectLightningDynamicAsset.StartPosition { get => _startPosition; set => _startPosition = value; }

    private Vector3 _endPosition;
    Vector3 Physical.IEffectLightningDynamicAsset.EndPosition { get => _endPosition; set => _endPosition = value; }

    private Rgba _color;
    Rgba Physical.IEffectLightningDynamicAsset.Color { get => _color; set => _color = value; }

    private float _thickness;
    float Physical.IEffectLightningDynamicAsset.Thickness { get => _thickness; set => _thickness = value; }

    private float _branchSpeed;
    float Physical.IEffectLightningDynamicAsset.BranchSpeed { get => _branchSpeed; set => _branchSpeed = value; }

    private int _damage;
    int Physical.IEffectLightningDynamicAsset.Damage { get => _damage; set => _damage = value; }

    private float _knockBackSpeed;
    float Physical.IEffectLightningDynamicAsset.KnockBackSpeed { get => _knockBackSpeed; set => _knockBackSpeed = value; }

    private uint _collisionEnabled;
    uint Physical.IEffectLightningDynamicAsset.CollisionEnabled { get => _collisionEnabled; set => _collisionEnabled = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLightning"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
        (GameVersion.Incredibles, 2),
        (GameVersion.ROTU, 2),
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(EffectLightningDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.StartPosition = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.EndPosition = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Thickness = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.BranchSpeed = v);
        reader.ReadAssetId(asset, static (o, v) => o.MainTextureId = v);
        reader.ReadAssetId(asset, static (o, v) => o.BranchTextureId = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.Damage = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.KnockBackSpeed = v);
        reader.ReadAssetId(asset, static (o, v) => o.SoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.SoundHit1Id = v);
        reader.ReadAssetId(asset, static (o, v) => o.SoundHit2Id = v);
        reader.ReadAssetId(asset, static (o, v) => o.FollowStartId = v);
        reader.ReadAssetId(asset, static (o, v) => o.FollowEndId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.CollisionEnabled = v);
    }

    internal static void Write(EffectLightningDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.StartPosition);
        writer.Write(asset.Physical.EndPosition);
        writer.WriteRgba32(asset.Physical.Color);
        writer.Write(asset.Physical.Thickness);
        writer.Write(asset.Physical.BranchSpeed);
        writer.Write(asset.MainTextureId);
        writer.Write(asset.BranchTextureId);
        writer.Write(asset.Physical.Damage);
        writer.Write(asset.Physical.KnockBackSpeed);
        writer.Write(asset.SoundId);
        writer.Write(asset.SoundHit1Id);
        writer.Write(asset.SoundHit2Id);
        writer.Write(asset.FollowStartId);
        writer.Write(asset.FollowEndId);
        writer.Write(asset.Physical.CollisionEnabled);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLightningDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLightningDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>start</c> in the game's source.</summary>
        Vector3 StartPosition { get; set; }

        /// <summary>Unknown. Named <c>end</c> in the game's source.</summary>
        Vector3 EndPosition { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>thickness</c> in the game's source.</summary>
        float Thickness { get; set; }

        /// <summary>Unknown. Named <c>branchSpeed</c> in the game's source.</summary>
        float BranchSpeed { get; set; }

        /// <summary>Unknown. Named <c>damage</c> in the game's source.</summary>
        int Damage { get; set; }

        /// <summary>Unknown. Named <c>knockBackSpeed</c> in the game's source.</summary>
        float KnockBackSpeed { get; set; }

        /// <summary>Unknown. Named <c>collisionEnabled</c> in the game's source.</summary>
        uint CollisionEnabled { get; set; }
    }
}
