
using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using EduTrack.CodeFirst.SeleniumTests.Configuration;

namespace EduTrack.CodeFirst.SeleniumTests.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }

    protected WebDriverWait Wait { get; }

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;

        Wait = new WebDriverWait(
            driver,
            TestSettings.Timeout);

        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException));
    }

    // =====================================
    // WAIT FOR VISIBLE ELEMENT
    // =====================================

    protected IWebElement Visible(By by)
    {
        return Wait.Until(d =>
            d.FindElements(by)
             .FirstOrDefault(e => e.Displayed))!;
    }

    // =====================================
    // CLICK ELEMENT
    // =====================================

    protected void Click(By by)
    {
        Wait.Until(d =>
        {
            var element = d.FindElements(by)
                .FirstOrDefault(x =>
                    x.Displayed && x.Enabled);

            if (element == null)
            {
                return false;
            }

            try
            {
                element.Click();

                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
        });
    }

    // =====================================
    // FILL INPUT FIELD
    // =====================================

    protected void Fill(By by, string value)
    {
        var element = Visible(by);

        element.Clear();

        element.SendKeys(value);
    }

    // =====================================
    // SELECT DROPDOWN OPTION
    // =====================================

    protected void Select(By by, string text)
    {
        Wait.Until(d =>
        {
            var element = d.FindElements(by)
                .FirstOrDefault(e =>
                    e.Displayed && e.Enabled);

            if (element == null)
            {
                return false;
            }

            var select = new SelectElement(element);

            if (!select.Options.Any(o => o.Text == text))
            {
                return false;
            }

            select.SelectByText(text);

            return true;
        });
    }

    // =====================================
    // LOCATE BUTTON BY TEXT
    // =====================================

    protected static By Button(string text)
    {
        return By.XPath(
            $"//button[normalize-space(.)='{text}']");
    }

    // =====================================
    // NAVIGATE TO PAGE
    // =====================================

    protected void Navigate(string route)
    {
        Driver.Navigate().GoToUrl(
            TestSettings.BaseUrl + "#/" + route);
    }

    // =====================================
    // VERIFY CURRENT ROUTE
    // =====================================

    protected void RouteIs(string route)
    {
        Wait.Until(d =>
            d.Url.EndsWith(
                "#/" + route,
                StringComparison.OrdinalIgnoreCase));
    }

    // =====================================
    // WAIT FOR ELEMENT DISAPPEARANCE
    // =====================================

    protected void Gone(By by)
    {
        Wait.Until(d =>
            !d.FindElements(by)
              .Any(e => e.Displayed));
    }

    // =====================================
    // SIDEBAR NAVIGATION
    // =====================================

    public void OpenNav(string route)
    {
        Click(By.CssSelector(
            $"nav a[href$='#/{route}']"));
    }
}
