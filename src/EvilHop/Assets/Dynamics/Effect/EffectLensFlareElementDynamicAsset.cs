using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that draws one textured element of a lens flare.
/// </summary>
public sealed class EffectLensFlareElementDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLensFlareElement, version: 3), Physical.IEffectLensFlareElementDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> the element draws.</summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLensFlareElementDynamicAsset Physical => this;

    private float _position;
    float Physical.IEffectLensFlareElementDynamicAsset.Position { get => _position; set => _position = value; }

    private float _width;
    float Physical.IEffectLensFlareElementDynamicAsset.Width { get => _width; set => _width = value; }

    private float _height;
    float Physical.IEffectLensFlareElementDynamicAsset.Height { get => _height; set => _height = value; }

    private float _u0;
    float Physical.IEffectLensFlareElementDynamicAsset.U0 { get => _u0; set => _u0 = value; }

    private float _v0;
    float Physical.IEffectLensFlareElementDynamicAsset.V0 { get => _v0; set => _v0 = value; }

    private float _u1;
    float Physical.IEffectLensFlareElementDynamicAsset.U1 { get => _u1; set => _u1 = value; }

    private float _v1;
    float Physical.IEffectLensFlareElementDynamicAsset.V1 { get => _v1; set => _v1 = value; }

    private Rgba _color;
    Rgba Physical.IEffectLensFlareElementDynamicAsset.Color { get => _color; set => _color = value; }

    private uint _mode;
    uint Physical.IEffectLensFlareElementDynamicAsset.Mode { get => _mode; set => _mode = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLensFlareElement"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 3),
    };

    internal static void Read(EffectLensFlareElementDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.SkipRuntime(4, "texture"); // RwTexture*
        reader.ReadSingle(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Width = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Height = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.U0 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.V0 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.U1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.V1 = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Mode = v);
    }

    internal static void Write(EffectLensFlareElementDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.TextureId);
        writer.Write(0u); // runtime-resolved
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Width);
        writer.Write(asset.Physical.Height);
        writer.Write(asset.Physical.U0);
        writer.Write(asset.Physical.V0);
        writer.Write(asset.Physical.U1);
        writer.Write(asset.Physical.V1);
        writer.WriteRgba32(asset.Physical.Color);
        writer.Write(asset.Physical.Mode);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLensFlareElementDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLensFlareElementDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        float Position { get; set; }

        /// <summary>Unknown. Named <c>width</c> in the game's source.</summary>
        float Width { get; set; }

        /// <summary>Unknown. Named <c>height</c> in the game's source.</summary>
        float Height { get; set; }

        /// <summary>Unknown. Named <c>uv[0][0]</c> in the game's source.</summary>
        float U0 { get; set; }

        /// <summary>Unknown. Named <c>uv[0][1]</c> in the game's source.</summary>
        float V0 { get; set; }

        /// <summary>Unknown. Named <c>uv[1][0]</c> in the game's source.</summary>
        float U1 { get; set; }

        /// <summary>Unknown. Named <c>uv[1][1]</c> in the game's source.</summary>
        float V1 { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>mode</c> in the game's source.</summary>
        uint Mode { get; set; }
    }
}
