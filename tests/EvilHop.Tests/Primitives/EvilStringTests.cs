using EvilHop.Primitives;

namespace EvilHop.Tests.Primitives;

public class EvilStringTests
{
    public static IEnumerable<object[]> EvilStringData =>
    [
        [new byte[] { 0x00, 0x00 }, ""],
        [new byte[] { 0x54, 0x75, 0x65, 0x20, 0x41, 0x75, 0x67, 0x20, 0x30, 0x36, 0x20,
            0x31, 0x32, 0x3A, 0x32, 0x31, 0x3A, 0x31, 0x34, 0x20, 0x32, 0x30, 0x30, 0x32, 0x0A, 0x00,
        }, "Tue Aug 06 12:21:14 2002\n"],
        [new byte[] { 0x5F, 0x50, 0x52, 0x4A, 0x5F, 0x56, 0x57, 0x45, 0x50, 0x5F, 0x57,
            0x49, 0x54, 0x43, 0x48, 0x44, 0x4F, 0x43, 0x54, 0x4F, 0x52, 0x00,
        }, "_PRJ_VWEP_WITCHDOCTOR"],
        [new byte[] { 0x63, 0x73, 0x64, 0x5F, 0x6A, 0x75, 0x6D, 0x70, 0x73, 0x70, 0x72,
            0x69, 0x6E, 0x67, 0x5F, 0x30, 0x30, 0x2E, 0x61, 0x6E, 0x6D, 0x00,
        }, "csd_jumpspring_00.anm"],
        [new byte[] { 0x5C, 0x5C, 0x6A, 0x6F, 0x62, 0x5C, 0x73, 0x64, 0x32, 0x5C, 0x5C,
            0x63, 0x67, 0x5C, 0x63, 0x68, 0x72, 0x5C, 0x70, 0x32, 0x5C, 0x73, 0x64, 0x5C, 0x6C, 0x61,
            0x74, 0x65, 0x73, 0x74, 0x5C, 0x63, 0x73, 0x64, 0x5F, 0x6A, 0x75, 0x6D, 0x70, 0x73, 0x70,
            0x72, 0x69, 0x6E, 0x67, 0x5F, 0x30, 0x30, 0x2E, 0x61, 0x6E, 0x6D, 0x00, 0x00,
        }, "\\\\job\\sd2\\\\cg\\chr\\p2\\sd\\latest\\csd_jumpspring_00.anm"],
    ];

    [Theory]
    [MemberData(nameof(EvilStringData))]
    public void EvilString_ReadEvilString_ExpectedValue(byte[] data, string expected)
    {
        using BinaryReader reader = new(new MemoryStream(data));

        string value = reader.ReadEvilString();

        Assert.Equal(expected, value);
    }

    // The games read the padding byte and ignore its value.
    [Theory]
    [InlineData(0x01)]
    [InlineData(0x33)]
    [InlineData(0xFF)]
    public void EvilString_ReadEvilString_NonZeroPaddingByte_ReadsTheStringAndSkipsThePadding(byte padding)
    {
        using BinaryReader reader = new(new MemoryStream([0x41, 0x42, 0x00, padding, 0x43, 0x00]));

        string first = reader.ReadEvilString();
        string second = reader.ReadEvilString();

        Assert.Equal("AB", first);
        Assert.Equal("C", second);
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0x33)]
    [InlineData(0xFF)]
    public void EvilString_ReadThenWrite_NonZeroPaddingByte_WritesZeroPadding(byte padding)
    {
        using BinaryReader reader = new(new MemoryStream([0x41, 0x42, 0x00, padding]));
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);

        writer.WriteEvilString(reader.ReadEvilString());

        Assert.Equal([0x41, 0x42, 0x00, 0x00], stream.ToArray());
    }

    [Theory]
    [MemberData(nameof(EvilStringData))]
    public void EvilString_WriteEvilString_ExpectedBytes(byte[] data, string value)
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);

        writer.WriteEvilString(value);

        Assert.Equal(data, stream.ToArray());
    }

    // Each side of the 128-byte stack buffer, for reading and for writing with padding.
    [Theory]
    [InlineData(125)]
    [InlineData(126)]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(129)]
    [InlineData(1000)]
    public void EvilString_WriteThenRead_LongString_RoundTrips(int length)
    {
        string value = new([.. Enumerable.Range(0, length).Select(i => (char)('a' + i % 26))]);
        using MemoryStream stream = new();
        using (BinaryWriter writer = new(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            writer.WriteEvilString(value);

        Assert.Equal(length % 2 == 0 ? length + 2 : length + 1, stream.Length);
        stream.Position = 0;
        using BinaryReader reader = new(stream);
        Assert.Equal(value, reader.ReadEvilString());
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact]
    public void EvilString_ReadThenWrite_EveryByteAStringCanHold_ReproducesThem()
    {
        byte[] data = [.. Enumerable.Range(1, 255).Select(b => (byte)b), 0x00];
        using BinaryReader reader = new(new MemoryStream(data));

        string value = reader.ReadEvilString();

        Assert.Equal(new string([.. Enumerable.Range(1, 255).Select(b => (char)b)]), value);
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.WriteEvilString(value);
        Assert.Equal(data, stream.ToArray());
    }

    [Fact]
    public void EvilString_WriteEvilString_AccentedLetter_WritesItsLatin1Byte()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);

        writer.WriteEvilString("Décor");

        Assert.Equal([0x44, 0xE9, 0x63, 0x6F, 0x72, 0x00], stream.ToArray());
    }

    // Past U+00FF there is no byte for the character: the closest Latin-1 one, or '?' for each half of a
    // surrogate pair and anything else.
    [Theory]
    [InlineData("a😀", new byte[] { 0x61, 0x3F, 0x3F, 0x00 })]
    [InlineData("中", new byte[] { 0x3F, 0x00 })]
    [InlineData("ā", new byte[] { 0x61, 0x00 })]
    public void EvilString_WriteEvilString_CharacterPastLatin1_WritesAReplacement(string value, byte[] expected)
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);

        writer.WriteEvilString(value);

        Assert.Equal(expected, stream.ToArray());
    }

    [Fact]
    public void EvilString_WriteEvilString_Null_ThrowsArgumentNullException()
    {
        using BinaryWriter writer = new(new MemoryStream());

        Assert.Throws<ArgumentNullException>(() => writer.WriteEvilString(null!));
    }

    public static TheoryData<byte[]> TruncatedStrings => new(
        [],
        [0x41, 0x42],
        [0x41, 0x42, 0x00],
        [0x00]);

    // The terminator or, after an even-length string, the padding byte is missing.
    [Theory]
    [MemberData(nameof(TruncatedStrings))]
    public void EvilString_ReadEvilString_Truncated_ThrowsEndOfStreamException(byte[] data)
    {
        using BinaryReader reader = new(new MemoryStream(data));

        Assert.Throws<EndOfStreamException>(() => reader.ReadEvilString());
    }

    [Theory]
    [MemberData(nameof(TruncatedStrings))]
    public void EvilString_ReadEvilString_TruncatedOnAnEndianReader_ThrowsEndOfStreamException(byte[] data)
    {
        using EndianReader reader = new(new MemoryStream(data), Endianness.Big);

        Assert.Throws<EndOfStreamException>(() => reader.ReadEvilString());
    }
}
