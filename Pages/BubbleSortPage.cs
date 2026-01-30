using StackTraceVisioMaui.Algorithms.Sorting;

namespace StackTraceVisioMaui.Pages;

public class BubbleSortPage : AlgorithmPage
{
    public BubbleSortPage() : base(new BubbleSort())
    {
        Title = "Bubble Sort";
    }
}
