
using OpenQA.Selenium;

namespace EduTrack.CodeFirst.SeleniumTests.Pages;

public sealed class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver)
        : base(driver)
    {
    }

    // Open Login page

    public void Open()
    {
        Navigate("login");

        EnsureLoaded();
    }

    // Verify Login page has loaded

    public void EnsureLoaded()
    {
        RouteIs("login");

        Visible(By.CssSelector(
            "input[name='email']"));

        Visible(By.CssSelector(
            "input[name='password']"));
    }

    // Perform Login

    public void Login(
        string email,
        string password)
    {
        EnsureLoaded();

        Fill(By.Name("email"), email);

        Fill(By.Name("password"), password);

        Click(Button("Sign in"));

        RouteIs("dashboard");

        Visible(By.CssSelector(".hero-tag"));
    }
}
