// Run with:     dotnet run -- --input input.txt --target-length 6 --min-parts 2
// All args are optional. Defaults: input=./input.txt, target-length=6, min-parts=2, max-parts=unbounded.
using Peripass.DeveloperTest.Helpers;
using Peripass.DeveloperTest.Interfaces;
using Peripass.DeveloperTest.Models;
using Peripass.DeveloperTest.Models.Options;
using Peripass.DeveloperTest.Services;
using Peripass.DeveloperTest.Sinks;
using Peripass.DeveloperTest.Sinks.Interfaces;
using System.Diagnostics;

namespace Peripass.DeveloperTest;

public static class Program
{
    public static int Main(string[] args)
    {
        AppOptions options = new AppOptions();
        if (!File.Exists(options.InputPath))
        {
            Console.Error.WriteLine($"Input file not found: {options.InputPath}");
            Console.ReadLine();
            return 1;
        }
        
        IWordService source = new WordService();
        IResultSink sink = new ConsoleResultSink();

        string[] words = source.GetWords(options.InputPath).ToArray();
        WordCombiner solver = new WordCombiner(new WordCombinerOptions
        {
            TargetLength = options.TargetLength,
            MinParts = options.MinParts,
            MaxParts = options.MaxParts
        });

        Stopwatch sw = Stopwatch.StartNew();
        IEnumerable<CombinationResult> results = solver.FindCombinations(words);

        foreach (CombinationResult? r in results.OrderBy(r => r.Target).ThenBy(r => string.Join('+', r.Parts)))
        {
            sink.Write($"{string.Join('+', r.Parts)}={r.Target}");
        }

        sw.Stop();
        sink.Write($"Completed in {sw.ElapsedMilliseconds} ms. " +
                                $"Words: {words.Length}, TargetLength: {options.TargetLength}, MinParts: {options.MinParts}, MaxParts: {options.MaxParts?.ToString() ?? "∞"}.");
        return 0;
    }
}
