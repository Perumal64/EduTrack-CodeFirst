
using EduTrack.CodeFirst.SeleniumTests.Configuration;
using EduTrack.CodeFirst.SeleniumTests.Pages;
using OpenQA.Selenium;
using Xunit;

namespace EduTrack.CodeFirst.SeleniumTests.Tests;

public sealed class StudentWorkflowTests
    : SeleniumTestBase
{
    [Fact]
    public void E2E05_StudentReadOnlyAccess()
    {
        Run(() =>
        {
            // =====================================
            // 1. LOGIN AS STUDENT
            // =====================================

            var login =
                new LoginPage(Driver);

            login.Open();

            login.Login(
                TestSettings.StudentEmail,
                TestSettings.StudentPassword);

            // =====================================
            // 2. VERIFY STUDENT DASHBOARD
            // =====================================

            var dashboard =
                new DashboardPage(Driver);

            Assert.Equal(
                "STUDENT PORTAL",
                dashboard.Portal);

            Assert.DoesNotContain(
                "Total users",
                dashboard.Metrics());

            // =====================================
            // 3. VERIFY COURSE READ-ONLY ACCESS
            // =====================================

            var courses =
                new CoursesPage(Driver);

            courses.Open();

            Assert.True(
                courses.CardCount > 0,
                "Create at least one demonstration course as Teacher before running this test.");

            Assert.False(
                courses.HasMutationControls());

            // =====================================
            // 4. VERIFY RESOURCE READ-ONLY ACCESS
            // =====================================

            var resources =
                new CoursesPage(
                    Driver,
                    "resource");

            resources.Open();

            Assert.True(
                resources.CardCount > 0,
                "Create at least one demonstration resource before running this test.");

            Assert.False(
                resources.HasMutationControls());

            // =====================================
            // 5. VERIFY RESOURCE LINK AVAILABLE
            // =====================================

            Assert.NotEmpty(
                Driver.FindElements(
                    By.CssSelector(
                        ".catalog-card a[href^='http']")));

            // =====================================
            // 6. VERIFY BACKEND AUTHORIZATION
            // =====================================

            var status =
                ((IJavaScriptExecutor)Driver)
                .ExecuteAsyncScript(@"

                    const done =
                        arguments[arguments.length - 1];

                    const session =
                        JSON.parse(
                            sessionStorage.getItem(
                                'edutrack-codefirst-session'
                            )
                        );

                    fetch('/api/Courses', {

                        method: 'POST',

                        headers: {
                            'Authorization':
                                'Bearer ' + session.token,

                            'Content-Type':
                                'application/json'
                        },

                        body: JSON.stringify({
                            courseName: '',
                            description: '',
                            categoryId: 0
                        })

                    })
                    .then(r => done(r.status))
                    .catch(() => done(0));

                ");

            // Student should receive 403 Forbidden

            Assert.Equal(
                403,
                System.Convert.ToInt32(status));
        });
    }
}
