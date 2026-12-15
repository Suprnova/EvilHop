using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a race timer.
/// </summary>
public sealed class RaceTimerDynamicAsset() : DynamicAsset(DynamicKind.RaceTimer, version: 2), Physical.IRaceTimerDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IRaceTimerDynamicAsset Physical => this;

    private byte _countDown;
    byte Physical.IRaceTimerDynamicAsset.CountDown { get => _countDown; set => _countDown = value; }

    private int _startTime;
    int Physical.IRaceTimerDynamicAsset.StartTime { get => _startTime; set => _startTime = value; }

    private int _victoryTime;
    int Physical.IRaceTimerDynamicAsset.VictoryTime { get => _victoryTime; set => _victoryTime = value; }

    private float _warnTime1;
    float Physical.IRaceTimerDynamicAsset.WarnTime1 { get => _warnTime1; set => _warnTime1 = value; }

    private float _warnTime2;
    float Physical.IRaceTimerDynamicAsset.WarnTime2 { get => _warnTime2; set => _warnTime2 = value; }

    private float _warnTime3;
    float Physical.IRaceTimerDynamicAsset.WarnTime3 { get => _warnTime3; set => _warnTime3 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.RaceTimer"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(RaceTimerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadByte(asset, static (o, v) => o.Physical.CountDown = v);
        reader.SkipPadding(3);
        reader.ReadInt32(asset, static (o, v) => o.Physical.StartTime = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.VictoryTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WarnTime1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WarnTime2 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WarnTime3 = v);
    }

    internal static void Write(RaceTimerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.CountDown);
        writer.Write(new byte[3]);
        writer.Write(asset.Physical.StartTime);
        writer.Write(asset.Physical.VictoryTime);
        writer.Write(asset.Physical.WarnTime1);
        writer.Write(asset.Physical.WarnTime2);
        writer.Write(asset.Physical.WarnTime3);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="RaceTimerDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IRaceTimerDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>countDown</c> in the game's source.</summary>
        byte CountDown { get; set; }

        /// <summary>Unknown. Named <c>startTime</c> in the game's source.</summary>
        int StartTime { get; set; }

        /// <summary>Unknown. Named <c>victoryTime</c> in the game's source.</summary>
        int VictoryTime { get; set; }

        /// <summary>Unknown. Named <c>warnTime1</c> in the game's source.</summary>
        float WarnTime1 { get; set; }

        /// <summary>Unknown. Named <c>warnTime2</c> in the game's source.</summary>
        float WarnTime2 { get; set; }

        /// <summary>Unknown. Named <c>warnTime3</c> in the game's source.</summary>
        float WarnTime3 { get; set; }
    }
}
