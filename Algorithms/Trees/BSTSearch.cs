using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Trees
{
    public class BSTSearch : IAlgorithm
    {
        public string Name => "جستجو در درخت جستجوی دودویی";
        public string Description => "این الگوریتم به دنبال یک مقدار خاص در درخت جستجوی دودویی می‌گردد. از ریشه شروع کرده و در هر مرحله مقدار هدف را با گره فعلی مقایسه می‌کند؛ اگر برابر نبود، بر اساس کوچک‌تر یا بزرگ‌تر بودن به زیردرخت چپ یا راست می‌رود.";
        public string Complexity => "O(log n)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public Node Search(Node root, int target) {
    if (root == null || root.val == target)
        return root;
    if (target < root.val)
        return Search(root.left, target);
    return Search(root.right, target);
}" }
        };

        private class InternalNode
        {
            public int Value;
            public int Id;
            public InternalNode? Left;
            public InternalNode? Right;
        }

        private int _nextId = 0;

        public List<TraceStep> GenerateTrace(object input)
        {
            var data = (int[])input;
            var target = data.Last();
            var keys = data.Take(data.Length - 1).ToArray();

            // Build static tree first
            _nextId = 0;
            InternalNode? root = null;
            foreach (var k in keys)
            {
                root = Insert(root, k);
            }

            var trace = new List<TraceStep>();
            trace.Add(new TraceStep 
            { 
                Type = "init", 
                Description = $"Searching for {target}", 
                TreeData = GetSnapshot(root),
                Variables = new() { ["target"] = target }
            });

            InternalNode? curr = root;
            while (curr != null)
            {
                trace.Add(new TraceStep 
                { 
                    Type = "compare", 
                    Description = $"Comparing {target} with {curr.Value}", 
                    TreeData = GetSnapshot(root, curr.Id),
                    Variables = new() { ["target"] = target, ["current"] = curr.Value },
                    LineHighlights = new() { 2 }
                });

                if (curr.Value == target)
                {
                    trace.Add(new TraceStep 
                    { 
                        Type = "found", 
                        Description = $"Found target {target}!", 
                        TreeData = GetSnapshot(root, curr.Id, true),
                        Variables = new() { ["found"] = true },
                        LineHighlights = new() { 3 }
                    });
                    return trace;
                }

                if (target < curr.Value)
                {
                    trace.Add(new TraceStep { Type = "move", Description = $"{target} < {curr.Value}, moving Left", Variables = new() { ["direction"] = "Left" }, LineHighlights = new() { 4, 5 } });
                    curr = curr.Left;
                }
                else
                {
                    trace.Add(new TraceStep { Type = "move", Description = $"{target} > {curr.Value}, moving Right", Variables = new() { ["direction"] = "Right" }, LineHighlights = new() { 6 } });
                    curr = curr.Right;
                }
            }

            trace.Add(new TraceStep { Type = "not-found", Description = "Target not in tree.", Variables = new() { ["found"] = false } });
            return trace;
        }

        private InternalNode Insert(InternalNode? node, int val)
        {
            if (node == null) return new InternalNode { Value = val, Id = _nextId++ };
            if (val < node.Value) node.Left = Insert(node.Left, val);
            else if (val > node.Value) node.Right = Insert(node.Right, val);
            return node;
        }

        private TreeData GetSnapshot(InternalNode? root, int activeId = -1, bool isSuccess = false)
        {
            var nodes = new List<TreeNode>();
            var edges = new List<TreeEdge>();
            if (root == null) return new TreeData { Nodes = nodes, Edges = edges };

            var inorderList = new List<InternalNode>();
            void Inorder(InternalNode? n)
            {
                if (n == null) return;
                Inorder(n.Left);
                inorderList.Add(n);
                Inorder(n.Right);
            }
            Inorder(root);

            void Build(InternalNode? n, int depth)
            {
                if (n == null) return;
                int rank = inorderList.IndexOf(n);
                double x = (rank + 1) * (100.0 / (inorderList.Count + 1));
                double y = 40 + (depth * 60);

                nodes.Add(new TreeNode 
                { 
                    Id = n.Id, 
                    Value = n.Value, 
                    X = x, 
                    Y = y, 
                    Active = n.Id == activeId,
                    Highlight = isSuccess && n.Id == activeId
                });

                if (n.Left != null)
                {
                    edges.Add(new TreeEdge { Source = n.Id, Target = n.Left.Id });
                    Build(n.Left, depth + 1);
                }
                if (n.Right != null)
                {
                    edges.Add(new TreeEdge { Source = n.Id, Target = n.Right.Id });
                    Build(n.Right, depth + 1);
                }
            }
            Build(root, 0);
            return new TreeData { Nodes = nodes, Edges = edges };
        }

        public object GenerateDefaultInput()
        {
            Random r = new Random();
            var set = new HashSet<int>();
            while (set.Count < 10) set.Add(r.Next(10, 99));
            var arr = set.ToArray();
            var target = r.Next(0, 2) == 0 ? arr[r.Next(arr.Length)] : r.Next(10, 99);
            return arr.Concat(new[] { target }).ToArray();
        }
    }
}
