using EvilHop.Assets;
using EvilHop.Assets.Serialization;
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

    [Fact]
    public void ReadRemainingMemory_StreamExposingItsBuffer_IsASliceOfIt()
    {
        byte[] bytes = [0x01, 0x02, 0x03, 0x04, 0x05, 0x06];
        using var reader = new EndianReader(new MemoryStream(bytes, 1, 4, writable: false, publiclyVisible: true), Endianness.Big);
        reader.ReadByte();

        var remaining = reader.ReadRemainingMemory();

        Assert.True(System.Runtime.InteropServices.MemoryMarshal.TryGetArray(remaining, out var segment));
        Assert.Same(bytes, segment.Array);
        Assert.Equal(2, segment.Offset);
        Assert.Equal<byte>([0x03, 0x04, 0x05], remaining.ToArray());
        Assert.Equal(reader.BaseStream.Length, reader.BaseStream.Position);
    }

    [Fact]
    public void ReadRemainingMemory_StreamKeepingItsBufferPrivate_IsACopy()
    {
        byte[] bytes = [0x01, 0x02, 0x03, 0x04, 0x05, 0x06];
        using var reader = new EndianReader(new MemoryStream(bytes, 1, 4, writable: false), Endianness.Big);
        reader.ReadByte();

        var remaining = reader.ReadRemainingMemory();

        Assert.True(System.Runtime.InteropServices.MemoryMarshal.TryGetArray(remaining, out var segment));
        Assert.NotSame(bytes, segment.Array);
        Assert.Equal<byte>([0x03, 0x04, 0x05], remaining.ToArray());
        Assert.Equal(reader.BaseStream.Length, reader.BaseStream.Position);
    }

    /// <summary>A stream that reads like a <see cref="MemoryStream"/> but can't seek, as a network or pipe stream can't.</summary>
    private sealed class ForwardOnlyStream(byte[] bytes) : MemoryStream(bytes)
    {
        public override bool CanSeek => false;
    }

    private static EndianReader Reader(byte[] bytes, bool seekable) =>
        new(seekable ? new MemoryStream(bytes) : new ForwardOnlyStream(bytes), Endianness.Big);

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

        Allocations.AssertThrowsWithinBudget<EndOfStreamException>(() => reader.ReadBytes(count));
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
    [InlineData(true)]
    [InlineData(false)]
    public void ReadBytes_Span_FillsItFromTheStream(bool seekable)
    {
        using var reader = Reader([0x01, 0x02, 0x03, 0x04, 0x05], seekable);
        byte[] buffer = new byte[4];

        reader.ReadBytes(buffer.AsSpan());

        Assert.Equal([0x01, 0x02, 0x03, 0x04], buffer);
        Assert.Equal(0x05, reader.ReadByte());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadBytes_SpanLongerThanTheStream_ThrowsEndOfStreamException(bool seekable)
    {
        using var reader = Reader([0x01, 0x02, 0x03], seekable);

        Assert.Throws<EndOfStreamException>(() => reader.ReadBytes(new byte[4].AsSpan()));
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

        Allocations.AssertThrowsWithinBudget<EndOfStreamException>(() => reader.SkipBytes(count));
    }

    // Twelve bytes after a 2-byte read leave 10: room for 3 items of 3 bytes.
    [Theory]
    [InlineData(2L, 2)]
    [InlineData(3L, 3)]
    [InlineData(4L, 3)]
    [InlineData(uint.MaxValue, 3)]
    [InlineData(long.MaxValue, 3)]
    [InlineData(0L, 0)]
    [InlineData(-5L, 0)]
    public void CapacityFor_DeclaredCount_IsCappedAtWhatTheRestOfTheStreamHolds(long declared, int expected)
    {
        using var reader = Reader(new byte[12], seekable: true);
        reader.ReadUInt16();

        Assert.Equal(expected, reader.CapacityFor(declared, 3));
    }

    [Fact]
    public void CapacityFor_StreamThatCantSeek_IsZero()
    {
        using var reader = Reader(new byte[12], seekable: false);

        Assert.Equal(0, reader.CapacityFor(2, 3));
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void SkipBytes_NegativeCount_ThrowsArgumentOutOfRangeException(long count)
    {
        using var reader = Reader(new byte[4], seekable: true);

        Assert.Throws<ArgumentOutOfRangeException>(() => reader.SkipBytes(count));
    }

    private static readonly byte[] EightBytes = [0x40, 0x09, 0x21, 0xFB, 0x54, 0x44, 0x2D, 0x18];

    [Theory]
    [InlineData(Endianness.Big)]
    [InlineData(Endianness.Little)]
    public void ReadDouble_RespectsConstructedEndianness(Endianness endianness)
    {
        byte[] bytes = endianness == Endianness.Big ? EightBytes : [.. EightBytes.Reverse()];
        using var reader = Reader(endianness, bytes);

        Assert.Equal(Math.PI, reader.ReadDouble());
    }

    [Theory]
    [InlineData(Endianness.Big)]
    [InlineData(Endianness.Little)]
    public void ReadInt64_RespectsConstructedEndianness(Endianness endianness)
    {
        byte[] bytes = endianness == Endianness.Big ? [0xF1, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88] : [0x88, 0x77, 0x66, 0x55, 0x44, 0x33, 0x22, 0xF1];
        using var reader = Reader(endianness, bytes);

        Assert.Equal(unchecked((long)0xF122334455667788), reader.ReadInt64());
    }

    [Theory]
    [InlineData(Endianness.Big)]
    [InlineData(Endianness.Little)]
    public void ReadUInt64_RespectsConstructedEndianness(Endianness endianness)
    {
        byte[] bytes = endianness == Endianness.Big ? [0xF1, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88] : [0x88, 0x77, 0x66, 0x55, 0x44, 0x33, 0x22, 0xF1];
        using var reader = Reader(endianness, bytes);

        Assert.Equal(0xF122334455667788ul, reader.ReadUInt64());
    }

    /// <summary>Each number read, by its size in bytes.</summary>
    public static TheoryData<string, int> NumberReads => new()
    {
        { nameof(EndianReader.ReadInt16), 2 },
        { nameof(EndianReader.ReadUInt16), 2 },
        { nameof(EndianReader.ReadInt32), 4 },
        { nameof(EndianReader.ReadUInt32), 4 },
        { nameof(EndianReader.ReadSingle), 4 },
        { nameof(EndianReader.ReadDouble), 8 },
        { nameof(EndianReader.ReadInt64), 8 },
        { nameof(EndianReader.ReadUInt64), 8 },
    };

    private static object Read(EndianReader reader, string method) => method switch
    {
        nameof(EndianReader.ReadInt16) => (object)reader.ReadInt16(),
        nameof(EndianReader.ReadUInt16) => (object)reader.ReadUInt16(),
        nameof(EndianReader.ReadInt32) => (object)reader.ReadInt32(),
        nameof(EndianReader.ReadUInt32) => (object)reader.ReadUInt32(),
        nameof(EndianReader.ReadSingle) => (object)reader.ReadSingle(),
        nameof(EndianReader.ReadDouble) => (object)reader.ReadDouble(),
        nameof(EndianReader.ReadInt64) => (object)reader.ReadInt64(),
        nameof(EndianReader.ReadUInt64) => (object)reader.ReadUInt64(),
        _ => throw new ArgumentOutOfRangeException(nameof(method)),
    };

    [Theory]
    [MemberData(nameof(NumberReads))]
    public void ReadNumber_OneByteShort_ThrowsEndOfStreamExceptionNamingTheShortfall(string method, int size)
    {
        foreach (bool seekable in new[] { true, false })
        {
            using var reader = Reader(new byte[size - 1], seekable);

            var ex = Assert.Throws<EndOfStreamException>(() => Read(reader, method));

            Assert.Equal($"Expected to read {size} bytes, but only {size - 1} remained in the stream.", ex.Message);
        }
    }

    /// <summary>A stream that hands over at most one byte per read.</summary>
    private sealed class TricklingStream(byte[] bytes) : MemoryStream(bytes)
    {
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));
        public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(buffer.Length, 1)]);
    }

    [Theory]
    [MemberData(nameof(NumberReads))]
    public void ReadNumber_StreamGivingOneByteAtATime_ReadsTheWholeNumber(string method, int size)
    {
        byte[] bytes = [.. Enumerable.Range(0x41, size).Select(b => (byte)b)];
        using var whole = Reader(Endianness.Big, bytes);
        using var trickled = new EndianReader(new TricklingStream(bytes), Endianness.Big);

        Assert.Equal(Read(whole, method), Read(trickled, method));
        Assert.Equal(size, trickled.BaseStream.Position);
    }

    [Theory]
    [MemberData(nameof(NumberReads))]
    public void ReadNumber_DisposedReader_ThrowsObjectDisposedException(string method, int size)
    {
        using var stream = new MemoryStream(new byte[size]);
        var reader = new EndianReader(stream, Endianness.Big, leaveOpen: true);
        reader.Dispose();

        Assert.Throws<ObjectDisposedException>(() => Read(reader, method));
    }

    // They have no field kinds of their own: each is one 8-byte field of bytes, as when they read through ReadBytes.
    [Theory]
    [InlineData(nameof(EndianReader.ReadDouble))]
    [InlineData(nameof(EndianReader.ReadInt64))]
    [InlineData(nameof(EndianReader.ReadUInt64))]
    public void ReadEightByteNumber_Recorded_IsOneFieldOfBytes(string method)
    {
        using var stream = new MemoryStream(new byte[8]);
        var recorder = new FieldRecorder(stream, Endianness.Little);
        using var reader = new EndianReader(stream, Endianness.Little) { Recorder = recorder };

        Read(reader, method);

        Assert.Equal(
            [new FieldEntry(0, 8, FieldMap.Unnamed, FieldSurface.Logical, FieldKind.Bytes, Endianness.Little)],
            recorder.Build(8).Fields);
    }

    [Fact]
    public void ReadChars_BytesPastAscii_ReadsEachAsItsLatin1Character()
    {
        using var reader = Reader(Endianness.Big, [0x41, 0x80, 0xE9, 0xFF]);

        Assert.Equal("A\u0080éÿ", new string(reader.ReadChars(4)));
    }

    // Every number read, and the reads built from them, without a heap array each.
    [Fact]
    public void ReadNumbers_ManyTimes_AllocateNothing()
    {
        const int Rounds = 1000;
        const int RoundSize = (2 * 2) + (4 * 3) + (8 * 3) + 4 + 8 + 12 + 4 + 12 + 16;
        using var reader = Reader(Endianness.Big, new byte[RoundSize * (Rounds + 1)]);
        void Round()
        {
            reader.ReadInt16(); reader.ReadUInt16();
            reader.ReadInt32(); reader.ReadUInt32(); reader.ReadSingle();
            reader.ReadDouble(); reader.ReadInt64(); reader.ReadUInt64();
            reader.ReadAssetId(); reader.ReadVector2(); reader.ReadVector3();
            reader.ReadAssetId(); reader.ReadRgb(); reader.ReadRgba();
        }
        Round();

        long allocated = Allocations.Of(() =>
        {
            for (int i = 0; i < Rounds; i++) Round();
        });

        Assert.True(allocated < 1024, $"{Rounds} rounds allocated {allocated} bytes.");
    }
}
