using EvilHop.Common;
using EvilHop.Primitives;
using System.Numerics;

namespace EvilHop.Tests.Primitives;

public class EndianReaderTests
{
    private static EndianReader Reader(Endianness endianness, byte[] bytes) =>
        new(new MemoryStream(bytes), endianness);

    public static IEnumerable<object[]> Int16Data =>
    [
        [Endianness.Big, new byte[] { 0x11, 0x22 }, (short)0x1122],
        [Endianness.Little, new byte[] { 0x22, 0x11 }, (short)0x1122],
    ];

    [Theory]
    [MemberData(nameof(Int16Data))]
    public void ReadInt16_RespectsConstructedEndianness(Endianness endianness, byte[] bytes, short expected)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(expected, reader.ReadInt16());
    }

    public static IEnumerable<object[]> UInt16Data =>
    [
        [Endianness.Big, new byte[] { 0x11, 0x22 }, (ushort)0x1122],
        [Endianness.Little, new byte[] { 0x22, 0x11 }, (ushort)0x1122],
    ];

    [Theory]
    [MemberData(nameof(UInt16Data))]
    public void ReadUInt16_RespectsConstructedEndianness(Endianness endianness, byte[] bytes, ushort expected)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(expected, reader.ReadUInt16());
    }

    public static IEnumerable<object[]> Int32Data =>
    [
        [Endianness.Big, new byte[] { 0x11, 0x22, 0x33, 0x44 }, 0x11223344],
        [Endianness.Little, new byte[] { 0x44, 0x33, 0x22, 0x11 }, 0x11223344],
    ];

    [Theory]
    [MemberData(nameof(Int32Data))]
    public void ReadInt32_RespectsConstructedEndianness(Endianness endianness, byte[] bytes, int expected)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(expected, reader.ReadInt32());
    }

    public static IEnumerable<object[]> UInt32Data =>
    [
        [Endianness.Big, new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, 0xDEADBEEFu],
        [Endianness.Little, new byte[] { 0xEF, 0xBE, 0xAD, 0xDE }, 0xDEADBEEFu],
    ];

    [Theory]
    [MemberData(nameof(UInt32Data))]
    public void ReadUInt32_RespectsConstructedEndianness(Endianness endianness, byte[] bytes, uint expected)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(expected, reader.ReadUInt32());
    }

    public static IEnumerable<object[]> SingleData =>
    [
        [Endianness.Big, new byte[] { 0x3F, 0xC0, 0x00, 0x00 }, 1.5f],
        [Endianness.Little, new byte[] { 0x00, 0x00, 0xC0, 0x3F }, 1.5f],
    ];

    [Theory]
    [MemberData(nameof(SingleData))]
    public void ReadSingle_RespectsConstructedEndianness(Endianness endianness, byte[] bytes, float expected)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(expected, reader.ReadSingle());
    }

    public static IEnumerable<object[]> Vector3Data =>
    [
        [Endianness.Big, new byte[]
        {
            0x3F, 0xC0, 0x00, 0x00, // 1.5
            0xC0, 0x20, 0x00, 0x00, // -2.5
            0x3F, 0x00, 0x00, 0x00, // 0.5
        }],
        [Endianness.Little, new byte[]
        {
            0x00, 0x00, 0xC0, 0x3F, // 1.5
            0x00, 0x00, 0x20, 0xC0, // -2.5
            0x00, 0x00, 0x00, 0x3F, // 0.5
        }],
    ];

    [Theory]
    [MemberData(nameof(Vector3Data))]
    public void ReadVector3_RespectsConstructedEndianness(Endianness endianness, byte[] bytes)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(new Vector3(1.5f, -2.5f, 0.5f), reader.ReadVector3());
    }

    public static IEnumerable<object[]> AssetIdData =>
    [
        [Endianness.Big, new byte[] { 0x12, 0x34, 0x56, 0x78 }],
        [Endianness.Little, new byte[] { 0x78, 0x56, 0x34, 0x12 }],
    ];

    [Theory]
    [MemberData(nameof(AssetIdData))]
    public void ReadAssetId_RespectsConstructedEndianness(Endianness endianness, byte[] bytes)
    {
        using var reader = Reader(endianness, bytes);
        Assert.Equal(new AssetId(0x12345678), reader.ReadAssetId());
    }

    [Fact]
    public void ReadRemainingBytes_ReturnsEverythingPastTheCurrentPosition()
    {
        using var reader = Reader(Endianness.Big, [0x01, 0x02, 0x03, 0x04, 0x05]);
        reader.ReadByte();
        reader.ReadByte();

        Assert.Equal<byte>([0x03, 0x04, 0x05], reader.ReadRemainingBytes());
    }

    /// <summary>A stream that reads like a <see cref="MemoryStream"/> but can't seek, as a network or pipe stream can't.</summary>
    private sealed class ForwardOnlyStream(byte[] bytes) : MemoryStream(bytes)
    {
        public override bool CanSeek => false;
    }

    /// <summary>Little more than the exception: far under any length these tests declare.</summary>
    private const long AllocationBudget = 1024 * 1024;

    private static EndianReader Reader(byte[] bytes, bool seekable) =>
        new(seekable ? new MemoryStream(bytes) : new ForwardOnlyStream(bytes), Endianness.Big);

    private static long AllocatedBy(Action action)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    // Past the 64 KiB a read allocates before checking, the largest positive int, and a length a
    // 32-bit size field gives when it is cast to int unchecked (0x80000000 is negative as int).
    public static TheoryData<long, bool> PastTheEndData => new()
    {
        { 64 * 1024 + 1, true },
        { 64 * 1024 + 1, false },
        { 0x7FFFFFC0, true },
        { 0x7FFFFFC0, false },
        { int.MaxValue, true },
        { int.MaxValue, false },
        { 0x80000000, true },
        { 0x80000000, false },
        { uint.MaxValue, true },
        { uint.MaxValue, false },
    };

    [Theory]
    [MemberData(nameof(PastTheEndData))]
    public void ReadBytes_CountPastTheEnd_ThrowsEndOfStreamExceptionWithoutAllocatingTheCount(long count, bool seekable)
    {
        using var reader = Reader(new byte[12], seekable);

        long allocated = AllocatedBy(() => Assert.Throws<EndOfStreamException>(() => reader.ReadBytes(count)));

        Assert.True(allocated < AllocationBudget, $"Allocated {allocated} bytes.");
    }

    [Theory]
    [InlineData(64 * 1024 + 1)]
    [InlineData(300_017)]
    public void ReadBytes_MoreThanAChunkFromAForwardOnlyStream_ReturnsEveryByte(int count)
    {
        byte[] bytes = new byte[count];
        for (int i = 0; i < count; i++) bytes[i] = (byte)(i * 31 + (i >> 8)); // no run repeats a chunk's
        using var reader = Reader(bytes, seekable: false);

        Assert.Equal(bytes, reader.ReadBytes(count));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadBytes_FewerBytesThanRequested_ThrowsEndOfStreamException(bool seekable)
    {
        using var reader = Reader([0x01, 0x02, 0x03], seekable);

        Assert.Throws<EndOfStreamException>(() => reader.ReadBytes(4));
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData((long)int.MinValue)]
    [InlineData(long.MinValue)]
    public void ReadBytes_NegativeCount_ThrowsArgumentOutOfRangeException(long count)
    {
        using var reader = Reader(new byte[4], seekable: true);

        Assert.Throws<ArgumentOutOfRangeException>(() => reader.ReadBytes(count));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void ReadBytes_NegativeIntCount_ThrowsArgumentOutOfRangeException(int count)
    {
        using var reader = Reader(new byte[4], seekable: true);

        Assert.Throws<ArgumentOutOfRangeException>(() => reader.ReadBytes(count));
    }

    /// <summary>A seekable stream that claims to hold far more than one array can, without holding anything.</summary>
    private sealed class EndlessStream : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => long.MaxValue;
        public override long Position { get; set; }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    [Fact]
    public void ReadBytes_MoreThanAnArrayHoldsFromAStreamThatHasThem_ThrowsInvalidDataException()
    {
        using var reader = new EndianReader(new EndlessStream(), Endianness.Big);

        Assert.Throws<InvalidDataException>(() => reader.ReadBytes((long)Array.MaxLength + 1));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SkipBytes_WithinTheStream_LeavesTheReaderPastThem(bool seekable)
    {
        using var reader = Reader([0x01, 0x02, 0x03, 0x04, 0x05, 0x06], seekable);

        reader.SkipBytes(5);

        Assert.Equal(0x06, reader.ReadByte());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SkipBytes_MoreThanItsBufferFromEitherStream_SkipsExactlyThatMany(bool seekable)
    {
        byte[] bytes = new byte[10_001];
        bytes[^1] = 0x5A;
        using var reader = Reader(bytes, seekable);

        reader.SkipBytes(10_000);

        Assert.Equal(0x5A, reader.ReadByte());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SkipBytes_Zero_LeavesThePositionAlone(bool seekable)
    {
        using var reader = Reader([0x7E], seekable);

        reader.SkipBytes(0);

        Assert.Equal(0x7E, reader.ReadByte());
    }

    public static TheoryData<long, bool> SkipPastTheEndData => new()
    {
        { 13, true },
        { 13, false },
        { 0x7FFFFFC0, true },
        { 0x7FFFFFC0, false },
        { 0x7FFFFFFFL * 4, true },
        { 0x7FFFFFFFL * 4, false },
    };

    [Theory]
    [MemberData(nameof(SkipPastTheEndData))]
    public void SkipBytes_PastTheEnd_ThrowsEndOfStreamExceptionWithoutAllocatingTheCount(long count, bool seekable)
    {
        using var reader = Reader(new byte[12], seekable);

        long allocated = AllocatedBy(() => Assert.Throws<EndOfStreamException>(() => reader.SkipBytes(count)));

        Assert.True(allocated < AllocationBudget, $"Allocated {allocated} bytes.");
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void SkipBytes_NegativeCount_ThrowsArgumentOutOfRangeException(long count)
    {
        using var reader = Reader(new byte[4], seekable: true);

        Assert.Throws<ArgumentOutOfRangeException>(() => reader.SkipBytes(count));
    }
}
