using EvilHop.Common;

namespace EvilHop.Tests.Common;

public class Crc32Mpeg2Tests
{
    /// <summary>CRC-32/MPEG-2 a bit at a time, straight from its definition: no tables.</summary>
    private static uint Reference(ReadOnlySpan<byte> data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            crc ^= (uint)b << 24;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 0x80000000) != 0 ? (crc << 1) ^ 0x04C11DB7 : crc << 1;
        }
        return crc;
    }

    /// <summary><paramref name="length"/> bytes of a pattern that hits every byte value.</summary>
    private static byte[] Pattern(int length)
    {
        byte[] data = new byte[length];
        for (int i = 0; i < length; i++) data[i] = (byte)((i * 167) + (i >> 8) + 13);
        return data;
    }

    [Fact]
    public void Compute_Empty_ReturnsTheInitialValue() =>
        Assert.Equal(0xFFFFFFFFu, Crc32Mpeg2.Compute([]));

    [Fact]
    public void Compute_CheckVector_MatchesTheCatalogue() =>
        Assert.Equal(0x0376E6E7u, Crc32Mpeg2.Compute("123456789"u8));

    // Every length to 128: under, at and past each block size a fast CRC folds at once (8, 16, 32, 64 bytes).
    public static TheoryData<int> Lengths => [.. Enumerable.Range(0, 129)];

    [Theory]
    [MemberData(nameof(Lengths))]
    public void Compute_AnyLength_MatchesTheReference(int length)
    {
        byte[] data = Pattern(length);

        Assert.Equal(Reference(data), Crc32Mpeg2.Compute(data));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void Compute_SliceStartingMidBuffer_MatchesTheReference(int start)
    {
        ReadOnlySpan<byte> slice = Pattern(start + 100).AsSpan(start);

        Assert.Equal(Reference(slice), Crc32Mpeg2.Compute(slice));
    }

    [Fact]
    public void Compute_SeveralMegabytes_MatchesTheReference()
    {
        byte[] data = Pattern((3 * 1024 * 1024) + 5);

        Assert.Equal(Reference(data), Crc32Mpeg2.Compute(data));
    }

    [Theory]
    [InlineData(0x00)]
    [InlineData(0xFF)]
    public void Compute_RunsOfOneByte_MatchTheReference(byte value)
    {
        byte[] data = Enumerable.Repeat(value, 77).ToArray();

        Assert.Equal(Reference(data), Crc32Mpeg2.Compute(data));
    }
}
