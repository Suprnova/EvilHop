using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Serialization;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;

namespace EvilHop.Assets;

/// <summary>
/// A field that an asset class's <see cref="FieldMap"/>s can hold, whichever asset it is.
/// </summary>
public sealed record FieldPath
{
    /// <summary>
    /// The <see cref="FieldEntry.Path"/> with every index written <c>[]</c>: <c>Physical.BaseFlags</c>,
    /// <c>Links[].Params[]</c>.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>Which surface of the asset holds the field.</summary>
    public required FieldSurface Surface { get; init; }

    /// <summary>How the field's bytes are read.</summary>
    public required FieldKind Kind { get; init; }

    /// <inheritdoc cref="FieldEntry.EnumType"/>
    public Type? EnumType { get; init; }

    /// <inheritdoc cref="FieldEntry.IsBaseType"/>
    public bool IsBaseType { get; init; }
}

/// <summary>
/// The fields an asset class can have, with no archive or asset at hand: every path
/// <see cref="AssetView.Describe"/> can give for it under a <see cref="FormatProfile"/>.
/// </summary>
/// <remarks>
/// <para>
/// The paths come from the codecs' own reads, as a <see cref="FieldMap"/>'s do: each codec reads made-up inputs that take
/// it down its branches. A class lists a field only some of its assets have, such as one motion's of a
/// <see cref="PlatformAsset"/>.
/// </para>
/// <para>
/// Left out is what isn't a field: a read that names none (<see cref="FieldMap.Unnamed"/>) and what is under it, the bytes
/// of a <see cref="PayloadAsset"/>, <see cref="FieldMap.Unread"/> and <see cref="FieldMap.UnparsedTail"/>. Padding a codec
/// skips is listed, as <c>Physical.Loop.Padding</c>.
/// </para>
/// <para>
/// A class holds each path once. No codec reads one path in two ways; were one to, the listing would give the first.
/// </para>
/// </remarks>
public static class FieldPaths
{
    private const string Padding = nameof(Padding);

    private static readonly ConcurrentDictionary<FormatProfile, IReadOnlyDictionary<Type, IReadOnlyList<FieldPath>>> Listings = new();

    /// <summary>
    /// Each abstract class whose fields its subclasses share, with the names of the members it adds to its base's: the
    /// fields under them are the family's.
    /// </summary>
    internal static IReadOnlyDictionary<Type, HashSet<string>> Families { get; } = new Dictionary<Type, HashSet<string>>(
    [
        Family<BaseAsset, Physical.IBaseAsset>(),
        Family<EntityAsset, Physical.IEntity>(),
        Family<CameraAsset, Physical.ICameraAsset>(),
        Family<DynamicAsset, Physical.IDynamicAsset>(),
        Family<CarryingCarryablePropertyDynamicAsset, Physical.ICarryingCarryablePropertyDynamicAsset>(),
        Family<EnemyIN2DynamicAsset, Physical.IEnemyIN2DynamicAsset>(PhysicalMembers<Physical.IEntity>()),
        Family<EnemyRATSDynamicAsset, Physical.IEnemyRATSDynamicAsset>(PhysicalMembers<Physical.IEntity>()),
        Family<EnemyRATSSwarmDynamicAsset, Physical.IEnemyRATSSwarmDynamicAsset>(),
        Family<EnemySBDynamicAsset, Physical.IEnemySBDynamicAsset>(PhysicalMembers<Physical.IEntity>()),
        Family<HUDDynamicAsset, Physical.IHUDDynamicAsset>(),
        Family<HUDMeterDynamicAsset, Physical.IHUDMeterDynamicAsset>(),
        Family<UIDynamicAsset, Physical.IUIDynamicAsset>(),
    ]);

    /// <summary>
    /// The asset classes with fields that a view can hold under <paramref name="profile"/>, and the abstract classes they
    /// derive from.
    /// </summary>
    /// <remarks>
    /// An asset EvilHop doesn't type is of a class that isn't public, which <see cref="object.GetType"/> gives and this
    /// lists: <c>GenericBaseAsset</c> or <c>GenericEntityAsset</c>, beside <see cref="GenericDynamicAsset"/>.
    /// </remarks>
    /// <param name="profile">The format to list the classes of.</param>
    /// <returns>The classes, in the order of their names.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="profile"/> has no <see cref="FormatProfile.Platform"/>.</exception>
    public static IReadOnlyList<Type> ClassesOf(FormatProfile profile) =>
        [.. ListingOf(profile).Keys.OrderBy(type => type.Name, StringComparer.Ordinal)];

    /// <summary>
    /// The fields the maps of <paramref name="assetClass"/> can hold under <paramref name="profile"/>.
    /// </summary>
    /// <param name="assetClass">
    /// An asset class. An abstract one, such as <see cref="BaseAsset"/>, lists the fields its own members can have, those
    /// only some of its classes read included: <see cref="BaseAsset.Links"/>', though a <see cref="SplineAsset"/> has none.
    /// </param>
    /// <param name="profile">The format to list the fields of.</param>
    /// <returns>
    /// Each path once, in ordinal order; empty for a class <see cref="ClassesOf"/> doesn't list, such as one
    /// <paramref name="profile"/>'s game doesn't have.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="assetClass"/> isn't an asset class.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="profile"/> has no <see cref="FormatProfile.Platform"/>.</exception>
    public static IReadOnlyList<FieldPath> Of(Type assetClass, FormatProfile profile)
    {
        ArgumentNullException.ThrowIfNull(assetClass);
        if (!typeof(Asset).IsAssignableFrom(assetClass))
            throw new ArgumentException($"{assetClass} isn't an {nameof(Asset)} class.", nameof(assetClass));

        return ListingOf(profile).TryGetValue(assetClass, out var paths) ? paths : [];
    }

    private static IReadOnlyDictionary<Type, IReadOnlyList<FieldPath>> ListingOf(FormatProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return Listings.GetOrAdd(profile, List);
    }

    private static Dictionary<Type, IReadOnlyList<FieldPath>> List(FormatProfile profile)
    {
        var classes = new Dictionary<Type, Dictionary<string, FieldPath>>();
        foreach (var codec in CodecsOf(profile))
        {
            foreach (var input in codec.Inputs)
            {
                var (asset, recorder) = codec.Read(input, profile);
                if (asset is null) continue;

                foreach (var path in recorder.Build((uint)input.Length).Fields.Select(PathOf).OfType<FieldPath>())
                {
                    AddTo(classes, asset.GetType(), path);

                    string member = MemberOf(path.Path);
                    for (var parent = asset.GetType().BaseType; parent is not null; parent = parent.BaseType)
                        if (Families.ContainsKey(parent) && Declares(parent, member)) AddTo(classes, parent, path);
                }
            }
        }

        return classes.ToDictionary(
            entry => entry.Key,
            IReadOnlyList<FieldPath> (entry) => [.. entry.Value.Values.OrderBy(path => path.Path, StringComparer.Ordinal)]);
    }

    private static void AddTo(Dictionary<Type, Dictionary<string, FieldPath>> classes, Type type, FieldPath path)
    {
        if (!classes.TryGetValue(type, out var paths)) classes[type] = paths = new(StringComparer.Ordinal);
        paths.TryAdd(path.Path, path);
    }

    /// <summary>Every codec that reads under <paramref name="profile"/>: each asset type's, and each layout of each dynamic kind's.</summary>
    internal static IEnumerable<FieldCodec> CodecsOf(FormatProfile profile) =>
    [
        .. AssetCodecs.Types.Where(type => type is not AssetType.Dynamic).Select(type => new FieldCodec(type)),
        // No dynamic has kind 0, so this is one with no typed model.
        new FieldCodec(AssetType.Dynamic),
        .. DynamicCodecs.LayoutsOf(profile.Game).Select(layout => new FieldCodec(AssetType.Dynamic, layout.Kind, layout.Version)),
    ];

    /// <summary>The field a listing holds for <paramref name="field"/>, or <see langword="null"/> when it isn't one.</summary>
    internal static FieldPath? PathOf(FieldEntry field)
    {
        string[] segments = field.Path.Split('.');
        return segments.Contains(FieldMap.Unnamed) || (field.Surface is FieldSurface.Unmodeled && segments[^1] is not Padding)
            ? null
            : new FieldPath
            {
                Path = Indexless(field.Path),
                Surface = field.Surface,
                Kind = field.Kind,
                EnumType = field.EnumType,
                IsBaseType = field.IsBaseType,
            };
    }

    /// <summary><paramref name="path"/> with every index written <c>[]</c>.</summary>
    private static string Indexless(string path)
    {
        if (!path.Contains('[', StringComparison.Ordinal)) return path;

        var made = new StringBuilder(path.Length);
        bool inIndex = false;
        foreach (char c in path)
        {
            if (c is ']') inIndex = false;
            if (!inIndex) made.Append(c);
            if (c is '[') inIndex = true;
        }
        return made.ToString();
    }

    /// <summary>The member a path starts at, under <c>Physical.</c> when it is a physical one.</summary>
    private static string MemberOf(string path)
    {
        int from = path.StartsWith(FieldReads.PhysicalPrefix, StringComparison.Ordinal) ? FieldReads.PhysicalPrefix.Length : 0;
        int end = path.AsSpan(from).IndexOfAny('.', '[');
        return end < 0 ? path : path[..(from + end)];
    }

    /// <summary>Whether <paramref name="type"/> or an abstract class it derives from adds <paramref name="member"/>.</summary>
    private static bool Declares(Type? type, string member)
    {
        for (; type is not null; type = type.BaseType)
            if (Families.TryGetValue(type, out var members) && members.Contains(member)) return true;
        return false;
    }

    // Annotated, so that trimming keeps the properties whose names these read.
    private static KeyValuePair<Type, HashSet<string>> Family<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TClass,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TPhysical>(params IEnumerable<string> embedded)
        where TClass : Asset =>
        new(typeof(TClass),
        [
            .. typeof(TClass).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Select(property => property.Name),
            .. PhysicalMembers<TPhysical>(),
            .. embedded,
        ]);

    private static IEnumerable<string> PhysicalMembers<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TPhysical>() =>
        typeof(TPhysical).GetProperties().Select(property => FieldReads.PhysicalPrefix + property.Name);
}
