namespace DSALabsApi.Models;

public class StackOperationRequest
{
    public int Capacity { get; set; } = 10;
    public List<StackOperation> Operations { get; set; } = [];
}

public class StackOperation
{
    public string Op { get; set; } = ""; // Push, Pop, Peek, IsEmpty, IsFull, Display, Size
    public int? Value { get; set; }
}

public class QueueOperationRequest
{
    public int Capacity { get; set; } = 10;
    public List<QueueOperation> Operations { get; set; } = [];
}

public class QueueOperation
{
    public string Op { get; set; } = ""; // Enqueue, Dequeue, Peek, IsEmpty, IsFull, Display, Size
    public int? Value { get; set; }
}

public class OperationResult
{
    public string Operation { get; set; } = "";
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public object? Result { get; set; }
    public List<string>? CurrentState { get; set; }   // ← changed from List<int>?
}

public class OperationsResponse
{
    public List<OperationResult> Steps { get; set; } = [];
    public string FinalState { get; set; } = "";
}

public class ParenthesesRequest
{
    public string Expression { get; set; } = "";
}

public class ParenthesesResponse
{
    public string Expression { get; set; } = "";
    public bool IsBalanced { get; set; }
    public string Explanation { get; set; } = "";
}

public class TicketRequest
{
    public int Capacity { get; set; } = 20;
    public List<TicketOperation> Operations { get; set; } = [];
}

public class TicketOperation
{
    public string Op { get; set; } = ""; // Enqueue, Dequeue, Peek, Display
    public string? CustomerName { get; set; }
}

public class TicketResponse
{
    public List<OperationResult> Steps { get; set; } = [];
    public string FinalQueue { get; set; } = "";
}