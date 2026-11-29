using Microsoft.AspNetCore.Mvc;
using DSALabsApi.Models;
using DSALabsApi.Services;

namespace DSALabsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataStructuresController : ControllerBase
{
    private readonly ParenthesesChecker _paren = new();
    private readonly TicketBookingService _ticket = new();

    // ─────────────────────────────────────────────────────────────
    // TASK 01 + 04 — STACK (array-based)
    // ─────────────────────────────────────────────────────────────
    [HttpPost("stack")]
    public ActionResult<OperationsResponse> Stack([FromBody] StackOperationRequest req)
    {
        var stack = new ArrayStack(req.Capacity);
        var response = new OperationsResponse();

        foreach (var op in req.Operations)
        {
            var res = new OperationResult { Operation = op.Op };

            switch (op.Op.ToLower())
            {
                case "push":
                    if (op.Value is null)
                    {
                        res.Success = false;
                        res.Message = "push requires a value";
                    }
                    else if (stack.Push(op.Value.Value))
                    {
                        res.Success = true;
                        res.Message = $"Pushed {op.Value}";
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Stack OVERFLOW (full)";
                    }
                    break;

                case "pop":
                    if (stack.Pop(out int p))
                    {
                        res.Success = true;
                        res.Message = $"Popped {p}";
                        res.Result = p;
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Stack UNDERFLOW (empty)";
                    }
                    break;

                case "peek":
                    if (stack.Peek(out int pk))
                    {
                        res.Success = true;
                        res.Message = $"Top = {pk}";
                        res.Result = pk;
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Stack is EMPTY";
                    }
                    break;

                case "isempty":
                    res.Success = true;
                    res.Result = stack.IsEmpty;
                    res.Message = $"IsEmpty = {stack.IsEmpty}";
                    break;

                case "isfull":
                    res.Success = true;
                    res.Result = stack.IsFull;
                    res.Message = $"IsFull = {stack.IsFull}";
                    break;

                case "size":
                    res.Success = true;
                    res.Result = stack.Size;
                    res.Message = $"Size = {stack.Size}";
                    break;

                case "display":
                    res.Success = true;
                    res.Result = stack.Display();
                    res.Message = "Top → Bottom: " + string.Join(", ", stack.Display());
                    break;

                default:
                    res.Success = false;
                    res.Message = $"Unknown op: {op.Op}";
                    break;
            }

            res.CurrentState = stack.Snapshot().Select(x => x.ToString()).ToList();
            response.Steps.Add(res);
        }

        response.FinalState = string.Join(" | ", stack.Display());
        return Ok(response);
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 02 + 04 — QUEUE (array-based circular)
    // ─────────────────────────────────────────────────────────────
    [HttpPost("queue")]
    public ActionResult<OperationsResponse> Queue([FromBody] QueueOperationRequest req)
    {
        var queue = new ArrayQueue(req.Capacity);
        var response = new OperationsResponse();

        foreach (var op in req.Operations)
        {
            var res = new OperationResult { Operation = op.Op };

            switch (op.Op.ToLower())
            {
                case "enqueue":
                    if (op.Value is null)
                    {
                        res.Success = false;
                        res.Message = "enqueue requires a value";
                    }
                    else if (queue.Enqueue(op.Value.Value))
                    {
                        res.Success = true;
                        res.Message = $"Enqueued {op.Value}";
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Queue OVERFLOW (full)";
                    }
                    break;

                case "dequeue":
                    if (queue.Dequeue(out int d))
                    {
                        res.Success = true;
                        res.Message = $"Dequeued {d}";
                        res.Result = d;
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Queue UNDERFLOW (empty)";
                    }
                    break;

                case "peek":
                    if (queue.Peek(out int pk))
                    {
                        res.Success = true;
                        res.Message = $"Front = {pk}";
                        res.Result = pk;
                    }
                    else
                    {
                        res.Success = false;
                        res.Message = "Queue is EMPTY";
                    }
                    break;

                case "isempty":
                    res.Success = true;
                    res.Result = queue.IsEmpty;
                    res.Message = $"IsEmpty = {queue.IsEmpty}";
                    break;

                case "isfull":
                    res.Success = true;
                    res.Result = queue.IsFull;
                    res.Message = $"IsFull = {queue.IsFull}";
                    break;

                case "size":
                    res.Success = true;
                    res.Result = queue.Size;
                    res.Message = $"Size = {queue.Size}";
                    break;

                case "display":
                    res.Success = true;
                    res.Result = queue.Display();
                    res.Message = "Front → Rear: " + string.Join(", ", queue.Display());
                    break;

                default:
                    res.Success = false;
                    res.Message = $"Unknown op: {op.Op}";
                    break;
            }

            res.CurrentState = queue.Display().Select(x => x.ToString()).ToList();
            response.Steps.Add(res);
        }

        response.FinalState = string.Join(" | ", queue.Display());
        return Ok(response);
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 05 — BALANCED PARENTHESES
    // ─────────────────────────────────────────────────────────────
    [HttpPost("parentheses")]
    public ActionResult<ParenthesesResponse> Parentheses([FromBody] ParenthesesRequest req)
    {
        if (string.IsNullOrEmpty(req.Expression))
            return BadRequest("Expression must not be empty.");

        var (balanced, explanation) = _paren.Check(req.Expression);

        return Ok(new ParenthesesResponse
        {
            Expression = req.Expression,
            IsBalanced = balanced,
            Explanation = explanation
        });
    }

    // ─────────────────────────────────────────────────────────────
    // TASK 06 — TICKET BOOKING (Queue)
    // ─────────────────────────────────────────────────────────────
    [HttpPost("tickets")]
    public ActionResult<TicketResponse> Tickets([FromBody] TicketRequest req)
    {
        return Ok(_ticket.Run(req.Capacity, req.Operations));
    }
}