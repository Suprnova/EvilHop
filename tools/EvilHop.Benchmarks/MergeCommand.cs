using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Serialization;
using System.Diagnostics;
using System.Globalization;

namespace EvilHop.Benchmarks;

/// <summary>
/// <c>merge</c>: merges one archive into another as HeavyModManager does, and reports the first merge in
/// a fresh process (cold), the median of the merges after it (warm), and the process's peak working set
/// after the cold one.
/// </summary>
/// <remarks>
/// <para>
/// The merge rule: each asset of the source replaces the destination's asset with the same ID, in that
/// asset's layer, or else goes into a new layer of its source layer's type. The destination's session is
/// then committed and the archive saved into memory. The source is only read, so it is read as a view.
/// </para>
/// <para>
/// Given a source and a destination, it merges that pair in this process. Given neither, it merges each of
/// <see cref="DefaultPairs"/> in a process of its own, since only a fresh process has a cold merge and a
/// peak working set of its own.
/// </para>
/// </remarks>
internal static class MergeCommand
{
    /// <summary>The merges <c>plans/aot-and-session-performance.md</c> first measured: small, large and largest destination.</summary>
    private static readonly (string Source, string Destination)[] DefaultPairs =
    [
        ("bfbb/release/GC/NTSC-U/US/bc/bc01.HIP", "bfbb/release/GC/NTSC-U/US/boot.HIP"),
        ("bfbb/release/GC/NTSC-U/US/hb/hb01.HIP", "bfbb/release/GC/NTSC-U/US/b3/b303.HOP"),
        ("bfbb/release/GC/NTSC-U/US/boot.HIP", "bfbb/release/GC/NTSC-U/US/mn/mnu5.HIP"),
    ];

    private const string Header = "pair\tsource_bytes\tdestination_bytes\treplaced\tadded\tcold_us\twarm_us\twarm_bytes\tpeak_working_set_bytes";

    public static int Execute(Options options)
    {
        if (options.Positional.Count is not (0 or 2))
            throw new ArgumentException("merge takes a source and a destination archive, or neither for the default pairs.");

        if (options.Positional.Count == 0) return MergeDefaults(options);

        string row = MergeHere(options, options.Positional[0], options.Positional[1]);
        using var output = options.OpenOutput();
        if (!options.RowOnly)
        {
            output.WriteLine(Comment(options));
            output.WriteLine(Header);
        }
        output.WriteLine(row);
        return 0;
    }

    private static int MergeDefaults(Options options)
    {
        string self = Environment.ProcessPath
            ?? throw new InvalidOperationException("Can't find this tool's executable to start a merge in a new process.");

        using var output = options.OpenOutput();
        output.WriteLine(Comment(options));
        output.WriteLine(Header);

        foreach (var (source, destination) in DefaultPairs)
        {
            var start = new ProcessStartInfo(self) { RedirectStandardOutput = true };
            foreach (string arg in (string[])["merge", source, destination, "--root", Path.GetFullPath(options.Root),
                "--iterations", Invariant($"{options.Iterations}"), "--warmup", Invariant($"{options.Warmup}"), "--row-only"])
                start.ArgumentList.Add(arg);

            using var child = Process.Start(start)
                ?? throw new InvalidOperationException($"Couldn't start '{self}'.");
            string row = child.StandardOutput.ReadToEnd().Trim();
            child.WaitForExit();
            if (child.ExitCode != 0)
            {
                Console.Error.WriteLine($"Merging {source} into {destination} failed.");
                return child.ExitCode;
            }
            output.WriteLine(row);
            Console.Error.WriteLine(row);
        }
        return 0;
    }

    private static string MergeHere(Options options, string sourcePath, string destinationPath)
    {
        var corpus = new Corpus(options.Root, BuildProfiles.LoadDefault());
        var source = corpus.Find(sourcePath);
        var destination = corpus.Find(destinationPath);
        byte[] sourceBytes = File.ReadAllBytes(source.FullPath);
        byte[] destinationBytes = File.ReadAllBytes(destination.FullPath);
        var sourceSerializer = corpus.SerializerFor(source, sourceBytes);
        var destinationSerializer = corpus.SerializerFor(destination, destinationBytes);

        var counts = Measure.Time(() => Merge(sourceBytes, sourceSerializer, destinationBytes, destinationSerializer), out var cold);
        long peak = Measure.PeakWorkingSet();

        var warm = new List<Cost>(options.Iterations);
        for (int i = -options.Warmup; i < options.Iterations; i++)
        {
            Measure.Settle();
            Measure.Time(() => Merge(sourceBytes, sourceSerializer, destinationBytes, destinationSerializer), out var cost);
            if (i >= 0) warm.Add(cost);
        }
        var median = Measure.Median(warm);

        return Invariant($"{source.RelativePath} -> {destination.RelativePath}\t{sourceBytes.Length}\t{destinationBytes.Length}\t{counts.Replaced}\t{counts.Added}\t{cold.Microseconds}\t{median.Microseconds}\t{median.Bytes}\t{peak}");
    }

    private static (int Replaced, int Added) Merge(byte[] sourceBytes, Serializer sourceSerializer, byte[] destinationBytes, Serializer destinationSerializer)
    {
        var source = Archive.Load(new MemoryStream(sourceBytes, writable: false), sourceSerializer).ReadAssets();
        var destination = Archive.Load(new MemoryStream(destinationBytes, writable: false), destinationSerializer);
        int replaced = 0, added = 0;

        using (var session = destination.OpenAssets())
        {
            var byId = new Dictionary<AssetId, Asset>();
            foreach (var layer in session.Layers)
                foreach (var asset in layer.Assets)
                    byId.TryAdd(asset.Id, asset);

            foreach (var layer in source.Layers)
            {
                // Taken from the back, which empties a layer in linear time, then added in their own order.
                Asset[] assets = [.. layer.Assets];
                for (int i = assets.Length - 1; i >= 0; i--)
                    layer.Remove(assets[i]);

                Layer? newLayer = null;
                foreach (var asset in assets)
                {
                    if (byId.TryGetValue(asset.Id, out var existing) && existing.Layer is { } target)
                    {
                        target.Remove(existing);
                        target.Add(asset);
                        byId[asset.Id] = asset;
                        replaced++;
                    }
                    else
                    {
                        (newLayer ??= session.CreateLayer(layer.Type)).Add(asset);
                        added++;
                    }
                }
            }

            session.Commit();
        }

        var saved = new MemoryStream(destinationBytes.Length);
        destination.Save(saved);
        return (replaced, added);
    }

    private static string Comment(Options options) =>
        Invariant($"# runtime={Measure.Runtime} iterations={options.Iterations} warmup={options.Warmup}");

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
