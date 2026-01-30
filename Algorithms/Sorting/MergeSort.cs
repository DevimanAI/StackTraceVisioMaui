using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Sorting
{
    public class MergeSort : IAlgorithm
    {
        public string Name => "مرتب‌سازی ادغامی";
        public string Description => "مرتب‌سازی ادغامی یک الگوریتم تقسیم و غلبه است که آرایه را به صورت بازگشتی به دو نیمه تقسیم می‌کند، آن‌ها را مرتب می‌کند و سپس دوباره با هم ادغام می‌کند تا آرایه نهایی مرتب‌شده حاصل شود.";
        public string Complexity => "O(n log n)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public void MergeSort(int[] arr, int l, int r) {
    if (l < r) {
        int m = l + (r - l) / 2;
        MergeSort(arr, l, m);
        MergeSort(arr, m + 1, r);
        Merge(arr, l, m, r);
    }
}

void Merge(int[] arr, int l, int m, int r) {
    // ... merging logic ...
}" }
        };

        private List<TraceStep> _trace = new();

        public List<TraceStep> GenerateTrace(object input)
        {
            int[] data = (int[])input;
            int[] arr = (int[])data.Clone();
            _trace = new List<TraceStep>();

            _trace.Add(new TraceStep { Type = "init", Array = arr.ToList(), Description = "Initial array" });
            DoMergeSort(arr, 0, arr.Length - 1);
            _trace.Add(new TraceStep { Type = "finish", Array = arr.ToList(), Description = "Sort Complete" });

            return _trace;
        }

        private void DoMergeSort(int[] arr, int l, int r)
        {
            if (l < r)
            {
                int m = l + (r - l) / 2;

                _trace.Add(new TraceStep
                {
                    Type = "split",
                    Array = arr.ToList(),
                    Highlights = Enumerable.Range(l, r - l + 1).ToList(),
                    Description = $"Splitting range [{l}, {r}] at mid {m}",
                    Variables = new() { ["l"] = l, ["r"] = r, ["m"] = m },
                    LineHighlights = new() { 2, 3 }
                });

                DoMergeSort(arr, l, m);
                DoMergeSort(arr, m + 1, r);
                Merge(arr, l, m, r);
            }
        }

        private void Merge(int[] arr, int l, int m, int r)
        {
            int n1 = m - l + 1;
            int n2 = r - m;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int x = 0; x < n1; ++x) L[x] = arr[l + x];
            for (int y = 0; y < n2; ++y) R[y] = arr[m + 1 + y];

            int i = 0, j = 0;
            int k = l;

            _trace.Add(new TraceStep
            {
                Type = "merge-init",
                Array = arr.ToList(),
                Highlights = Enumerable.Range(l, r - l + 1).ToList(),
                Description = $"Merging ranges [{l}, {m}] and [{m + 1}, {r}]",
                Variables = new() { ["l"] = l, ["m"] = m, ["r"] = r },
                LineHighlights = new() { 6 }
            });

            while (i < n1 && j < n2)
            {
                _trace.Add(new TraceStep
                {
                    Type = "compare",
                    Array = arr.ToList(),
                    Highlights = new() { l + i, m + 1 + j },
                    Description = $"Comparing {L[i]} and {R[j]}",
                    Variables = new() { ["L_val"] = L[i], ["R_val"] = R[j] }
                });

                if (L[i] <= R[j])
                {
                    arr[k] = L[i];
                    i++;
                }
                else
                {
                    arr[k] = R[j];
                    j++;
                }

                _trace.Add(new TraceStep
                {
                    Type = "update",
                    Array = arr.ToList(),
                    Highlights = new() { k },
                    Description = $"Placed {arr[k]} at index {k}"
                });
                k++;
            }

            while (i < n1)
            {
                arr[k] = L[i];
                _trace.Add(new TraceStep { Type = "update", Array = arr.ToList(), Highlights = new() { k }, Description = $"Remaining L element placed at {k}" });
                i++;
                k++;
            }

            while (j < n2)
            {
                arr[k] = R[j];
                _trace.Add(new TraceStep { Type = "update", Array = arr.ToList(), Highlights = new() { k }, Description = $"Remaining R element placed at {k}" });
                j++;
                k++;
            }
        }

        public object GenerateDefaultInput()
        {
            Random rand = new Random();
            return Enumerable.Range(0, 8).Select(_ => rand.Next(10, 90)).ToArray();
        }
    }
}
