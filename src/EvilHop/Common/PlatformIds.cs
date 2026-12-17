namespace EvilHop.Common;

/// <summary>
/// The platform identifiers a <c>PLAT</c> block's first string uses.
/// </summary>
internal static class PlatformIds
{
    /// <summary>
    /// The <see cref="Platform"/> named by <paramref name="id"/>, or <see langword="null"/> when it
    /// names none EvilHop knows.
    /// </summary>
    public static Platform? Parse(string id) => id switch
    {
        "GC" => Platform.GameCube,
        "XB" or "BX" => Platform.Xbox,
        "P2" or "PS2" => Platform.PlayStation2,
        _ => null
    };

    /// <summary>
    /// The identifier <paramref name="game"/>'s <c>PLAT</c> blocks carry for <paramref name="platform"/>:
    /// BFBB has its own for Xbox and PlayStation 2, and every game after it shares one set. N100F has no
    /// such block.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="platform"/> isn't a defined value.</exception>
    public static string Id(GameVersion game, Platform platform) => platform switch
    {
        Platform.GameCube => "GC",
        Platform.Xbox => game is GameVersion.BFBB ? "XB" : "BX",
        Platform.PlayStation2 => game is GameVersion.BFBB ? "P2" : "PS2",
        _ => throw new ArgumentOutOfRangeException(nameof(platform), platform, null)
    };
}
