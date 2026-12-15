namespace EvilHop.Primitives;

/// <summary>
/// A read-only view of <paramref name="length"/> bytes of a seekable <paramref name="inner"/> stream from
/// <paramref name="start"/>, ending where they do: a reader over it can't run past them, as over a copy of
/// those bytes, without the copy.
/// </summary>
/// <remarks>Disposing it leaves <paramref name="inner"/> open.</remarks>
/// <param name="inner">The stream to view. Each read seeks it, so it is left wherever the last read ended.</param>
/// <param name="start">Where the view starts in <paramref name="inner"/>.</param>
/// <param name="length">How many bytes the view holds.</param>
internal sealed class StreamWindow(Stream inner, long start, long length) : Stream
{
    private long _position;

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => length;

    public override long Position
    {
        get => _position;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _position = value;
        }
    }

    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public override int Read(Span<byte> buffer)
    {
        long remaining = length - _position;
        if (remaining <= 0 || buffer.IsEmpty) return 0;

        inner.Position = start + _position;
        int read = inner.Read(buffer[..(int)Math.Min(buffer.Length, remaining)]);
        _position += read;
        return read;
    }

    public override long Seek(long offset, SeekOrigin origin) => Position = origin switch
    {
        SeekOrigin.Begin => offset,
        SeekOrigin.Current => _position + offset,
        _ => length + offset
    };

    public override void Flush() { }
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
