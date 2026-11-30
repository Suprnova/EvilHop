using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A color, each channel interpolated independently over a particle's lifetime.
/// </summary>
public sealed class ParticleColorInterpolation
{
    /// <summary>The red channel.</summary>
    public ParticleInterpolation Red { get; set; } = new();

    /// <summary>The green channel.</summary>
    public ParticleInterpolation Green { get; set; } = new();

    /// <summary>The blue channel.</summary>
    public ParticleInterpolation Blue { get; set; } = new();

    /// <summary>The alpha channel.</summary>
    public ParticleInterpolation Alpha { get; set; } = new();

    internal static ParticleColorInterpolation Read(EndianReader reader, FormatProfile profile) => new()
    {
        Red = reader.Field(nameof(Red), r => ParticleInterpolation.Read(r, profile)),
        Green = reader.Field(nameof(Green), r => ParticleInterpolation.Read(r, profile)),
        Blue = reader.Field(nameof(Blue), r => ParticleInterpolation.Read(r, profile)),
        Alpha = reader.Field(nameof(Alpha), r => ParticleInterpolation.Read(r, profile)),
    };

    internal static void Write(ParticleColorInterpolation color, EndianWriter writer, FormatProfile profile)
    {
        ParticleInterpolation.Write(color.Red, writer, profile);
        ParticleInterpolation.Write(color.Green, writer, profile);
        ParticleInterpolation.Write(color.Blue, writer, profile);
        ParticleInterpolation.Write(color.Alpha, writer, profile);
    }
}
