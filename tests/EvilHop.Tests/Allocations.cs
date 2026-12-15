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

    /// <summary>Asserts that <paramref name="action"/> throws <typeparamref name="T"/> within <see cref="Budget"/>.</summary>
    public static T AssertThrowsWithinBudget<T>(Action action) where T : Exception
    {
        T? thrown = null;
        long allocated = Of(() => thrown = Assert.Throws<T>(action));
        Assert.True(allocated < Budget, $"Allocated {allocated} bytes.");
        return thrown!;
    }
}
