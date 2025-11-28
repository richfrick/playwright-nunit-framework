using Microsoft.Playwright;
using PlaywrightFramework.Driver;
using PlaywrightFramework.Driver.Config;

namespace PlaywrightFramework;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task Test1()
    {
        TestSettings testSettings = new TestSettings
        {
            Channel = "msedge",
            Headless = false,
            DriverType = DriverType.Edge,
        };
        
        PlaywrightDriver driver = new PlaywrightDriver();
        var page = await driver.InitializePlaywrightAsync(testSettings);
        
        //await page.ClickAsync("football");

    }
}