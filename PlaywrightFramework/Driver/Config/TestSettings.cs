namespace PlaywrightFramework.Driver.Config;

public class TestSettings
{
    public string Channel { get; set; }
    public bool Headless { get; set; }
    public DriverType DriverType { get; set; }
}

public enum DriverType
{
    Chromium,
    Firefox,
    Edge,
    Chrome,
    WebKit
}