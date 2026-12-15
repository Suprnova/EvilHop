using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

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

    private static readonly FormatProfile Rotu = Serializer.Create(GameVersion.ROTU, Platform.GameCube).Profile;

    // Each reader paired with its default constructor. ROTU has every optional field of each.
    public static TheoryData<string> Readers => ["Link", "ScriptEvent", "ProgressEvent"];

    private static (Func<EndianReader, object> Read, Func<object> Create) ReaderOf(string name) => name switch
    {
        "Link" => (r => Link.Read(r, Rotu, 0), () => new Link()),
        "ScriptEvent" => (r => ScriptAsset.ScriptEvent.Read(r, Rotu), () => new ScriptAsset.ScriptEvent()),
        _ => (r => ProgressScriptAsset.ProgressEvent.Read(r, Rotu), () => new ProgressScriptAsset.ProgressEvent()),
    };

    // Reading made four zeroed parameters and replaced them, and copied each buffer the reader allocated.
    [Theory]
    [MemberData(nameof(Readers))]
    public void Read_LinkOrEvent_AllocatesWhatItsDefaultDoesAndTheFourBuffersItReads(string name)
    {
        var (read, create) = ReaderOf(name);
        using var stream = new MemoryStream(new byte[64]);
        using var reader = new EndianReader(stream, Endianness.Big);
        object? kept = read(reader);
        kept = create();
        kept = new byte[4];

        stream.Position = 0;
        long reading = Allocations.Of(() => kept = read(reader));
        long creating = Allocations.Of(() => kept = create());
        long buffer = Allocations.Of(() => kept = new byte[4]);

        Assert.Equal(creating + 4 * buffer, reading);
        GC.KeepAlive(kept);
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
