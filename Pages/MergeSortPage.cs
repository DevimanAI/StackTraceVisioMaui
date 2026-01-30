using StackTraceVisioMaui.Algorithms.Sorting;

namespace StackTraceVisioMaui.Pages;

public class MergeSortPage : AlgorithmPage
{
    public MergeSortPage() : base(new MergeSort())
    {
        Title = "Merge Sort";
    }
}
