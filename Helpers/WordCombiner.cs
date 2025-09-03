using Peripass.DeveloperTest.Models;
using Peripass.DeveloperTest.Models.Options;
using System.Collections.Concurrent;

namespace Peripass.DeveloperTest.Helpers;

/// <summary>
/// Core solver: finds all combinations of words that concatenate to a target-length word that itself exists.
/// </summary>
public class WordCombiner
{
    private readonly WordCombinerOptions _options;

    public WordCombiner(WordCombinerOptions options) => _options = options;

    public IEnumerable<CombinationResult> FindCombinations(IEnumerable<string> words)
    {
        string[] normalized = words
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.Trim())
            .Where(w => w.Length > 0)
            .Distinct()
            .ToArray();

        HashSet<string> dict = new(normalized, StringComparer.OrdinalIgnoreCase);

        string[] targets = normalized.Where(w => w.Length == _options.TargetLength).ToArray();

        ConcurrentBag<CombinationResult> bag = [];

        targets.AsParallel().ForAll(target =>
        {
            foreach (string[] parts in SplitIntoKnownWords(target, dict, _options.MinParts, _options.MaxParts))
            {
                //add the word + combinations to the list
                bag.Add(new CombinationResult(target, parts));
            }
        });

        return bag;
    }

    /// <summary>
    /// Return all partitions of 'target' into N parts (N >= minParts and <= maxParts if specified)
    /// where each part exists in dict. Uses DFS with pruning by length/parts.
    /// Since the target length is small (default 6), this is extremely fast and clear.
    /// </summary>
    private static IEnumerable<string[]> SplitIntoKnownWords(
        string target,
        HashSet<string> dict,
        int minParts,
        int? maxParts)
    {
        List<string[]> results = [];
        List<string> parts = [];

        void DepthFirstSearch(int idx)
        {
            // If we've consumed the target, record only if we have enough parts
            if (idx == target.Length)
            {
                if (parts.Count >= minParts)
                    results.Add(parts.ToArray());
                return;
            }

            // If a max parts limit exists, prune when exceeding the cap
            if (maxParts.HasValue && parts.Count >= maxParts.Value) return;

            // Try every next segment length (at least 1 char)
            for (int len = 1; idx + len <= target.Length; len++)
            {
                string segment = target.AsSpan(idx, len).ToString();
                if (!dict.Contains(segment)) continue;

                parts.Add(segment);
                DepthFirstSearch(idx + len);
                parts.RemoveAt(parts.Count - 1);
            }
        }

        DepthFirstSearch(0);

        // Exclude the trivial 1-part match (the whole word) implicitly by MinParts >= 2 default.
        return results;
    }
}
