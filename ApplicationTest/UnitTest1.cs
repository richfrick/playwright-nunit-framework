using PlaywrightFramework.Driver;
using PlaywrightFramework.Driver.Config;

namespace PlaywrightFramework;

public class Tests
{
    private PlaywrightDriver _driver;
    private PlaywrightDriverInitializer _playwrightDriverInitializer;
    
    [SetUp]
    public async Task Setup()
    {
        TestSettings testSettings = new TestSettings
        {
            Headless = false,
            SlowMo = 0f,
            DriverType = DriverType.Chrome,
        };

        _playwrightDriverInitializer = new PlaywrightDriverInitializer();
        _driver = new PlaywrightDriver(testSettings, _playwrightDriverInitializer);
       
    }

    [Test]
    public async Task Test1()
    {
        var page = await _driver.Page;
        await page.GotoAsync("http://localhost:5173/");
        await page.Locator("[href=\"/articles?topic=football\"]").ClickAsync();
    }
    
    [Test]
    public async Task Test2()
    {
        var page = await _driver.Page;
        await page.GotoAsync("http://localhost:5173/");
        await page.Locator("[href=\"/articles?topic=cooking\"]").ClickAsync();
    }

    [TearDown]
    public async Task Teardown()
    {
        var browser = await _driver.Browser;
        await browser.CloseAsync();
        await browser.DisposeAsync();


    }
}