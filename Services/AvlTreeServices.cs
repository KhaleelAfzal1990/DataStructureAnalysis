namespace DSALabsApi.Services;

public class AvlNode
{
    public int Data;
    public AvlNode? Left;
    public AvlNode? Right;
    public int Height = 1;   // leaf height = 1
    public AvlNode(int d) { Data = d; }
}

/// <summary>
/// Self-balancing AVL Tree.
/// All operations: O(log n) guaranteed (height always ≤ 1.44·log n).
/// </summary>
public class AvlTreeServices
{
    public AvlNode? Root { get; private set; }

    public (string BalanceCase, string Rotation) Insert(int value)
    {
        string caseType = "none";
        string rotation = "none";

        Root = InsertRec(Root, value, ref caseType, ref rotation);
        return (caseType, rotation);
    }

    private AvlNode InsertRec(AvlNode? node, int value, ref string caseType, ref string rotation)
    {
        // 1. Normal BST insert
        if (node is null) return new AvlNode(value);
        if (value < node.Data)      node.Left  = InsertRec(node.Left,  value, ref caseType, ref rotation);
        else if (value > node.Data) node.Right = InsertRec(node.Right, value, ref caseType, ref rotation);
        else return node; // duplicates ignored

        // 2. Update height
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));

        // 3. Get balance factor
        int balance = GetBalance(node);

        // 4. Detect and fix the four rotation cases
        // LL: left-heavy, left child is left-heavy → Right rotation
        if (balance > 1 && value < node.Left!.Data)
        {
            caseType = "LL"; rotation = "Right";
            return RightRotate(node);
        }
        // RR: right-heavy, right child is right-heavy → Left rotation
        if (balance < -1 && value > node.Right!.Data)
        {
            caseType = "RR"; rotation = "Left";
            return LeftRotate(node);
        }
        // LR: left-heavy, left child is right-heavy → Left then Right
        if (balance > 1 && value > node.Left!.Data)
        {
            caseType = "LR"; rotation = "Left-Right";
            node.Left = LeftRotate(node.Left);
            return RightRotate(node);
        }
        // RL: right-heavy, right child is left-heavy → Right then Left
        if (balance < -1 && value < node.Right!.Data)
        {
            caseType = "RL"; rotation = "Right-Left";
            node.Right = RightRotate(node.Right);
            return LeftRotate(node);
        }

        return node;
    }

    // ───────── ROTATIONS ─────────
    private AvlNode RightRotate(AvlNode y)
    {
        var x = y.Left!;
        var t2 = x.Right;

        x.Right = y;
        y.Left  = t2;

        y.Height = 1 + Math.Max(GetHeight(y.Left),  GetHeight(y.Right));
        x.Height = 1 + Math.Max(GetHeight(x.Left),  GetHeight(x.Right));
        return x;
    }

    private AvlNode LeftRotate(AvlNode x)
    {
        var y = x.Right!;
        var t2 = y.Left;

        y.Left  = x;
        x.Right = t2;

        x.Height = 1 + Math.Max(GetHeight(x.Left),  GetHeight(x.Right));
        y.Height = 1 + Math.Max(GetHeight(y.Left),  GetHeight(y.Right));
        return y;
    }

    // ───────── HELPERS ─────────
    public int GetHeight(AvlNode? n) => n?.Height ?? 0;
    public int GetBalance(AvlNode? n) => n is null ? 0 : GetHeight(n.Left) - GetHeight(n.Right);

    public List<int> Inorder()
    {
        var res = new List<int>();
        InorderRec(Root, res);
        return res;
    }
    private static void InorderRec(AvlNode? n, List<int> res)
    {
        if (n is null) return;
        InorderRec(n.Left, res);
        res.Add(n.Data);
        InorderRec(n.Right, res);
    }

    public int Height() => GetHeight(Root);

    public string Visual()
    {
        var sb = new System.Text.StringBuilder();
        BuildVisual(Root, "", sb);
        return sb.ToString();
    }
    private static void BuildVisual(AvlNode? node, string indent, System.Text.StringBuilder sb)
    {
        if (node is null) return;
        BuildVisual(node.Right, indent + "    ", sb);
        sb.AppendLine($"{indent}{node.Data} (bf={GetBalanceStatic(node)})");
        BuildVisual(node.Left, indent + "    ", sb);
    }
    private static int GetBalanceStatic(AvlNode? n)
    {
        if (n is null) return 0;
        int lh = n.Left?.Height ?? 0;
        int rh = n.Right?.Height ?? 0;
        return lh - rh;
    }
}