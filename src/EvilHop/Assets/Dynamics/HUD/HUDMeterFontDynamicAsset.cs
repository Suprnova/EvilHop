using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="HUDMeterDynamicAsset"/> that shows its value as text.
/// </summary>
/// <remarks>
/// <see cref="GameVersion.BFBB"/>'s version 3 ends with <see cref="Physical.IHUDMeterFontDynamicAsset.CounterMode"/>,
/// which <see cref="GameVersion.TSSM"/>'s version 2 doesn't have.
/// </remarks>
public sealed partial class HUDMeterFontDynamicAsset()
    : HUDMeterDynamicAsset(DynamicKind.HUDMeterFont, version: 3), Physical.IHUDMeterFontDynamicAsset
{
    /// <summary>The font and colors the value is drawn with.</summary>
    public FontContext Font { get; set; } = new();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDMeterFontDynamicAsset Physical => this;

    private byte _counterMode;
    byte Physical.IHUDMeterFontDynamicAsset.CounterMode { get => _counterMode; set => _counterMode = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDMeterFont"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 3),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(HUDMeterFontDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadMeter(asset, reader, profile);
        asset.Font = reader.Field(nameof(asset.Font), profile, static (r, p) => FontContext.Read(r, p));
        if (asset.Physical.Version >= 3)
        {
            reader.ReadByte(asset, static (o, v) => o.Physical.CounterMode = v);
            reader.SkipPadding(3); // always zero
        }
    }

    internal static void Write(HUDMeterFontDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteMeter(asset, writer, profile);
        FontContext.Write(asset.Font, writer, profile);
        if (asset.Physical.Version >= 3)
        {
            writer.Write(asset.Physical.CounterMode);
            writer.WriteZeros(3); // padding
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDMeterFontDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDMeterFontDynamicAsset : IHUDMeterDynamicAsset
    {
        /// <summary>Unknown. Named <c>counter_mode</c> in the game's source.</summary>
        /// <remarks>Only present from version 3.</remarks>
        byte CounterMode { get; set; }
    }
}
