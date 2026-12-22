using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Serialization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace EvilHop.Tests.Assets;

[Collection(FieldPathCoverage.CodecRegistry)]
public partial class FieldPathsTests
{
    private static readonly FormatProfile Tssm = Serializer.Create(GameVersion.TSSM, Platform.Xbox).Profile;
    private static readonly FormatProfile TssmGameCube = Serializer.Create(GameVersion.TSSM, Platform.GameCube).Profile;

    private static string[] PathsOf<T>(FormatProfile profile) where T : Asset => PathsOf(typeof(T), profile);

    private static string[] PathsOf(Type type, FormatProfile profile) => [.. FieldPaths.Of(type, profile).Select(path => path.Path)];

    [Fact]
    public void Of_ConcreteClass_ListsItsPrefixFieldsAndLinks()
    {
        Assert.Equal(
        [
            "InitialValue",
            "InitialValue.Padding",
            "Links[].CheckAssetId",
            "Links[].DestinationAssetId",
            "Links[].DestinationEvent",
            "Links[].ParamWidgetAssetId",
            "Links[].Params[]",
            "Links[].SourceEvent",
            "Physical.BaseFlags",
            "Physical.BaseId",
            "Physical.BaseType",
            "Physical.LinkCount",
        ], PathsOf<CounterAsset>(Tssm));
    }

    [Theory]
    [InlineData("InitialValue", FieldSurface.Logical, FieldKind.S16)]
    [InlineData("InitialValue.Padding", FieldSurface.Unmodeled, FieldKind.Bytes)]
    [InlineData("Physical.BaseFlags", FieldSurface.Physical, FieldKind.S16)]
    [InlineData("Links[].CheckAssetId", FieldSurface.Logical, FieldKind.AssetId)]
    public void Of_ConcreteClass_GivesEachPathsSurfaceAndKind(string path, FieldSurface surface, FieldKind kind) =>
        Assert.Contains((path, surface, kind), FieldPaths.Of(typeof(CounterAsset), Tssm).Select(field => (field.Path, field.Surface, field.Kind)));

    [Theory]
    [InlineData(typeof(CounterAsset), "Physical.BaseFlags", typeof(BaseAssetFlags))]
    [InlineData(typeof(GenericDynamicAsset), "Physical.Kind", typeof(DynamicKind))]
    [InlineData(typeof(PlatformAsset), "Motion.Type", typeof(EntityMotion.Kind))]
    [InlineData(typeof(CounterAsset), "InitialValue", null)]
    [InlineData(typeof(ParticleSystemAsset), "SourceBlend", null)]
    public void Of_ConcreteClass_GivesTheEnumAPathStores(Type type, string path, Type? enumType) =>
        Assert.Equal(enumType, FieldPaths.Of(type, Tssm).Single(field => field.Path == path).EnumType);

    [Theory]
    [InlineData(typeof(CounterAsset), "Physical.BaseType")]
    [InlineData(typeof(EnemySBMindyDynamicAsset), "Physical.BaseType", "Physical.EntityBaseType")]
    public void Of_ConcreteClass_MarksItsBaseTypes(Type type, params string[] paths) =>
        Assert.Equal(paths, FieldPaths.Of(type, Tssm).Where(field => field.IsBaseType).Select(field => field.Path));

    /// <summary>The fields stored as another number than their enum's: a particle system's are one less.</summary>
    private static readonly string[] StoredInAnotherForm = ["ParticleSystemAsset SourceBlend", "ParticleSystemAsset DestinationBlend"];

    [Fact]
    public void Codecs_FieldsThatStoreAnEnum_GiveTheEnumOfTheirMember()
    {
        var wrong =
            from profile in FieldPathCoverage.Profiles
            from codec in FieldPathCoverage.CodecsOf(profile)
            from input in codec.Inputs
            let read = codec.Read(input, profile)
            where read.Asset is not null
            from field in read.Recorder.Build((uint)input.Length).Fields
            where FieldPaths.PathOf(field) is not null && field.Surface is FieldSurface.Logical or FieldSurface.Physical
            let name = $"{read.Asset!.GetType().Name} {field.Path}"
            let member = FieldMapTests.ValueAt(read.Asset, field.Path)
            let expected = StoredInAnotherForm.Contains(name) ? null : (member as Enum)?.GetType()
            where field.EnumType != expected && !FieldMapTests.IsMemberless(read.Asset!, field.Path)
            select $"{name}: {field.EnumType?.Name ?? "none"}, not {expected?.Name ?? "none"}";

        Assert.Empty(wrong.Distinct());
    }

    // A path that looks like a member's but isn't one is either a number no member holds, or a mistake.
    [Fact]
    public void Codecs_FieldsWithNoMember_AreTheKnownOnes()
    {
        var unresolved =
            from profile in FieldPathCoverage.Profiles
            from codec in FieldPathCoverage.CodecsOf(profile)
            from input in codec.Inputs
            let read = codec.Read(input, profile)
            where read.Asset is not null
            from field in read.Recorder.Build((uint)input.Length).Fields
            where FieldPaths.PathOf(field) is not null && field.Surface is FieldSurface.Logical or FieldSurface.Physical
            where ReferenceEquals(FieldMapTests.ValueAt(read.Asset, field.Path), FieldMapTests.Unresolved)
            select FieldMapTests.ShapeOf(read.Asset!, field.Path);

        Assert.Equal(FieldMapTests.Memberless, unresolved.Distinct().Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(typeof(JawDataTableAsset), "Entries[].Physical.DataStart")]
    [InlineData(typeof(SoundInfoAsset), "Physical.SoundBankOffsets[]")]
    public void Of_ClassStoringNumbersNoMemberHolds_ListsThemOnThePhysicalSurface(Type type, string path) =>
        Assert.Equal(FieldSurface.Physical, FieldPaths.Of(type, TssmGameCube).Single(field => field.Path == path).Surface);

    [Fact]
    public void Of_ClassWithRuntimeSlots_ListsThemOnTheRuntimeSurface() =>
        Assert.Contains(FieldPaths.Of(typeof(LightKitAsset), Tssm), path => path is { Path: "Lights[].PlatLight", Surface: FieldSurface.Runtime });

    [Theory]
    [InlineData("Motion.Type")]
    [InlineData("Motion.Orientations.Length")]
    [InlineData("Motion.Orientations[]")]
    public void Of_ClassWithKinds_ListsTheFieldsOfEveryKind(string path) => Assert.Contains(path, PathsOf<PlatformAsset>(Tssm));

    [Fact]
    public void Of_ClassReadingNoLinks_ListsNone() =>
        Assert.DoesNotContain(PathsOf<SplineAsset>(Tssm), path => path.StartsWith("Links", StringComparison.Ordinal));

    [Fact]
    public void Of_BaseAsset_ListsItsHeaderAndLinksOnly() =>
        Assert.Equal(PathsOf<CounterAsset>(Tssm).Where(path => !path.StartsWith("InitialValue", StringComparison.Ordinal)), PathsOf<BaseAsset>(Tssm));

    [Theory]
    [InlineData(typeof(EntityAsset), "Physical.CollisionFlags")]
    [InlineData(typeof(DynamicAsset), "Physical.Handle")]
    [InlineData(typeof(EnemySBDynamicAsset), "Position")]
    [InlineData(typeof(HUDMeterDynamicAsset), "Physical.Version")]
    public void Of_AbstractClass_ListsItsOwnAndItsBasesFields(Type type, string path)
    {
        string[] paths = PathsOf(type, Tssm);

        Assert.Contains(path, paths);
        Assert.Contains("Physical.BaseFlags", paths);
        Assert.Contains("Links[].CheckAssetId", paths);
    }

    [Fact]
    public void Of_ProfileWithoutAField_LeavesItOut()
    {
        var older = Tssm with { LinkHasExtendedFields = false };

        Assert.DoesNotContain("Links[].CheckAssetId", PathsOf<CounterAsset>(older));
        Assert.Contains("Links[].Params[]", PathsOf<CounterAsset>(older));
    }

    [Fact]
    public void Of_ClassTheGameDoesNotHave_IsEmpty()
    {
        var n100f = Serializer.Create(GameVersion.N100F, Platform.PlayStation2).Profile;

        Assert.Empty(FieldPaths.Of(typeof(EnemySBMindyDynamicAsset), n100f));
        Assert.DoesNotContain(typeof(EnemySBMindyDynamicAsset), FieldPaths.ClassesOf(n100f));
    }

    [Theory]
    [InlineData(typeof(EmptyAsset))]
    [InlineData(typeof(PayloadAsset))]
    [InlineData(typeof(Asset))]
    public void Of_ClassWithNoFields_IsEmpty(Type type)
    {
        Assert.Empty(FieldPaths.Of(type, Tssm));
        Assert.DoesNotContain(type, FieldPaths.ClassesOf(Tssm));
    }

    [Fact]
    public void Of_TypeThatIsNoAsset_ThrowsArgumentException() =>
        Assert.Throws<ArgumentException>("assetClass", () => FieldPaths.Of(typeof(Link), Tssm));

    [Fact]
    public void Of_ProfileWithNoPlatform_ThrowsInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => FieldPaths.Of(typeof(CounterAsset), Tssm with { Platform = null }));

    [Fact]
    public void ClassesOf_Profile_ListsTypedUntypedAndAbstractClassesByName()
    {
        var classes = FieldPaths.ClassesOf(Tssm);

        Assert.Contains(typeof(PlatformAsset), classes);
        Assert.Contains(typeof(EnemySBMindyDynamicAsset), classes);
        Assert.Contains(typeof(GenericDynamicAsset), classes);
        Assert.Contains(typeof(UIDynamicAsset), classes);
        Assert.Equal(classes.OrderBy(type => type.Name, StringComparer.Ordinal), classes);
        Assert.All(classes, type => Assert.NotEmpty(FieldPaths.Of(type, Tssm)));
    }

    [Fact]
    public void Of_EveryClassOfEveryProfile_HoldsOnlyFieldsEachOnce()
    {
        foreach (var profile in FieldPathCoverage.Profiles)
        {
            foreach (var type in FieldPaths.ClassesOf(profile))
            {
                string[] paths = PathsOf(type, profile);
                Assert.Equal(paths.Distinct().Order(StringComparer.Ordinal), paths);
                Assert.DoesNotContain(paths, path => path.Split('.').Any(segment => segment is FieldMap.Unnamed or FieldMap.Unread or FieldMap.UnparsedTail));
                Assert.DoesNotContain(paths, path => Digits.IsMatch(path));
            }
        }
    }

    [GeneratedRegex(@"\[\d")]
    private static partial Regex Digits { get; }

    /// <summary>The listing's contract: whatever a map of a real asset holds, its class lists.</summary>
    [Theory]
    [InlineData("unofficial/tssm.hip", GameVersion.TSSM, Platform.GameCube)]
    [InlineData("bfbb/minimal.hip", GameVersion.BFBB, Platform.GameCube)]
    [InlineData("incredibles/minimal.hip", GameVersion.Incredibles, Platform.GameCube)]
    [InlineData("n100f/minimal.hip", GameVersion.N100F, Platform.GameCube)]
    [InlineData("ratatouille/minimal.hip", GameVersion.Ratatouille, Platform.GameCube)]
    [InlineData("rotu/minimal.hip", GameVersion.ROTU, Platform.GameCube)]
    [InlineData("tssm/minimal.hip", GameVersion.TSSM, Platform.GameCube)]
    public void Of_ClassOfAMappedAsset_ListsItsMapsFields(string file, GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "TestData", file));
        var view = Archive.Load(stream, Serializer.Create(profile)).ReadAssets();

        var missing =
            from asset in view.Layers.SelectMany(layer => layer.Assets)
            let listed = FieldPaths.Of(asset.GetType(), profile).ToHashSet()
            from field in view.Describe(asset).Fields.Select(FieldPaths.PathOf).OfType<FieldPath>()
            where !listed.Contains(field)
            select $"{asset.GetType().Name} {field}";

        Assert.Empty(missing.Distinct());
    }

    [Fact]
    public void CodecsOf_EveryProfile_ReadEachPathOneWay()
    {
        var shapes =
            from profile in FieldPathCoverage.Profiles
            from codec in FieldPathCoverage.CodecsOf(profile)
            from input in codec.Inputs
            let read = codec.Read(input, profile)
            where read.Asset is not null
            from path in read.Recorder.Reads.Select(FieldPaths.PathOf).OfType<FieldPath>()
            group path by (profile, read.Asset!.GetType(), path.Path) into ways
            where ways.Distinct().Skip(1).Any()
            select $"{ways.Key.Item2.Name} {ways.Key.Path}";

        Assert.Empty(shapes.Distinct());
    }

    /// <summary>
    /// A read only some value of a field reaches needs an input in <c>FieldInputs</c> that gives that value: without one,
    /// no listing holds its path.
    /// </summary>
    [Fact]
    public void Listings_EverySetterReadOfTheCodecs_Runs() =>
        Assert.DoesNotContain(FieldPathCoverage.SetterReadsNeverRun(), read => !ReadFromACopy.Any(name => read.StartsWith($"EvilHop.Assets.{name}+", StringComparison.Ordinal)));

    /// <summary>
    /// The reads a listing can't hold: they are made of a copy of the asset's bytes, which its map gives as one field.
    /// </summary>
    private static readonly string[] ReadFromACopy = ["SoundInfoAsset"];

    [Fact]
    public void Listings_EveryNameTheCodecsGiveARead_IsInTheListingOfItsClass()
    {
        var namesByClass = FieldPathCoverage.Profiles
            .SelectMany(profile => FieldPaths.ClassesOf(profile).SelectMany(type => PathsOf(type, profile).Select(path => (type.Name, path))))
            .Distinct()
            .SelectMany(listed => listed.path.Split('.').Select(segment => (listed.Name, Segment: segment.Replace("[]", "", StringComparison.Ordinal))))
            .ToLookup(listed => listed.Name, listed => listed.Segment);
        var everyName = namesByClass.SelectMany(names => names).ToHashSet();

        string sources = typeof(FieldPathsTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(metadata => metadata.Key == "AssetSources").Value!;
        int reads = 0;
        var missing = new List<string>();
        foreach (string file in Directory.EnumerateFiles(sources, "*.cs", SearchOption.AllDirectories))
        {
            // The class a file is named for, without the nested type it holds.
            string name = Path.GetFileName(file).Split('.')[0];
            if (name is nameof(FieldReads) || ReadFromACopy.Contains(name)) continue;

            // Shared by several classes, a helper's names need only be in one of them.
            var listed = namesByClass.Contains(name) ? namesByClass[name].ToHashSet() : everyName;
            foreach (Match match in NamedRead.Matches(File.ReadAllText(file)))
            {
                reads++;
                string leaf = match.Groups["name"].Value.Split('.')[^1].Split('[')[0];
                if (!listed.Contains(leaf)) missing.Add($"{Path.GetFileName(file)}: {match.Groups["name"].Value}");
            }
        }

        // The scan's own check: far fewer means it no longer matches how the codecs are written.
        Assert.InRange(reads, 2000, int.MaxValue);
        Assert.Empty(missing.Distinct());
    }

    /// <summary>
    /// A setter's member, or the name given with <c>nameof</c>, as a runtime slot's or for a number no member holds, in a
    /// call on a reader.
    /// </summary>
    [GeneratedRegex("""
        [rR]eader(?:\.\w+\([^)]*\))?\.(?:
            Read\w+\([^;]*?static\ \((?:ref\ )?(?:\w+\ )?\w+,\ (?:[\w.]+\ )?\w+\)\ =>\ \w+\.(?<name>[\w.]+)(?:\[[^\]]*\])?\ =\ |
            (?:Read\w+(?:<[\w.]+>)?|Field|Element)\((?:[^;"]*?,\ )?(?:\w*PhysicalPrefix\ \+\ )?nameof\((?<name>[\w.]+)\) |
            (?:Read\w+|Element)\(PhysicalPrefix\ \+\ "(?<name>\w+)" |
            SkipRuntime\([^;]*?(?:nameof\((?<name>[\w.]+)\)|"(?<name>[^"]+)")\)
        )
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex NamedRead { get; }

    [Fact]
    public void Families_AreEveryAbstractClassWithFields()
    {
        var expected = typeof(Asset).Assembly.GetTypes()
            .Where(type => type.IsAbstract && typeof(BaseAsset).IsAssignableFrom(type));

        Assert.Equal(expected.OrderBy(type => type.Name, StringComparer.Ordinal), FieldPaths.Families.Keys.OrderBy(type => type.Name, StringComparer.Ordinal));
    }

    [Fact]
    public void Inputs_EachFieldTheyGive_IsReadByTheirCodec()
    {
        var read =
            from profile in FieldPathCoverage.Profiles
            from codec in FieldPathCoverage.CodecsOf(profile)
            from input in codec.Inputs.Skip(CommonInputs)
            let result = codec.Read(input, profile)
            where result.Asset is not null
            from index in Enumerable.Range(0, result.Recorder.Reads.Count)
            select (codec.Type, codec.Kind, input.Text, Field: FieldInput.KeyOf(result.Recorder.Reads[index].Path, [.. result.Recorder.Reads.Take(index)]));
        var known = read.ToHashSet();

        var unread =
            from codec in FieldPathCoverage.Profiles.SelectMany(FieldPathCoverage.CodecsOf).DistinctBy(codec => (codec.Type, codec.Kind))
            from input in codec.Inputs.Skip(CommonInputs)
            from field in input.Fields
            where !known.Contains((codec.Type, codec.Kind, input.Text, field))
            select $"{codec.Type} {codec.Kind} \"{input.Text}\": {field}";

        Assert.Empty(unread);
    }

    /// <summary>How many inputs every codec gets before its own: no bytes set, and one link.</summary>
    private const int CommonInputs = 2;
}
