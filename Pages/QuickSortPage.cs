using StackTraceVisioMaui.Algorithms.Sorting;

namespace StackTraceVisioMaui.Pages;

public class QuickSortPage : AlgorithmPage
{
    public QuickSortPage() : base(new QuickSort())
    {
        Title = "Quick Sort";
    }
}
