using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that grows grass, placing copies of a model over a grass mesh.
/// </summary>
public sealed class EffectGrassDynamicAsset()
    : DynamicAsset(DynamicKind.EffectGrass, version: 2), Physical.IEffectGrassDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.GrassMesh"/> the grass grows over.</summary>
    public AssetId MeshId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Model"/> placed as grass.</summary>
    public AssetId ModelId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectGrassDynamicAsset Physical => this;

    private byte _orient;
    byte Physical.IEffectGrassDynamicAsset.Orient { get => _orient; set => _orient = value; }

    private ushort _grassFlags;
    ushort Physical.IEffectGrassDynamicAsset.GrassFlags { get => _grassFlags; set => _grassFlags = value; }

    private float _widthScale;
    float Physical.IEffectGrassDynamicAsset.WidthScale { get => _widthScale; set => _widthScale = value; }

    private float _heightScale;
    float Physical.IEffectGrassDynamicAsset.HeightScale { get => _heightScale; set => _heightScale = value; }

    private float _densityScale;
    float Physical.IEffectGrassDynamicAsset.DensityScale { get => _densityScale; set => _densityScale = value; }

    private float _widthMin;
    float Physical.IEffectGrassDynamicAsset.WidthMin { get => _widthMin; set => _widthMin = value; }

    private float _heightMin;
    float Physical.IEffectGrassDynamicAsset.HeightMin { get => _heightMin; set => _heightMin = value; }

    private float _animate;
    float Physical.IEffectGrassDynamicAsset.Animate { get => _animate; set => _animate = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectGrass"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
    };

    internal static void Read(EffectGrassDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadByte(asset, static (o, v) => o.Physical.Orient = v);
        reader.SkipPadding(1); // always zero
        reader.ReadUInt16(asset, static (o, v) => o.Physical.GrassFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.MeshId = v);
        reader.ReadAssetId(asset, static (o, v) => o.ModelId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WidthScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.HeightScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DensityScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WidthMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.HeightMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Animate = v);
    }

    internal static void Write(EffectGrassDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Orient);
        writer.WriteZeros(1); // padding
        writer.Write(asset.Physical.GrassFlags);
        writer.Write(asset.MeshId);
        writer.Write(asset.ModelId);
        writer.Write(asset.Physical.WidthScale);
        writer.Write(asset.Physical.HeightScale);
        writer.Write(asset.Physical.DensityScale);
        writer.Write(asset.Physical.WidthMin);
        writer.Write(asset.Physical.HeightMin);
        writer.Write(asset.Physical.Animate);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectGrassDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectGrassDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>orient</c> in the game's source.</summary>
        byte Orient { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        ushort GrassFlags { get; set; }

        /// <summary>Unknown. Named <c>width_scale</c> in the game's source.</summary>
        float WidthScale { get; set; }

        /// <summary>Unknown. Named <c>height_scale</c> in the game's source.</summary>
        float HeightScale { get; set; }

        /// <summary>Unknown. Named <c>density_scale</c> in the game's source.</summary>
        float DensityScale { get; set; }

        /// <summary>Unknown. Named <c>width_min</c> in the game's source.</summary>
        float WidthMin { get; set; }

        /// <summary>Unknown. Named <c>height_min</c> in the game's source.</summary>
        float HeightMin { get; set; }

        /// <summary>Unknown. Named <c>animate</c> in the game's source.</summary>
        float Animate { get; set; }
    }
}
