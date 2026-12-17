using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;

namespace EvilHop.Tests.Assets;

public class ParameterTests
{
    private static byte[] WrittenBytes(Parameter parameter)
    {
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true))
            parameter.WriteTo(writer);
        return stream.ToArray();
    }

    [Fact]
    public void RawParameter_WriteTo_RoundTripsBytesUnchanged()
    {
        byte[] bytes = [0xDE, 0xAD, 0xBE, 0xEF];
        var parameter = new RawParameter(bytes);

        Assert.Equal(bytes, WrittenBytes(parameter));
    }

    [Fact]
    public void RawParameter_CallerChangesTheArrayAfterward_KeepsTheBytesItWasGiven()
    {
        byte[] bytes = [0xDE, 0xAD, 0xBE, 0xEF];
        var parameter = new RawParameter(bytes);

        bytes[0] = 0x00;

        Assert.Equal<byte>([0xDE, 0xAD, 0xBE, 0xEF], parameter.Bytes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(5)]
    public void RawParameter_ArrayNotFourBytes_ThrowsArgumentException(int length) =>
        Assert.Throws<ArgumentException>(() => new RawParameter(new byte[length]));

    [Fact]
    public void ReadFour_ZeroAndNonZeroParameters_KeepsEachOnesBytes()
    {
        using var reader = new EndianReader(new MemoryStream([0, 0, 0, 0, 1, 2, 3, 4, 0, 0, 0, 5, 0, 0, 0, 0]), Endianness.Big);

        var parameters = RawParameter.ReadFour(reader, nameof(Link.Params));

        Assert.Equal<byte[]>(
            [[0, 0, 0, 0], [1, 2, 3, 4], [0, 0, 0, 5], [0, 0, 0, 0]],
            parameters.Select(p => ((RawParameter)p).Bytes.ToArray()));
    }

    // Zero parameters share their bytes, but each is its own parameter: replacing one's leaves the others.
    [Fact]
    public void ReadFour_ZeroParameters_AreEachTheirOwn()
    {
        using var reader = new EndianReader(new MemoryStream(new byte[16]), Endianness.Big);
        var parameters = RawParameter.ReadFour(reader, nameof(Link.Params));

        ((RawParameter)parameters[0]).Bytes = [9, 9, 9, 9];

        Assert.Equal([0, 0, 0, 0], ((RawParameter)parameters[1]).Bytes);
    }

    [Fact]
    public void FloatParameter_WriteTo_WritesBigEndianBytes()
    {
        var parameter = new FloatParameter(1.5f);

        Assert.Equal<byte>([0x3F, 0xC0, 0x00, 0x00], WrittenBytes(parameter));
    }

    [Fact]
    public void IntParameter_WriteTo_WritesBigEndianBytes()
    {
        var parameter = new IntParameter(0x12345678);

        Assert.Equal<byte>([0x12, 0x34, 0x56, 0x78], WrittenBytes(parameter));
    }

    [Fact]
    public void AssetIdParameter_WriteTo_WritesBigEndianBytes()
    {
        var parameter = new AssetIdParameter(new AssetId(0x12345678));

        Assert.Equal<byte>([0x12, 0x34, 0x56, 0x78], WrittenBytes(parameter));
    }
}
