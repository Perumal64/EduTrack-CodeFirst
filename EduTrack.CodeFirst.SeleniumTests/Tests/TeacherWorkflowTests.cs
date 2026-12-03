
using EduTrack.CodeFirst.SeleniumTests.Configuration;
using EduTrack.CodeFirst.SeleniumTests.Pages;
using Xunit;

namespace EduTrack.CodeFirst.SeleniumTests.Tests;

public sealed class TeacherWorkflowTests
    : SeleniumTestBase
{
    [Fact]
    public void E2E04_TeacherCourseAndResourceCrud()
    {
        Run(() =>
        {
            // =====================================
            // 1. LOGIN AS TEACHER
            // =====================================

            var login =
                new LoginPage(Driver);

            login.Open();

            login.Login(
                TestSettings.TeacherEmail,
                TestSettings.TeacherPassword);

            // =====================================
            // 2. GENERATE UNIQUE TEST DATA
            // =====================================

            string course =
                Unique("Selenium Course");

            string renamedCourse =
                course + " Updated";

            string resource =
                Unique("Selenium Resource");

            string renamedResource =
                resource + " Updated";

            // =====================================
            // 3. OPEN COURSES
            // =====================================

            var courses =
                new CoursesPage(Driver);

            courses.Open();

            // =====================================
            // 4. CREATE COURSE
            // =====================================

            courses.CreateCourse(course);

            Assert.True(
                courses.HasCard(course));

            // =====================================
            // 5. UPDATE COURSE
            // =====================================

            courses.RenameCourse(
                course,
                renamedCourse);

            Assert.True(
                courses.HasCard(renamedCourse));

            // =====================================
            // 6. OPEN RESOURCES
            // =====================================

            var resources =
                new CoursesPage(
                    Driver,
                    "resource");

            resources.Open();

            // =====================================
            // 7. CREATE RESOURCE
            // =====================================

            resources.CreateResource(
                resource,
                renamedCourse);

            Assert.True(
                resources.HasCard(resource));

            // =====================================
            // 8. UPDATE RESOURCE
            // =====================================

            resources.RenameResource(
                resource,
                renamedResource);

            Assert.Equal(
                "https://react.dev/learn",
                resources.ResourceLink(
                    renamedResource));

            // =====================================
            // 9. DELETE RESOURCE
            // =====================================

            resources.Delete(renamedResource);

            Assert.False(
                resources.HasCard(
                    renamedResource));

            // =====================================
            // 10. DELETE COURSE
            // =====================================

            courses.Open();

            courses.Delete(renamedCourse);

            Assert.False(
                courses.HasCard(
                    renamedCourse));
        });
    }
}
