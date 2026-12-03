
using System.Linq;
using EduTrack.CodeFirst.SeleniumTests.Configuration;
using EduTrack.CodeFirst.SeleniumTests.Pages;
using OpenQA.Selenium;
using Xunit;

namespace EduTrack.CodeFirst.SeleniumTests.Tests;

public sealed class AuthenticationTests
    : SeleniumTestBase
{
    // =====================================
    // TEST 1 - REGISTER TEACHER
    // =====================================

    [Fact]
    public void E2E01_RegisterTeacher()
    {
        Run(() =>
        {
            RegisterAndLogin("Teacher");
        });
    }

    // =====================================
    // TEST 2 - REGISTER STUDENT
    // =====================================

    [Fact]
    public void E2E02_RegisterStudent()
    {
        Run(() =>
        {
            RegisterAndLogin("Student");
        });
    }

    // Common registration and login workflow

    private void RegisterAndLogin(string role)
    {
        string name =
            Unique("Selenium " + role);

        string email =
            System.Guid.NewGuid().ToString("N") +
            "@example.com";

        const string password =
            "E2eDemo@12345";

        // Register new user

        var register =
            new RegisterPage(Driver);

        register.Register(
            name,
            role,
            email,
            password);

        // Login with newly created account

        var login =
            new LoginPage(Driver);

        login.Login(email, password);

        // Verify correct dashboard

        var dashboard =
            new DashboardPage(Driver);

        Assert.Equal(
            role.ToUpperInvariant() + " PORTAL",
            dashboard.Portal);

        dashboard.WaitForStatistics();

        // Verify profile information

        dashboard.OpenNav("profile");

        var wait =
            new OpenQA.Selenium.Support.UI.WebDriverWait(
                Driver,
                TestSettings.Timeout);

        Assert.True(
            wait.Until(d =>
                d.FindElements(
                    By.CssSelector(".profile dd"))
                .Any(e => e.Text == email)));
    }

    // =====================================
    // TEST 3 - TEACHER LOGIN AND DASHBOARD
    // =====================================

    [Fact]
    public void E2E03_TeacherLoginAndDashboard()
    {
        Run(() =>
        {
            var login =
                new LoginPage(Driver);

            login.Open();

            login.Login(
                TestSettings.TeacherEmail,
                TestSettings.TeacherPassword);

            var dashboard =
                new DashboardPage(Driver);

            Assert.Equal(
                "TEACHER PORTAL",
                dashboard.Portal);

            Assert.Contains(
                "Total users",
                dashboard.Metrics());

            Assert.Contains(
                "Students",
                dashboard.Metrics());

            Assert.Contains(
                "Teachers",
                dashboard.Metrics());
        });
    }

    // =====================================
    // TEST 6 - LOGOUT AND PROTECTED ROUTE
    // =====================================

    [Fact]
    public void E2E06_LogoutAndProtectedRoute()
    {
        Run(() =>
        {
            var login =
                new LoginPage(Driver);

            login.Open();

            login.Login(
                TestSettings.StudentEmail,
                TestSettings.StudentPassword);

            var dashboard =
                new DashboardPage(Driver);

            // Perform logout

            dashboard.Logout();

            // Verify session token removed

            Assert.Null(
                ((IJavaScriptExecutor)Driver)
                .ExecuteScript(
                    "return sessionStorage.getItem('edutrack-codefirst-session');"));

            // Attempt protected route access

            dashboard.OpenProtectedCourses();

            // User should return to Login

            login.EnsureLoaded();
        });
    }
}
