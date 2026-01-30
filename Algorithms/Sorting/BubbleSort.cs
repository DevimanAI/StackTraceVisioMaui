using System;
using System.Collections.Generic;
using System.Linq;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Sorting
{
    public class BubbleSort : IAlgorithm
    {
        public string Name => "مرتب‌سازی حبابی";
        public string Description => "الگوریتم مرتب‌سازی حبابی یکی از ساده‌ترین روش‌های مرتب‌سازی است. در این روش، جفت‌عنصرهای مجاور با هم مقایسه می‌شوند و اگر در ترتیب نادرستی باشند، جایشان با هم عوض می‌شود. این روند تا زمانی که کل لیست مرتب شود تکرار می‌گردد.";
        public string Complexity => "O(n²)";
        public Dictionary<string, string> Code => new Dictionary<string, string>
        {
            { "csharp", @"public void BubbleSort(int[] arr) {
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++) {
        for (int j = 0; j < n - i - 1; j++) {
            if (arr[j] > arr[j + 1]) {
                int temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
}" },
            { "javascript", @"function bubbleSort(arr) {
  let n = arr.length;
  for (let i = 0; i < n - 1; i++) {
    for (let j = 0; j < n - i - 1; j++) {
      if (arr[j] > arr[j + 1]) {
        let temp = arr[j];
        arr[j] = arr[j + 1];
        arr[j + 1] = temp;
      }
    }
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
                for (int j = 0; j < n - i - 1; j++)
                {
                    trace.Add(new TraceStep
                    {
                        Type = "compare",
                        Array = arr.ToList(),
                        Highlights = new List<int> { j, j + 1 },
                        Description = $"Comparing {arr[j]} and {arr[j + 1]}",
                        Variables = new Dictionary<string, object> { { "i", i }, { "j", j } },
                        LineHighlights = new List<int> { 4 }
                    });

                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        trace.Add(new TraceStep
                        {
                            Type = "swap",
                            Array = arr.ToList(),
                            Highlights = new List<int> { j, j + 1 },
                            Description = $"Swapped {arr[j + 1]} and {arr[j]}",
                            Variables = new Dictionary<string, object> { { "i", i }, { "j", j } },
                            LineHighlights = new List<int> { 5, 6, 7 }
                        });
                    }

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
