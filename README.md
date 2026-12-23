# Week 10 - Binary Search Tree & AVL Tree (C#)

## Contents
- `Week10_BST_AVL.csproj` - Visual Studio / .NET 8 console project.
- `src/Program.cs` - Tasks 01-04: BST operations, deletion, AVL insertion, all four rotations and balance checks.
- `LeetCode/LeetCodeSolutions.cs` - reference implementations for LeetCode #700, #98 and #110.
- `Reports/Lab_Report.docx` - editable lab report.

## Run in Visual Studio
1. Extract this ZIP file.
2. Open `Week10_BST_AVL.csproj` in Visual Studio 2022 (with .NET 8 SDK installed).
3. Set the project as Startup Project if prompted.
4. Press `Ctrl + F5` or click **Start Without Debugging**.
5. Select a task from the console menu. Choose `5` to run all demonstrations.

You can also run from a terminal in the project folder:
```bash
dotnet run
```

## GitHub upload
1. Create a new empty repository on GitHub (for example `Week10-BST-AVL`).
2. Extract the ZIP and open a terminal in the extracted folder.
3. Run:
```bash
git init
git add .
git commit -m "Complete Week 10 BST and AVL lab"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```
Replace the remote URL with the repository URL provided by your instructor. Do not upload `bin/` or `obj/` folders if Visual Studio creates them.

## Notes
- Duplicate keys are ignored in both trees.
- BST average-case operations are O(log n), worst-case O(n) when the tree becomes skewed.
- AVL search/insert are O(log n); a rotation itself is O(1).
- The LeetCode file is a study/reference file. Submit each solution separately in the matching LeetCode problem editor; LeetCode supplies its own `TreeNode` definition, so do not paste the extra `TreeNode` class there.
- Run and understand the code, then capture your own execution screenshots and Accepted LeetCode screenshots. The PDF requires those as evidence where requested.
