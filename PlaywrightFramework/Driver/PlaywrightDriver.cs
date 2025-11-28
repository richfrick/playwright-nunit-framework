using Microsoft.Playwright;
using PlaywrightFramework.Driver.Config;

namespace PlaywrightFramework.Driver;

public class PlaywrightDriver
{
    public IBrowser Browser;
    public IBrowserContext BrowserContext;
    private readonly TestSettings _testSettings;
    public Task<IPage> Page;

    public PlaywrightDriver(TestSettings testSetings)
    {
        _testSettings = testSetings;
        Page = Task.Run(() => InitializePlaywrightAsync());
    }
    
    private async Task<IPage> InitializePlaywrightAsync()
    {
        var browserContext = await GetBrowserAsync(_testSettings);
        var page = await browserContext.NewPageAsync();

        await page.GotoAsync("http://localhost:5173/");

        return page;
    }

    private async Task<IBrowser> GetBrowserAsync(TestSettings testSettings)
    {
        var playwrightDriver = await Playwright.CreateAsync();

        var browserOption = new BrowserTypeLaunchOptions
        {
            Headless = testSettings.Headless,
            Channel = testSettings.Channel
        };

        return testSettings.DriverType switch
        {
            DriverType.Chromium => await playwrightDriver.Chromium.LaunchAsync(browserOption),
            DriverType.Chrome => await playwrightDriver["chrome"].LaunchAsync(browserOption),
            DriverType.Edge => await playwrightDriver.Chromium.LaunchAsync(browserOption),
            DriverType.Firefox => await playwrightDriver.Firefox.LaunchAsync(browserOption),
            _ => await playwrightDriver.Chromium.LaunchAsync(browserOption)
        };
    }
}