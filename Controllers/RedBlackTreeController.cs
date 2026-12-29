using Microsoft.AspNetCore.Mvc;
using DSALabsApi.Models;
using DSALabsApi.Services;

namespace DSALabsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RedBlackTreeController : ControllerBase
{
    // ================================================================
    // TASK 01: Basic Red-Black Tree structure (BST insertion, no balancing)
    // POST: api/RedBlackTree/task01
    // ================================================================
    [HttpPost("task01")]
    public ActionResult<Task01Response> Task01([FromBody] InsertRequest request)
    {
        if (request.Values == null || request.Values.Length == 0)
            return BadRequest("Please provide at least one value.");

        var tree = new RedBlackTreeService();
        foreach (var v in request.Values)
            tree.InsertBasic(v);

        return Ok(new Task01Response
        {
            Message = $"Inserted {request.Values.Length} values using basic BST insertion (no balancing).",
            InorderTraversal = tree.Inorder()
        });
    }

    // ================================================================
    // TASK 02: Insertion with balancing (recoloring + rotations)
    // POST: api/RedBlackTree/task02
    // ================================================================
    [HttpPost("task02")]
    public ActionResult<Task02Response> Task02([FromBody] InsertRequest request)
    {
        if (request.Values == null || request.Values.Length == 0)
            return BadRequest("Please provide at least one value.");

        var tree = new RedBlackTreeService();
        var logs = new List<string>();

        foreach (var v in request.Values)
        {
            logs.Add($"--- Inserting {v} ---");
            logs.AddRange(tree.Insert(v));
        }

        return Ok(new Task02Response
        {
            InsertionLogs = logs,
            FinalInorder = tree.Inorder()
        });
    }

    // ================================================================
    // TASK 03: Search + all traversals
    // POST: api/RedBlackTree/task03
    // ================================================================
    [HttpPost("task03")]
    public ActionResult<Task03Response> Task03([FromBody] SearchRequestRB request)
    {
        if (request.Values == null || request.Values.Length == 0)
            return BadRequest("Please provide values to build the tree.");

        var tree = new RedBlackTreeService();
        foreach (var v in request.Values)
            tree.Insert(v);

        bool found = tree.Search(request.Key);

        return Ok(new Task03Response
        {
            Found = found,
            Inorder = tree.Inorder(),
            Preorder = tree.Preorder(),
            Postorder = tree.Postorder()
        });
    }

    // ================================================================
    // BONUS: Performance comparison with plain BST
    // POST: api/RedBlackTree/performance
    // ================================================================
    [HttpPost("performance")]
    public IActionResult Performance([FromBody] InsertRequest request)
    {
        if (request.Values == null || request.Values.Length == 0)
            return BadRequest("Please provide values.");

        // Build RB tree and measure
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var rbTree = new RedBlackTreeService();
        foreach (var v in request.Values)
            rbTree.Insert(v);
        sw.Stop();
        long rbTicks = sw.ElapsedTicks;

        // Build plain BST and measure
        sw.Restart();
        var bst = new SimpleBst();
        foreach (var v in request.Values)
            bst.Insert(v);
        sw.Stop();
        long bstTicks = sw.ElapsedTicks;

        return Ok(new
        {
            InputCount = request.Values.Length,
            RedBlackTreeTimeTicks = rbTicks,
            PlainBstTimeTicks = bstTicks,
            Note = "Times are in Stopwatch ticks (100ns each on most systems)."
        });
    }
}

/// <summary>
/// A plain Binary Search Tree used ONLY for the performance comparison bonus.
/// It has no balancing, so on sorted input it degenerates to a linked list.
/// </summary>
internal class SimpleBst
{
    private class Node
    {
        public int Data;
        public Node? Left, Right;
        public Node(int d) { Data = d; }
    }

    private Node? _root;

    public void Insert(int data)
    {
        if (_root == null) { _root = new Node(data); return; }
        Node cur = _root;
        while (true)
        {
            if (data < cur.Data)
            {
                if (cur.Left == null) { cur.Left = new Node(data); return; }
                cur = cur.Left;
            }
            else if (data > cur.Data)
            {
                if (cur.Right == null) { cur.Right = new Node(data); return; }
                cur = cur.Right;
            }
            else return;
        }
    }
}