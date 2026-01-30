using StackTraceVisioMaui.Algorithms.Sorting;

namespace StackTraceVisioMaui.Pages;

public class SelectionSortPage : AlgorithmPage
{
    public SelectionSortPage() : base(new SelectionSort())
    {
        Title = "Selection Sort";
    }
}
