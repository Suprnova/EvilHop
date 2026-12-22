using EvilHop.Benchmarks;

const string Usage = """
    EvilHop.Benchmarks - times EvilHop over the local archives in artifacts/.

      run      [--filter <pattern>]        each archive's load, view, open, commit and save
      merge    [<source> <destination>]    a HeavyModManager-style merge, cold and warm; the default pairs when none given
      compare  <before> <after>            the change between two results files of the same verb

    Options:
      --root <dir>         the corpus root, laid out as artifacts/ is (default: artifacts)
      --filter <pattern>   a path prefix, or a glob with * and **, such as bfbb/release/GC/**
      --iterations <n>     measured runs each median is taken over (default: 5)
      --warmup <n>         unmeasured runs before them (default: 1)
      --out <file>         where results go (default: standard output)

    Archives are named by their path under the root, such as bfbb/release/GC/NTSC-U/US/boot.HIP.
    `dotnet run -c Release` measures under JIT; a `dotnet publish` of this project, under Native AOT.
    """;

Options options;
try
{
    options = Options.Parse(args);
}
catch (ArgumentException e)
{
    Console.Error.WriteLine(e.Message);
    Console.Error.WriteLine(Usage);
    return 2;
}

try
{
    return options.Verb switch
    {
        "run" => RunCommand.Execute(options),
        "merge" => MergeCommand.Execute(options),
        "compare" => CompareCommand.Execute(options),
        _ => throw new ArgumentException($"Unknown verb '{options.Verb}'."),
    };
}
catch (Exception e) when (e is ArgumentException or IOException or InvalidDataException)
{
    Console.Error.WriteLine(e.Message);
    if (e is ArgumentException) Console.Error.WriteLine(Usage);
    return 2;
}
