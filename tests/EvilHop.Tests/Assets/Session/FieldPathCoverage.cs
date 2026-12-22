using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Serialization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

namespace EvilHop.Tests.Assets;

/// <summary>What <see cref="FieldPaths"/> reaches of the codecs.</summary>
internal static class FieldPathCoverage
{
    /// <summary>
    /// The collection of the tests that register codecs and those that list every codec, which can't run at once: the
    /// registry is one table for the whole process.
    /// </summary>
    public const string CodecRegistry = "Codec registry";

    /// <summary>Every codec that reads under <paramref name="profile"/> but the ones other tests register for types of their own.</summary>
    public static IEnumerable<FieldCodec> CodecsOf(FormatProfile profile) =>
        FieldPaths.CodecsOf(profile).Where(codec => Enum.IsDefined(codec.Type) && (codec.Kind == default || Enum.IsDefined(codec.Kind)));

    /// <summary>
    /// Every game and platform's profile, and each game's with every switch the other way, so between them the codecs
    /// take both sides of each.
    /// </summary>
    public static IReadOnlyList<FormatProfile> Profiles { get; } =
    [
        .. from game in Enum.GetValues<GameVersion>()
           from platform in Enum.GetValues<Platform>()
           from profile in (FormatProfile[])[Serializer.Create(game, platform).Profile, Flipped(Serializer.Create(game, platform).Profile)]
           select profile,
    ];

    private static FormatProfile Flipped(FormatProfile profile)
    {
        var flipped = profile with { };
        foreach (var property in typeof(FormatProfile).GetProperties().Where(property => property.PropertyType == typeof(bool)))
            property.SetValue(flipped, !(bool)property.GetValue(profile)!);
        return flipped;
    }

    /// <summary>
    /// The setter reads no listing runs, as the method each is in and its number among that method's lambdas.
    /// </summary>
    /// <remarks>
    /// The compiler caches each static lambda in a field of its own, null until the read that passes it first runs. Other
    /// tests run codecs too, so this lists the paths in a copy of the assemblies nothing else has used.
    /// </remarks>
    public static string[] SetterReadsNeverRun()
    {
        var context = new Isolated();
        try
        {
            var copy = context.LoadFromAssemblyPath(typeof(FieldPathCoverage).Assembly.Location);
            var run = copy.GetType(typeof(FieldPathCoverage).FullName!, throwOnError: true)!
                .GetMethod(nameof(ListAllThenFindUnusedSetters), BindingFlags.NonPublic | BindingFlags.Static)!;
            return (string[])run.Invoke(null, null)!;
        }
        finally
        {
            context.Unload();
        }
    }

    private static string[] ListAllThenFindUnusedSetters()
    {
        foreach (var profile in Profiles) FieldPaths.ClassesOf(profile);

        return
        [
            .. from type in typeof(FieldPaths).Assembly.GetTypes()
               where type.IsDefined(typeof(CompilerGeneratedAttribute)) && !type.ContainsGenericParameters
               from field in type.GetFields(BindingFlags.Public | BindingFlags.Static)
               where IsSetter(field.FieldType) && field.GetValue(null) is null
               let number = field.Name[(field.Name.LastIndexOf('>') + 1)..].TrimStart('9', '_')
               let method = type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance).First(method => method.Name.EndsWith($"b__{number}", StringComparison.Ordinal))
               select $"{type.DeclaringType!.FullName} {method.Name}",
        ];
    }

    private static bool IsSetter(Type type) =>
        type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(Action<,>) || type.GetGenericTypeDefinition() == typeof(RefAction<,>));

    private sealed class Isolated() : AssemblyLoadContext(isCollectible: true)
    {
        protected override Assembly? Load(AssemblyName assemblyName) =>
            assemblyName.Name == typeof(FieldPaths).Assembly.GetName().Name ? LoadFromAssemblyPath(typeof(FieldPaths).Assembly.Location) : null;
    }
}
