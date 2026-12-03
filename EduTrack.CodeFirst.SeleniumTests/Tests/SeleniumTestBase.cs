
using System;
using System.IO;
using OpenQA.Selenium;
using EduTrack.CodeFirst.SeleniumTests.Drivers;
using Xunit;

[assembly: CollectionBehavior(
    DisableTestParallelization = true)]

namespace EduTrack.CodeFirst.SeleniumTests.Tests;

public abstract class SeleniumTestBase : IDisposable
{
    // Create browser for each test

    protected IWebDriver Driver { get; } =
        WebDriverFactory.Create();

    // Generate unique test data

    protected static string Unique(string prefix)
    {
        return prefix + " " +
            Guid.NewGuid().ToString("N")[..10];
    }

    // Execute test and capture failure screenshot

    protected void Run(
        Action test,
        [System.Runtime.CompilerServices.CallerMemberName]
        string name = "test")
    {
        try
        {
            test();
        }
        catch
        {
            try
            {
                var folder = Path.Combine(
                    AppContext.BaseDirectory,
                    "SeleniumScreenshots");

                Directory.CreateDirectory(folder);

                string fileName =
                    name + "-" +
                    DateTime.UtcNow.ToString(
                        "yyyyMMdd-HHmmss") +
                    ".png";

                var screenshot =
                    ((ITakesScreenshot)Driver)
                    .GetScreenshot();

                screenshot.SaveAsFile(
                    Path.Combine(folder, fileName));
            }
            catch
            {
                // Do not hide original test failure
            }

            throw;
        }
    }

    // Close browser after each test

    public void Dispose()
    {
        try
        {
            Driver.Quit();
        }
        finally
        {
            Driver.Dispose();
        }
    }
}
