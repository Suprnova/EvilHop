using EvilHop.Common;
using System.Collections.Frozen;
using System.Globalization;

namespace EvilHop.Assets;

/// <summary>
/// Names the events of a <see cref="Link"/> for a game known only at runtime.
/// </summary>
/// <remarks>
/// <para>
/// An event is a number into one list the engine keeps, which each game extends and in which some games rename or
/// reuse a slot, so the same number can mean different things in different games. Each game's names are an enum:
/// <see cref="N100FEvent"/>, <see cref="BFBBEvent"/>, <see cref="TSSMEvent"/>, <see cref="IncrediblesEvent"/>,
/// <see cref="ROTUEvent"/> and <see cref="RatatouilleEvent"/>.
/// </para>
/// <para>
/// The names are the engine's own identifiers, from the debug information of BFBB, TSSM and Ratatouille, whose
/// counts match the event names each game's executable keeps. N100F, the Incredibles and ROTU keep neither, so
/// they take the names of the game their events come from: each enum says which.
/// </para>
/// </remarks>
public static class GameEvents
{
    private static readonly int N100FCount = Enum.GetValues<N100FEvent>().Length;
    private static readonly int BFBBCount = Enum.GetValues<BFBBEvent>().Length;
    private static readonly int TSSMCount = Enum.GetValues<TSSMEvent>().Length;
    private static readonly int IncrediblesCount = Enum.GetValues<IncrediblesEvent>().Length;
    private static readonly int ROTUCount = Enum.GetValues<ROTUEvent>().Length;
    private static readonly int RatatouilleCount = Enum.GetValues<RatatouilleEvent>().Length;

    /// <summary>
    /// How many events <paramref name="game"/> has: every event from 0 to one below this has a name.
    /// </summary>
    /// <param name="game">The game.</param>
    /// <returns>The number of events.</returns>
    public static int CountOf(GameVersion game) => game switch
    {
        GameVersion.N100F => N100FCount,
        GameVersion.BFBB => BFBBCount,
        GameVersion.TSSM => TSSMCount,
        GameVersion.Incredibles => IncrediblesCount,
        GameVersion.ROTU => ROTUCount,
        GameVersion.Ratatouille => RatatouilleCount,
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, null),
    };

    /// <summary>
    /// The name of event <paramref name="id"/> in <paramref name="game"/>.
    /// </summary>
    /// <param name="game">The game.</param>
    /// <param name="id">The event, as <see cref="Link.SourceEvent"/> or <see cref="Link.DestinationEvent"/> holds it.</param>
    /// <returns>Its name, or <see langword="null"/> when <paramref name="game"/> has no such event.</returns>
    public static string? NameOf(GameVersion game, short id) => game switch
    {
        GameVersion.N100F => Enum.GetName((N100FEvent)id),
        GameVersion.BFBB => Enum.GetName((BFBBEvent)id),
        GameVersion.TSSM => Enum.GetName((TSSMEvent)id),
        GameVersion.Incredibles => Enum.GetName((IncrediblesEvent)id),
        GameVersion.ROTU => Enum.GetName((ROTUEvent)id),
        GameVersion.Ratatouille => Enum.GetName((RatatouilleEvent)id),
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, null),
    };

    /// <summary>
    /// Finds the event <paramref name="game"/> names <paramref name="name"/>.
    /// </summary>
    /// <param name="game">The game.</param>
    /// <param name="name">The name, as <see cref="NameOf"/> gives it; case matters.</param>
    /// <param name="id">The event, or 0 when there's none.</param>
    /// <returns>Whether <paramref name="game"/> has an event named <paramref name="name"/>.</returns>
    public static bool TryGetId(GameVersion game, string name, out short id)
    {
        ArgumentNullException.ThrowIfNull(name);
        var ids = game switch
        {
            GameVersion.N100F => Ids<N100FEvent>.ByName,
            GameVersion.BFBB => Ids<BFBBEvent>.ByName,
            GameVersion.TSSM => Ids<TSSMEvent>.ByName,
            GameVersion.Incredibles => Ids<IncrediblesEvent>.ByName,
            GameVersion.ROTU => Ids<ROTUEvent>.ByName,
            GameVersion.Ratatouille => Ids<RatatouilleEvent>.ByName,
            _ => throw new ArgumentOutOfRangeException(nameof(game), game, null),
        };
        return ids.TryGetValue(name, out id);
    }

    /// <summary>
    /// <typeparamref name="T"/>'s events by name, built the first time a game's name is looked up.
    /// </summary>
    /// <remarks>
    /// Not <see cref="Enum.TryParse{TEnum}(string, out TEnum)"/>, which also takes a number or a list of names, nor
    /// <see cref="Enum.IsDefined(Type, object)"/>, which searches every name on each call.
    /// </remarks>
    private static class Ids<T> where T : struct, Enum
    {
        public static readonly FrozenDictionary<string, short> ByName = Enum.GetValues<T>().ToFrozenDictionary(
            value => value.ToString(), value => Convert.ToInt16(value, CultureInfo.InvariantCulture), StringComparer.Ordinal);
    }
}
