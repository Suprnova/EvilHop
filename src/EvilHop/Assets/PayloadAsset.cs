using EvilHop.Common;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="Asset"/> whose body is a file embedded verbatim in the archive, such as
/// a RenderWare stream, a Bink video, or an audio stream.
/// </summary>
public abstract class PayloadAsset(AssetType type) : Asset(type)
{
    /// <summary>The embedded file.</summary>
    /// <remarks>
    /// Read-only, since it may be a slice of bytes this asset doesn't own: payloads read by an
    /// <see cref="AssetView"/> share the view's copy of the archive's data, and those read by an
    /// <see cref="AssetSession"/> share the archive's data itself, rather than each copying their part.
    /// </remarks>
    internal ReadOnlyMemory<byte> Data
    {
        get;
        set
        {
            field = value;
            _dataChecksum = null;
        }
    }

    /// <summary>The CRC-32/MPEG-2 of <see cref="Data"/>, once hashed, until <see cref="Data"/> is replaced.</summary>
    private uint? _dataChecksum;

    /// <summary>
    /// The CRC-32/MPEG-2 of <see cref="Data"/>, hashed only the first time it is asked for since
    /// <see cref="Data"/> was last replaced: a commit then skips every payload it hashed already.
    /// </summary>
    internal uint DataChecksum => _dataChecksum ??= Crc32Mpeg2.Compute(Data.Span);

    /// <summary>
    /// Records <paramref name="checksum"/> as <see cref="Data"/>'s hash, for a reader that hashed the
    /// same bytes already.
    /// </summary>
    internal void RememberDataChecksum(uint checksum) => _dataChecksum = checksum;

    /// <inheritdoc/>
    public override SupportState Support => SupportState.Payload;

    /// <summary>
    /// Writes this <see cref="PayloadAsset"/>'s embedded file to <paramref name="stream"/>.
    /// </summary>
    /// <param name="stream">The stream to write to.</param>
    public void SaveTo(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        stream.Write(Data.Span);
    }

    /// <summary>
    /// Replaces this <see cref="PayloadAsset"/>'s embedded file with the contents of
    /// <paramref name="stream"/>, read to its end.
    /// </summary>
    /// <param name="stream">The stream to read from.</param>
    public void LoadFrom(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        // A stream that knows its length is read straight into an array of that length, rather than
        // through a buffer that grows by doubling and is then copied out.
        byte[] data = stream.CanSeek ? new byte[Math.Clamp(stream.Length - stream.Position, 0, Array.MaxLength)] : [];
        int filled = stream.ReadAtLeast(data, data.Length, throwOnEndOfStream: false);

        // Whatever is left: all of a stream that can't seek, and anything one that can grew by meanwhile.
        using var rest = new MemoryStream();
        stream.CopyTo(rest);
        Data = rest.Length == 0
            ? data.AsMemory(0, filled)
            : (byte[])[.. data.AsSpan(0, filled), .. rest.GetBuffer().AsSpan(0, (int)rest.Length)];
    }

    /// <summary>
    /// Writes this <see cref="PayloadAsset"/>'s embedded file to <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path to write the file to.</param>
    public void SaveToFile(string path)
    {
        using var file = File.Create(path);
        SaveTo(file);
    }

    /// <summary>
    /// Replaces this <see cref="PayloadAsset"/>'s embedded file with the contents of the file at
    /// <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path to read the file from.</param>
    public void LoadFromFile(string path)
    {
        using var file = File.OpenRead(path);
        LoadFrom(file);
    }

    /// <summary>
    /// Not supported. A <see cref="PayloadAsset"/> has no unparsed region - its whole body is the
    /// embedded file, replaced through <see cref="LoadFromFile"/>.
    /// </summary>
    /// <param name="bytes">Unused.</param>
    /// <exception cref="NotSupportedException">Always.</exception>
    public override void SetUnparsedTail(byte[] bytes) =>
        throw new NotSupportedException(
            $"A {nameof(PayloadAsset)}'s body is an embedded file, not a parsed record with an " +
            $"unparsed remainder, so it has nowhere to put these bytes. Use " +
            $"{nameof(LoadFromFile)} to replace the file instead.");
}
