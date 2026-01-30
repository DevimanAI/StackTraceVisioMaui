using StackTraceVisioMaui.ViewModels;

namespace StackTraceVisioMaui.Pages;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
		BindingContext = new HomeViewModel();
	}
}
