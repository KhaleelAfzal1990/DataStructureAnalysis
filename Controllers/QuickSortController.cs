using Microsoft.AspNetCore.Mvc;
using DSALabsApi.Models;
using DSALabsApi.Services;

namespace QuickSortApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuickSortController : ControllerBase
{
    private readonly QuickSortService _quickSort = new();
    private readonly QuickSelectService _quickSelect = new();
    private readonly QuickPerformanceService _performance = new();

    // POST: /api/sorting/quicksort
    [HttpPost("quicksort")]
    public ActionResult<SortResponse> QuickSort([FromBody] SortRequest request)
    {
        if (request.Array is null || request.Array.Length == 0)
            return BadRequest("Array must not be empty.");

        if (!Enum.TryParse<PivotStrategy>(request.Strategy, true, out var strategy))
            return BadRequest("Strategy must be: First, Last, MedianOfThree, or Random.");

        return Ok(_quickSort.Sort(request.Array, strategy));
    }

    // POST: /api/sorting/quickselect
    [HttpPost("quickselect")]
    public ActionResult<QuickSelectResponse> QuickSelect([FromBody] QuickSelectRequest request)
    {
        if (request.Array is null || request.Array.Length == 0)
            return BadRequest("Array must not be empty.");

        try
        {
            return Ok(_quickSelect.Select(request.Array, request.K));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // POST: /api/sorting/performance
    [HttpPost("performance")]
    public ActionResult<List<PerformanceResult>> Performance([FromBody] PerformanceRequest request)
    {
        return Ok(_performance.RunComparison(request.Sizes));
    }
}