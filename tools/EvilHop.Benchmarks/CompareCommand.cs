using System.Globalization;

namespace EvilHop.Benchmarks;

/// <summary>
/// <c>compare</c>: reads two results files of the same verb, before and after a change, and prints each
/// numeric column's total over the rows both have, and how it changed.
/// </summary>
/// <remarks>
/// Rows are matched by their first column. Columns ending <c>_us</c> are shown in milliseconds and those
/// ending <c>bytes</c> in megabytes. With ten or fewer rows, such as <c>merge</c>'s, each row's times are
/// shown as well.
/// </remarks>
internal static class CompareCommand
{
    private const int RowsShownAtMost = 10;

    public static int Execute(Options options)
    {
        if (options.Positional.Count != 2)
            throw new ArgumentException("compare takes two results files: before, then after.");

        var before = Table.Read(options.Positional[0]);
        var after = Table.Read(options.Positional[1]);
        if (!before.Header.SequenceEqual(after.Header))
            throw new ArgumentException("The two files have different columns; compare results of the same verb.");

        foreach (string comment in before.Comments) Console.WriteLine($"before {comment}");
        foreach (string comment in after.Comments) Console.WriteLine($"after  {comment}");

        string[] keys = [.. before.Rows.Keys.Where(after.Rows.ContainsKey)];
        Console.WriteLine(Invariant($"{keys.Length} rows in both, {before.Rows.Count - keys.Length} only before, {after.Rows.Count - keys.Length} only after"));
        Console.WriteLine();

        int[] columns = [.. Enumerable.Range(1, before.Header.Length - 1)
            .Where(column => keys.All(key => IsNumber(before.Rows[key], column) && IsNumber(after.Rows[key], column)))];

        Console.WriteLine($"{"column",-24} {"before",14} {"after",14} {"change",8}");
        foreach (int column in columns)
        {
            long total(Table table) => keys.Sum(key => long.Parse(table.Rows[key][column], CultureInfo.InvariantCulture));
            Line(before.Header[column], total(before), total(after));
        }

        if (keys.Length <= RowsShownAtMost)
        {
            foreach (string key in keys)
            {
                Console.WriteLine();
                Console.WriteLine(key);
                foreach (int column in columns.Where(column => before.Header[column].EndsWith("_us", StringComparison.Ordinal)))
                    Line(before.Header[column], Value(before, key, column), Value(after, key, column));
            }
        }
        return 0;
    }

    private static long Value(Table table, string key, int column) =>
        long.Parse(table.Rows[key][column], CultureInfo.InvariantCulture);

    private static bool IsNumber(string[] row, int column) =>
        column < row.Length && long.TryParse(row[column], NumberStyles.Integer, CultureInfo.InvariantCulture, out _);

    private static void Line(string column, long before, long after)
    {
        string change = before == 0 ? "" : Invariant($"{(after - before) * 100.0 / before:+0.0;-0.0;0.0}%");
        Console.WriteLine(Invariant($"{column,-24} {Format(column, before),14} {Format(column, after),14} {change,8}"));
    }

    private static string Format(string column, long value) =>
        column.EndsWith("_us", StringComparison.Ordinal) ? Invariant($"{value / 1e3:F1} ms")
        : column.EndsWith("bytes", StringComparison.Ordinal) ? Invariant($"{value / 1e6:F1} MB")
        : Invariant($"{value}");

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

    /// <summary>A results file: its <c>#</c> lines, its header, and its rows by their first column.</summary>
    private sealed record Table(List<string> Comments, string[] Header, Dictionary<string, string[]> Rows)
    {
        public static Table Read(string path)
        {
            var comments = new List<string>();
            string[]? header = null;
            var rows = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (string line in File.ReadLines(path))
            {
                if (line.Length == 0) continue;
                if (line.StartsWith('#')) comments.Add(line);
                else if (header is null) header = line.Split('\t');
                else
                {
                    string[] cells = line.Split('\t');
                    rows[cells[0]] = cells;
                }
            }
            return new Table(comments, header ?? throw new ArgumentException($"'{path}' has no header row."), rows);
        }
    }
}
