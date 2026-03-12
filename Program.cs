
using System.Diagnostics;


class Program
{
    static async Task Main()
    {
        Console.WriteLine("Getting random LeetCode problem...");

        string problem = await GetRandomProblem();

        string url = $"https://leetcode.com/problems/{problem}/";

        Console.WriteLine($"Opening: {url}");

        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }

    static async Task<string> GetRandomProblem()
    {
        List<string> problems = new List<string>
        {
            "two-sum",
            "swap-nodes-in-pairs",
            "remove-all-adjacent-duplicates-in-string-ii",
            "remove-all-adjacent-duplicates-in-string",
            "top-k-frequent-elements",
            "minimum-pair-removal-to-sort-array-ii",
            "minimum-pair-removal-to-sort-array-i",
            "permutation-in-string",
            "implement-stack-using-queues",
            "zigzag-conversion",
            "sum-of-subarray-minimums",
            "longest-increasing-subsequence",
            "rotate-string",
            "monotonic-array",
            "minimum-cost-path-with-edge-reversals",
            "powx-n",
            "jump-game",
            "unique-paths",
            "missing-number",
            "minimum-cost-path-with-teleportations",
            "reverse-words-in-a-string",
            "reverse-string",
            "single-number",
            "find-peak-element",
            "top-k-frequent-words",
            "evaluate-reverse-polish-notation",
            "arranging-coins",
            "maximize-area-of-square-hole-in-grid",
            "count-subarrays-with-median-k",
            "make-array-zero-by-subtracting-equal-amounts",
            "maximum-units-on-a-truck",
            "search-a-2d-matrix-ii",
            "merge-k-sorted-lists",
            "median-of-two-sorted-arrays",
            "count-and-say",
            "maximum-subarray",
            "kth-largest-element-in-an-array",
            "string-to-integer-atoi",
            "set-matrix-zeroes",
            "search-a-2d-matrix",
            "article-views-i",
            "middle-of-the-linked-list",
            "reverse-pairs",
            "subsets",
            "separate-squares-i",
            "merge-two-sorted-lists",
            "perfect-rectangle",
            "recyclable-and-low-fat-products",
            "separate-squares-ii",
            "running-sum-of-1d-array",
            "first-unique-character-in-a-string",
            "house-robber",
            "binary-tree-right-side-view",
            "shuffle-the-array",
            "random-pick-with-weight",
            "valid-parentheses",
            "capacity-to-ship-packages-within-d-days",
            "intersection-of-two-linked-lists",
            "minimum-cost-to-convert-string-i",
            "132-pattern",
            "next-permutation",
            "max-consecutive-ones",
            "elimination-game",
            "spiral-matrix-ii",
            "move-zeroes",
            "divide-an-array-into-subarrays-with-minimum-cost",
            "peak-index-in-a-mountain-array",
            "n-queens",
            "unique-binary-search-trees",
            "find-the-maximum-length-of-valid-subsequence",
            "binary-subarrays-with-sum",
            "minimum-falling-path-sum",
            "average-time-of-process-per-machine",
            "rotting-oranges",
            "design-parking-system",
            "word-search"
        };

        Random rand = new Random();
        int index = rand.Next(problems.Count);

        return problems[index];
    }
}