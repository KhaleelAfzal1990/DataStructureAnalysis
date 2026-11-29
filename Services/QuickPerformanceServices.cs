using System.Diagnostics;
using DSALabsApi.Models;

namespace DSALabsApi.Services;

public class QuickPerformanceService
{
    private readonly QuickSortService _quickSort = new();

    public List<PerformanceResult> RunComparison(int[] sizes)
    {
        var results = new List<PerformanceResult>();
        var datasets = new (string Name, Func<int, int[]> Generator)[]
        {
            ("Random", GenerateRandom),
            ("Sorted", GenerateSorted),
            ("ReverseSorted", GenerateReverseSorted),
            ("ManyDuplicates", GenerateDuplicates)
        };

        foreach (int n in sizes)
        {
            foreach (var (name, gen) in datasets)
            {
                int[] data = gen(n);

                // Last pivot
                results.Add(Measure("QuickSort-Last", name, data,
                    arr => _quickSort.Sort(arr, PivotStrategy.Last)));

                // Random pivot
                results.Add(Measure("QuickSort-Random", name, data,
                    arr => _quickSort.Sort(arr, PivotStrategy.Random)));

                // Median-of-three
                results.Add(Measure("QuickSort-MedianOfThree", name, data,
                    arr => _quickSort.Sort(arr, PivotStrategy.MedianOfThree)));

                // Built-in sort
                results.Add(MeasureBuiltIn(name, data));
            }
        }
        return results;
    }

    private PerformanceResult Measure(string algo, string dataset, int[] data, Func<int[], SortResponse> action)
    {
        var sw = Stopwatch.StartNew();
        var response = action((int[])data.Clone());
        sw.Stop();

        return new PerformanceResult
        {
            Algorithm = algo,
            Dataset = dataset,
            Size = data.Length,
            TimeMs = sw.ElapsedMilliseconds,
            Comparisons = response.Comparisons
        };
    }

    private PerformanceResult MeasureBuiltIn(string dataset, int[] data)
    {
        var sw = Stopwatch.StartNew();
        Array.Sort((int[])data.Clone());
        sw.Stop();
        return new PerformanceResult
        {
            Algorithm = "Array.Sort",
            Dataset = dataset,
            Size = data.Length,
            TimeMs = sw.ElapsedMilliseconds,
            Comparisons = -1 // Not exposed
        };
    }

    private int[] GenerateRandom(int n)
    {
        var rnd = new Random(42);
        var arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = rnd.Next(1, 1_000_000);
        return arr;
    }

    private int[] GenerateSorted(int n) => Enumerable.Range(1, n).ToArray();

    private int[] GenerateReverseSorted(int n) => Enumerable.Range(1, n).Reverse().ToArray();

    private int[] GenerateDuplicates(int n)
    {
        var rnd = new Random(42);
        var arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = rnd.Next(0, 10);
        return arr;
    }
}