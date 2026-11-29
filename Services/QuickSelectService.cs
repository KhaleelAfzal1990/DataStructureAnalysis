using DSALabsApi.Models;

namespace DSALabsApi.Services;

public class QuickSelectService
{
    public QuickSelectResponse Select(int[] input, int k)
    {
        if (k < 1 || k > input.Length)
            throw new ArgumentException($"k must be between 1 and {input.Length}");

        int[] arr = (int[])input.Clone();
        var log = new List<string>();

        int result = QuickSelect(arr, 0, arr.Length - 1, k - 1, log);

        return new QuickSelectResponse
        {
            OriginalArray = (int[])input.Clone(),
            K = k,
            KthSmallest = result,
            PartitionLog = log
        };
    }

    private int QuickSelect(int[] arr, int low, int high, int targetIndex, List<string> log)
    {
        while (low < high)
        {
            int pivotIndex = Partition(arr, low, high);
            log.Add($"Partition [low={low}, high={high}] → pivot index = {pivotIndex}");

            if (pivotIndex == targetIndex) return arr[pivotIndex];
            if (pivotIndex > targetIndex) high = pivotIndex - 1;
            else low = pivotIndex + 1;
        }
        return arr[low];
    }

    private int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high];
        int i = low - 1;
        for (int j = low; j < high; j++)
        {
            if (arr[j] <= pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        return i + 1;
    }
}