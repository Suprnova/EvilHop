using EvilHop.Primitives;
using System.Runtime.InteropServices;

namespace EvilHop.Tests.Primitives;

public sealed class FreshBufferStreamTests : IDisposable
{
    private readonly FreshBufferStream _stream = new();

    public void Dispose() => _stream.Dispose();

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(64)]
    public void Restart_ThenWrite_HandsOutTheBytesWritten(int capacity)
    {
        _stream.Restart(capacity);

        _stream.Write([0x0A, 0x0B, 0x0C]);

        Assert.Equal([0x0A, 0x0B, 0x0C], _stream.Written.ToArray());
    }

    [Fact]
    public void Restart_LeavesTheBytesOfTheRecordBeforeAsTheyWere()
    {
        _stream.Restart(2);
        _stream.Write([0x01, 0x02]);
        var first = _stream.Written;

        _stream.Restart(2);
        _stream.Write([0x03, 0x04]);

        Assert.Equal([0x01, 0x02], first.ToArray());
        Assert.Equal([0x03, 0x04], _stream.Written.ToArray());
    }

    [Fact]
    public void Written_RecordFillingItsCapacity_IsTheWholeArrayNotACopy()
    {
        _stream.Restart(4);

        _stream.Write([0x01, 0x02, 0x03, 0x04]);

        Assert.True(MemoryMarshal.TryGetArray(_stream.Written, out var segment));
        Assert.Equal(4, segment.Array!.Length);
        Assert.Equal(0, segment.Offset);
    }

    [Theory]
    [InlineData(0, 1000)]
    [InlineData(1, 300)]
    [InlineData(256, 257)]
    public void Write_PastTheCapacity_GrowsAndKeepsEarlierBytes(int capacity, int length)
    {
        byte[] data = [.. Enumerable.Range(0, length).Select(i => (byte)(i * 7))];
        _stream.Restart(capacity);

        _stream.Write(data.AsSpan(0, 1));
        _stream.Write(data.AsSpan(1));

        Assert.Equal(data, _stream.Written.ToArray());
    }

    [Fact]
    public void Position_SetBack_OverwritesWithoutChangingTheLength()
    {
        _stream.Restart(8);
        _stream.Write([0x01, 0x02, 0x03, 0x04]);

        _stream.Position = 1;
        _stream.WriteByte(0xFF);

        Assert.Equal(4, _stream.Length);
        Assert.Equal([0x01, 0xFF, 0x03, 0x04], _stream.Written.ToArray());
    }

    [Fact]
    public void Position_SetPastTheEnd_FillsTheGapWithZeros()
    {
        _stream.Restart(0);
        _stream.WriteByte(0x01);

        _stream.Seek(2, SeekOrigin.Current);
        _stream.WriteByte(0x02);

        Assert.Equal([0x01, 0x00, 0x00, 0x02], _stream.Written.ToArray());
    }

    [Fact]
    public void SetLength_ShortenedThenLengthened_ReadsZerosPastTheShortenedEnd()
    {
        _stream.Restart(4);
        _stream.Write([0x01, 0x02, 0x03, 0x04]);

        _stream.SetLength(1);
        _stream.SetLength(4);

        Assert.Equal([0x01, 0x00, 0x00, 0x00], _stream.Written.ToArray());
    }

    [Fact]
    public void Restart_StartsAtPositionZero()
    {
        _stream.Restart(4);
        _stream.Write([0x01, 0x02]);

        _stream.Restart(4);

        Assert.Equal(0, _stream.Position);
        Assert.Equal(0, _stream.Length);
    }
}
