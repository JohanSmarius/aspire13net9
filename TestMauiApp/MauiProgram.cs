using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TestMauiApp;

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

		builder.AddServiceDefaults();

		builder.Services.AddHttpClient<DemoClient>(options => options.BaseAddress = new Uri("https+http://apiservice"));

#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
