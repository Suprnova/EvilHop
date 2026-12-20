using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets the texture of the marks bullets leave.
/// </summary>
public sealed class BulletMarkDynamicAsset()
    : DynamicAsset(DynamicKind.BulletMark, version: 1), Physical.IBulletMarkDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> the mark draws.</summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBulletMarkDynamicAsset Physical => this;

    private float _size;
    float Physical.IBulletMarkDynamicAsset.Size { get => _size; set => _size = value; }

    private float _lifetime;
    float Physical.IBulletMarkDynamicAsset.Lifetime { get => _lifetime; set => _lifetime = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BulletMark"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(BulletMarkDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Size = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Lifetime = v);
    }

    internal static void Write(BulletMarkDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.TextureId);
        writer.Write(asset.Physical.Size);
        writer.Write(asset.Physical.Lifetime);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BulletMarkDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IBulletMarkDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>size</c> in the game's source.</summary>
        float Size { get; set; }

        /// <summary>Unknown. Named <c>lifetime</c> in the game's source.</summary>
        float Lifetime { get; set; }
    }
}
