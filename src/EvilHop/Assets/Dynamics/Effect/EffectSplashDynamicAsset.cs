using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes a timed splash at a place, with a sound.
/// </summary>
public sealed class EffectSplashDynamicAsset()
    : DynamicAsset(DynamicKind.EffectSplash, version: 2), Physical.IEffectSplashDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the splash plays.</summary>
    public AssetId SoundGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectSplashDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IEffectSplashDynamicAsset.Position { get => _position; set => _position = value; }

    private uint _motionType;
    uint Physical.IEffectSplashDynamicAsset.MotionType { get => _motionType; set => _motionType = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectSplash"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
    };

    internal static void Read(EffectSplashDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.MotionType = v);
        reader.ReadAssetId(asset, static (o, v) => o.SoundGroupId = v);
    }

    internal static void Write(EffectSplashDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.MotionType);
        writer.Write(asset.SoundGroupId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectSplashDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectSplashDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>motion_type</c> in the game's source.</summary>
        uint MotionType { get; set; }
    }
}
