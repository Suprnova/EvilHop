using EvilHop.Assets;
using EvilHop.Common;

namespace EvilHop.Tests.Assets;

public class GameEventsTests
{
    /// <summary>Each game's enum and how many events it has, from the tables its sources keep.</summary>
    public static readonly TheoryData<GameVersion, Type, int> Games = new()
    {
        { GameVersion.N100F, typeof(N100FEvent), 306 },
        { GameVersion.BFBB, typeof(BFBBEvent), 541 },
        { GameVersion.TSSM, typeof(TSSMEvent), 803 },
        { GameVersion.Incredibles, typeof(IncrediblesEvent), 818 },
        { GameVersion.ROTU, typeof(ROTUEvent), 1032 },
        { GameVersion.Ratatouille, typeof(RatatouilleEvent), 1109 },
    };

    [Theory]
    [MemberData(nameof(Games))]
    public void CountOf_EachGame_IsItsTableSize(GameVersion game, Type _, int count)
    {
        Assert.Equal(count, GameEvents.CountOf(game));
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void EventEnum_EachGame_NamesEveryEventBelowItsCountOnce(GameVersion _, Type enumType, int count)
    {
        var values = Enum.GetValues(enumType).Cast<object>().Select(Convert.ToInt32);

        Assert.Equal(Enumerable.Range(0, count), values.Order());
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void NameOf_EventPastTheTable_ReturnsNull(GameVersion game, Type _, int count)
    {
        Assert.Null(GameEvents.NameOf(game, (short)count));
        Assert.Null(GameEvents.NameOf(game, -1));
    }

    [Theory]
    [InlineData(GameVersion.BFBB, 207, "ShaggyMount")]
    [InlineData(GameVersion.TSSM, 207, "Impact")]
    [InlineData(GameVersion.TSSM, 423, "EnterSpongeBob")]
    [InlineData(GameVersion.ROTU, 423, "EnterMrI")]
    [InlineData(GameVersion.Ratatouille, 13, "UNUSED_Open")]
    [InlineData(GameVersion.ROTU, 13, "Open")]
    [InlineData(GameVersion.N100F, 305, "DispatcherScreenAdjustOFF")]
    [InlineData(GameVersion.Incredibles, 803, "UIIsBattleScene")]
    [InlineData(GameVersion.TSSM, 671, "EvaluateCounterValue")]
    public void NameOf_EventOfAGame_ReturnsThatGamesName(GameVersion game, short id, string name)
    {
        Assert.Equal(name, GameEvents.NameOf(game, id));
    }

    [Fact]
    public void NameOf_N100F_IsBFBBsFirstEvents()
    {
        for (short id = 0; id < GameEvents.CountOf(GameVersion.N100F); id++)
            Assert.Equal(GameEvents.NameOf(GameVersion.BFBB, id), GameEvents.NameOf(GameVersion.N100F, id));
    }

    [Fact]
    public void NameOf_Incredibles_IsTSSMsEventsThenRatatouillesWithoutTheirUnusedPrefix()
    {
        int tssm = GameEvents.CountOf(GameVersion.TSSM);
        for (short id = 0; id < GameEvents.CountOf(GameVersion.Incredibles); id++)
        {
            string expected = id < tssm
                ? GameEvents.NameOf(GameVersion.TSSM, id)!
                : GameEvents.NameOf(GameVersion.Ratatouille, id)!.Replace("UNUSED_", "", StringComparison.Ordinal);
            Assert.Equal(expected, GameEvents.NameOf(GameVersion.Incredibles, id));
        }
    }

    [Fact]
    public void NameOf_ROTU_IsRatatouillesFirstEventsWithoutTheirUnusedPrefix()
    {
        for (short id = 0; id < GameEvents.CountOf(GameVersion.ROTU); id++)
        {
            string rat = GameEvents.NameOf(GameVersion.Ratatouille, id)!;
            string rotu = GameEvents.NameOf(GameVersion.ROTU, id)!;
            if (id == (short)ROTUEvent.UNUSED_NPCPatrol)
                Assert.Equal(rat, rotu);
            else
                Assert.Equal(rat.Replace("UNUSED_", "", StringComparison.Ordinal), rotu);
        }
    }

    [Theory]
    [InlineData(GameVersion.BFBB, "Unknown", 0)]
    [InlineData(GameVersion.TSSM, "Impact", 207)]
    [InlineData(GameVersion.Ratatouille, "UNUSED_Open", 13)]
    [InlineData(GameVersion.Ratatouille, "UISysMessageWaitResponseExtra", 1031)]
    public void TryGetId_NameOfAGame_ReturnsItsEvent(GameVersion game, string name, short expected)
    {
        Assert.True(GameEvents.TryGetId(game, name, out short id));
        Assert.Equal(expected, id);
    }

    [Theory]
    [InlineData(GameVersion.TSSM, "EnterMrI")]
    [InlineData(GameVersion.TSSM, "impact")]
    [InlineData(GameVersion.BFBB, "5")]
    [InlineData(GameVersion.BFBB, "Enable, Disable")]
    [InlineData(GameVersion.Ratatouille, "Open")]
    [InlineData(GameVersion.BFBB, "")]
    [InlineData(GameVersion.TSSM, " Impact")]
    [InlineData(GameVersion.TSSM, "Impact ")]
    public void TryGetId_NameTheGameDoesNotHave_ReturnsFalse(GameVersion game, string name)
    {
        Assert.False(GameEvents.TryGetId(game, name, out short id));
        Assert.Equal(0, id);
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void TryGetId_EveryNameOfAGame_ReturnsTheEventItNames(GameVersion game, Type _, int count)
    {
        for (short expected = 0; expected < count; expected++)
        {
            Assert.True(GameEvents.TryGetId(game, GameEvents.NameOf(game, expected)!, out short id));
            Assert.Equal(expected, id);
        }
    }

    [Fact]
    public void TryGetId_NullName_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => GameEvents.TryGetId(GameVersion.BFBB, null!, out _));
    }

    [Fact]
    public void TryGetId_GameWithoutEvents_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameEvents.TryGetId((GameVersion)(-1), "Unknown", out _));
    }
}
