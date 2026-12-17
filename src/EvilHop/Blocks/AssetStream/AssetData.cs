using EvilHop.Assets;

namespace EvilHop.Blocks;

/// <summary>
/// An archive's asset data, the <see cref="StreamData"/> block's bytes, placed where they sit in the archive, so each
/// asset's bytes can be cut out by its <see cref="AssetHeader"/>.
/// </summary>
/// <remarks>
/// <see cref="Archive.MeasureAssetData"/> gives one. It holds the block's bytes, not a copy, and the position they were
/// measured at, so it answers for the blocks as they were then: measure again after changing any block that precedes
/// the data or replacing the data.
/// </remarks>
public sealed class AssetData
{
    internal AssetData(ReadOnlyMemory<byte> data, long start)
    {
        Data = data;
        Start = start;
    }

    /// <summary>The <see cref="StreamData"/> block's bytes.</summary>
    public ReadOnlyMemory<byte> Data { get; }

    /// <summary>The offset of <see cref="Data"/> from the start of the archive, as <see cref="AssetHeader.Offset"/> counts.</summary>
    public long Start { get; }

    /// <summary>
    /// Cuts out the bytes <paramref name="header"/> describes, as reading the archive's assets does.
    /// </summary>
    /// <param name="header">The asset's header.</param>
    /// <param name="bytes">
    /// The asset's <see cref="AssetHeader.Size"/> bytes, a slice of <see cref="Data"/>; empty when the size is 0.
    /// </param>
    /// <returns>
    /// <see langword="false"/> when the header places bytes outside <see cref="Data"/>, which reading the archive's
    /// assets reports and degrades to an empty asset.
    /// </returns>
    public bool TryGetBytes(AssetHeader header, out ReadOnlyMemory<byte> bytes)
    {
        ArgumentNullException.ThrowIfNull(header);
        if (header.Size == 0)
        {
            bytes = ReadOnlyMemory<byte>.Empty;
            return true;
        }

        if (!AssetReader.TryGetRange(Start, Data.Length, header.Offset, header.Size, out var range))
        {
            bytes = ReadOnlyMemory<byte>.Empty;
            return false;
        }

        bytes = Data[range];
        return true;
    }
}
