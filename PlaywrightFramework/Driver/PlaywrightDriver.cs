using Microsoft.Playwright;
using PlaywrightFramework.Driver.Config;

namespace PlaywrightFramework.Driver;

public class PlaywrightDriver
{
    public async Task<IPage> InitializePlaywrightAsync(TestSettings testSettings)
    {
        var browserContext = await GetBrowserAsync(testSettings);
        var page = await browserContext.NewPageAsync();

        await page.GotoAsync("http://localhost:5173/");

        return page;
    }

    public async Task<IBrowser> GetBrowserAsync(TestSettings testSettings)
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