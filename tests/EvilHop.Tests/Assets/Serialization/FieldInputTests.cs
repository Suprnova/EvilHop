using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Primitives;

namespace EvilHop.Tests.Assets.Serialization;

public class FieldInputTests
{
    private const string Count = nameof(Count);
    private const string Items = nameof(Items);

    private static EndianReader ReaderOf(FieldInput input, Endianness order = Endianness.Big)
    {
        var stream = new MemoryStream(new byte[input.Length]);
        return new EndianReader(stream, order) { Recorder = new FieldRecorder(stream, order, input) };
    }

    [Theory]
    [InlineData(Endianness.Big)]
    [InlineData(Endianness.Little)]
    public void Provide_FieldWithAValue_IsReadAsItInItsOrder(Endianness order)
    {
        using var reader = ReaderOf(new FieldInput("Count=258 Items[1].Count=7"), order);

        Assert.Equal(0u, reader.ReadUInt32());
        Assert.Equal(258, reader.ReadUInt16(Count));
        using (reader.Field(Items, 0)) Assert.Equal(0, reader.ReadByte(Count));
        using (reader.Field(Items, 1)) Assert.Equal(7, reader.ReadByte(Count));
        Assert.Equal(8, reader.BaseStream.Position);
    }

    [Fact]
    public void Provide_FieldInAnotherByteOrder_IsReadAsItsValue()
    {
        using var reader = ReaderOf(new FieldInput("Count=258"));

        Assert.Equal(258, reader.WithEndianness(Endianness.Little).ReadInt32(Count));
    }

    [Fact]
    public void Provide_UnnamedReads_AreCountedUnderTheirScope()
    {
        using var reader = ReaderOf(new FieldInput("Unnamed#2=5 Items[0].Unnamed=9"));

        Assert.Equal(0u, reader.ReadUInt32());
        using (reader.Field(Items, 0)) Assert.Equal(9u, reader.ReadUInt32());
        Assert.Equal(5u, reader.ReadUInt32());
    }

    [Fact]
    public void Provide_ReadPastTheEnd_WritesNothing()
    {
        using var reader = ReaderOf(new FieldInput("Count=1 End=2"));

        Assert.Throws<EndOfStreamException>(() => reader.ReadUInt32(Count));
        Assert.Equal(2, reader.BaseStream.Length);
    }

    [Theory]
    [InlineData(Endianness.Big)]
    [InlineData(Endianness.Little)]
    public void Provide_Bytes_StartWithTheNumberLittleEndian(Endianness order)
    {
        using var reader = ReaderOf(new FieldInput("Count=859984710"), order);

        Assert.Equal("FSB3\0"u8.ToArray(), reader.ReadBytes(5, Count));
    }

    [Fact]
    public void Provide_FieldThatIsNoIntegerNorBytes_ThrowsInvalidOperationException()
    {
        using var reader = ReaderOf(new FieldInput("Count=1"));

        Assert.Throws<InvalidOperationException>(() => reader.ReadSingle(Count));
    }

    [Theory]
    [InlineData("", FieldInput.DefaultLength)]
    [InlineData("End=136", 136)]
    [InlineData("Count=1 End=0", 0)]
    public void Length_IsTheEndGivenOrTheDefault(string text, int length) => Assert.Equal(length, new FieldInput(text).Length);

    [Theory]
    [InlineData("Count")]
    [InlineData("Count=0x10")]
    [InlineData("Count=-1")]
    [InlineData("Count=1=2")]
    public void Constructor_MalformedSetting_ThrowsFormatException(string text) =>
        Assert.Throws<FormatException>(() => new FieldInput(text));
}
