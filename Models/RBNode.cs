namespace DSALabsApi.Models;

/// <summary>
/// Represents a single node in a Red-Black Tree.
/// Each node stores: data (key), color, left child, right child, and parent pointer.
/// </summary>
public class RBNode
{
    public int Data { get; set; }
    public bool IsRed { get; set; }          // true = Red, false = Black
    public RBNode? Left { get; set; }
    public RBNode? Right { get; set; }
    public RBNode? Parent { get; set; }

    public RBNode(int data)
    {
        Data = data;
        IsRed = true;          // New nodes are always inserted as Red
        Left = null;
        Right = null;
        Parent = null;
    }

    public string ColorName => IsRed ? "RED" : "BLACK";
}