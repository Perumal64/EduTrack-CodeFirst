
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduTrack.CodeFirst.SeleniumTests.Drivers;

public static class WebDriverFactory
{
    public static IWebDriver Create()
    {
        var options = new ChromeOptions();

        // Configure browser window size
        options.AddArgument("--window-size=1440,1000");

        // Configure browser language
        options.AddArgument("--lang=en-US");

        // Accept local development HTTPS certificate
        options.AcceptInsecureCertificates = true;

        // Optional headless execution
        if (Environment.GetEnvironmentVariable(
            "EDUTRACK_HEADLESS") == "1")
        {
            options.AddArgument("--headless=new");
        }

        var driver = new ChromeDriver(options);

        driver.Manage().Timeouts().ImplicitWait =
            TimeSpan.Zero;

        driver.Manage().Timeouts().PageLoad =
            TimeSpan.FromSeconds(45);

        return driver;
    }
}
