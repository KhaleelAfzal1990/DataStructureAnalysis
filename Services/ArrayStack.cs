namespace DSALabsApi.Services;

/// <summary>
/// Fixed-size Stack implemented using an array.
/// - push:  O(1)
/// - pop:   O(1)
/// - peek:  O(1)
/// - size:  O(1)
/// </summary>
public class ArrayStack
{
    private readonly int[] _items;
    private int _top;            // index of top element; -1 when empty

    public int Capacity => _items.Length;
    public int Size => _top + 1;
    public bool IsEmpty => _top == -1;
    public bool IsFull => _top == _items.Length - 1;

    public ArrayStack(int capacity)
    {
        if (capacity <= 0) throw new ArgumentException("Capacity must be > 0");
        _items = new int[capacity];
        _top = -1;
    }

    /// <summary>Insert at top. Returns false if full (overflow).</summary>
    public bool Push(int value)
    {
        if (IsFull) return false;
        _items[++_top] = value;
        return true;
    }

    /// <summary>Remove & return top. Returns false if empty (underflow).</summary>
    public bool Pop(out int value)
    {
        value = 0;
        if (IsEmpty) return false;
        value = _items[_top--];
        return true;
    }

    /// <summary>View top without removing.</summary>
    public bool Peek(out int value)
    {
        value = 0;
        if (IsEmpty) return false;
        value = _items[_top];
        return true;
    }

    /// <summary>Returns elements top → bottom.</summary>
    public List<int> Display()
    {
        var result = new List<int>();
        for (int i = _top; i >= 0; i--) result.Add(_items[i]);
        return result;
    }

    /// <summary>Returns elements bottom → top (for drawing state).</summary>
    public List<int> Snapshot()
    {
        var result = new List<int>();
        for (int i = 0; i <= _top; i++) result.Add(_items[i]);
        return result;
    }
}