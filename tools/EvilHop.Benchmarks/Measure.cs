using System.Diagnostics;
using System.Runtime;

namespace EvilHop.Benchmarks;

/// <summary>What one phase cost: its wall time, and what the calling thread allocated during it.</summary>
internal readonly record struct Cost(long Microseconds, long Bytes);

/// <summary>Times phases and summarizes repeated runs of them.</summary>
internal static class Measure
{
    /// <summary><c>AOT</c> when running as a Native AOT executable, otherwise <c>JIT</c>.</summary>
    /// <remarks>
    /// Not <see cref="System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported"/>: <c>PublishAot</c>
    /// turns that off under JIT too, to make a debug run behave like the published one. Nothing is ever
    /// JIT-compiled in a Native AOT process.
    /// </remarks>
    public static string Runtime => JitInfo.GetCompiledMethodCount() > 0 ? "JIT" : "AOT";

    /// <summary>Runs <paramref name="action"/>, returning its result and, in <paramref name="cost"/>, what it cost.</summary>
    public static T Time<T>(Func<T> action, out Cost cost)
    {
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        T result = action();
        long microseconds = (long)Stopwatch.GetElapsedTime(start).TotalMicroseconds;
        cost = new Cost(microseconds, GC.GetAllocatedBytesForCurrentThread() - allocated);
        return result;
    }

    /// <summary>Runs <paramref name="action"/> and returns what it cost.</summary>
    public static Cost Time(Action action)
    {
        Time(() => { action(); return 0; }, out var cost);
        return cost;
    }

    /// <summary>
    /// Collects garbage left by earlier work, so that a phase isn't charged for collecting it. Never
    /// called inside a timed phase.
    /// </summary>
    public static void Settle()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    /// <summary>The median of <paramref name="costs"/>, taken for time and for allocation separately.</summary>
    public static Cost Median(IReadOnlyList<Cost> costs) =>
        new(Median(costs.Select(cost => cost.Microseconds)), Median(costs.Select(cost => cost.Bytes)));

    private static long Median(IEnumerable<long> values)
    {
        long[] sorted = [.. values.Order()];
        int middle = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
    }

    /// <summary>The peak working set of this process so far, in bytes.</summary>
    public static long PeakWorkingSet()
    {
        using var process = Process.GetCurrentProcess();
        process.Refresh();
        return process.PeakWorkingSet64;
    }
}
