using System;
using System.Collections.Generic;

namespace Week10_BST_AVL;

// Week 10: Binary Search Tree and AVL Tree
// Run this project and select a task from the menu.
internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== WEEK 10: BST & AVL TREE ===");
            Console.WriteLine("1. Task 01 - BST insertion, search and traversals");
            Console.WriteLine("2. Task 02 - BST deletion and complexity demo");
            Console.WriteLine("3. Task 03 - AVL insertion (10 nodes)");
            Console.WriteLine("4. Task 04 - AVL rotations and balance factors");
            Console.WriteLine("5. Run all demonstrations");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1": RunBstTraversalDemo(); break;
                case "2": RunBstDeletionDemo(); break;
                case "3": RunAvlInsertionDemo(); break;
                case "4": RunAvlRotationDemo(); break;
                case "5":
                    RunBstTraversalDemo();
                    RunBstDeletionDemo();
                    RunAvlInsertionDemo();
                    RunAvlRotationDemo();
                    break;
                case "0": return;
                default: Console.WriteLine("Invalid option. Try again."); break;
            }
        }
    }

    private static void RunBstTraversalDemo()
    {
        Console.WriteLine("\n--- TASK 01: BST ---");
        var bst = new BinarySearchTree();
        int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 35, 90 };
        foreach (int value in values) bst.Insert(value);

        Console.WriteLine("Inserted: " + string.Join(", ", values));
        Console.WriteLine("Inorder:   " + bst.Inorder());
        Console.WriteLine("Preorder:  " + bst.Preorder());
        Console.WriteLine("Postorder: " + bst.Postorder());
        Console.WriteLine("Search 40: " + (bst.Search(40) ? "Found" : "Not Found"));
        Console.WriteLine("Search 95: " + (bst.Search(95) ? "Found" : "Not Found"));
    }

    private static void RunBstDeletionDemo()
    {
        Console.WriteLine("\n--- TASK 02: BST DELETION ---");
        var bst = new BinarySearchTree();
        int[] values = { 50, 30, 70, 20, 40, 60, 80, 35, 45, 75 };
        foreach (int value in values) bst.Insert(value);

        Console.WriteLine("Initial inorder: " + bst.Inorder());

        // Leaf node: 20
        bst.Delete(20);
        Console.WriteLine("After deleting leaf 20: " + bst.Inorder());

        // One-child node: 40 has child 35 and 45 in this tree, so it has two children.
        // Use a separate small tree to demonstrate a one-child deletion clearly.
        var oneChildTree = new BinarySearchTree();
        foreach (int value in new[] { 30, 20, 40, 35 }) oneChildTree.Insert(value);
        Console.WriteLine("One-child demo initial: " + oneChildTree.Inorder());
        oneChildTree.Delete(40);
        Console.WriteLine("After deleting node 40 (one child 35): " + oneChildTree.Inorder());

        // Two-child node: 50
        bst.Delete(50);
        Console.WriteLine("After deleting node 50 (two children): " + bst.Inorder());
        Console.WriteLine("Search deleted 50: " + (bst.Search(50) ? "Found" : "Not Found"));
    }

    private static void RunAvlInsertionDemo()
    {
        Console.WriteLine("\n--- TASK 03: AVL INSERTION ---");
        var avl = new AvlTree();
        int[] values = { 30, 20, 10, 25, 28, 27, 50, 60, 15, 5 };
        foreach (int value in values)
        {
            avl.Insert(value);
            Console.WriteLine($"After inserting {value}: {avl.Inorder()}");
        }
        Console.WriteLine("Final tree balance factors:");
        avl.PrintBalanceFactors();
        Console.WriteLine("Balanced: " + (avl.IsBalanced() ? "Yes" : "No"));
    }


    private static void RunAvlRotationDemo()
    {
        Console.WriteLine("\n--- TASK 04: AVL ROTATION CASES ---");
        ShowRotationCase("LL", new[] { 30, 20, 10 });
        ShowRotationCase("RR", new[] { 10, 20, 30 });
        ShowRotationCase("LR", new[] { 30, 10, 20 });
        ShowRotationCase("RL", new[] { 10, 30, 20 });

        Console.WriteLine("\nRandom-style insertion sequence (12 values):");
        var avl = new AvlTree();
        int[] values = { 45, 20, 60, 10, 30, 50, 70, 5, 15, 25, 35, 65 };
        foreach (int value in values)
        {
            avl.Insert(value);
            Console.WriteLine($"Insert {value,-3} | Inorder: {avl.Inorder()} | Balanced: {avl.IsBalanced()}");
        }
        Console.WriteLine("Final balance factors:");
        avl.PrintBalanceFactors();
    }

    private static void ShowRotationCase(string name, int[] values)
    {
        var avl = new AvlTree();
        Console.WriteLine($"\n{name} case input: {string.Join(", ", values)}");
        for (int i = 0; i < values.Length; i++)
        {
            if (i == values.Length - 1)
            {
                Console.WriteLine("  balance factors BEFORE the final insertion/rotation:");
                avl.PrintBalanceFactors();
            }
            avl.Insert(values[i]);
            Console.WriteLine($"  after {values[i]}: {avl.Inorder()}");
        }
        Console.WriteLine("  balance factors AFTER insertion/rotation:");
        avl.PrintBalanceFactors();
        Console.WriteLine("  balanced: " + avl.IsBalanced());
    }
}

public sealed class BstNode
{
    public int Data { get; set; }
    public BstNode? Left { get; set; }
    public BstNode? Right { get; set; }

    public BstNode(int data) => Data = data;
}

public sealed class BinarySearchTree
{
    private BstNode? Root { get; set; }

    public void Insert(int value) => Root = Insert(Root, value);

    private static BstNode Insert(BstNode? root, int value)
    {
        if (root == null) return new BstNode(value);
        if (value < root.Data) root.Left = Insert(root.Left, value);
        else if (value > root.Data) root.Right = Insert(root.Right, value);
        // Duplicate values are ignored.
        return root;
    }

    public bool Search(int key)
    {
        BstNode? current = Root;
        while (current != null)
        {
            if (key == current.Data) return true;
            current = key < current.Data ? current.Left : current.Right;
        }
        return false;
    }

    public void Delete(int key) => Root = Delete(Root, key);

    private static BstNode? Delete(BstNode? root, int key)
    {
        if (root == null) return null;
        if (key < root.Data) root.Left = Delete(root.Left, key);
        else if (key > root.Data) root.Right = Delete(root.Right, key);
        else
        {
            if (root.Left == null) return root.Right;   // no left child
            if (root.Right == null) return root.Left;  // no right child

            // Two children: copy the inorder successor (smallest in right subtree).
            BstNode successor = Minimum(root.Right);
            root.Data = successor.Data;
            root.Right = Delete(root.Right, successor.Data);
        }
        return root;
    }

    private static BstNode Minimum(BstNode node)
    {
        while (node.Left != null) node = node.Left;
        return node;
    }

    public string Inorder() => string.Join(" ", TraverseInorder(Root));
    public string Preorder() => string.Join(" ", TraversePreorder(Root));
    public string Postorder() => string.Join(" ", TraversePostorder(Root));

    private static IEnumerable<int> TraverseInorder(BstNode? node)
    {
        if (node == null) yield break;
        foreach (int value in TraverseInorder(node.Left)) yield return value;
        yield return node.Data;
        foreach (int value in TraverseInorder(node.Right)) yield return value;
    }

    private static IEnumerable<int> TraversePreorder(BstNode? node)
    {
        if (node == null) yield break;
        yield return node.Data;
        foreach (int value in TraversePreorder(node.Left)) yield return value;
        foreach (int value in TraversePreorder(node.Right)) yield return value;
    }

    private static IEnumerable<int> TraversePostorder(BstNode? node)
    {
        if (node == null) yield break;
        foreach (int value in TraversePostorder(node.Left)) yield return value;
        foreach (int value in TraversePostorder(node.Right)) yield return value;
        yield return node.Data;
    }
}

public sealed class AvlNode
{
    public int Data { get; set; }
    public AvlNode? Left { get; set; }
    public AvlNode? Right { get; set; }
    public int Height { get; set; } = 1;

    public AvlNode(int data) => Data = data;
}

public sealed class AvlTree
{
    private AvlNode? Root { get; set; }

    public static int GetHeight(AvlNode? node) => node?.Height ?? 0;
    public static int GetBalance(AvlNode? node) =>
        node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

    public void Insert(int value) => Root = Insert(Root, value);

    private static AvlNode Insert(AvlNode? node, int value)
    {
        if (node == null) return new AvlNode(value);

        if (value < node.Data) node.Left = Insert(node.Left, value);
        else if (value > node.Data) node.Right = Insert(node.Right, value);
        else return node; // Ignore duplicates.

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        int balance = GetBalance(node);

        // LL case
        if (balance > 1 && value < node.Left!.Data) return RightRotate(node);
        // RR case
        if (balance < -1 && value > node.Right!.Data) return LeftRotate(node);
        // LR case
        if (balance > 1 && value > node.Left!.Data)
        {
            node.Left = LeftRotate(node.Left);
            return RightRotate(node);
        }
        // RL case
        if (balance < -1 && value < node.Right!.Data)
        {
            node.Right = RightRotate(node.Right);
            return LeftRotate(node);
        }
        return node;
    }

    public static AvlNode RightRotate(AvlNode y)
    {
        AvlNode x = y.Left!;
        AvlNode? t2 = x.Right;
        x.Right = y;
        y.Left = t2;
        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));
        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));
        return x;
    }

    public static AvlNode LeftRotate(AvlNode x)
    {
        AvlNode y = x.Right!;
        AvlNode? t2 = y.Left;
        y.Left = x;
        x.Right = t2;
        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));
        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));
        return y;
    }

    public string Inorder() => string.Join(" ", Traverse(Root));

    private static IEnumerable<int> Traverse(AvlNode? node)
    {
        if (node == null) yield break;
        foreach (int value in Traverse(node.Left)) yield return value;
        yield return node.Data;
        foreach (int value in Traverse(node.Right)) yield return value;
    }

    public void PrintBalanceFactors() => PrintBalanceFactors(Root);

    private static void PrintBalanceFactors(AvlNode? node)
    {
        if (node == null) return;
        PrintBalanceFactors(node.Left);
        Console.WriteLine($"Node {node.Data}: height={node.Height}, balance factor={GetBalance(node)}");
        PrintBalanceFactors(node.Right);
    }

    public bool IsBalanced() => IsBalanced(Root);

    private static bool IsBalanced(AvlNode? node)
    {
        if (node == null) return true;
        int balance = GetBalance(node);
        return Math.Abs(balance) <= 1 && IsBalanced(node.Left) && IsBalanced(node.Right);
    }
}
