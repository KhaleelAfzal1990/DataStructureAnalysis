namespace DSALabsApi.Services;

/// <summary>
/// Fixed-size circular Queue implemented using an array.
/// Using circular indexing so we don't waste space after dequeue.
/// - enqueue: O(1)
/// - dequeue: O(1)
/// - peek:    O(1)
/// - size:    O(1)
/// </summary>
public class ArrayQueue
{
    private readonly int[] _items;
    private int _front;   // index of first element
    private int _rear;    // index of last element (-1 if empty)
    private int _size;

    public int Capacity => _items.Length;
    public int Size => _size;
    public bool IsEmpty => _size == 0;
    public bool IsFull => _size == _items.Length;

    public ArrayQueue(int capacity)
    {
        if (capacity <= 0) throw new ArgumentException("Capacity must be > 0");
        _items = new int[capacity];
        _front = 0;
        _rear = -1;
        _size = 0;
    }

    public bool Enqueue(int value)
    {
        if (IsFull) return false;               // overflow
        _rear = (_rear + 1) % Capacity;         // circular wrap
        _items[_rear] = value;
        _size++;
        return true;
    }

    public bool Dequeue(out int value)
    {
        value = 0;
        if (IsEmpty) return false;              // underflow
        value = _items[_front];
        _front = (_front + 1) % Capacity;
        _size--;
        return true;
    }

    public bool Peek(out int value)
    {
        value = 0;
        if (IsEmpty) return false;
        value = _items[_front];
        return true;
    }

    /// <summary>Returns elements front → rear.</summary>
    public List<int> Display()
    {
        var result = new List<int>();
        for (int i = 0; i < _size; i++)
            result.Add(_items[(_front + i) % Capacity]);
        return result;
    }
}