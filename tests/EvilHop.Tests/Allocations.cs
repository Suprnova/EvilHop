namespace EvilHop.Tests;

/// <summary>
/// Measures what a read allocates, for tests that a length or count the input declares but doesn't hold
/// costs no more than the input itself.
/// </summary>
internal static class Allocations
{
    /// <summary>Little more than an exception and its message: far under any length these tests declare.</summary>
    public const long Budget = 1024 * 1024;

    /// <summary>The bytes <paramref name="action"/> allocates on the current thread.</summary>
    public static long Of(Action action)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    /// <summary>
    /// The fewest bytes <paramref name="action"/> allocates on the current thread over a few calls.
    /// </summary>
    /// <remarks>
    /// The runtime can allocate on the calling thread once, while it moves a method up a compilation tier, so a single
    /// call can measure what isn't the action's. An action that allocates does so on every call, so the fewest still
    /// shows it.
    /// </remarks>
    public static long LeastOf(Action action)
    {
        long least = long.MaxValue;
        for (int i = 0; i < 3; i++) least = Math.Min(least, Of(action));
        return least;
    }

    /// <summary>Asserts that <paramref name="action"/> throws <typeparamref name="T"/> within <see cref="Budget"/>.</summary>
    public static T AssertThrowsWithinBudget<T>(Action action) where T : Exception
    {
        T? thrown = null;
        long allocated = Of(() => thrown = Assert.Throws<T>(action));
        Assert.True(allocated < Budget, $"Allocated {allocated} bytes.");
        return thrown!;
    }
}
