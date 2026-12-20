using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that slows the game's time.
/// </summary>
public sealed class BulletTimeDynamicAsset()
    : DynamicAsset(DynamicKind.BulletTime, version: 1), Physical.IBulletTimeDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBulletTimeDynamicAsset Physical => this;

    private float _frequency;
    float Physical.IBulletTimeDynamicAsset.Frequency { get => _frequency; set => _frequency = value; }

    private float _fadeOut;
    float Physical.IBulletTimeDynamicAsset.FadeOut { get => _fadeOut; set => _fadeOut = value; }

    private float _originalTimer;
    float Physical.IBulletTimeDynamicAsset.OriginalTimer { get => _originalTimer; set => _originalTimer = value; }

    private float _originalScale;
    float Physical.IBulletTimeDynamicAsset.OriginalScale { get => _originalScale; set => _originalScale = value; }

    private byte _globalFlag;
    byte Physical.IBulletTimeDynamicAsset.GlobalFlag { get => _globalFlag; set => _globalFlag = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BulletTime"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(BulletTimeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.Frequency = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeOut = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OriginalTimer = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OriginalScale = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.GlobalFlag = v);
        reader.SkipPadding(3); // always zero
    }

    internal static void Write(BulletTimeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Frequency);
        writer.Write(asset.Physical.FadeOut);
        writer.Write(asset.Physical.OriginalTimer);
        writer.Write(asset.Physical.OriginalScale);
        writer.Write(asset.Physical.GlobalFlag);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BulletTimeDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IBulletTimeDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>frequency</c> in the game's source.</summary>
        float Frequency { get; set; }

        /// <summary>Unknown. Named <c>fadeout</c> in the game's source.</summary>
        float FadeOut { get; set; }

        /// <summary>Unknown. Named <c>originaltimer</c> in the game's source.</summary>
        float OriginalTimer { get; set; }

        /// <summary>Unknown. Named <c>originalscale</c> in the game's source.</summary>
        float OriginalScale { get; set; }

        /// <summary>Unknown. Named <c>global</c> in the game's source.</summary>
        byte GlobalFlag { get; set; }
    }
}
