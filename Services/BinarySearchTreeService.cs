namespace DSALabsApi.Services;

public class BstNode
{
    public int Data;
    public BstNode? Left;
    public BstNode? Right;
    public BstNode(int d) { Data = d; }
}

/// <summary>
/// Classic Binary Search Tree.
/// Time complexity:
///   Insert / Search / Delete:
///     Best & Average (balanced): O(log n)
///     Worst (skewed):            O(n)
/// Space: O(n) storage, O(h) recursion stack.
/// </summary>
public class BinarySearchTreeService
{
    public BstNode? Root { get; private set; }
    public int Count { get; private set; }

    // ───────── INSERT ─────────
    public void Insert(int value)
    {
        Root = InsertRec(Root, value);
    }

    private BstNode InsertRec(BstNode? node, int value)
    {
        if (node is null) { Count++; return new BstNode(value); }
        if (value < node.Data)      node.Left  = InsertRec(node.Left,  value);
        else if (value > node.Data) node.Right = InsertRec(node.Right, value);
        // duplicates ignored
        return node;
    }

    // ───────── SEARCH ─────────
    public (bool Found, int Comparisons, string Path) Search(int key)
    {
        var path = new List<int>();
        int comparisons = 0;
        var cur = Root;

        while (cur is not null)
        {
            comparisons++;
            path.Add(cur.Data);
            if (key == cur.Data) return (true, comparisons, string.Join(" → ", path));
            cur = key < cur.Data ? cur.Left : cur.Right;
        }
        return (false, comparisons, string.Join(" → ", path));
    }

    // ───────── DELETE ─────────
    /// <summary>
    /// Returns a human-readable case: "leaf", "one-child", "two-children", or "not-found".
    /// </summary>
    public string Delete(int key)
    {
        var (found, _, _) = Search(key);
        if (!found) return "not-found";

        Root = DeleteRec(Root, key);
        Count--;
        return "deleted";
    }

    private BstNode? DeleteRec(BstNode? node, int key)
    {
        if (node is null) return null;

        if (key < node.Data)      node.Left  = DeleteRec(node.Left,  key);
        else if (key > node.Data) node.Right = DeleteRec(node.Right, key);
        else
        {
            // Case 1 & 2: no child or one child
            if (node.Left is null)  return node.Right;
            if (node.Right is null) return node.Left;

            // Case 3: two children — replace with inorder successor (min of right subtree)
            int successor = MinValue(node.Right);
            node.Data = successor;
            node.Right = DeleteRec(node.Right, successor);
        }
        return node;
    }

    private static int MinValue(BstNode node)
    {
        while (node.Left is not null) node = node.Left;
        return node.Data;
    }

    /// <summary>
    /// Classify deletion case for reporting (checked BEFORE deleting).
    /// </summary>
    public string DeletionCase(int key)
    {
        var cur = Root;
        while (cur is not null)
        {
            if (key == cur.Data)
            {
                if (cur.Left is null && cur.Right is null) return "leaf";
                if (cur.Left is null || cur.Right is null) return "one-child";
                return "two-children";
            }
            cur = key < cur.Data ? cur.Left : cur.Right;
        }
        return "not-found";
    }

    // ───────── TRAVERSALS ─────────
    public List<int> Inorder()
    {
        var res = new List<int>();
        InorderRec(Root, res);
        return res;
    }
    private static void InorderRec(BstNode? n, List<int> res)
    {
        if (n is null) return;
        InorderRec(n.Left, res);
        res.Add(n.Data);
        InorderRec(n.Right, res);
    }

    public List<int> Preorder()
    {
        var res = new List<int>();
        PreorderRec(Root, res);
        return res;
    }
    private static void PreorderRec(BstNode? n, List<int> res)
    {
        if (n is null) return;
        res.Add(n.Data);
        PreorderRec(n.Left, res);
        PreorderRec(n.Right, res);
    }

    public List<int> Postorder()
    {
        var res = new List<int>();
        PostorderRec(Root, res);
        return res;
    }
    private static void PostorderRec(BstNode? n, List<int> res)
    {
        if (n is null) return;
        PostorderRec(n.Left, res);
        PostorderRec(n.Right, res);
        res.Add(n.Data);
    }

    // ───────── HELPERS ─────────
    public int Height() => HeightRec(Root);
    private static int HeightRec(BstNode? n)
        => n is null ? 0 : 1 + Math.Max(HeightRec(n.Left), HeightRec(n.Right));

    /// <summary>
    /// ASCII tree visual (rotated 90°, root on the left).
    /// </summary>
    public string Visual()
    {
        var sb = new System.Text.StringBuilder();
        BuildVisual(Root, "", sb);
        return sb.ToString();
    }

    private static void BuildVisual(BstNode? node, string indent, System.Text.StringBuilder sb)
    {
        if (node is null) return;
        BuildVisual(node.Right, indent + "    ", sb);
        sb.AppendLine(indent + node.Data);
        BuildVisual(node.Left, indent + "    ", sb);
    }
}