// LeetCode #700, #98 and #110
// Submit the relevant class/method on LeetCode. LeetCode provides the TreeNode definition.
// These methods are kept together here for study; submit one Solution class at a time.

using System;

public class TreeNode
{
    public int val;
    public TreeNode? left;
    public TreeNode? right;
    public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

// #700 - Search in a Binary Search Tree
public class SearchBSTSolution
{
    public TreeNode? SearchBST(TreeNode? root, int val)
    {
        while (root != null && root.val != val)
            root = val < root.val ? root.left : root.right;
        return root;
    }
}

// #98 - Validate Binary Search Tree
public class ValidateBSTSolution
{
    public bool IsValidBST(TreeNode? root) =>
        Validate(root, long.MinValue, long.MaxValue);

    private bool Validate(TreeNode? node, long min, long max)
    {
        if (node == null) return true;
        if (node.val <= min || node.val >= max) return false;
        return Validate(node.left, min, node.val) &&
               Validate(node.right, node.val, max);
    }
}

// #110 - Balanced Binary Tree
public class BalancedTreeSolution
{
    public bool IsBalanced(TreeNode? root) => Height(root) != -1;

    // -1 means an unbalanced subtree; otherwise return its height.
    private int Height(TreeNode? node)
    {
        if (node == null) return 0;
        int leftHeight = Height(node.left);
        if (leftHeight == -1) return -1;
        int rightHeight = Height(node.right);
        if (rightHeight == -1 || Math.Abs(leftHeight - rightHeight) > 1)
            return -1;
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}
