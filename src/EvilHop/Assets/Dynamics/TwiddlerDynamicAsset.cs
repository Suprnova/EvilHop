using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that maps an analog input onto an object.
/// </summary>
public sealed class TwiddlerDynamicAsset()
    : DynamicAsset(DynamicKind.Twiddler, version: 2), Physical.ITwiddlerDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the object the input drives, such as a <see cref="AssetType.Platform"/>.</summary>
    public AssetId TwiddleeId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITwiddlerDynamicAsset Physical => this;

    private uint _twiddlerType;
    uint Physical.ITwiddlerDynamicAsset.TwiddlerType { get => _twiddlerType; set => _twiddlerType = value; }

    private uint _axis;
    uint Physical.ITwiddlerDynamicAsset.Axis { get => _axis; set => _axis = value; }

    private float _inputMin;
    float Physical.ITwiddlerDynamicAsset.InputMin { get => _inputMin; set => _inputMin = value; }

    private float _inputMax;
    float Physical.ITwiddlerDynamicAsset.InputMax { get => _inputMax; set => _inputMax = value; }

    private float _outputMin;
    float Physical.ITwiddlerDynamicAsset.OutputMin { get => _outputMin; set => _outputMin = value; }

    private float _outputMax;
    float Physical.ITwiddlerDynamicAsset.OutputMax { get => _outputMax; set => _outputMax = value; }

    private float _defaultValue;
    float Physical.ITwiddlerDynamicAsset.DefaultValue { get => _defaultValue; set => _defaultValue = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Twiddler"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(TwiddlerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.TwiddleeId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TwiddlerType = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Axis = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InputMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InputMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OutputMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OutputMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DefaultValue = v);
    }

    internal static void Write(TwiddlerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.TwiddleeId);
        writer.Write(asset.Physical.TwiddlerType);
        writer.Write(asset.Physical.Axis);
        writer.Write(asset.Physical.InputMin);
        writer.Write(asset.Physical.InputMax);
        writer.Write(asset.Physical.OutputMin);
        writer.Write(asset.Physical.OutputMax);
        writer.Write(asset.Physical.DefaultValue);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TwiddlerDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ITwiddlerDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>type</c> in the game's source.</summary>
        uint TwiddlerType { get; set; }

        /// <summary>Unknown. Named <c>axis</c> in the game's source.</summary>
        uint Axis { get; set; }

        /// <summary>Unknown. Named <c>inputMin</c> in the game's source.</summary>
        float InputMin { get; set; }

        /// <summary>Unknown. Named <c>inputMax</c> in the game's source.</summary>
        float InputMax { get; set; }

        /// <summary>Unknown. Named <c>outputMin</c> in the game's source.</summary>
        float OutputMin { get; set; }

        /// <summary>Unknown. Named <c>outputMax</c> in the game's source.</summary>
        float OutputMax { get; set; }

        /// <summary>Unknown. Named <c>defaultValue</c> in the game's source.</summary>
        float DefaultValue { get; set; }
    }
}
