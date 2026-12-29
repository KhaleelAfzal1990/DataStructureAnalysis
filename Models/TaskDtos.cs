namespace DSALabsApi.Models;

public class InsertRequest
{
    public int[] Values { get; set; } = Array.Empty<int>();
}

public class Task01Response
{
    public List<string> InorderTraversal { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

public class Task02Response
{
    public List<string> InsertionLogs { get; set; } = new();
    public List<string> FinalInorder { get; set; } = new();
}

public class SearchRequestRB
{
    public int Key { get; set; }
    public int[] Values { get; set; } = Array.Empty<int>();
}

public class Task03Response
{
    public bool Found { get; set; }
    public string Result => Found ? "Found" : "Not Found";
    public List<string> Inorder { get; set; } = new();
    public List<string> Preorder { get; set; } = new();
    public List<string> Postorder { get; set; } = new();
}