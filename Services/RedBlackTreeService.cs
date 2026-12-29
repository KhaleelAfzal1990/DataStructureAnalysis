using DSALabsApi.Models;

namespace DSALabsApi.Services;

/// <summary>
/// Red-Black Tree implementation covering:
///   Task 01 - Basic BST-style insertion + Inorder traversal with colors
///   Task 02 - Insertion with balancing (recoloring + rotations)
///   Task 03 - Search + Inorder, Preorder, Postorder traversals
/// </summary>
public class RedBlackTreeService
{
    public RBNode? Root { get; private set; }

    // ---------------------------------------------------------------
    // TASK 01: Basic BST insertion (NO balancing)
    // ---------------------------------------------------------------
    /// <summary>
    /// Inserts a node using standard BST rules only (no Red-Black balancing).
    /// Used for Task 01 to demonstrate the raw BST structure.
    /// </summary>
    public void InsertBasic(int data)
    {
        RBNode newNode = new RBNode(data);

        if (Root == null)
        {
            Root = newNode;
            Root.IsRed = false; // root is black
            return;
        }

        RBNode current = Root;
        RBNode parent = null!;

        while (current != null)
        {
            parent = current;
            if (data < current.Data)
                current = current.Left!;
            else if (data > current.Data)
                current = current.Right!;
            else
                return; // duplicate – ignore
        }

        newNode.Parent = parent;
        if (data < parent.Data)
            parent.Left = newNode;
        else
            parent.Right = newNode;

        // NOTE: No balancing here – this is Task 01 (basic BST structure)
    }

    // ---------------------------------------------------------------
    // TASK 02: Red-Black insertion with balancing
    // ---------------------------------------------------------------
    /// <summary>
    /// Inserts a node and restores Red-Black properties using recoloring
    /// and rotations. Returns a log of the balancing operations performed.
    /// </summary>
    public List<string> Insert(int data)
    {
        var log = new List<string>();
        RBNode newNode = new RBNode(data);

        // 1) Standard BST insertion
        if (Root == null)
        {
            Root = newNode;
            Root.IsRed = false;
            log.Add("Inserted as root (Black)");
            return log;
        }

        RBNode current = Root;
        RBNode parent = null!;

        while (current != null)
        {
            parent = current;
            if (data < current.Data)
                current = current.Left!;
            else if (data > current.Data)
                current = current.Right!;
            else
            {
                log.Add($"Duplicate value {data} ignored");
                return log;
            }
        }

        newNode.Parent = parent;
        if (data < parent.Data)
            parent.Left = newNode;
        else
            parent.Right = newNode;

        log.Add($"Inserted {data} as RED child of {parent.Data}");

        // 2) Fix violations
        FixInsert(newNode, log);
        return log;
    }

    /// <summary>
    /// Restores Red-Black properties after insertion.
    /// Cases handled:
    ///   Case 1: Uncle is RED        -> recolor parent, uncle, grandparent
    ///   Case 2: Uncle is BLACK, node is inner child -> rotate parent
    ///   Case 3: Uncle is BLACK, node is outer child -> rotate grandparent + recolor
    /// </summary>
    private void FixInsert(RBNode node, List<string> log)
    {
        while (node != Root && node.Parent != null && node.Parent.IsRed)
        {
            RBNode parent = node.Parent;
            RBNode grandParent = parent.Parent!;

            bool parentIsLeftChild = parent == grandParent.Left;
            RBNode uncle = parentIsLeftChild ? grandParent.Right! : grandParent.Left!;

            // Case 1: Uncle is RED -> recolor only
            if (uncle != null && uncle.IsRed)
            {
                parent.IsRed = false;
                uncle.IsRed = false;
                grandParent.IsRed = true;
                log.Add($"Case 1 (Recolor): parent {parent.Data}, uncle {uncle.Data} -> BLACK, grandparent {grandParent.Data} -> RED");
                node = grandParent;
                continue;
            }

            // Case 2 / Case 3: Uncle is BLACK
            if (parentIsLeftChild)
            {
                // Left-Left or Left-Right
                if (node == parent.Right)
                {
                    // Case 2: Left-Right -> left rotate parent
                    LeftRotate(parent, log);
                    node = parent;
                    parent = node.Parent!;
                }
                // Case 3: Left-Left -> right rotate grandparent
                RightRotate(grandParent, log);
                parent.IsRed = false;
                grandParent.IsRed = true;
                log.Add($"Case 3 (Recolor): parent {parent.Data} -> BLACK, grandparent {grandParent.Data} -> RED");
            }
            else
            {
                // Right-Right or Right-Left
                if (node == parent.Left)
                {
                    // Case 2: Right-Left -> right rotate parent
                    RightRotate(parent, log);
                    node = parent;
                    parent = node.Parent!;
                }
                // Case 3: Right-Right -> left rotate grandparent
                LeftRotate(grandParent, log);
                parent.IsRed = false;
                grandParent.IsRed = true;
                log.Add($"Case 3 (Recolor): parent {parent.Data} -> BLACK, grandparent {grandParent.Data} -> RED");
            }
        }

        // Root must always be black
        if (Root != null)
            Root.IsRed = false;
    }

    // ---------------------------------------------------------------
    // Rotation helpers (public so Task 02 can demonstrate them directly)
    // ---------------------------------------------------------------
    public void LeftRotate(RBNode x, List<string>? log = null)
    {
        RBNode? y = x.Right;
        if (y == null) return;

        x.Right = y.Left;
        if (y.Left != null)
            y.Left.Parent = x;

        y.Parent = x.Parent;
        if (x.Parent == null)
            Root = y;
        else if (x == x.Parent.Left)
            x.Parent.Left = y;
        else
            x.Parent.Right = y;

        y.Left = x;
        x.Parent = y;

        log?.Add($"Left Rotation around {x.Data}");
    }

    public void RightRotate(RBNode y, List<string>? log = null)
    {
        RBNode? x = y.Left;
        if (x == null) return;

        y.Left = x.Right;
        if (x.Right != null)
            x.Right.Parent = y;

        x.Parent = y.Parent;
        if (y.Parent == null)
            Root = x;
        else if (y == y.Parent.Right)
            y.Parent.Right = x;
        else
            y.Parent.Left = x;

        x.Right = y;
        y.Parent = x;

        log?.Add($"Right Rotation around {y.Data}");
    }

    // ---------------------------------------------------------------
    // TASK 03: Search
    // ---------------------------------------------------------------
    /// <summary>
    /// Searches for a key. Returns true if found.
    /// This is identical to BST search because the RB structure
    /// preserves BST ordering.
    /// </summary>
    public bool Search(int key)
    {
        RBNode? current = Root;
        while (current != null)
        {
            if (key == current.Data) return true;
            current = key < current.Data ? current.Left : current.Right;
        }
        return false;
    }

    // ---------------------------------------------------------------
    // TASK 03: Traversals
    // ---------------------------------------------------------------
    public List<string> Inorder() => Inorder(Root, new List<string>());

    private List<string> Inorder(RBNode? node, List<string> result)
    {
        if (node == null) return result;
        Inorder(node.Left, result);
        result.Add($"{node.Data}({node.ColorName})");
        Inorder(node.Right, result);
        return result;
    }

    public List<string> Preorder() => Preorder(Root, new List<string>());

    private List<string> Preorder(RBNode? node, List<string> result)
    {
        if (node == null) return result;
        result.Add($"{node.Data}({node.ColorName})");
        Preorder(node.Left, result);
        Preorder(node.Right, result);
        return result;
    }

    public List<string> Postorder() => Postorder(Root, new List<string>());

    private List<string> Postorder(RBNode? node, List<string> result)
    {
        if (node == null) return result;
        Postorder(node.Left, result);
        Postorder(node.Right, result);
        result.Add($"{node.Data}({node.ColorName})");
        return result;
    }

    /// <summary>
    /// Resets the tree (used for clean test cases).
    /// </summary>
    public void Clear() => Root = null;
}