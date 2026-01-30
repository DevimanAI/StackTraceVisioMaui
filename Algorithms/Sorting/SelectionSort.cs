using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Sorting
{
    public class SelectionSort : IAlgorithm
    {
        public string Name => "مرتب‌سازی انتخابی";
        public string Description => "در الگوریتم مرتب‌سازی انتخابی، لیست به دو بخش مرتب‌شده و مرتب‌نشده تقسیم می‌شود. در هر مرحله، کوچک‌ترین عنصر از بخش مرتب‌نشده انتخاب شده و به انتهای بخش مرتب‌شده (با جابجایی) اضافه می‌گردد.";
        public string Complexity => "O(n²)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public void SelectionSort(int[] arr) {
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++) {
        int minIdx = i;
        for (int j = i + 1; j < n; j++) {
            if (arr[j] < arr[minIdx]) {
                minIdx = j;
            }
        }
        int temp = arr[minIdx];
        arr[minIdx] = arr[i];
        arr[i] = temp;
    }
}" }
        };

        public List<TraceStep> GenerateTrace(object input)
        {
            int[] data = (int[])input;
            int[] arr = (int[])data.Clone();
            int n = arr.Length;
            var trace = new List<TraceStep>();

            trace.Add(new TraceStep
            {
                Type = "init",
                Array = arr.ToList(),
                Description = "Initial array",
                Variables = new Dictionary<string, object> { { "n", n } }
            });

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                trace.Add(new TraceStep
                {
                    Type = "compare",
                    Array = arr.ToList(),
                    Highlights = new List<int> { i },
                    Description = $"Starting pass {i + 1}. Assumed min at index {i}",
                    Variables = new Dictionary<string, object> { { "i", i }, { "minIdx", minIdx } },
                    LineHighlights = new List<int> { 2, 3 }
                });

                for (int j = i + 1; j < n; j++)
                {
                    trace.Add(new TraceStep
                    {
                        Type = "compare",
                        Array = arr.ToList(),
                        Highlights = new List<int> { j, minIdx },
                        Description = $"Checking if {arr[j]} < {arr[minIdx]}",
                        Variables = new Dictionary<string, object> { { "i", i }, { "j", j }, { "minIdx", minIdx } },
                        LineHighlights = new List<int> { 4, 5 }
                    });

                    if (arr[j] < arr[minIdx])
                    {
                        minIdx = j;
                        trace.Add(new TraceStep
                        {
                            Type = "update",
                            Array = arr.ToList(),
                            Highlights = new List<int> { minIdx },
                            Description = $"New minimum {arr[minIdx]} found at index {minIdx}",
                            Variables = new Dictionary<string, object> { { "i", i }, { "j", j }, { "minIdx", minIdx } },
                            LineHighlights = new List<int> { 6 }
                        });
                    }
                }

                if (minIdx != i)
                {
                    int temp = arr[minIdx];
                    arr[minIdx] = arr[i];
                    arr[i] = temp;

                    trace.Add(new TraceStep
                    {
                        Type = "swap",
                        Array = arr.ToList(),
                        Highlights = new List<int> { i, minIdx },
                        Description = $"Swapped indices {i} and {minIdx}",
                        Variables = new Dictionary<string, object> { { "i", i }, { "minIdx", minIdx } },
                        LineHighlights = new List<int> { 9, 10, 11 }
                    });
                }
            }

            trace.Add(new TraceStep
            {
                Type = "finish",
                Array = arr.ToList(),
                Description = "Sorted array",
                Variables = new Dictionary<string, object>()
            });

            return trace;
        }

        public object GenerateDefaultInput()
        {
            Random rand = new Random();
            return Enumerable.Range(0, 10).Select(_ => rand.Next(10, 90)).ToArray();
        }
    }
}
