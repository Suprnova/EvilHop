using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;
using EvilHop.Serialization.Sniffing;

namespace EvilHop.Tests;

public class ArchiveCreateTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 10, 9, 8, 7, TimeSpan.Zero);

    private static readonly GameVersion[] AllGames = Enum.GetValues<GameVersion>();
    private static readonly Platform[] AllPlatforms = Enum.GetValues<Platform>();

    public static TheoryData<GameVersion, Platform> Builds =>
        [.. AllGames.SelectMany(game => AllPlatforms.Select(platform => (game, platform)))];

    public static TheoryData<GameVersion, Platform> BuildsWithAStamp =>
        [.. AllGames.Where(game => game is not GameVersion.N100F)
            .SelectMany(game => AllPlatforms.Select(platform => (game, platform)))];

    public static TheoryData<GameVersion, Platform> BuildsAfterBFBB =>
        [.. AllGames.Where(game => game is not (GameVersion.N100F or GameVersion.BFBB))
            .SelectMany(game => AllPlatforms.Select(platform => (game, platform)))];

    private static Archive Create(GameVersion game, Platform platform) =>
        Archive.Create(Serializer.Create(game, platform), Now);

    private static Archive Create(Platform platform) => Create(GameVersion.TSSM, platform);

    private static Package PackageOf(Archive archive) => archive.Roots.OfType<Package>().Single();

    private static byte[] Save(Archive archive)
    {
        using var stream = new MemoryStream();
        archive.Save(stream);
        return stream.ToArray();
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Create_AnyGame_HasTheValuesEveryGameShares(GameVersion game, Platform platform)
    {
        var archive = Create(game, platform);
        var dictionary = archive.Roots.OfType<Dictionary>().Single();

        Assert.Equal(2u, PackageOf(archive).Version.SubVersion);
        Assert.Equal(1u, PackageOf(archive).Version.CompatVersion);
        Assert.Equal(0u, dictionary.AssetTable.Inf.Value);
        Assert.Equal(0u, dictionary.LayerTable.Inf.Value);
        Assert.Equal(0xFFFFFFFFu, archive.Roots.OfType<AssetStream>().Single().Header.Value);
    }

    [Theory]
    [InlineData(Platform.GameCube)]
    [InlineData(Platform.Xbox)]
    [InlineData(Platform.PlayStation2)]
    public void Create_N100F_NamesNoPlatformAndEndsItsDateInANewline(Platform platform)
    {
        var package = PackageOf(Create(GameVersion.N100F, platform));

        Assert.Equal(["PVER", "PFLG", "PCNT", "PCRT", "PMOD"], package.Children.Select(child => child.Tag));
        Assert.Equal(ClientVersion.N100FRelease, package.Version.ClientVersion);
        Assert.Equal(PackFlags.Default, package.Flags.Flags);
        Assert.Equal("Tue Nov 10 09:08:07 2026\n", package.Created.CreatedDateString);
    }

    [Theory]
    [InlineData(Platform.GameCube, 0x0229002Eu, "GC", "GameCube")]
    [InlineData(Platform.Xbox, 0x022A002Eu, "XB", "Xbox")]
    [InlineData(Platform.PlayStation2, 0x022C002Eu, "P2", "PlayStation 2")]
    public void Create_BFBB_NamesThePlatformInItsFlagsAndStamp(Platform platform, uint flags, string id, string name)
    {
        var package = PackageOf(Create(GameVersion.BFBB, platform));

        Assert.Equal(["PVER", "PFLG", "PCNT", "PCRT", "PMOD", "PLAT"], package.Children.Select(child => child.Tag));
        Assert.Equal(ClientVersion.Default, package.Version.ClientVersion);
        Assert.Equal(flags, (uint)package.Flags.Flags);
        Assert.Equal("Tue Nov 10 09:08:07 2026", package.Created.CreatedDateString);
        Assert.Equal(id, package.Platform!.PlatformId);
        Assert.Equal(name, package.Platform.PlatformName);
        Assert.Equal("NTSC", package.Platform.Region);
        Assert.Equal("US Common", package.Platform.Language);
        Assert.Equal("Sponge Bob", package.Platform.GameName);
    }

    [Theory]
    [MemberData(nameof(BuildsAfterBFBB))]
    public void Create_GameAfterBFBB_NamesThePlatformInItsStampAlone(GameVersion game, Platform platform)
    {
        var package = PackageOf(Create(game, platform));

        Assert.Equal(["PVER", "PFLG", "PCNT", "PCRT", "PMOD", "PLAT"], package.Children.Select(child => child.Tag));
        Assert.Equal(ClientVersion.Default, package.Version.ClientVersion);
        Assert.Equal(PackFlags.Default, package.Flags.Flags);
        Assert.Equal("Tue Nov 10 09:08:07 2026", package.Created.CreatedDateString);
        Assert.Equal(
            platform switch { Platform.GameCube => "GC", Platform.Xbox => "BX", _ => "PS2" },
            package.Platform!.PlatformId);
        Assert.Null(package.Platform.PlatformName);
        Assert.Equal("NTSC", package.Platform.Region);
        Assert.Equal("US", package.Platform.Language);
        Assert.Equal("Incredibles", package.Platform.GameName);
    }

    [Fact]
    public void Create_StampsCreationAndModificationWithTheCurrentTime()
    {
        var package = Create(Platform.Xbox).Roots.OfType<Package>().Single();

        Assert.Equal(Now, package.Created.CreatedDate);
        Assert.Equal("Tue Nov 10 09:08:07 2026", package.Created.CreatedDateString);
        Assert.Equal(Now, package.Modified.ModifiedDate);
    }

    [Fact]
    public void Create_WithoutAFixedTime_UsesTheCurrentTime()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        var created = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox))
            .Roots.OfType<Package>().Single().Created.CreatedDate;

        Assert.InRange(created, before, DateTimeOffset.UtcNow.AddSeconds(1));
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Create_HasNoAssetsOrLayersAndPadsToThePlatformsAlignment(GameVersion game, Platform platform)
    {
        int alignment = platform is Platform.GameCube ? 32 : 2048;

        var archive = Create(game, platform);

        Assert.Equal(["HIPA", "PACK", "DICT", "STRM"], archive.Roots.Select(root => root.Tag));
        var counts = archive.Roots.OfType<Package>().Single().Counts;
        Assert.Equal(0u, counts.AssetCount);
        Assert.Equal(0u, counts.LayerCount);
        Assert.Equal(0, Save(archive).Length % alignment);
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Create_ThenSave_ReloadsExplicitlyAndSavesIdenticalBytes(GameVersion game, Platform platform)
    {
        byte[] created = Save(Create(game, platform));

        var reloaded = Archive.Load(new MemoryStream(created), game, platform);

        Assert.Equal(created, Save(reloaded));
    }

    [Theory]
    [MemberData(nameof(BuildsWithAStamp))]
    public void Create_ThenSave_SniffsAsStronglyThePlatformItWasCreatedFor(GameVersion game, Platform platform)
    {
        byte[] created = Save(Create(game, platform));

        var result = Serializer.Sniff(new MemoryStream(created), game);

        Assert.True(result.IsStrong);
        Assert.Equal(PlatformSource.PlatStamp, result.PlatformSource);
        Assert.Equal(platform, result.Profile!.Platform);
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Create_ThenAddingACounter_ReadsBackUnderTheCreatedPlatformOnly(GameVersion game, Platform platform)
    {
        var archive = Create(game, platform);
        using (var session = archive.OpenAssets())
        {
            var counter = new CounterAsset { Name = "counter", InitialValue = 3 };
            counter.CalculateId();
            session.CreateLayer(LayerType.Default).Add(counter);
        }
        byte[] saved = Save(archive);
        var otherPlatform = platform is Platform.GameCube ? Platform.Xbox : Platform.GameCube;

        short Read(Platform readAs)
        {
            using var session = Archive.Load(new MemoryStream(saved), game, readAs).OpenAssets();
            return session.Layers.SelectMany(layer => layer.Assets).OfType<CounterAsset>().Single().InitialValue;
        }

        Assert.Equal(3, Read(platform));
        Assert.Equal(768, Read(otherPlatform));
    }

    [Theory]
    [InlineData(GameVersion.N100F)]
    [InlineData(GameVersion.TSSM)]
    public void Create_SerializerStatingNoPlatform_ThrowsInvalidOperationException(GameVersion game) =>
        Assert.Throws<InvalidOperationException>(() => Archive.Create(Serializer.Create(game)));

    [Fact]
    public void Create_NullSerializer_ThrowsArgumentNullException() =>
        Assert.Throws<ArgumentNullException>(() => Archive.Create(null!));

    [Fact]
    public void Save_LoadedArchive_KeepsItsPlatBlock()
    {
        var created = Create(Platform.Xbox);
        var package = created.Roots.OfType<Package>().Single();
        package.Platform!.Region = "PAL";
        package.Platform.Language = "UK";
        byte[] saved = Save(created);

        var reloaded = Archive.Load(new MemoryStream(saved), GameVersion.TSSM, Platform.PlayStation2);

        Assert.Equal(saved, Save(reloaded));
        var stamp = reloaded.Roots.OfType<Package>().Single().Platform!;
        Assert.Equal("BX", stamp.PlatformId);
        Assert.Equal("PAL", stamp.Region);
    }
}
