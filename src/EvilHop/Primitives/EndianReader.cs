using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace EvilHop.Primitives;

/// <summary>
/// A <see cref="BinaryReader"/> that reads multi-byte primitives in a fixed <see cref="Primitives.Endianness"/>,
/// decided once at construction. Characters are Latin-1, a byte each.
/// </summary>
/// <param name="input">The stream to read from.</param>
/// <param name="endianness">The byte order to read multi-byte fields in.</param>
/// <param name="leaveOpen">Whether or not <paramref name="input"/> is left open after this reader is disposed.</param>
public sealed class EndianReader(Stream input, Endianness endianness, bool leaveOpen = false)
    : BinaryReader(input, Encoding.Latin1, leaveOpen)
{
    /// <summary>The byte order this reader was constructed with.</summary>
    public Endianness Endianness { get; } = endianness;

    /// <summary>Records each read as a field, when a <see cref="FieldMap"/> is being built.</summary>
    internal FieldRecorder? Recorder { get; set; }

    /// <summary>
    /// A reader over the same stream in <paramref name="endianness"/>, recorded alongside this one:
    /// this reader when it already reads in that order.
    /// </summary>
    /// <remarks>Never needs disposing: it leaves the stream open and owns nothing else.</remarks>
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Thin, non-owning wrapper over this reader's own stream - see remarks.")]
    internal EndianReader WithEndianness(Endianness endianness) => endianness == Endianness
        ? this
        : new(BaseStream, endianness, leaveOpen: true) { Recorder = Recorder };

    /// <summary>
    /// The most bytes a read allocates before checking that the stream holds them, and the step a read
    /// from a stream that can't seek grows by.
    /// </summary>
    private const int ChunkSize = 64 * 1024;

    /// <summary>The most <see cref="SkipBytes"/> reads at a time from a stream that can't seek.</summary>
    private const int SkipBufferSize = 4 * 1024;

    private FieldRead Record(FieldKind kind) => new(Recorder, kind, Endianness);

    /// <inheritdoc cref="ReadBytes(long)"/>
    public override byte[] ReadBytes(int count) => ReadBytes((long)count);

    /// <summary>
    /// Reads <paramref name="count"/> bytes, throwing <see cref="EndOfStreamException"/> instead of
    /// silently returning fewer if the stream runs out first - every codec that reads a fixed-size
    /// field goes through this. The multi-byte number reads check the same way into a stack buffer,
    /// without allocating.
    /// </summary>
    /// <remarks>
    /// <paramref name="count"/> is often a length the stream itself declares, so a read of more than 64 KiB
    /// allocates only what the stream holds: a seekable stream is checked for <paramref name="count"/>
    /// bytes before anything is allocated, and any other stream is read in growing chunks.
    /// </remarks>
    /// <param name="count">The number of bytes to read.</param>
    /// <returns>The <paramref name="count"/> bytes read.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="count"/> bytes.</exception>
    /// <exception cref="InvalidDataException"><paramref name="count"/> is more than one array can hold.</exception>
    public byte[] ReadBytes(long count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        using var read = Record(FieldKind.Bytes);
        if (count <= ChunkSize) return ReadExactly((int)count);

        if (!BaseStream.CanSeek) return ReadChunked(count);

        ThrowIfPastEnd(count);
        return count <= Array.MaxLength ? ReadExactly((int)count) : throw TooLong(count);
    }

    /// <summary>
    /// Fills <paramref name="buffer"/> from the stream, recorded as <see cref="ReadBytes(long)"/> records a read of
    /// its length, without allocating.
    /// </summary>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="buffer"/> is full.</exception>
    internal void ReadBytes(Span<byte> buffer)
    {
        using var read = Record(FieldKind.Bytes);
        Fill(buffer);
    }

    /// <summary>
    /// Fills <paramref name="values"/> from the stream in one read, recorded as one <see cref="FieldKind.Bytes"/>
    /// field, without allocating.
    /// </summary>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="values"/> is full.</exception>
    internal void ReadUInt32s(Span<uint> values)
    {
        ReadBytes(MemoryMarshal.AsBytes(values));
        ToHostOrder(values);
    }

    /// <summary>
    /// Reads <paramref name="count"/> numbers as <see cref="ReadBytes(long)"/> reads their bytes, so a count the
    /// stream can't back allocates only what the stream holds.
    /// </summary>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="count"/> numbers.</exception>
    /// <exception cref="InvalidDataException">The numbers are more bytes than one array can hold.</exception>
    internal uint[] ReadUInt32s(uint count)
    {
        uint[] values = MemoryMarshal.Cast<byte, uint>(ReadBytes((long)count * sizeof(uint))).ToArray();
        ToHostOrder(values);
        return values;
    }

    private void ToHostOrder(Span<uint> values)
    {
        if (Endianness == Endianness.Big == BitConverter.IsLittleEndian)
            BinaryPrimitives.ReverseEndianness(values, values);
    }

    /// <summary>
    /// Reads past <paramref name="count"/> bytes without keeping them: a seekable stream seeks, any other
    /// is read through a small buffer, so no length allocates its own size.
    /// </summary>
    /// <remarks>Recorded as one <see cref="FieldKind.Bytes"/> field, as <see cref="ReadBytes(long)"/> would be.</remarks>
    /// <param name="count">The number of bytes to skip.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="count"/> bytes.</exception>
    public void SkipBytes(long count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        using var read = Record(FieldKind.Bytes);
        if (count == 0) return;
        if (BaseStream.CanSeek)
        {
            ThrowIfPastEnd(count);
            BaseStream.Seek(count, SeekOrigin.Current);
            return;
        }

        // Pooled, not on the stack: a stack buffer is cleared at every call, whatever the count.
        byte[] buffer = ArrayPool<byte>.Shared.Rent((int)Math.Min(count, SkipBufferSize));
        try
        {
            for (long skipped = 0; skipped < count;)
            {
                int got = BaseStream.Read(buffer, 0, (int)Math.Min(buffer.Length, count - skipped));
                if (got == 0) throw EndOfStream(count, skipped);
                skipped += got;
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Fills <paramref name="buffer"/> from the stream, as <see cref="ReadBytes(long)"/> reads a short
    /// count but without allocating: each number read goes through this.
    /// </summary>
    /// <exception cref="EndOfStreamException">The stream ends before <paramref name="buffer"/> is full.</exception>
    private void Fill(Span<byte> buffer)
    {
        int filled = 0;
        while (filled < buffer.Length)
        {
            int got = base.Read(buffer[filled..]);
            if (got == 0) throw EndOfStream(buffer.Length, filled);
            filled += got;
        }
    }

    private byte[] ReadExactly(int count)
    {
        byte[] bytes = base.ReadBytes(count);
        return bytes.Length == count ? bytes : throw EndOfStream(count, bytes.Length);
    }

    /// <summary>
    /// Reads <paramref name="count"/> bytes into a buffer that at most doubles what has been read so far,
    /// so a stream that ends early has cost about what it held.
    /// </summary>
    private byte[] ReadChunked(long count)
    {
        byte[] bytes = new byte[ChunkSize];
        int filled = 0;
        while (filled < count)
        {
            if (filled == bytes.Length)
            {
                if (bytes.Length == Array.MaxLength) throw TooLong(count);
                Array.Resize(ref bytes, (int)Math.Min(Math.Min(count, Array.MaxLength), 2L * bytes.Length));
            }
            int got = BaseStream.Read(bytes, filled, bytes.Length - filled);
            if (got == 0) throw EndOfStream(count, filled);
            filled += got;
        }
        return bytes;
    }

    /// <summary>Throws when a seekable stream holds fewer than <paramref name="count"/> bytes past its position.</summary>
    private void ThrowIfPastEnd(long count)
    {
        if (!BaseStream.CanSeek) return;
        long remaining = Math.Max(0, BaseStream.Length - BaseStream.Position);
        if (count > remaining) throw EndOfStream(count, remaining);
    }

    /// <summary>
    /// A capacity to reserve for <paramref name="declared"/> items the stream says follow, each at least
    /// <paramref name="bytesEach"/> bytes: no more than the rest of a seekable stream can hold, so a count
    /// it can't back reserves only what is there, and nothing for a stream that can't seek.
    /// </summary>
    internal int CapacityFor(long declared, int bytesEach)
    {
        if (declared <= 0 || !BaseStream.CanSeek) return 0;
        long remaining = Math.Max(0, BaseStream.Length - BaseStream.Position);
        return (int)Math.Min(Math.Min(declared, remaining / bytesEach), Array.MaxLength);
    }

    private static EndOfStreamException EndOfStream(long count, long remaining) =>
        new($"Expected to read {count} bytes, but only {remaining} remained in the stream.");

    private static InvalidDataException TooLong(long count) => new($"Can't read {count} bytes into one array.");

    /// <inheritdoc/>
    public override byte ReadByte()
    {
        using var read = Record(FieldKind.U8);
        return base.ReadByte();
    }

    /// <inheritdoc/>
    public override sbyte ReadSByte()
    {
        using var read = Record(FieldKind.S8);
        return base.ReadSByte();
    }

    /// <inheritdoc/>
    public override short ReadInt16()
    {
        using var read = Record(FieldKind.S16);
        Span<byte> bytes = stackalloc byte[2];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadInt16BigEndian(bytes)
            : BinaryPrimitives.ReadInt16LittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override ushort ReadUInt16()
    {
        using var read = Record(FieldKind.U16);
        Span<byte> bytes = stackalloc byte[2];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadUInt16BigEndian(bytes)
            : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override int ReadInt32()
    {
        using var read = Record(FieldKind.S32);
        Span<byte> bytes = stackalloc byte[4];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadInt32BigEndian(bytes)
            : BinaryPrimitives.ReadInt32LittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override uint ReadUInt32()
    {
        using var read = Record(FieldKind.U32);
        Span<byte> bytes = stackalloc byte[4];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadUInt32BigEndian(bytes)
            : BinaryPrimitives.ReadUInt32LittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override float ReadSingle()
    {
        using var read = Record(FieldKind.F32);
        Span<byte> bytes = stackalloc byte[4];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadSingleBigEndian(bytes)
            : BinaryPrimitives.ReadSingleLittleEndian(bytes);
    }

    // The 8-byte reads have no field kinds of their own, and are recorded as the bytes they read.

    /// <inheritdoc/>
    public override double ReadDouble()
    {
        using var read = Record(FieldKind.Bytes);
        Span<byte> bytes = stackalloc byte[8];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadDoubleBigEndian(bytes)
            : BinaryPrimitives.ReadDoubleLittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override long ReadInt64()
    {
        using var read = Record(FieldKind.Bytes);
        Span<byte> bytes = stackalloc byte[8];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadInt64BigEndian(bytes)
            : BinaryPrimitives.ReadInt64LittleEndian(bytes);
    }

    /// <inheritdoc/>
    public override ulong ReadUInt64()
    {
        using var read = Record(FieldKind.Bytes);
        Span<byte> bytes = stackalloc byte[8];
        Fill(bytes);
        return Endianness == Endianness.Big
            ? BinaryPrimitives.ReadUInt64BigEndian(bytes)
            : BinaryPrimitives.ReadUInt64LittleEndian(bytes);
    }

    /// <summary>Reads two consecutive <see cref="ReadSingle"/>s as a <see cref="Vector2"/>.</summary>
    public Vector2 ReadVector2()
    {
        using var read = Record(FieldKind.Vector2);
        return new(ReadSingle(), ReadSingle());
    }

    /// <summary>Reads three consecutive <see cref="ReadSingle"/>s as a <see cref="Vector3"/>.</summary>
    public Vector3 ReadVector3()
    {
        using var read = Record(FieldKind.Vector3);
        return new(ReadSingle(), ReadSingle(), ReadSingle());
    }

    /// <summary>Reads an <see cref="AssetId"/>.</summary>
    public AssetId ReadAssetId()
    {
        using var read = Record(FieldKind.AssetId);
        return new(ReadUInt32());
    }

    /// <summary>Reads three consecutive <see cref="ReadSingle"/>s as an <see cref="Rgb"/>.</summary>
    public Rgb ReadRgb()
    {
        using var read = Record(FieldKind.Rgb);
        return new(ReadSingle(), ReadSingle(), ReadSingle());
    }

    /// <summary>Reads three consecutive bytes, each scaled from 0-255 to 0-1, as an <see cref="Rgb"/>.</summary>
    public Rgb ReadRgb24()
    {
        using var read = Record(FieldKind.Rgb24);
        return new(ReadByte() / 255f, ReadByte() / 255f, ReadByte() / 255f);
    }

    /// <summary>Reads four consecutive <see cref="ReadSingle"/>s as an <see cref="Rgba"/>.</summary>
    public Rgba ReadRgba()
    {
        using var read = Record(FieldKind.Rgba);
        return new(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
    }

    /// <summary>Reads four consecutive bytes, each scaled from 0-255 to 0-1, as an <see cref="Rgba"/>.</summary>
    public Rgba ReadRgba32()
    {
        using var read = Record(FieldKind.Rgba32);
        return new(ReadByte() / 255f, ReadByte() / 255f, ReadByte() / 255f, ReadByte() / 255f);
    }

    /// <summary>Reads every byte remaining between the current position and the end of the stream.</summary>
    public byte[] ReadRemainingBytes() => ReadBytes(BaseStream.Length - BaseStream.Position);

    /// <summary>
    /// Reads every byte remaining, as <see cref="ReadRemainingBytes"/> does, but from a
    /// <see cref="MemoryStream"/> whose buffer is publicly visible as a slice of that buffer rather
    /// than a copy: the stream's creator, by exposing its buffer, lets what is read keep it.
    /// </summary>
    internal ReadOnlyMemory<byte> ReadRemainingMemory()
    {
        if (BaseStream is not MemoryStream memory || !memory.TryGetBuffer(out var buffer)) return ReadRemainingBytes();

        using var read = Record(FieldKind.Bytes);
        int position = (int)memory.Position;
        int remaining = Math.Max(0, (int)memory.Length - position);
        memory.Position = position + remaining;
        return buffer.AsMemory(position, remaining);
    }
}
