using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sends pulses on a cycle whose width can change over time.
/// </summary>
public sealed class LogicFunctionGeneratorDynamicAsset()
    : DynamicAsset(DynamicKind.LogicFunctionGenerator, version: 1), Physical.ILogicFunctionGeneratorDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ILogicFunctionGeneratorDynamicAsset Physical => this;

    private float _startCycleWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.StartCycleWidth { get => _startCycleWidth; set => _startCycleWidth = value; }

    private float _middleCycleWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.MiddleCycleWidth { get => _middleCycleWidth; set => _middleCycleWidth = value; }

    private float _endCycleWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.EndCycleWidth { get => _endCycleWidth; set => _endCycleWidth = value; }

    private float _startPulseWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.StartPulseWidth { get => _startPulseWidth; set => _startPulseWidth = value; }

    private float _middlePulseWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.MiddlePulseWidth { get => _middlePulseWidth; set => _middlePulseWidth = value; }

    private float _endPulseWidth;
    float Physical.ILogicFunctionGeneratorDynamicAsset.EndPulseWidth { get => _endPulseWidth; set => _endPulseWidth = value; }

    private float _middleTime;
    float Physical.ILogicFunctionGeneratorDynamicAsset.MiddleTime { get => _middleTime; set => _middleTime = value; }

    private float _endTime;
    float Physical.ILogicFunctionGeneratorDynamicAsset.EndTime { get => _endTime; set => _endTime = value; }

    private byte _middleEnabled;
    byte Physical.ILogicFunctionGeneratorDynamicAsset.MiddleEnabled { get => _middleEnabled; set => _middleEnabled = value; }

    private byte _endEnabled;
    byte Physical.ILogicFunctionGeneratorDynamicAsset.EndEnabled { get => _endEnabled; set => _endEnabled = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.LogicFunctionGenerator"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(LogicFunctionGeneratorDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.StartCycleWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MiddleCycleWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.EndCycleWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.StartPulseWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MiddlePulseWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.EndPulseWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MiddleTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.EndTime = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.MiddleEnabled = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.EndEnabled = v);
        reader.SkipPadding(2); // always zero
    }

    internal static void Write(LogicFunctionGeneratorDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.StartCycleWidth);
        writer.Write(asset.Physical.MiddleCycleWidth);
        writer.Write(asset.Physical.EndCycleWidth);
        writer.Write(asset.Physical.StartPulseWidth);
        writer.Write(asset.Physical.MiddlePulseWidth);
        writer.Write(asset.Physical.EndPulseWidth);
        writer.Write(asset.Physical.MiddleTime);
        writer.Write(asset.Physical.EndTime);
        writer.Write(asset.Physical.MiddleEnabled);
        writer.Write(asset.Physical.EndEnabled);
        writer.WriteZeros(2); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="LogicFunctionGeneratorDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ILogicFunctionGeneratorDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>startCycleWidth</c> in the game's source.</summary>
        float StartCycleWidth { get; set; }

        /// <summary>Unknown. Named <c>middleCycleWidth</c> in the game's source.</summary>
        float MiddleCycleWidth { get; set; }

        /// <summary>Unknown. Named <c>endCycleWidth</c> in the game's source.</summary>
        float EndCycleWidth { get; set; }

        /// <summary>Unknown. Named <c>startPulseWidth</c> in the game's source.</summary>
        float StartPulseWidth { get; set; }

        /// <summary>Unknown. Named <c>middlePulseWidth</c> in the game's source.</summary>
        float MiddlePulseWidth { get; set; }

        /// <summary>Unknown. Named <c>endPulseWidth</c> in the game's source.</summary>
        float EndPulseWidth { get; set; }

        /// <summary>Unknown. Named <c>middleTime</c> in the game's source.</summary>
        float MiddleTime { get; set; }

        /// <summary>Unknown. Named <c>endTime</c> in the game's source.</summary>
        float EndTime { get; set; }

        /// <summary>Unknown. Named <c>middleEnabled</c> in the game's source.</summary>
        byte MiddleEnabled { get; set; }

        /// <summary>Unknown. Named <c>endEnabled</c> in the game's source.</summary>
        byte EndEnabled { get; set; }
    }
}
