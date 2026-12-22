using EvilHop.Common;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

/// <summary>
/// One asset ID that an asset names: a link's destination, a group's item, a typed asset's own ID
/// field, and the like.
/// </summary>
/// <param name="Source">The asset that names <paramref name="Target"/>.</param>
/// <param name="Layer">The index of <paramref name="Source"/>'s layer in <see cref="AssetView.Layers"/>.</param>
/// <param name="Index">The position of <paramref name="Source"/> in its layer.</param>
/// <param name="Field">
/// The member path that holds the ID, from <paramref name="Source"/>: <c>Links[2].DestinationAssetId</c>,
/// <c>Items[5]</c>, or <c>Physical.ModelId</c> for a member of the physical surface.
/// </param>
/// <param name="Target">The ID named. It need not belong to an asset of the same archive.</param>
public readonly record struct AssetReference(Asset Source, int Layer, int Index, string Field, AssetId Target);

/// <summary>
/// Lookups and plain joins over an <see cref="AssetView"/>'s assets: an asset by ID, by name and by
/// type, the asset IDs an asset names, and every asset that names an ID.
/// </summary>
/// <remarks>
/// <para>
/// Every list is in load order: layer by layer, then by position in the layer. The index is built
/// from the view's assets as they are when <see cref="AssetView.Index"/> is first read; editing them
/// afterwards isn't reflected.
/// </para>
/// <para>
/// References are found from the members' types: every <see cref="AssetId"/> an asset holds, in its
/// own members, in collections and in nested types such as links and script events, is a reference,
/// apart from <see cref="AssetId.None"/> and the members that store the asset's own ID again. A link
/// parameter is a reference only when it is an <see cref="AssetIdParameter"/>.
/// </para>
/// </remarks>
public sealed class AssetIndex
{
    // Every list is an array of its exact length: the index lives as long as its view, and nearly every
    // name, and most assets and targets, have one entry, which a List would hold in a separate array of four.
    private readonly Dictionary<AssetId, Asset> _byId;
    private readonly Dictionary<string, Asset[]> _byStoredName;
    private readonly Dictionary<AssetType, Asset[]> _byType;
    private readonly Dictionary<Asset, int> _loadOrder;
    private readonly Dictionary<Asset, AssetReference[]> _from;
    private readonly Dictionary<AssetId, AssetReference[]> _to;

    [RequiresUnreferencedCode(AssetReferenceWalker.Message)]
    internal AssetIndex(IReadOnlyList<Layer> layers)
    {
        int count = layers.Sum(layer => layer.Assets.Count);
        _byId = new(count);
        _loadOrder = new(count, ReferenceEqualityComparer.Instance);
        _from = new(count, ReferenceEqualityComparer.Instance);
        var byStoredName = new Dictionary<string, List<Asset>>(count, StringComparer.OrdinalIgnoreCase);
        var byType = new Dictionary<AssetType, List<Asset>>();
        var to = new Dictionary<AssetId, List<AssetReference>>();
        var from = new List<AssetReference>();

        for (int layer = 0; layer < layers.Count; layer++)
        {
            var assets = layers[layer].Assets;
            for (int index = 0; index < assets.Count; index++)
            {
                var asset = assets[index];
                _loadOrder[asset] = _loadOrder.Count;
                _byId.TryAdd(asset.Id, asset);
                AddTo(byStoredName, asset.Name, asset);
                AddTo(byType, asset.Type, asset);

                AssetReferenceWalker.Walk(asset, (field, target) =>
                {
                    var reference = new AssetReference(asset, layer, index, field, target);
                    from.Add(reference);
                    AddTo(to, target, reference);
                });
                _from[asset] = [.. from];
                from.Clear();
            }
        }

        _byStoredName = ToArrays(byStoredName);
        _byType = ToArrays(byType);
        _to = ToArrays(to);
    }

    /// <summary>
    /// The asset whose ID is <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The ID to look up.</param>
    /// <returns>The asset, or <see langword="null"/> when no asset of the view has that ID.</returns>
    public Asset? Find(AssetId id) => _byId.GetValueOrDefault(id);

    /// <summary>
    /// Every asset <paramref name="name"/> can mean: each asset whose ID is the hash of
    /// <paramref name="name"/> under its own type's transform (<see cref="AssetId.FromName(string, AssetType)"/>),
    /// and each asset whose stored name is <paramref name="name"/>, ignoring letter case.
    /// </summary>
    /// <remarks>
    /// The ID finds an asset whose stored name differs from the one its ID was hashed from, such as an
    /// <see cref="AssetType.Animation"/> stored without <c>.anm</c>. The stored name finds one by the
    /// truncated form an archive keeps of a long name, whose hash isn't the ID.
    /// </remarks>
    /// <param name="name">The name to look up.</param>
    /// <returns>The matching assets, in load order.</returns>
    public IReadOnlyList<Asset> FindByName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        // Every type but a few hashes the name as given, so one hash covers them; each name-transforming
        // type of the view adds its own. An asset found keeps its place only if its own type gives its ID.
        var matches = new List<Asset>();
        AddIdMatch(matches, name, AssetId.FromName(name));
        foreach (var type in AssetId.NameTransformingTypes)
            if (_byType.ContainsKey(type))
                AddIdMatch(matches, name, AssetId.FromName(name, type));

        // An asset belongs to one layer once, so the stored-name list holds each asset once: only the
        // few ID matches can repeat one, and checking against them alone keeps many same-named assets
        // linear, where checking each against every match so far cost their number squared.
        int idMatches = matches.Count;
        if (_byStoredName.TryGetValue(name, out var byStoredName))
            foreach (var asset in byStoredName)
                if (!ContainsSame(matches, idMatches, asset))
                    matches.Add(asset);

        if (matches.Count == 0) return [];
        if (matches.Count > 1)
            matches.Sort((a, b) => _loadOrder[a].CompareTo(_loadOrder[b]));
        return matches;
    }

    private void AddIdMatch(List<Asset> matches, string name, AssetId id)
    {
        if (_byId.TryGetValue(id, out var asset)
            && asset.Id == AssetId.FromName(name, asset.Type)
            && !ContainsSame(matches, matches.Count, asset))
            matches.Add(asset);
    }

    /// <summary>Whether <paramref name="asset"/> is one of the first <paramref name="count"/> of <paramref name="assets"/>.</summary>
    private static bool ContainsSame(List<Asset> assets, int count, Asset asset)
    {
        for (int i = 0; i < count; i++)
            if (ReferenceEquals(assets[i], asset)) return true;
        return false;
    }

    /// <summary>
    /// Every asset of <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The type to look up.</param>
    /// <returns>The assets of that type, in load order.</returns>
    public IReadOnlyList<Asset> OfType(AssetType type) => _byType.GetValueOrDefault(type) ?? [];

    /// <summary>
    /// The stored name of the asset whose ID is <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The ID to name.</param>
    /// <returns>The name, or <see langword="null"/> when no asset of the view has that ID.</returns>
    public string? NameOf(AssetId id) => Find(id)?.Name;

    /// <summary>
    /// The asset IDs <paramref name="asset"/> names.
    /// </summary>
    /// <param name="asset">An asset of the view.</param>
    /// <returns>Its references, in member order.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="asset"/> isn't an asset of the view.</exception>
    public IReadOnlyList<AssetReference> ReferencesFrom(Asset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return _from.TryGetValue(asset, out var references)
            ? references
            : throw new ArgumentException($"The asset isn't one of this {nameof(AssetIndex)}'s.", nameof(asset));
    }

    /// <summary>
    /// Every reference to <paramref name="id"/>, whether or not an asset of the view has that ID.
    /// </summary>
    /// <param name="id">The ID named.</param>
    /// <returns>The references, in load order of their sources.</returns>
    public IReadOnlyList<AssetReference> ReferencesTo(AssetId id) => _to.GetValueOrDefault(id) ?? [];

    private static void AddTo<TKey, TValue>(Dictionary<TKey, List<TValue>> lists, TKey key, TValue value) where TKey : notnull
    {
        if (!lists.TryGetValue(key, out var list)) lists[key] = list = [];
        list.Add(value);
    }

    private static Dictionary<TKey, TValue[]> ToArrays<TKey, TValue>(Dictionary<TKey, List<TValue>> lists) where TKey : notnull
    {
        var arrays = new Dictionary<TKey, TValue[]>(lists.Count, lists.Comparer);
        foreach (var (key, list) in lists)
            arrays.Add(key, [.. list]);
        return arrays;
    }
}
