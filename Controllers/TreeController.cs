using Microsoft.AspNetCore.Mvc;
using DSALabsApi.Models;
using DSALabsApi.Services;

namespace DSALabsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TreeController : ControllerBase
{
    // ─────────────────────────────────────────────────────────────
    // TASK 01 — BST Insert + Traversals
    // ─────────────────────────────────────────────────────────────
    [HttpPost("bst/insert")]
    public ActionResult<BstTraversalResponse> BstInsert([FromBody] BstInsertRequest req)
    {
        if (req.Values.Count == 0) return BadRequest("Provide at least one value.");

        var bst = new BinarySearchTreeService();
        foreach (var v in req.Values) bst.Insert(v);

        return Ok(new BstTraversalResponse
        {
            InsertedValues = req.Values,
            Inorder = bst.Inorder(),
            Preorder = bst.Preorder(),
            Postorder = bst.Postorder(),
            Height = bst.Height(),
            NodeCount = bst.Count,
            TreeVisual = bst.Visual()
        });
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 01 — BST Search
    // ─────────────────────────────────────────────────────────────
    [HttpPost("bst/search")]
    public ActionResult<BstSearchResponse> BstSearch([FromBody] BstSearchRequest req)
    {
        var bst = new BinarySearchTreeService();
        foreach (var v in req.Values) bst.Insert(v);

        var (found, comparisons, path) = bst.Search(req.Key);
        return Ok(new BstSearchResponse
        {
            Key = req.Key,
            Found = found,
            Comparisons = comparisons,
            Path = path
        });
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 02 — BST Delete (leaf / one-child / two-children)
    // ─────────────────────────────────────────────────────────────
    [HttpPost("bst/delete")]
    public ActionResult<BstDeleteResponse> BstDelete([FromBody] BstDeleteRequest req)
    {
        var bst = new BinarySearchTreeService();
        foreach (var v in req.Values) bst.Insert(v);

        var response = new BstDeleteResponse();
        foreach (var key in req.DeleteValues)
        {
            var caseType = bst.DeletionCase(key);
            bst.Delete(key);
            response.Steps.Add(new DeleteStep
            {
                Deleted = key,
                Case = caseType,
                InorderAfter = bst.Inorder()
            });
        }
        response.FinalInorder = bst.Inorder();
        return Ok(response);
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 03 + 04 — AVL Insert + Rotations
    // ─────────────────────────────────────────────────────────────
    [HttpPost("avl/insert")]
    public ActionResult<AvlResponse> AvlInsert([FromBody] AvlInsertRequest req)
    {
        if (req.Values.Count == 0) return BadRequest("Provide at least one value.");

        var avl = new AvlTreeServices();
        var response = new AvlResponse();

        foreach (var v in req.Values)
        {
            var (caseType, rotation) = avl.Insert(v);
            response.Steps.Add(new AvlStep
            {
                Inserted = v,
                BalanceCase = caseType,
                Rotation = rotation,
                BalanceFactorAtRoot = avl.GetBalance(avl.Root),
                InorderAfter = avl.Inorder()
            });
        }

        response.FinalInorder = avl.Inorder();
        response.FinalHeight = avl.Height();
        response.TreeVisual = avl.Visual();
        return Ok(response);
    }
}