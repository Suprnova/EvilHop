using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Assets;

/// <summary>
/// A named grouping of <see cref="Asset"/>s, based on the "category" of their type.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/EvilEngine/HIP_(File_Format)#Layers">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class Layer
{
    /// <summary>
    /// The <see cref="Layer"/>'s type, retrieved from <see cref="LayerHeader.Type"/>.
    /// </summary>
    public LayerType Type { get; set; }
    /// <summary>
    /// The <see cref="Layer"/>'s debug value, retrieved from <see cref="LayerDebug.Value"/>.
    /// A new layer's is <c>0xFFFFFFFF</c>, which every layer of every released game has.
    /// </summary>
    public uint DebugValue { get; set; } = 0xFFFFFFFF;

    /// <summary>
    /// A list of <see cref="Asset"/>s that belong to this <see cref="Layer"/>.
    /// </summary>
    public IReadOnlyList<Asset> Assets => _assets;
    private readonly List<Asset> _assets = [];

    /// <summary>
    /// Adds the provided <paramref name="asset"/> to this <see cref="Layer"/>.
    /// </summary>
    /// <param name="asset">The <see cref="Asset"/> to add.</param>
    /// <exception cref="InvalidOperationException">If the provided <paramref name="asset"/> already belongs to a <see cref="Layer"/>.</exception>
    public void Add(Asset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (asset.Layer is not null)
            throw new InvalidOperationException("Asset already belongs to a layer.");
        asset.Layer = this;
        asset.LastPossibleIndex = _assets.Count;
        _assets.Add(asset);
    }

    /// <summary>
    /// Removes the provided <paramref name="asset"/> from this <see cref="Layer"/>.
    /// </summary>
    /// <param name="asset">The <see cref="Asset"/> to remove.</param>
    /// <returns><see langword="true"/> if <paramref name="asset"/> was present, otherwise <see langword="false"/>.</returns>
    public bool Remove(Asset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        // An asset knows its layer, so one of another layer's is turned away without a search. The last
        // asset is taken without one too, which makes emptying a layer from the back linear.
        if (asset.Layer != this) return false;
        if (ReferenceEquals(_assets[^1], asset)) _assets.RemoveAt(_assets.Count - 1);
        else _assets.Remove(asset);
        asset.Layer = null;
        return true;
    }

    /// <summary>
    /// Puts <paramref name="replacement"/> in <paramref name="existing"/>'s place in this
    /// <see cref="Layer"/>, and takes <paramref name="existing"/> out of it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="Remove"/> then <see cref="Add"/> would put <paramref name="replacement"/> at the end
    /// instead. The order is written out: a commit lays assets out in it, so a replacement that keeps
    /// its place leaves the assets after it where they were, and an asset replaced by an identical one
    /// commits to the archive's own bytes.
    /// </para>
    /// <para>
    /// <paramref name="existing"/> belongs to no layer afterward, as after <see cref="Remove"/>.
    /// Replacing an asset with itself changes nothing.
    /// </para>
    /// </remarks>
    /// <param name="existing">The <see cref="Asset"/> to replace, one of this layer's.</param>
    /// <param name="replacement">The <see cref="Asset"/> to put in its place, belonging to no layer.</param>
    /// <exception cref="ArgumentException"><paramref name="existing"/> isn't one of this layer's assets.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="replacement"/> already belongs to a <see cref="Layer"/>, and isn't <paramref name="existing"/>.
    /// </exception>
    public void Replace(Asset existing, Asset replacement)
    {
        ArgumentNullException.ThrowIfNull(existing);
        ArgumentNullException.ThrowIfNull(replacement);
        if (existing.Layer != this) throw new ArgumentException("Asset doesn't belong to this layer.", nameof(existing));
        if (ReferenceEquals(existing, replacement)) return;
        if (replacement.Layer is not null)
            throw new InvalidOperationException("Asset already belongs to a layer.");

        // Searching back from the last place existing can be passes only as many assets as were removed
        // from before it, usually none. Keeping exact indices instead would have every Remove renumber
        // the assets after it. Asset doesn't override Equals, so this finds existing itself.
        int index = _assets.LastIndexOf(existing, Math.Min(existing.LastPossibleIndex, _assets.Count - 1));
        _assets[index] = replacement;
        existing.Layer = null;
        replacement.Layer = this;
        replacement.LastPossibleIndex = index;
    }
}
