using System;
using System.Collections.Generic;

namespace StackTraceVisioMaui.Models
{
    public class TraceStep
    {
        public string Type { get; set; } = string.Empty; // init, compare, swap, update, call, return
        public List<int>? Array { get; set; }
        public List<int>? Highlights { get; set; }
        public Dictionary<string, object>? Variables { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<int>? LineHighlights { get; set; }
        public TreeData? TreeData { get; set; }
    }

    public class TreeData
    {
        public List<TreeNode>? Nodes { get; set; }
        public List<TreeEdge>? Edges { get; set; }
    }

    public class TreeNode
    {
        public int Id { get; set; }
        public int? Value { get; set; }
        public int? N { get; set; } // For Fibonacci
        public double X { get; set; } // Percentage 0-100
        public double Y { get; set; } // Pixel offset
        public bool Highlight { get; set; }
        public bool Active { get; set; }
    }

    public class TreeEdge
    {
        public int Source { get; set; }
        public int Target { get; set; }
    }
}
