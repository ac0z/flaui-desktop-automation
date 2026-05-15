using FlaUI.Desktop.Tests.Base;
using FlaUI.Desktop.Tests.Pages;
using NUnit.Framework;

namespace FlaUI.Desktop.Tests.Tests;

/// <summary>
/// Tests covering main window behavior.
/// Demonstrates the test structure and naming conventions.
///
/// [Category("Smoke")] marks tests suitable for fast pre-release checks.
/// [Category("Regression")] marks tests for the full regression suite.
/// </summary>
[TestFixture]
[Category("MainWindow")]
public class MainWindowTests : TestBase
{
    private MainWindowPage _mainWindow = null!;

    [SetUp]
    public new void Setup()
    {
        base.Setup();
        _mainWindow = new MainWindowPage(MainWindow);
    }

    [Test]
    [Category("Smoke")]
    [Description("Verifies that the main window loads with all required UI elements visible.")]
    public void MainWindow_Load_AllRequiredElementsVisible()
    {
        _mainWindow.AssertWindowLoaded();
    }

    [Test]
    [Category("Smoke")]
    [Description("Verifies that a search returns results for a known valid query.")]
    public void Search_WithValidQuery_DisplaysResults()
    {
        _mainWindow.Search("test query");
        _mainWindow.AssertResultsDisplayed();
    }

    [Test]
    [Category("Regression")]
    [Description("Verifies that clearing the search input resets results.")]
    public void Search_AfterClear_ResultsReset()
    {
        _mainWindow.Search("test query");
        _mainWindow.AssertResultsDisplayed();

        _mainWindow.ClearSearch();
        _mainWindow.Search(string.Empty);

        // After clearing, results grid should be empty or show default state
        var rows = _mainWindow.GetGridRows();
        Assert.That(rows.Length, Is.EqualTo(0),
            "Expected empty results after clearing search.");
    }

    [Test]
    [Category("Regression")]
    [Description("Verifies that the status bar reflects the current application state.")]
    public void StatusBar_AfterSearch_ShowsResultCount()
    {
        _mainWindow.Search("test query");

        var status = _mainWindow.GetStatusText();
        Assert.That(status, Does.Contain("result"),
            $"Expected status bar to show result count, got: '{status}'");
    }
}
