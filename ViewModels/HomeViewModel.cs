using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StackTraceVisioMaui.Models;
using StackTraceVisioMaui.Algorithms.Base;
using sorting = StackTraceVisioMaui.Algorithms.Sorting;
using trees = StackTraceVisioMaui.Algorithms.Trees;

namespace StackTraceVisioMaui.ViewModels
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        public ICommand NavigateCommand { get; }
        
        public TraceStep BubbleSortPreview { get; }
        public TraceStep SelectionSortPreview { get; }
        public TraceStep QuickSortPreview { get; }
        public TraceStep MergeSortPreview { get; }
        public TraceStep BSTInsertPreview { get; }
        public TraceStep BSTSearchPreview { get; }

        public HomeViewModel()
        {
            NavigateCommand = new Command<string>(async (route) => 
            {
                await Shell.Current.GoToAsync($"//{route}");
            });

            BubbleSortPreview = GetInterestingStep(new sorting.BubbleSort());
            SelectionSortPreview = GetInterestingStep(new sorting.SelectionSort());
            QuickSortPreview = GetInterestingStep(new sorting.QuickSort());
            MergeSortPreview = GetInterestingStep(new sorting.MergeSort());
            BSTInsertPreview = GetInterestingStep(new trees.BSTInsert());
            BSTSearchPreview = GetInterestingStep(new trees.BSTSearch());
        }

        private TraceStep GetInterestingStep(IAlgorithm algo)
        {
            var input = algo.GenerateDefaultInput();
            var trace = algo.GenerateTrace(input);
            if (trace.Count > 2) return trace[trace.Count / 2];
            return trace.LastOrDefault() ?? new TraceStep();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
