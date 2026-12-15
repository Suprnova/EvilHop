using EvilHop.Blocks;
using System.Buffers.Binary;

namespace EvilHop.Common;

/// <summary>
/// Computes the CRC-32/MPEG-2 checksum <see cref="AssetDebug.Checksum"/> is calculated
/// with.
/// </summary>
public static class Crc32Mpeg2
{
    private const uint Polynomial = 0x04C11DB7;

    /// <summary>
    /// Eight 256-entry tables, one after another (slicing-by-8). Table <c>t</c> maps a byte to what it
    /// adds to the CRC with <c>t</c> more bytes after it, so eight bytes are folded in at once.
    /// </summary>
    private static readonly uint[] Tables = BuildTables();

    /// <summary>
    /// Computes the CRC-32/MPEG-2 checksum of <paramref name="data"/>.
    /// </summary>
    /// <param name="data">The bytes to checksum.</param>
    /// <returns>The computed checksum.</returns>
    public static uint Compute(ReadOnlySpan<byte> data)
    {
        uint[] t = Tables;
        uint crc = 0xFFFFFFFF;

        // Each byte's lookups depend on the CRC only through the first word, so the eight are independent.
        while (data.Length >= 8)
        {
            uint high = BinaryPrimitives.ReadUInt32BigEndian(data) ^ crc;
            uint low = BinaryPrimitives.ReadUInt32BigEndian(data[4..]);
            crc = t[(7 * 256) + (high >> 24)]
                ^ t[(6 * 256) + ((high >> 16) & 0xFF)]
                ^ t[(5 * 256) + ((high >> 8) & 0xFF)]
                ^ t[(4 * 256) + (high & 0xFF)]
                ^ t[(3 * 256) + (low >> 24)]
                ^ t[(2 * 256) + ((low >> 16) & 0xFF)]
                ^ t[256 + ((low >> 8) & 0xFF)]
                ^ t[low & 0xFF];
            data = data[8..];
        }

        foreach (byte b in data)
            crc = (crc << 8) ^ t[(crc >> 24) ^ b];
        return crc;
    }

    private static uint[] BuildTables()
    {
        var tables = new uint[8 * 256];
        for (uint i = 0; i < 256; i++)
        {
            uint crc = i << 24;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 0x80000000) != 0 ? (crc << 1) ^ Polynomial : crc << 1;
            tables[i] = crc;
        }

        // A byte followed by one more is its value one table back, pushed through that byte: shifted
        // out the top and folded back in by the first table.
        for (int table = 1; table < 8; table++)
        {
            for (int i = 0; i < 256; i++)
            {
                uint previous = tables[((table - 1) * 256) + i];
                tables[(table * 256) + i] = (previous << 8) ^ tables[previous >> 24];
            }
        }
        return tables;
    }
}
