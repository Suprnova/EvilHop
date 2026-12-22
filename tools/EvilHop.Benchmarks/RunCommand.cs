using EvilHop.Serialization;
using System.Diagnostics;
using System.Globalization;

namespace EvilHop.Benchmarks;

/// <summary>
/// <c>run</c>: for each archive, times loading it, reading a view, opening a session, committing it and
/// saving, and writes one row of medians per archive.
/// </summary>
/// <remarks>
/// Archives are read one at a time, and each file is read into memory before anything is timed, so disk
/// time isn't counted. Every run of the phases starts from a fresh load after a garbage collection. Saving
/// writes to <see cref="Stream.Null"/>, so that the time is EvilHop's and not a growing stream's.
/// </remarks>
internal static class RunCommand
{
    private static readonly string[] Phases = ["load", "view", "open", "commit", "save"];

    public static int Execute(Options options)
    {
        var corpus = new Corpus(options.Root, BuildProfiles.LoadDefault());
        var totals = new Cost[Phases.Length];
        long bytesTotal = 0;
        int archives = 0, failed = 0, diagnosticsTotal = 0;
        var clock = Stopwatch.StartNew();

        using (var output = options.OpenOutput())
        {
            output.WriteLine(Invariant($"# runtime={Measure.Runtime} iterations={options.Iterations} warmup={options.Warmup} filter={options.Filter ?? "(all)"}"));
            output.WriteLine(string.Join('\t', ["path", "platform", "bytes", "assets", "diagnostics", .. Phases.SelectMany(phase => new[] { $"{phase}_us", $"{phase}_bytes" })]));

            foreach (var archive in corpus.Discover(options.Filter))
            {
                byte[] bytes = File.ReadAllBytes(archive.FullPath);
                var serializer = corpus.SerializerFor(archive, bytes);
                try
                {
                    var result = Bench(bytes, serializer, options);
                    output.WriteLine(Invariant($"{archive.RelativePath}\t{serializer.Profile.Platform}\t{bytes.Length}\t{result.Assets}\t{result.Diagnostics}\t{string.Join('\t', result.Phases.Select(cost => Invariant($"{cost.Microseconds}\t{cost.Bytes}")))}"));

                    for (int i = 0; i < totals.Length; i++)
                        totals[i] = new Cost(totals[i].Microseconds + result.Phases[i].Microseconds, totals[i].Bytes + result.Phases[i].Bytes);
                    bytesTotal += bytes.Length;
                    diagnosticsTotal += result.Diagnostics;
                    archives++;
                }
                catch (Exception e) when (e is FormatException or InvalidOperationException or NotSupportedException)
                {
                    output.WriteLine($"# failed {archive.RelativePath}: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
                    failed++;
                }

                if ((archives + failed) % 100 == 0)
                    Console.Error.WriteLine(Invariant($"{archives + failed} archives, {clock.Elapsed.TotalSeconds:F0} s"));
            }
        }

        if (archives + failed == 0)
        {
            Console.Error.WriteLine("No archives matched.");
            return 1;
        }

        Console.Error.WriteLine(Invariant($"{archives} archives ({bytesTotal / 1e6:F0} MB), {failed} failed, {diagnosticsTotal} diagnostics, {clock.Elapsed.TotalSeconds:F1} s, {Measure.Runtime}"));
        for (int i = 0; i < Phases.Length; i++)
            Console.Error.WriteLine(Invariant($"  {Phases[i],-7} {totals[i].Microseconds / 1e3,10:F1} ms {totals[i].Bytes / 1e6,10:F1} MB allocated"));
        return failed == 0 ? 0 : 1;
    }

    private sealed record Result(Cost[] Phases, int Assets, int Diagnostics);

    private static Result Bench(byte[] bytes, Serializer serializer, Options options)
    {
        var samples = Phases.Select(_ => new List<Cost>(options.Iterations)).ToArray();
        int assets = 0, diagnostics = 0;

        for (int i = -options.Warmup; i < options.Iterations; i++)
        {
            Measure.Settle();
            var archive = Measure.Time(() => Archive.Load(new MemoryStream(bytes, writable: false), serializer), out var load);
            var view = Measure.Time(archive.ReadAssets, out var read);
            Cost open, commit;
            using (var session = Measure.Time(archive.OpenAssets, out open))
                commit = Measure.Time(session.Commit);
            var save = Measure.Time(() => archive.Save(Stream.Null));

            if (i < 0) continue;
            Cost[] costs = [load, read, open, commit, save];
            for (int phase = 0; phase < costs.Length; phase++)
                samples[phase].Add(costs[phase]);
            assets = view.Layers.Sum(layer => layer.Assets.Count);
            diagnostics = view.Diagnostics.Count;
        }

        return new Result([.. samples.Select(Measure.Median)], assets, diagnostics);
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
