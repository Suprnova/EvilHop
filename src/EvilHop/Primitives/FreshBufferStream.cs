namespace EvilHop.Primitives;

/// <summary>
/// A write-only <see cref="Stream"/> that writes into a new array each time it is
/// <see cref="Restart"/>ed, handing the bytes written out as a slice of that array rather than a copy.
/// </summary>
/// <remarks>
/// One stream, and one writer over it, can then write many records that each keep their own bytes: a
/// <see cref="MemoryStream"/> reuses its buffer, so each record would have to be copied out of it, and
/// a <see cref="MemoryStream"/> and writer per record cost more than the record for small ones.
/// </remarks>
internal sealed class FreshBufferStream : Stream
{
    private byte[] _buffer = [];
    private int _length;
    private int _position;

    /// <summary>
    /// Starts a new record in a new array of <paramref name="capacity"/> bytes, grown if the record
    /// needs more. The array before it is left as it was.
    /// </summary>
    public void Restart(int capacity)
    {
        _buffer = capacity > 0 ? new byte[capacity] : [];
        _length = 0;
        _position = 0;
    }

    /// <summary>The bytes written since the last <see cref="Restart"/>.</summary>
    public ReadOnlyMemory<byte> Written => _buffer.AsMemory(0, _length);

    public override bool CanRead => false;
    public override bool CanSeek => true;
    public override bool CanWrite => true;
    public override long Length => _length;

    public override long Position
    {
        get => _position;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, Array.MaxLength);
            _position = (int)value;
        }
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        int end = checked(_position + buffer.Length);
        EnsureCapacity(end);
        buffer.CopyTo(_buffer.AsSpan(_position));
        _position = end;
        _length = Math.Max(_length, end);
    }

    public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

    public override void WriteByte(byte value) => Write([value]);

    public override long Seek(long offset, SeekOrigin origin) => Position = origin switch
    {
        SeekOrigin.Begin => offset,
        SeekOrigin.Current => _position + offset,
        SeekOrigin.End => _length + offset,
        _ => throw new ArgumentOutOfRangeException(nameof(origin)),
    };

    /// <remarks>Bytes past a shortened length read as zero if it is lengthened again, as in a <see cref="MemoryStream"/>.</remarks>
    public override void SetLength(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, Array.MaxLength);
        int length = (int)value;
        EnsureCapacity(length);
        if (length < _length) _buffer.AsSpan(length, _length - length).Clear();
        _length = length;
        _position = Math.Min(_position, length);
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    /// <summary>Grows the array to hold <paramref name="needed"/> bytes, doubling so repeated writes stay cheap.</summary>
    private void EnsureCapacity(int needed)
    {
        if (needed <= _buffer.Length) return;
        int capacity = (int)Math.Clamp(Math.Max((long)_buffer.Length * 2, 256), needed, Array.MaxLength);
        Array.Resize(ref _buffer, capacity);
    }
}
