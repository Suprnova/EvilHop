using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UIDynamicAsset"/> that draws a box from nine images.
/// </summary>
public sealed partial class UIBoxDynamicAsset()
    : UIDynamicAsset(DynamicKind.UIBox, version: 2), Physical.IUIBoxDynamicAsset
{
    private const int PartCount = 9;

    private ImmutableArray<Part> _parts = [.. Enumerable.Range(0, PartCount).Select(_ => new Part())];

    /// <summary>The nine images the box is drawn from.</summary>
    /// <exception cref="ArgumentException">The assigned value's length isn't 9.</exception>
    public ImmutableArray<Part> Parts
    {
        get => _parts;
        set => _parts = value.Length == PartCount
            ? value
            : throw new ArgumentException($"{nameof(Parts)} must contain exactly {PartCount} elements.", nameof(value));
    }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IUIBoxDynamicAsset Physical => this;

    private float _borderWidth;
    float Physical.IUIBoxDynamicAsset.BorderWidth { get => _borderWidth; set => _borderWidth = value; }

    private float _borderHeight;
    float Physical.IUIBoxDynamicAsset.BorderHeight { get => _borderHeight; set => _borderHeight = value; }

    private float _widthPerUV;
    float Physical.IUIBoxDynamicAsset.WidthPerUV { get => _widthPerUV; set => _widthPerUV = value; }

    private float _heightPerUV;
    float Physical.IUIBoxDynamicAsset.HeightPerUV { get => _heightPerUV; set => _heightPerUV = value; }

    private float _centerWidthPerUV;
    float Physical.IUIBoxDynamicAsset.CenterWidthPerUV { get => _centerWidthPerUV; set => _centerWidthPerUV = value; }

    private float _centerHeightPerUV;
    float Physical.IUIBoxDynamicAsset.CenterHeightPerUV { get => _centerHeightPerUV; set => _centerHeightPerUV = value; }

    private byte _scaleHSide;
    byte Physical.IUIBoxDynamicAsset.ScaleHSide { get => _scaleHSide; set => _scaleHSide = value; }

    private byte _scaleVSide;
    byte Physical.IUIBoxDynamicAsset.ScaleVSide { get => _scaleVSide; set => _scaleVSide = value; }

    private byte _scaleCenter;
    byte Physical.IUIBoxDynamicAsset.ScaleCenter { get => _scaleCenter; set => _scaleCenter = value; }

    private byte _stretchUVsOnMotionScale;
    byte Physical.IUIBoxDynamicAsset.StretchUVsOnMotionScale { get => _stretchUVsOnMotionScale; set => _stretchUVsOnMotionScale = value; }

    private byte _forceAlphaWrite;
    byte Physical.IUIBoxDynamicAsset.ForceAlphaWrite { get => _forceAlphaWrite; set => _forceAlphaWrite = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.UIBox"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
        (GameVersion.Incredibles, 2),
        (GameVersion.ROTU, 2),
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(UIBoxDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadUI(asset, reader, profile);
        var parts = ImmutableArray.CreateBuilder<Part>(PartCount);
        for (int i = 0; i < PartCount; i++)
            parts.Add(reader.Element(nameof(asset.Parts), i, profile, static (r, p) => Part.Read(r, p)));
        asset.Parts = parts.MoveToImmutable();
        reader.ReadSingle(asset, static (o, v) => o.Physical.BorderWidth = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.BorderHeight = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WidthPerUV = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.HeightPerUV = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CenterWidthPerUV = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CenterHeightPerUV = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ScaleHSide = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ScaleVSide = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ScaleCenter = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.StretchUVsOnMotionScale = v);
        if (profile.UIHasForceAlphaWrite)
        {
            reader.ReadByte(asset, static (o, v) => o.Physical.ForceAlphaWrite = v);
            reader.SkipPadding(3); // always zero
        }
    }

    internal static void Write(UIBoxDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteUI(asset, writer, profile);
        foreach (var part in asset.Parts)
            Part.Write(part, writer, profile);
        writer.Write(asset.Physical.BorderWidth);
        writer.Write(asset.Physical.BorderHeight);
        writer.Write(asset.Physical.WidthPerUV);
        writer.Write(asset.Physical.HeightPerUV);
        writer.Write(asset.Physical.CenterWidthPerUV);
        writer.Write(asset.Physical.CenterHeightPerUV);
        writer.Write(asset.Physical.ScaleHSide);
        writer.Write(asset.Physical.ScaleVSide);
        writer.Write(asset.Physical.ScaleCenter);
        writer.Write(asset.Physical.StretchUVsOnMotionScale);
        if (profile.UIHasForceAlphaWrite)
        {
            writer.Write(asset.Physical.ForceAlphaWrite);
            writer.Write((byte)0); // padding
            writer.Write((byte)0);
            writer.Write((byte)0);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="UIBoxDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IUIBoxDynamicAsset : IUIDynamicAsset
    {
        /// <summary>Unknown. Named <c>borderWidth</c> in the game's source.</summary>
        float BorderWidth { get; set; }

        /// <summary>Unknown. Named <c>borderHeight</c> in the game's source.</summary>
        float BorderHeight { get; set; }

        /// <summary>Unknown. Named <c>widthPerUV</c> in the game's source.</summary>
        float WidthPerUV { get; set; }

        /// <summary>Unknown. Named <c>heightPerUV</c> in the game's source.</summary>
        float HeightPerUV { get; set; }

        /// <summary>Unknown. Named <c>centerWidthPerUV</c> in the game's source.</summary>
        float CenterWidthPerUV { get; set; }

        /// <summary>Unknown. Named <c>centerHeightPerUV</c> in the game's source.</summary>
        float CenterHeightPerUV { get; set; }

        /// <summary>Unknown. Named <c>scaleHSide</c> in the game's source.</summary>
        byte ScaleHSide { get; set; }

        /// <summary>Unknown. Named <c>scaleVSide</c> in the game's source.</summary>
        byte ScaleVSide { get; set; }

        /// <summary>Unknown. Named <c>scaleCenter</c> in the game's source.</summary>
        byte ScaleCenter { get; set; }

        /// <summary>Unknown. Named <c>stretchUVsOnMotionScale</c> in the game's source.</summary>
        byte StretchUVsOnMotionScale { get; set; }

        /// <summary>Unknown. Named <c>forceAlphaWrite</c> in the game's source.</summary>
        /// <remarks>Not present in a build whose <see cref="FormatProfile.UIHasForceAlphaWrite"/> is <see langword="false"/>.</remarks>
        byte ForceAlphaWrite { get; set; }
    }
}
