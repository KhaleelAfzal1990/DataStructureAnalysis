using DSALabsApi.Models;

namespace DSALabsApi.Services;

public enum PivotStrategy { First, Last, MedianOfThree, Random }

public class QuickSortService
{
    public int Comparisons { get; private set; }
    public int Swaps { get; private set; }
    public int MaxDepth { get; private set; }
    public List<string> Log { get; private set; } = [];
    private readonly Random _random = new();

    public SortResponse Sort(int[] input, PivotStrategy strategy)
    {
        // Reset counters
        Comparisons = 0;
        Swaps = 0;
        MaxDepth = 0;
        Log.Clear();

        int[] arr = (int[])input.Clone();
        QuickSort(arr, 0, arr.Length - 1, strategy, 0);

        return new SortResponse
        {
            OriginalArray = (int[])input.Clone(),
            SortedArray = arr,
            Comparisons = Comparisons,
            Swaps = Swaps,
            MaxRecursionDepth = MaxDepth,
            PartitionLog = new List<string>(Log),
            Strategy = strategy.ToString()
        };
    }

    private void QuickSort(int[] arr, int low, int high, PivotStrategy strategy, int depth)
    {
        if (low >= high) return;

        MaxDepth = Math.Max(MaxDepth, depth);

        int pivotIndex = Partition(arr, low, high, strategy);
        QuickSort(arr, low, pivotIndex - 1, strategy, depth + 1);
        QuickSort(arr, pivotIndex + 1, high, strategy, depth + 1);
    }

    private int Partition(int[] arr, int low, int high, PivotStrategy strategy)
    {
        // Choose pivot and swap it to the end
        int pivotIdx = ChoosePivotIndex(arr, low, high, strategy);
        Swap(arr, pivotIdx, high);

        int pivot = arr[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            Comparisons++;
            if (arr[j] <= pivot)
            {
                i++;
                Swap(arr, i, j);
            }
        }
        Swap(arr, i + 1, high);

        Log.Add($"Partition [low={low}, high={high}] → pivot={pivot} placed at index {i + 1}");
        return i + 1;
    }

    private int ChoosePivotIndex(int[] arr, int low, int high, PivotStrategy strategy)
    {
        return strategy switch
        {
            PivotStrategy.First => low,
            PivotStrategy.Last => high,
            PivotStrategy.MedianOfThree => MedianOfThree(arr, low, high),
            PivotStrategy.Random => _random.Next(low, high + 1),
            _ => high
        };
    }

    private int MedianOfThree(int[] arr, int low, int high)
    {
        int mid = low + (high - low) / 2;
        int a = arr[low], b = arr[mid], c = arr[high];

        if ((a <= b && b <= c) || (c <= b && b <= a)) return mid;
        if ((b <= a && a <= c) || (c <= a && a <= b)) return low;
        return high;
    }

    private void Swap(int[] arr, int i, int j)
    {
        if (i == j) return;
        (arr[i], arr[j]) = (arr[j], arr[i]);
        Swaps++;
    }
}