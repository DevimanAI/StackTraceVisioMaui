using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Trees
{
    public class BSTInsert : IAlgorithm
    {
        public string Name => "درج در درخت جستجوی دودویی";
        public string Description => "این الگوریتم یک مقدار جدید را در درخت جستجوی دودویی (BST) درج می‌کند. در هر مرحله، مقدار جدید با ریشه مقایسه می‌شود؛ اگر کوچک‌تر بود به سمت چپ و اگر بزرگ‌تر بود به سمت راست هدایت می‌شود تا به یک موقعیت خالی برسد.";
        public string Complexity => "O(log n)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public Node Insert(Node root, int val) {
    if (root == null) return new Node(val);
    if (val < root.val)
        root.left = Insert(root.left, val);
    else
        root.right = Insert(root.right, val);
    return root;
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
        private List<TraceStep> _trace = new();

        public List<TraceStep> GenerateTrace(object input)
        {
            int[] keys = (int[])input;
            _trace = new List<TraceStep>();
            InternalNode? root = null;
            _nextId = 0;

            _trace.Add(new TraceStep { Type = "init", Description = "Empty Tree", TreeData = new TreeData { Nodes = new(), Edges = new() } });

            foreach (var key in keys)
            {
                root = DoInsert(root, key, null);
            }

            _trace.Add(new TraceStep { Type = "finish", Description = "Insertion Complete", TreeData = GetSnapshot(root) });
            return _trace;
        }

        private InternalNode DoInsert(InternalNode? node, int val, InternalNode? parent)
        {
            if (node == null)
            {
                var newNode = new InternalNode { Value = val, Id = _nextId++ };
                _trace.Add(new TraceStep 
                { 
                    Type = "insert", 
                    Description = $"Inserted {val}", 
                    TreeData = GetSnapshot(parent ?? newNode, newNode.Id),
                    Variables = new() { ["inserted"] = val },
                    LineHighlights = new() { 1 }
                });
                return newNode;
            }

            _trace.Add(new TraceStep 
            { 
                Type = "compare", 
                Description = $"Comparing {val} with {node.Value}", 
                TreeData = GetSnapshot(GetRoot(node, parent), node.Id),
                Variables = new() { ["key"] = val, ["current"] = node.Value },
                LineHighlights = new() { 2 }
            });

            if (val < node.Value)
            {
                node.Left = DoInsert(node.Left, val, node);
            }
            else
            {
                node.Right = DoInsert(node.Right, val, node);
            }

            return node;
        }

        private InternalNode GetRoot(InternalNode current, InternalNode? parent)
        {
            // Simple way to get root for snapshot during recursion
            // In a real app we'd pass root down or use a wrapper
            return parent == null ? current : GetRoot(parent, null); // This is a hack for the trace
        }

        private TreeData GetSnapshot(InternalNode? root, int activeId = -1)
        {
            var nodes = new List<TreeNode>();
            var edges = new List<TreeEdge>();
            if (root == null) return new TreeData { Nodes = nodes, Edges = edges };

            // Inorder to get X layout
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
                    Active = n.Id == activeId 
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
            while (set.Count < 8) set.Add(r.Next(10, 99));
            return set.ToArray();
        }
    }
}
