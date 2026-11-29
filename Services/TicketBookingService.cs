using DSALabsApi.Models;

namespace DSALabsApi.Services;

public class TicketBookingService
{
    public TicketResponse Run(int capacity, List<TicketOperation> ops)
    {
        var queue = new Queue<string>(capacity);
        var response = new TicketResponse();

        foreach (var op in ops)
        {
            var res = new OperationResult { Operation = op.Op };
            switch (op.Op.ToLower())
            {
                case "enqueue":
                    if (queue.Count >= capacity)
                    {
                        res.Success = false;
                        res.Message = "Queue is FULL (overflow)";
                    }
                    else
                    {
                        queue.Enqueue(op.CustomerName ?? "Guest");
                        res.Success = true;
                        res.Message = $"Enqueued {op.CustomerName}";
                        res.Result = op.CustomerName;
                    }
                    break;

                case "dequeue":
                    if (queue.Count == 0)
                    {
                        res.Success = false;
                        res.Message = "Queue is EMPTY (underflow)";
                    }
                    else
                    {
                        var served = queue.Dequeue();
                        res.Success = true;
                        res.Message = $"Served {served}";
                        res.Result = served;
                    }
                    break;

                case "peek":
                    if (queue.Count == 0)
                    {
                        res.Success = false;
                        res.Message = "Queue is EMPTY";
                    }
                    else
                    {
                        res.Success = true;
                        res.Message = $"Next customer: {queue.Peek()}";
                        res.Result = queue.Peek();
                    }
                    break;

                case "display":
                    res.Success = true;
                    res.Message = queue.Count == 0
                        ? "Queue is EMPTY"
                        : $"Queue: {string.Join(" → ", queue)}";
                    break;

                default:
                    res.Success = false;
                    res.Message = $"Unknown op: {op.Op}";
                    break;
            }

            res.CurrentState = queue.ToList();
            response.Steps.Add(res);
        }

        response.FinalQueue = queue.Count == 0
            ? "EMPTY"
            : string.Join(" → ", queue);

        return response;
    }
}