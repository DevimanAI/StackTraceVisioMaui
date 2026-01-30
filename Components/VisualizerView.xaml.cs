using Microsoft.Maui.Graphics;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Components;

public partial class VisualizerView : ContentView
{
	public static readonly BindableProperty CurrentStepProperty =
		BindableProperty.Create(nameof(CurrentStep), typeof(TraceStep), typeof(VisualizerView), null, propertyChanged: OnCurrentStepChanged);

	public TraceStep CurrentStep
	{
		get => (TraceStep)GetValue(CurrentStepProperty);
		set => SetValue(CurrentStepProperty, value);
	}

	public VisualizerView()
	{
		InitializeComponent();
	}

	private static void OnCurrentStepChanged(BindableObject bindable, object oldValue, object newValue)
	{
		var view = (VisualizerView)bindable;
		view.drawable.CurrentStep = (TraceStep)newValue;
		view.graphicsView.Invalidate();
	}
}
