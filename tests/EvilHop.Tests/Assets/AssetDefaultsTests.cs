using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Tests.Assets;

public class AssetDefaultsTests
{
    private const AssetFlags UnknownFlag = (AssetFlags)0x80000000;

    public static TheoryData<AssetType> NamedTypes => [.. Enum.GetValues<AssetType>()];

    /// <summary>Every named type is in some official archive, and no asset in one has no flags.</summary>
    [Theory]
    [MemberData(nameof(NamedTypes))]
    public void FlagsOf_NamedType_HasExactlyOneSource(AssetType type)
    {
        foreach (var game in Enum.GetValues<GameVersion>())
            foreach (var platform in Enum.GetValues<Platform>())
            {
                var source = AssetDefaults.FlagsOf(type, game, platform) & (AssetFlags.SourceFile | AssetFlags.SourceVirtual);
                Assert.True(source is AssetFlags.SourceFile or AssetFlags.SourceVirtual, $"{game} {platform}: {source}");
            }
    }

    [Theory]
    [InlineData(AssetType.SimpleObject, AssetFlags.SourceVirtual)]
    [InlineData(AssetType.Dynamic, AssetFlags.SourceVirtual)]
    [InlineData(AssetType.Script, AssetFlags.SourceVirtual)]
    [InlineData(AssetType.PickupTable, AssetFlags.SourceVirtual)]
    [InlineData(AssetType.Texture, AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData(AssetType.JSP, AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData(AssetType.Subtitles, AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData(AssetType.Cutscene, AssetFlags.SourceFile)]
    [InlineData(AssetType.BinkVideo, AssetFlags.SourceFile)]
    [InlineData(AssetType.Model, AssetFlags.SourceFile | AssetFlags.ReadTransform)]
    [InlineData(AssetType.Animation, AssetFlags.SourceFile | AssetFlags.WriteTransform)]
    [InlineData(AssetType.LightKit, AssetFlags.SourceFile | AssetFlags.ReadTransform | AssetFlags.WriteTransform)]
    public void FlagsOf_TypeEveryArchiveAgreesOn_IsTheSameForEveryGameAndPlatform(AssetType type, AssetFlags expected)
    {
        foreach (var game in Enum.GetValues<GameVersion>())
            foreach (var platform in Enum.GetValues<Platform>())
                Assert.Equal(expected, AssetDefaults.FlagsOf(type, game, platform));
    }

    [Theory]
    [InlineData(AssetType.BSP, GameVersion.N100F, Platform.GameCube, UnknownFlag | AssetFlags.SourceFile | AssetFlags.ReadTransform)]
    [InlineData(AssetType.BSP, GameVersion.N100F, Platform.PlayStation2, AssetFlags.SourceFile | AssetFlags.ReadTransform)]
    [InlineData(AssetType.BSP, GameVersion.N100F, Platform.Xbox, AssetFlags.SourceFile | AssetFlags.ReadTransform)]
    [InlineData(AssetType.Sound, GameVersion.N100F, Platform.GameCube, UnknownFlag | AssetFlags.SourceFile)]
    [InlineData(AssetType.Sound, GameVersion.N100F, Platform.PlayStation2, AssetFlags.SourceFile)]
    [InlineData(AssetType.Sound, GameVersion.N100F, Platform.Xbox, AssetFlags.SourceFile | AssetFlags.WriteTransform)]
    [InlineData(AssetType.Sound, GameVersion.BFBB, Platform.GameCube, AssetFlags.SourceFile | AssetFlags.WriteTransform)]
    [InlineData(AssetType.StreamingSound, GameVersion.N100F, Platform.GameCube, UnknownFlag | AssetFlags.SourceFile)]
    [InlineData(AssetType.StreamingSound, GameVersion.N100F, Platform.PlayStation2, AssetFlags.SourceFile)]
    [InlineData(AssetType.StreamingSound, GameVersion.ROTU, Platform.PlayStation2, AssetFlags.SourceFile | AssetFlags.WriteTransform)]
    [InlineData(AssetType.SoundInfo, GameVersion.N100F, Platform.GameCube, AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData(AssetType.SoundInfo, GameVersion.N100F, Platform.Xbox, AssetFlags.SourceVirtual)]
    [InlineData(AssetType.SoundInfo, GameVersion.TSSM, Platform.PlayStation2, AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData(AssetType.SoundInfo, GameVersion.Incredibles, Platform.GameCube, AssetFlags.SourceVirtual)]
    public void FlagsOf_TypeThatVaries_FollowsTheGameAndPlatform(
        AssetType type, GameVersion game, Platform platform, AssetFlags expected)
    {
        Assert.Equal(expected, AssetDefaults.FlagsOf(type, game, platform));
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(0x43555354u)]
    [InlineData(uint.MaxValue)]
    public void FlagsOf_TypeNoOfficialArchiveHas_IsNone(uint type)
    {
        Assert.Equal(AssetFlags.None, AssetDefaults.FlagsOf((AssetType)type, GameVersion.BFBB, Platform.GameCube));
    }
}
