using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Sorting
{
    public class QuickSort : IAlgorithm
    {
        public string Name => "مرتب‌سازی سریع";
        public string Description => "مرتب‌سازی سریع یک الگوریتم تقسیم و غلبه است. این الگوریتم یک عنصر را به عنوان محور (pivot) انتخاب کرده و آرایه را حول آن محور به دو زیرآرایه تقسیم می‌کند، به طوری که عناصر کوچک‌تر در یک طرف و عناصر بزرگ‌تر در طرف دیگر قرار گیرند.";
        public string Complexity => "O(n log n)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public void QuickSort(int[] arr, int low, int high) {
    if (low < high) {
        int pi = Partition(arr, low, high);
        QuickSort(arr, low, pi - 1);
        QuickSort(arr, pi + 1, high);
    }
}

int Partition(int[] arr, int low, int high) {
    int pivot = arr[high];
    int i = low - 1;
    for (int j = low; j < high; j++) {
        if (arr[j] < pivot) {
            i++;
            Swap(arr, i, j);
        }
    }
    Swap(arr, i + 1, high);
    return i + 1;
}" }
        };

        private List<TraceStep> _trace = new();

        public List<TraceStep> GenerateTrace(object input)
        {
            int[] data = (int[])input;
            int[] arr = (int[])data.Clone();
            _trace = new List<TraceStep>();

            _trace.Add(new TraceStep { Type = "init", Array = arr.ToList(), Description = "Initial array" });
            DoQuickSort(arr, 0, arr.Length - 1);
            _trace.Add(new TraceStep { Type = "finish", Array = arr.ToList(), Description = "Sort Complete" });

            return _trace;
        }

        private void DoQuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                DoQuickSort(arr, low, pi - 1);
                DoQuickSort(arr, pi + 1, high);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            _trace.Add(new TraceStep
            {
                Type = "compare",
                Array = arr.ToList(),
                Highlights = new List<int> { high },
                Description = $"Partitioning with pivot {pivot} (index {high})",
                Variables = new Dictionary<string, object> { { "pivot", pivot }, { "low", low }, { "high", high } },
                LineHighlights = new List<int> { 9, 10 }
            });

            for (int j = low; j < high; j++)
            {
                _trace.Add(new TraceStep
                {
                    Type = "compare",
                    Array = arr.ToList(),
                    Highlights = new List<int> { j, high },
                    Description = $"Comparing {arr[j]} with pivot {pivot}",
                    Variables = new Dictionary<string, object> { { "pivot", pivot }, { "i", i }, { "j", j } },
                    LineHighlights = new List<int> { 11, 12 }
                });

                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;

                    _trace.Add(new TraceStep
                    {
                        Type = "swap",
                        Array = arr.ToList(),
                        Highlights = new List<int> { i, j },
                        Description = $"Swapped {arr[i]} into smaller partition",
                        Variables = new Dictionary<string, object> { { "i", i }, { "j", j } },
                        LineHighlights = new List<int> { 13, 14 }
                    });
                }
            }

            int temp2 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;

            _trace.Add(new TraceStep
            {
                Type = "swap",
                Array = arr.ToList(),
                Highlights = new List<int> { i + 1, high },
                Description = $"Placed pivot {pivot} at index {i + 1}",
                Variables = new Dictionary<string, object> { { "pivotIndex", i + 1 } },
                LineHighlights = new List<int> { 17 }
            });

            return i + 1;
        }

        public object GenerateDefaultInput()
        {
            Random rand = new Random();
            return Enumerable.Range(0, 10).Select(_ => rand.Next(10, 90)).ToArray();
        }
    }
}
