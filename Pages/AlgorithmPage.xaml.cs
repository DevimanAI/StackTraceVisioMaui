using StackTraceVisioMaui.ViewModels;
using StackTraceVisioMaui.Algorithms.Base;

namespace StackTraceVisioMaui.Pages;

public partial class AlgorithmPage : ContentPage
{
	public AlgorithmPage()
	{
		InitializeComponent();
	}

	public AlgorithmPage(IAlgorithm algorithm) : this()
	{
		BindingContext = new AlgorithmViewModel(algorithm);
	}
}
