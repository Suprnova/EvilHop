using EvilHop.Assets;

namespace EvilHop.Common;

/// <summary>
/// Represents a reference to an <see cref="Asset"/>.
/// </summary>
/// <param name="Value">The underlying Asset ID uint.</param>
public readonly record struct AssetId(uint Value)
{
    /// <summary>
    /// Constructs an <see cref="AssetId"/> from the provided <paramref name="name"/>.
    /// </summary>
    /// <param name="name">The <see cref="string"/> to calculate from.</param>
    /// <returns>An <see cref="AssetId"/> pointing to an asset named <paramref name="name"/>.</returns>
    /// <remarks>
    /// This does not apply special logic used to accurately construct an asset's ID based on its
    /// type. For that functionality, use <see cref="FromName(string, AssetType)"/>.
    /// </remarks>
    public static AssetId FromName(string name) => new(BKDRHash.Calculate(name));

    /// <summary>
    /// Constructs an <see cref="AssetId"/> of the provided <paramref name="type"/> from the
    /// provided <paramref name="name"/>.
    /// </summary>
    /// <param name="name">The <see cref="string"/> to calculate from.</param>
    /// <param name="type">The <see cref="AssetType"/> to calculate for.</param>
    /// <returns>An <see cref="AssetId"/> pointing to an asset of type <paramref name="type"/> named <paramref name="name"/>.</returns>
    public static AssetId FromName(string name, AssetType type) =>
        new(BKDRHash.Calculate(TransformName(name, type)));

    /// <summary>
    /// The types whose IDs hash a transformed name; every other type hashes the name as given. Kept in
    /// step with <see cref="TransformName"/>.
    /// </summary>
    internal static readonly IReadOnlyList<AssetType> NameTransformingTypes =
        [AssetType.Animation, AssetType.DestructibleAsset, AssetType.MorphTarget];

    private static string TransformName(string name, AssetType type) => type switch
    {
        AssetType.Animation => Path.ChangeExtension(name, ".anm"),
        AssetType.DestructibleAsset => name + ".dff_destruct",
        AssetType.MorphTarget => Path.ChangeExtension(name, ".mph"),
        _ => name
    };

    /// <summary>
    /// Represents an <see cref="AssetId"/> that does not point to an asset.
    /// </summary>
    public static readonly AssetId None = new(0);

    /// <inheritdoc/>
    public override string ToString() => $"0x{Value:X8}";
}
