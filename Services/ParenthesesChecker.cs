namespace DSALabsApi.Services;

public class ParenthesesChecker
{
    /// <summary>
    /// Check balanced (), {}, [] using a Stack.
    /// Time: O(n)   Space: O(n)
    /// </summary>
    public (bool Balanced, string Explanation) Check(string s)
    {
        var stack = new Stack<char>();
        var log = new System.Text.StringBuilder();
        log.AppendLine($"Input: {s}");

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];

            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
                log.AppendLine($"  pos {i}: push '{c}'");
            }
            else if (c == ')' || c == '}' || c == ']')
            {
                if (stack.Count == 0)
                {
                    log.AppendLine($"  pos {i}: '{c}' — stack empty → MISMATCH");
                    return (false, log.ToString());
                }

                char open = stack.Pop();
                if (!IsMatching(open, c))
                {
                    log.AppendLine($"  pos {i}: '{c}' does not match '{open}' → MISMATCH");
                    return (false, log.ToString());
                }
                log.AppendLine($"  pos {i}: pop '{open}' matched with '{c}'");
            }
        }

        if (stack.Count > 0)
        {
            log.AppendLine($"  Leftover on stack: {string.Join(", ", stack)} → MISMATCH");
            return (false, log.ToString());
        }

        log.AppendLine("  All brackets matched ✓");
        return (true, log.ToString());
    }

    private static bool IsMatching(char open, char close) =>
        (open == '(' && close == ')') ||
        (open == '{' && close == '}') ||
        (open == '[' && close == ']');
}