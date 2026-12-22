# EvilHop.Benchmarks

A maintainer-only tool that times EvilHop over the real archives in `artifacts/`, under JIT or Native
AOT, and compares two runs. Nothing depends on it, and nothing in CI runs it. Never assert on its
numbers in a test.

It reads the same corpus layout as [`EvilHop.Corpus`](../EvilHop.Corpus/README.md), one folder per game
(`n100f`, `bfbb`, `incredibles`, `tssm`, `rotu`, `rat`), and reads each archive with the profile the
Corpus tool would: the platform its bytes declare, then
[`BuildProfiles.json`](../EvilHop.Corpus/BuildProfiles.json), which it shares rather than copies. Without
those, a build such as N100F's PS2 release is misread, its assets fall back to raw bytes, and it looks
cheaper than it is. Each row's `diagnostics` column shows when that happens.

## Usage

```
dotnet run -c Release --project tools/EvilHop.Benchmarks -- run --filter "bfbb/release/GC/**" --out before.tsv
dotnet run -c Release --project tools/EvilHop.Benchmarks -- merge --out merge.tsv
dotnet run -c Release --project tools/EvilHop.Benchmarks -- compare before.tsv after.tsv
```

- `run` - each archive's load, view (`ReadAssets`), open (`OpenAssets`), commit and save, one row per
  archive, with each phase's median time and allocation. A summary goes to standard error.
- `merge [<source> <destination>]` - a HeavyModManager-style merge: each source asset replaces the
  destination's asset with the same ID in place (`Layer.Replace`), or goes into a new layer of its source layer's type, then the
  destination is committed and saved into memory. Reports the first merge in a fresh process (`cold`),
  the median of the merges after it (`warm`) and the peak working set. With no pair, it runs the three
  pairs the AOT plan first measured, each in a process of its own.
- `compare <before> <after>` - totals per column over the rows both files have, and the change.

Options: `--root` (default `artifacts`), `--filter` (a path prefix, or a glob with `*` and `**`),
`--iterations` (default 5), `--warmup` (default 1), `--out` (default standard output). Archives are
named by their path under the root, such as `bfbb/release/GC/NTSC-U/US/boot.HIP`.

## Under Native AOT

```
dotnet publish tools/EvilHop.Benchmarks -c Release -o <dir>
<dir>/EvilHop.Benchmarks run --filter "bfbb/release/GC/**" --out aot.tsv
```

The project targets x86-64-v2 (`IlcInstructionSet`), as the main README asks of AOT apps, so the
numbers are what such an app gets. A build before that setting was added used the default instruction
set, whose checksums are slower: compare across it only with that in mind.

Each results file records the runtime it was measured under in its first line. Publishing on Windows
needs the Visual Studio C++ tools, and `vswhere.exe` on `PATH`
(`C:\Program Files (x86)\Microsoft Visual Studio\Installer`).

## Reading the numbers

- Run before and after a change as separate commands, so neither run shares a process with the other.
- Archives are read one at a time. A whole build is never held in memory.
- Each phase is timed after a garbage collection, from a fresh load, with the file already in memory, so
  disk time isn't counted. `save` writes to `Stream.Null`.
- Under JIT, a handful of iterations leaves much of EvilHop in tier-0 code, so JIT's warm numbers are
  pessimistic. Under AOT there is no warm-up to do, which is why its cold and warm merges are close.
- The full corpus is tens of gigabytes. Filter to the builds the change touches.
