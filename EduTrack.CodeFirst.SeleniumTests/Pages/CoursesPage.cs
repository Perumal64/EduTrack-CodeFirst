
using System;
using System.Linq;
using OpenQA.Selenium;

namespace EduTrack.CodeFirst.SeleniumTests.Pages;

public sealed class CoursesPage : BasePage
{
    private readonly string _kind;

    private string Plural =>
        _kind == "course"
            ? "courses"
            : "resources";

    private static readonly By Modal =
        By.CssSelector("dialog[open]");

    private static readonly By ResultCount =
        By.CssSelector(".result-count");

    public CoursesPage(
        IWebDriver driver,
        string kind = "course")
        : base(driver)
    {
        if (kind != "course" &&
            kind != "resource")
        {
            throw new ArgumentException(
                nameof(kind));
        }

        _kind = kind;
    }

    // =====================================
    // OPEN CATALOGUE PAGE
    // =====================================

    public void Open()
    {
        OpenNav(Plural);

        RouteIs(Plural);

        Visible(ResultCount);
    }

    // =====================================
    // LOCATE COURSE OR RESOURCE CARD
    // =====================================

    private static By Card(string name)
    {
        return By.XPath(
            $"//article[contains(concat(' ',normalize-space(@class),' '),' catalog-card ')][h2[normalize-space(.)='{name}']]");
    }

    // =====================================
    // CHECK CARD EXISTS
    // =====================================

    public bool HasCard(string name)
    {
        return Driver.FindElements(Card(name))
            .Any(e => e.Displayed);
    }

    public void WaitForCard(string name)
    {
        Visible(Card(name));
    }

    // =====================================
    // CREATE COURSE
    // =====================================

    public void CreateCourse(string name)
    {
        Click(Button("+ New course"));

        Fill(
            By.CssSelector(
                "dialog input[name='courseName']"),
            name);

        Fill(
            By.CssSelector(
                "dialog textarea[name='description']"),
            "Selenium automated course test.");

        Select(
            By.CssSelector(
                "dialog select[name='categoryId']"),
            "Programming");

        Save();

        WaitForCard(name);
    }

    // =====================================
    // UPDATE COURSE
    // =====================================

    public void RenameCourse(
        string oldName,
        string newName)
    {
        Click(By.CssSelector(
            $"button[aria-label='Edit {oldName}']"));

        Fill(
            By.CssSelector(
                "dialog input[name='courseName']"),
            newName);

        Save();

        WaitForCard(newName);

        Gone(Card(oldName));
    }

    // =====================================
    // CREATE RESOURCE
    // =====================================

    public void CreateResource(
        string title,
        string courseName)
    {
        Click(Button("+ New resource"));

        Select(
            By.CssSelector(
                "dialog select[name='courseId']"),
            courseName);

        Fill(
            By.CssSelector(
                "dialog input[name='title']"),
            title);

        Fill(
            By.CssSelector(
                "dialog input[name='resourceUrl']"),
            "https://react.dev/learn");

        Save();

        WaitForCard(title);
    }

    // =====================================
    // UPDATE RESOURCE
    // =====================================

    public void RenameResource(
        string oldTitle,
        string newTitle)
    {
        Click(By.CssSelector(
            $"button[aria-label='Edit {oldTitle}']"));

        Fill(
            By.CssSelector(
                "dialog input[name='title']"),
            newTitle);

        Save();

        WaitForCard(newTitle);

        Gone(Card(oldTitle));
    }

    // =====================================
    // SAVE MODAL FORM
    // =====================================

    private void Save()
    {
        Click(Button("Save " + _kind));

        Gone(Modal);
    }

    // =====================================
    // DELETE COURSE OR RESOURCE
    // =====================================

    public void Delete(string name)
    {
        Click(By.CssSelector(
            $"button[aria-label='Delete {name}']"));

        Click(Button("Confirm delete"));

        Gone(Modal);

        Gone(Card(name));

        Visible(ResultCount);
    }

    // =====================================
    // CHECK TEACHER CRUD BUTTONS
    // =====================================

    public bool HasMutationControls()
    {
        Visible(ResultCount);

        return Driver.FindElements(
            By.XPath(
                $"//button[normalize-space(.)='+ New {_kind}' or starts-with(@aria-label,'Edit ') or starts-with(@aria-label,'Delete ')]"))
            .Any(e => e.Displayed);
    }

    // =====================================
    // COUNT CATALOGUE CARDS
    // =====================================

    public int CardCount =>
        Driver.FindElements(
            By.CssSelector(".catalog-card")).Count;

    // =====================================
    // RETRIEVE RESOURCE URL
    // =====================================

    public string ResourceLink(string title)
    {
        return Visible(Card(title))
            .FindElement(
                By.CssSelector("a[href]"))
            .GetAttribute("href") ?? "";
    }
}
