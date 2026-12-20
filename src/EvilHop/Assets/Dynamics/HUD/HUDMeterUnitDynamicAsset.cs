using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="HUDMeterDynamicAsset"/> that shows its value as a row of models.
/// </summary>
public sealed class HUDMeterUnitDynamicAsset()
    : HUDMeterDynamicAsset(DynamicKind.HUDMeterUnit, version: 3), Physical.IHUDMeterUnitDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDMeterUnitDynamicAsset Physical => this;

    private AssetId _model0Id;
    AssetId Physical.IHUDMeterUnitDynamicAsset.Model0Id { get => _model0Id; set => _model0Id = value; }

    private Vector3 _model0Location;
    Vector3 Physical.IHUDMeterUnitDynamicAsset.Model0Location { get => _model0Location; set => _model0Location = value; }

    private Vector3 _model0Size;
    Vector3 Physical.IHUDMeterUnitDynamicAsset.Model0Size { get => _model0Size; set => _model0Size = value; }

    private AssetId _model1Id;
    AssetId Physical.IHUDMeterUnitDynamicAsset.Model1Id { get => _model1Id; set => _model1Id = value; }

    private Vector3 _model1Location;
    Vector3 Physical.IHUDMeterUnitDynamicAsset.Model1Location { get => _model1Location; set => _model1Location = value; }

    private Vector3 _model1Size;
    Vector3 Physical.IHUDMeterUnitDynamicAsset.Model1Size { get => _model1Size; set => _model1Size = value; }

    private Vector3 _offset;
    Vector3 Physical.IHUDMeterUnitDynamicAsset.Offset { get => _offset; set => _offset = value; }

    private uint _fillForward;
    uint Physical.IHUDMeterUnitDynamicAsset.FillForward { get => _fillForward; set => _fillForward = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDMeterUnit"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 3),
        (GameVersion.TSSM, 3),
    };

    internal static void Read(HUDMeterUnitDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadMeter(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.Model0Id = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Model0Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Model0Size = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.Model1Id = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Model1Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Model1Size = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.FillForward = v);
    }

    internal static void Write(HUDMeterUnitDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteMeter(asset, writer, profile);
        writer.Write(asset.Physical.Model0Id);
        writer.Write(asset.Physical.Model0Location);
        writer.Write(asset.Physical.Model0Size);
        writer.Write(asset.Physical.Model1Id);
        writer.Write(asset.Physical.Model1Location);
        writer.Write(asset.Physical.Model1Size);
        writer.Write(asset.Physical.Offset);
        writer.Write(asset.Physical.FillForward);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDMeterUnitDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDMeterUnitDynamicAsset : IHUDMeterDynamicAsset
    {
        /// <summary>Unknown. Named <c>model[0].id</c> in the game's source.</summary>
        AssetId Model0Id { get; set; }

        /// <summary>Unknown. Named <c>model[0].loc</c> in the game's source.</summary>
        Vector3 Model0Location { get; set; }

        /// <summary>Unknown. Named <c>model[0].size</c> in the game's source.</summary>
        Vector3 Model0Size { get; set; }

        /// <summary>Unknown. Named <c>model[1].id</c> in the game's source.</summary>
        AssetId Model1Id { get; set; }

        /// <summary>Unknown. Named <c>model[1].loc</c> in the game's source.</summary>
        Vector3 Model1Location { get; set; }

        /// <summary>Unknown. Named <c>model[1].size</c> in the game's source.</summary>
        Vector3 Model1Size { get; set; }

        /// <summary>Unknown. Named <c>offset</c> in the game's source.</summary>
        Vector3 Offset { get; set; }

        /// <summary>Unknown. Named <c>fill_forward</c> in the game's source.</summary>
        uint FillForward { get; set; }
    }
}
