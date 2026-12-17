using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Serialization;

/// <summary>
/// The root blocks of a new, empty archive of any game.
/// </summary>
/// <remarks>
/// The values are the ones the NTSC-U US archives in each game's release on each platform share. Some on
/// those discs aren't NTSC-U US archives and differ: ones stamped PAL, and BFBB's <c>font2.HIP</c> on
/// GameCube, which has no <c>PLAT</c>. Ratatouille's come from its one known build, a GameCube prototype;
/// on the other platforms it gets the identifiers the games before it use.
/// </remarks>
internal static class ArchiveTemplate
{
    private const uint SubVersion = 2;
    private const uint CompatVersion = 1;
    private const uint StreamHeaderValue = 0xFFFFFFFF;

    private const string Region = "NTSC";

    /// <summary>
    /// Builds the roots of an empty archive stamped as built for <paramref name="platform"/> at
    /// <paramref name="now"/>. Counts and stream padding are left for the first
    /// <see cref="Assets.AssetSession"/> commit to lay out.
    /// </summary>
    public static List<Block> Build(Serializer serializer, Platform platform, DateTimeOffset now)
    {
        var game = serializer.Profile.Game;
        var package = serializer.CreateBlock<Package>();
        package.Version = Version(serializer, game);
        package.Flags = Flags(serializer, game, platform);
        package.Counts = serializer.CreateBlock<PackageCount>();
        package.Created = Created(game, now);
        package.Modified = Modified(serializer, now);
        // N100F predates the block: nothing in its archives names the platform.
        if (game is not GameVersion.N100F) package.Platform = Stamp(serializer, game, platform);

        var dictionary = serializer.CreateBlock<Dictionary>();
        dictionary.AssetTable = AssetTable(serializer);
        dictionary.LayerTable = LayerTable(serializer);

        var stream = serializer.CreateBlock<AssetStream>();
        stream.Header = StreamHeader(serializer);
        stream.Data = serializer.CreateBlock<StreamData>();

        return [serializer.CreateBlock<HIPA>(), package, dictionary, stream];
    }

    private static PackageVersion Version(Serializer serializer, GameVersion game)
    {
        var version = serializer.CreateBlock<PackageVersion>();
        version.SubVersion = SubVersion;
        version.ClientVersion = game is GameVersion.N100F ? ClientVersion.N100FRelease : ClientVersion.Default;
        version.CompatVersion = CompatVersion;
        return version;
    }

    /// <summary>Only BFBB's flags name the platform, region and language.</summary>
    private static PackageFlags Flags(Serializer serializer, GameVersion game, Platform platform)
    {
        var flags = serializer.CreateBlock<PackageFlags>();
        flags.Flags = PackFlags.Default;
        if (game is GameVersion.BFBB)
            flags.Flags |= PackFlags.Platform | PackFlags.NTSC | PackFlags.LanguageUSCommon | platform switch
            {
                Platform.GameCube => PackFlags.GameCube,
                Platform.Xbox => PackFlags.Xbox,
                Platform.PlayStation2 => PackFlags.PlayStation2,
                _ => throw new ArgumentOutOfRangeException(nameof(platform), platform, null)
            };
        return flags;
    }

    private static PackageCreated Created(GameVersion game, DateTimeOffset now)
    {
        var created = new PackageCreated(now);
        if (game is GameVersion.N100F) created.CreatedDateString += '\n';
        return created;
    }

    private static PackageModified Modified(Serializer serializer, DateTimeOffset now)
    {
        var modified = serializer.CreateBlock<PackageModified>();
        modified.ModifiedDate = now;
        return modified;
    }

    /// <summary>Every game after BFBB still calls itself <c>Incredibles</c>.</summary>
    private static PackagePlatform Stamp(Serializer serializer, GameVersion game, Platform platform)
    {
        var stamp = serializer.CreateBlock<PackagePlatform>();
        stamp.PlatformId = PlatformIds.Id(game, platform);
        stamp.Region = Region;
        if (game is GameVersion.BFBB)
        {
            stamp.PlatformName = platform switch
            {
                Platform.GameCube => "GameCube",
                Platform.Xbox => "Xbox",
                Platform.PlayStation2 => "PlayStation 2",
                _ => throw new ArgumentOutOfRangeException(nameof(platform), platform, null)
            };
            stamp.Language = "US Common";
            stamp.GameName = "Sponge Bob";
        }
        else
        {
            stamp.Language = "US";
            stamp.GameName = "Incredibles";
        }
        return stamp;
    }

    private static AssetTable AssetTable(Serializer serializer)
    {
        var table = serializer.CreateBlock<AssetTable>();
        table.Inf = serializer.CreateBlock<AssetInf>();
        return table;
    }

    private static LayerTable LayerTable(Serializer serializer)
    {
        var table = serializer.CreateBlock<LayerTable>();
        table.Inf = serializer.CreateBlock<LayerInf>();
        return table;
    }

    private static StreamHeader StreamHeader(Serializer serializer)
    {
        var header = serializer.CreateBlock<StreamHeader>();
        header.Value = StreamHeaderValue;
        return header;
    }
}
