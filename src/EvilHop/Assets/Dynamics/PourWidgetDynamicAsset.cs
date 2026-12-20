using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that runs a pouring minigame.
/// </summary>
public sealed class PourWidgetDynamicAsset()
    : DynamicAsset(DynamicKind.PourWidget, version: 2), Physical.IPourWidgetDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the input dynamic that fills.</summary>
    public AssetId FillInputId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Counter"/> that keeps the score.</summary>
    public AssetId ScoreCounterId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IPourWidgetDynamicAsset Physical => this;

    private float _volume;
    float Physical.IPourWidgetDynamicAsset.Volume { get => _volume; set => _volume = value; }

    private uint _fillInputType;
    uint Physical.IPourWidgetDynamicAsset.FillInputType { get => _fillInputType; set => _fillInputType = value; }

    private float _fillInputMin;
    float Physical.IPourWidgetDynamicAsset.FillInputMin { get => _fillInputMin; set => _fillInputMin = value; }

    private float _fillInputMax;
    float Physical.IPourWidgetDynamicAsset.FillInputMax { get => _fillInputMax; set => _fillInputMax = value; }

    private float _fillFlowRate;
    float Physical.IPourWidgetDynamicAsset.FillFlowRate { get => _fillFlowRate; set => _fillFlowRate = value; }

    private AssetId _tiltInputId;
    AssetId Physical.IPourWidgetDynamicAsset.TiltInputId { get => _tiltInputId; set => _tiltInputId = value; }

    private uint _tiltInputType;
    uint Physical.IPourWidgetDynamicAsset.TiltInputType { get => _tiltInputType; set => _tiltInputType = value; }

    private float _tiltInputMin;
    float Physical.IPourWidgetDynamicAsset.TiltInputMin { get => _tiltInputMin; set => _tiltInputMin = value; }

    private float _tiltInputMax;
    float Physical.IPourWidgetDynamicAsset.TiltInputMax { get => _tiltInputMax; set => _tiltInputMax = value; }

    private float _fillWeight;
    float Physical.IPourWidgetDynamicAsset.FillWeight { get => _fillWeight; set => _fillWeight = value; }

    private float _spillWeight;
    float Physical.IPourWidgetDynamicAsset.SpillWeight { get => _spillWeight; set => _spillWeight = value; }

    private float _foamWeight;
    float Physical.IPourWidgetDynamicAsset.FoamWeight { get => _foamWeight; set => _foamWeight = value; }

    private AssetId _flowOutputId;
    AssetId Physical.IPourWidgetDynamicAsset.FlowOutputId { get => _flowOutputId; set => _flowOutputId = value; }

    private AssetId _fillOutputId;
    AssetId Physical.IPourWidgetDynamicAsset.FillOutputId { get => _fillOutputId; set => _fillOutputId = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.PourWidget"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(PourWidgetDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.Volume = v);
        reader.ReadAssetId(asset, static (o, v) => o.FillInputId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.FillInputType = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FillInputMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FillInputMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FillFlowRate = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.TiltInputId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TiltInputType = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TiltInputMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TiltInputMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FillWeight = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpillWeight = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FoamWeight = v);
        reader.ReadAssetId(asset, static (o, v) => o.ScoreCounterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.FlowOutputId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.FillOutputId = v);
    }

    internal static void Write(PourWidgetDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Volume);
        writer.Write(asset.FillInputId);
        writer.Write(asset.Physical.FillInputType);
        writer.Write(asset.Physical.FillInputMin);
        writer.Write(asset.Physical.FillInputMax);
        writer.Write(asset.Physical.FillFlowRate);
        writer.Write(asset.Physical.TiltInputId);
        writer.Write(asset.Physical.TiltInputType);
        writer.Write(asset.Physical.TiltInputMin);
        writer.Write(asset.Physical.TiltInputMax);
        writer.Write(asset.Physical.FillWeight);
        writer.Write(asset.Physical.SpillWeight);
        writer.Write(asset.Physical.FoamWeight);
        writer.Write(asset.ScoreCounterId);
        writer.Write(asset.Physical.FlowOutputId);
        writer.Write(asset.Physical.FillOutputId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="PourWidgetDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IPourWidgetDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>volume</c> in the game's source.</summary>
        float Volume { get; set; }

        /// <summary>Unknown. Named <c>fillInputType</c> in the game's source.</summary>
        uint FillInputType { get; set; }

        /// <summary>Unknown. Named <c>fillInputMin</c> in the game's source.</summary>
        float FillInputMin { get; set; }

        /// <summary>Unknown. Named <c>fillInputMax</c> in the game's source.</summary>
        float FillInputMax { get; set; }

        /// <summary>Unknown. Named <c>fillFlowRate</c> in the game's source.</summary>
        float FillFlowRate { get; set; }

        /// <summary>Unknown. Named <c>tiltInputID</c> in the game's source.</summary>
        AssetId TiltInputId { get; set; }

        /// <summary>Unknown. Named <c>tiltInputType</c> in the game's source.</summary>
        uint TiltInputType { get; set; }

        /// <summary>Unknown. Named <c>tiltInputMin</c> in the game's source.</summary>
        float TiltInputMin { get; set; }

        /// <summary>Unknown. Named <c>tiltInputMax</c> in the game's source.</summary>
        float TiltInputMax { get; set; }

        /// <summary>Unknown. Named <c>fillWeight</c> in the game's source.</summary>
        float FillWeight { get; set; }

        /// <summary>Unknown. Named <c>spillWeight</c> in the game's source.</summary>
        float SpillWeight { get; set; }

        /// <summary>Unknown. Named <c>foamWeight</c> in the game's source.</summary>
        float FoamWeight { get; set; }

        /// <summary>Unknown. Named <c>flowOutputID</c> in the game's source.</summary>
        AssetId FlowOutputId { get; set; }

        /// <summary>Unknown. Named <c>fillOutputID</c> in the game's source.</summary>
        AssetId FillOutputId { get; set; }
    }
}
