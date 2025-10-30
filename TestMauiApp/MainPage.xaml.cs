using Microsoft.Extensions.Logging;

namespace TestMauiApp;

public partial class MainPage : ContentPage
{
    private readonly DemoClient demoClient;
    private readonly ILogger<MainPage> logger;
    int count = 0;

    public MainPage(DemoClient demoClient, ILogger<MainPage> logger)
	{
		InitializeComponent();
        this.demoClient = demoClient;
        this.logger = logger;
    }

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);

		logger.LogInformation("Counter button clicked {Count} times", count);
		
	    var result = demoClient.CallApiService();

		InputEditor.Text = result;

    }
}
