using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="HUDDynamicAsset"/> that shows a value on the HUD, as the fields every meter has followed by its
/// kind's own.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the meter.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class HUDMeterDynamicAsset(DynamicKind kind, short version)
    : HUDDynamicAsset(kind, version), Physical.IHUDMeterDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played as the value starts rising, if any.</summary>
    public AssetId StartIncrementSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played as the value rises, if any.</summary>
    public AssetId IncrementSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played as the value starts falling, if any.</summary>
    public AssetId StartDecrementSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played as the value falls, if any.</summary>
    public AssetId DecrementSoundId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDMeterDynamicAsset Physical => this;

    private float _startValue;
    float Physical.IHUDMeterDynamicAsset.StartValue { get => _startValue; set => _startValue = value; }

    private float _minValue;
    float Physical.IHUDMeterDynamicAsset.MinValue { get => _minValue; set => _minValue = value; }

    private float _maxValue;
    float Physical.IHUDMeterDynamicAsset.MaxValue { get => _maxValue; set => _maxValue = value; }

    private float _incrementTime;
    float Physical.IHUDMeterDynamicAsset.IncrementTime { get => _incrementTime; set => _incrementTime = value; }

    private float _decrementTime;
    float Physical.IHUDMeterDynamicAsset.DecrementTime { get => _decrementTime; set => _decrementTime = value; }

    /// <summary>Reads the fields every meter has, which start its kind's region.</summary>
    internal static void ReadMeter(HUDMeterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadHUD(asset, reader, profile);
        reader.ReadSingle(asset, static (o, v) => o.Physical.StartValue = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MinValue = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxValue = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.IncrementTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DecrementTime = v);
        reader.ReadAssetId(asset, static (o, v) => o.StartIncrementSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.IncrementSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.StartDecrementSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.DecrementSoundId = v);
    }

    /// <summary>Writes what <see cref="ReadMeter"/> reads.</summary>
    internal static void WriteMeter(HUDMeterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteHUD(asset, writer, profile);
        writer.Write(asset.Physical.StartValue);
        writer.Write(asset.Physical.MinValue);
        writer.Write(asset.Physical.MaxValue);
        writer.Write(asset.Physical.IncrementTime);
        writer.Write(asset.Physical.DecrementTime);
        writer.Write(asset.StartIncrementSoundId);
        writer.Write(asset.IncrementSoundId);
        writer.Write(asset.StartDecrementSoundId);
        writer.Write(asset.DecrementSoundId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDMeterDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDMeterDynamicAsset : IHUDDynamicAsset
    {
        /// <summary>Unknown. Named <c>start_value</c> in the game's source.</summary>
        float StartValue { get; set; }

        /// <summary>Unknown. Named <c>min_value</c> in the game's source.</summary>
        float MinValue { get; set; }

        /// <summary>Unknown. Named <c>max_value</c> in the game's source.</summary>
        float MaxValue { get; set; }

        /// <summary>Unknown. Named <c>increment_time</c> in the game's source.</summary>
        float IncrementTime { get; set; }

        /// <summary>Unknown. Named <c>decrement_time</c> in the game's source.</summary>
        float DecrementTime { get; set; }
    }
}
