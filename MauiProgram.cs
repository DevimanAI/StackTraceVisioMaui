using Microsoft.Extensions.Logging;

namespace StackTraceVisioMaui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
        // Enable WebView debugging (essential for hybrid apps)
        // Microsoft.Maui.Controls.WebView.MauiWebView.EnableWebViewDebugging(); // Note: Method name varies by version, usually implicit or specific call needed
#endif

		return builder.Build();
	}
}
