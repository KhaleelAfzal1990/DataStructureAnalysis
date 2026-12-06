namespace DSALabsApi.Models;

public class BstInsertRequest
{
    public List<int> Values { get; set; } = [];
}

public class BstSearchRequest
{
    public List<int> Values { get; set; } = [];   // Build tree first
    public int Key { get; set; }
}

public class BstDeleteRequest
{
    public List<int> Values { get; set; } = [];
    public List<int> DeleteValues { get; set; } = [];
}

public class BstTraversalResponse
{
    public List<int> InsertedValues { get; set; } = [];
    public List<int> Inorder { get; set; } = [];
    public List<int> Preorder { get; set; } = [];
    public List<int> Postorder { get; set; } = [];
    public int Height { get; set; }
    public int NodeCount { get; set; }
    public string TreeVisual { get; set; } = "";
}

public class BstSearchResponse
{
    public int Key { get; set; }
    public bool Found { get; set; }
    public int Comparisons { get; set; }
    public string Path { get; set; } = "";
}

public class DeleteStep
{
    public int Deleted { get; set; }
    public string Case { get; set; } = ""; // "leaf", "one-child", "two-children"
    public List<int> InorderAfter { get; set; } = [];
}

public class BstDeleteResponse
{
    public List<DeleteStep> Steps { get; set; } = [];
    public List<int> FinalInorder { get; set; } = [];
}

public class AvlInsertRequest
{
    public List<int> Values { get; set; } = [];
}

public class AvlStep
{
    public int Inserted { get; set; }
    public string BalanceCase { get; set; } = "";   // "none", "LL", "RR", "LR", "RL"
    public string Rotation { get; set; } = "";      // "none", "Right", "Left", "Left-Right", "Right-Left"
    public int BalanceFactorAtRoot { get; set; }
    public List<int> InorderAfter { get; set; } = [];
}

public class AvlResponse
{
    public List<AvlStep> Steps { get; set; } = [];
    public List<int> FinalInorder { get; set; } = [];
    public int FinalHeight { get; set; }
    public string TreeVisual { get; set; } = "";
}