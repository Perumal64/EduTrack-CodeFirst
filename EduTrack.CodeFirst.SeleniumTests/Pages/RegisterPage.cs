
using OpenQA.Selenium;

namespace EduTrack.CodeFirst.SeleniumTests.Pages;

public sealed class RegisterPage : BasePage
{
    public RegisterPage(IWebDriver driver)
        : base(driver)
    {
    }

    public void Register(
        string name,
        string role,
        string email,
        string password)
    {
        // Navigate to registration page

        Navigate("register");

        RouteIs("register");

        // Enter name

        Fill(By.Name("name"), name);

        // Enter date of birth using JavaScript
        // to avoid regional date format problems

        var date = Visible(
            By.Name("dateOfBirth"));

        ((IJavaScriptExecutor)Driver)
            .ExecuteScript(@"
                const input = arguments[0];

                Object.getOwnPropertyDescriptor(
                    HTMLInputElement.prototype,
                    'value'
                ).set.call(input, '1998-06-15');

                input.dispatchEvent(
                    new Event('input', {
                        bubbles: true
                    })
                );

                input.dispatchEvent(
                    new Event('change', {
                        bubbles: true
                    })
                );
            ", date);

        // Select Teacher or Student

        Select(By.Name("designation"), role);

        // Enter email

        Fill(By.Name("email"), email);

        // Enter password

        Fill(By.Name("password"), password);

        // Submit registration

        Click(Button("Create account"));

        // Verify redirection to Login

        RouteIs("login");

        new LoginPage(Driver).EnsureLoaded();
    }
}
