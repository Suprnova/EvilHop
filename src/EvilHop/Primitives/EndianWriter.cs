using EvilHop.Common;
using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace EvilHop.Primitives;

/// <summary>
/// A <see cref="BinaryWriter"/> that writes multi-byte primitives in a fixed <see cref="Primitives.Endianness"/>,
/// decided once at construction. Characters are Latin-1, a byte each.
/// </summary>
/// <param name="output">The stream to write to.</param>
/// <param name="endianness">The byte order to write multi-byte fields in.</param>
/// <param name="leaveOpen">Whether or not <paramref name="output"/> is left open after this writer is disposed.</param>
public sealed class EndianWriter(Stream output, Endianness endianness, bool leaveOpen = false)
    : BinaryWriter(output, Encoding.Latin1, leaveOpen)
{
    /// <summary>The byte order this writer was constructed with.</summary>
    public Endianness Endianness { get; } = endianness;

    /// <inheritdoc/>
    /// <remarks>
    /// Writes straight to the stream. <see cref="BinaryWriter"/> sends a derived writer's spans through
    /// a pooled array to <see cref="BinaryWriter.Write(byte[], int, int)"/>, in case it overrides that;
    /// this writer is sealed and doesn't, and every number it writes is a span.
    /// </remarks>
    public override void Write(ReadOnlySpan<byte> buffer) => OutStream.Write(buffer);

    /// <summary>
    /// The stream's position, read without the flush <see cref="BinaryWriter.BaseStream"/> makes. Only a
    /// stream that can seek has one.
    /// </summary>
    internal long Position => OutStream.Position;

    /// <summary>The bytes a <see cref="WriteZeros"/> writes at a time.</summary>
    private const int ZeroChunkSize = 64;

    /// <summary>Writes <paramref name="count"/> zero bytes, padding or a field stored as zero, without allocating.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    internal void WriteZeros(long count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        Span<byte> zeros = stackalloc byte[ZeroChunkSize];
        zeros.Clear();
        for (; count > 0; count -= ZeroChunkSize)
            Write(zeros[..(int)Math.Min(count, ZeroChunkSize)]);
    }

    /// <summary>The numbers a <see cref="WriteUInt32s"/> writes at a time.</summary>
    private const int NumberChunkSize = 64;

    /// <summary>Writes <paramref name="values"/> a chunk at a time rather than one by one, without allocating.</summary>
    internal void WriteUInt32s(ReadOnlySpan<uint> values)
    {
        Span<uint> chunk = stackalloc uint[Math.Min(values.Length, NumberChunkSize)];
        while (!values.IsEmpty)
        {
            int count = Math.Min(values.Length, chunk.Length);
            values[..count].CopyTo(chunk);
            if (Endianness == Endianness.Big == BitConverter.IsLittleEndian)
                BinaryPrimitives.ReverseEndianness(chunk[..count], chunk);
            Write(MemoryMarshal.AsBytes(chunk[..count]));
            values = values[count..];
        }
    }

    /// <inheritdoc/>
    public override void Write(short value)
    {
        Span<byte> bytes = stackalloc byte[2];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteInt16BigEndian(bytes, value);
        else BinaryPrimitives.WriteInt16LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(ushort value)
    {
        Span<byte> bytes = stackalloc byte[2];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteUInt16BigEndian(bytes, value);
        else BinaryPrimitives.WriteUInt16LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(int value)
    {
        Span<byte> bytes = stackalloc byte[4];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteInt32BigEndian(bytes, value);
        else BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(uint value)
    {
        Span<byte> bytes = stackalloc byte[4];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        else BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(float value)
    {
        Span<byte> bytes = stackalloc byte[4];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteSingleBigEndian(bytes, value);
        else BinaryPrimitives.WriteSingleLittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(double value)
    {
        Span<byte> bytes = stackalloc byte[8];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteDoubleBigEndian(bytes, value);
        else BinaryPrimitives.WriteDoubleLittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(long value)
    {
        Span<byte> bytes = stackalloc byte[8];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteInt64BigEndian(bytes, value);
        else BinaryPrimitives.WriteInt64LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <inheritdoc/>
    public override void Write(ulong value)
    {
        Span<byte> bytes = stackalloc byte[8];
        if (Endianness == Endianness.Big) BinaryPrimitives.WriteUInt64BigEndian(bytes, value);
        else BinaryPrimitives.WriteUInt64LittleEndian(bytes, value);
        Write(bytes);
    }

    /// <summary>Writes a <see cref="Vector2"/> as two consecutive <see cref="Write(float)"/>s.</summary>
    public void Write(Vector2 value)
    {
        Write(value.X);
        Write(value.Y);
    }

    /// <summary>Writes a <see cref="Vector3"/> as three consecutive <see cref="Write(float)"/>s.</summary>
    public void Write(Vector3 value)
    {
        Write(value.X);
        Write(value.Y);
        Write(value.Z);
    }

    /// <summary>Writes an <see cref="AssetId"/>.</summary>
    public void Write(AssetId value) => Write(value.Value);

    /// <summary>Writes an <see cref="Rgb"/> as three consecutive <see cref="Write(float)"/>s.</summary>
    public void Write(Rgb value)
    {
        Write(value.R);
        Write(value.G);
        Write(value.B);
    }

    /// <summary>Writes an <see cref="Rgb"/> as three consecutive bytes, each channel scaled from 0-1 to 0-255.</summary>
    public void WriteRgb24(Rgb value)
    {
        Write(ToByte(value.R));
        Write(ToByte(value.G));
        Write(ToByte(value.B));
    }

    /// <summary>Writes an <see cref="Rgba"/> as four consecutive <see cref="Write(float)"/>s.</summary>
    public void Write(Rgba value)
    {
        Write(value.R);
        Write(value.G);
        Write(value.B);
        Write(value.A);
    }

    /// <summary>Writes an <see cref="Rgba"/> as four consecutive bytes, each channel scaled from 0-1 to 0-255.</summary>
    public void WriteRgba32(Rgba value)
    {
        Write(ToByte(value.R));
        Write(ToByte(value.G));
        Write(ToByte(value.B));
        Write(ToByte(value.A));
    }

    private static byte ToByte(float channel) => (byte)Math.Clamp(MathF.Round(channel * 255f), 0f, 255f);
}
