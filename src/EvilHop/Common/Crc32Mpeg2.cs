using EvilHop.Blocks;
using System.IO.Hashing;

namespace EvilHop.Common;

/// <summary>
/// Computes the CRC-32/MPEG-2 checksum <see cref="AssetDebug.Checksum"/> is calculated
/// with.
/// </summary>
public static class Crc32Mpeg2
{
    private static readonly Crc32ParameterSet Parameters = Crc32ParameterSet.Create(
        polynomial: 0x04C11DB7, initialValue: 0xFFFFFFFF, finalXorValue: 0, reflectValues: false);

    /// <summary>
    /// Computes the CRC-32/MPEG-2 checksum of <paramref name="data"/>.
    /// </summary>
    /// <param name="data">The bytes to checksum.</param>
    /// <returns>The computed checksum.</returns>
    public static uint Compute(ReadOnlySpan<byte> data) => Crc32.HashToUInt32(Parameters, data);
}
