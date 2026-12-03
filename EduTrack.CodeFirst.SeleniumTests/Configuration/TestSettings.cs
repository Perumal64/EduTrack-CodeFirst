
using System;

namespace EduTrack.CodeFirst.SeleniumTests.Configuration;

public static class TestSettings
{
    public static string BaseUrl =>
        (Environment.GetEnvironmentVariable("EDUTRACK_URL")
        ?? "https://localhost:7162/edutrack/")
        .TrimEnd('/') + "/";

    public static string TeacherEmail =>
        Environment.GetEnvironmentVariable(
            "EDUTRACK_TEACHER_EMAIL")
        ?? "teacher@example.com";

    public static string TeacherPassword =>
        Environment.GetEnvironmentVariable(
            "EDUTRACK_TEACHER_PASSWORD")
        ?? "DemoTeacher@123";

    public static string StudentEmail =>
        Environment.GetEnvironmentVariable(
            "EDUTRACK_STUDENT_EMAIL")
        ?? "student@example.com";

    public static string StudentPassword =>
        Environment.GetEnvironmentVariable(
            "EDUTRACK_STUDENT_PASSWORD")
        ?? "DemoStudent@123";

    public static TimeSpan Timeout =>
        TimeSpan.FromSeconds(25);
}
