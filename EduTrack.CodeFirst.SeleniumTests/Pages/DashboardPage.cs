
using System.Linq;
using OpenQA.Selenium;

namespace EduTrack.CodeFirst.SeleniumTests.Pages;

public sealed class DashboardPage : BasePage
{
    public DashboardPage(IWebDriver driver)
        : base(driver)
    {
    }

    // Retrieve Teacher or Student portal text

    public string Portal =>
        Visible(
            By.CssSelector(".hero-tag")).Text;

    // Retrieve welcome message

    public string Welcome =>
        Visible(
            By.CssSelector(".hero h2")).Text;

    // Wait for statistics to load

    public void WaitForStatistics()
    {
        Visible(
            By.CssSelector(".stats .stat strong"));
    }

    // Retrieve dashboard metric labels

    public string[] Metrics()
    {
        WaitForStatistics();

        return Driver.FindElements(
                By.CssSelector(".stats .stat p"))
            .Select(e => e.Text)
            .ToArray();
    }

    // Perform Logout

    public void Logout()
    {
        Click(By.CssSelector("button.logout"));

        new LoginPage(Driver).EnsureLoaded();
    }

    // Attempt to open protected page

    public void OpenProtectedCourses()
    {
        Navigate("courses");
    }
}
