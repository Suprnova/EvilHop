using System.Globalization;

namespace EvilHop.Benchmarks;

/// <summary>The command line: a verb, its positional arguments, and the options every verb shares.</summary>
internal sealed class Options
{
    public required string Verb { get; init; }
    public List<string> Positional { get; } = [];

    /// <summary>The corpus root, laid out as <c>artifacts/</c> is. Defaults to <c>artifacts</c>.</summary>
    public string Root { get; private set; } = "artifacts";

    /// <summary>Which archives <c>run</c> measures, as a <see cref="PathPattern"/>; all of them when unset.</summary>
    public string? Filter { get; private set; }

    /// <summary>How many measured runs each median is taken over. Defaults to 5.</summary>
    public int Iterations { get; private set; } = 5;

    /// <summary>How many unmeasured runs come first. Defaults to 1.</summary>
    public int Warmup { get; private set; } = 1;

    /// <summary>The file results go to; standard output when unset.</summary>
    public string? Out { get; private set; }

    /// <summary>Set by <c>merge</c> on the child it starts for each pair: write the row alone.</summary>
    public bool RowOnly { get; private set; }

    /// <exception cref="ArgumentException">Thrown when the command line can't be read.</exception>
    public static Options Parse(string[] args)
    {
        if (args.Length == 0) throw new ArgumentException("No verb given.");

        var options = new Options { Verb = args[0] };
        for (int i = 1; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg)
            {
                case "--root": options.Root = ValueAfter(args, ref i); break;
                case "--filter": options.Filter = ValueAfter(args, ref i); break;
                case "--iterations": options.Iterations = CountAfter(args, ref i, minimum: 1); break;
                case "--warmup": options.Warmup = CountAfter(args, ref i, minimum: 0); break;
                case "--out": options.Out = ValueAfter(args, ref i); break;
                case "--row-only": options.RowOnly = true; break;
                default:
                    if (arg.StartsWith("--", StringComparison.Ordinal))
                        throw new ArgumentException($"Unknown option '{arg}'.");
                    options.Positional.Add(arg);
                    break;
            }
        }
        return options;
    }

    /// <summary>A writer for <see cref="Out"/>, or for standard output when it is unset.</summary>
    public TextWriter OpenOutput() =>
        Out is null ? new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true } : new StreamWriter(Out);

    private static string ValueAfter(string[] args, ref int i) =>
        ++i < args.Length ? args[i] : throw new ArgumentException($"'{args[i - 1]}' needs a value.");

    private static int CountAfter(string[] args, ref int i, int minimum)
    {
        string name = args[i];
        string value = ValueAfter(args, ref i);
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int count) && count >= minimum
            ? count
            : throw new ArgumentException($"'{name}' needs a whole number of at least {minimum}, not '{value}'.");
    }
}
