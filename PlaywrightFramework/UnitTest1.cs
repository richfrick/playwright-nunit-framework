using Microsoft.Playwright;
using PlaywrightFramework.Driver;
using PlaywrightFramework.Driver.Config;

namespace PlaywrightFramework;

public class Tests
{
    private PlaywrightDriver _driver;
    [SetUp]
    public async Task Setup()
    {
        TestSettings testSettings = new TestSettings
        {
            Channel = "msedge",
            Headless = false,
            DriverType = DriverType.Edge,
        };

        _driver = new PlaywrightDriver(testSettings);
    }

    [Test]
    public async Task Test1()
    {
        await _driver.Page.Result.Locator("[href=\"/articles?topic=football\"]").ClickAsync();
    }

    [TearDown]
    public void teardown()
    {
        
    }
}