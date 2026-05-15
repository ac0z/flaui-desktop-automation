using FlaUI.Core.AutomationElements;
using FlaUI.Desktop.Tests.Pages;

namespace FlaUI.Desktop.Tests.Pages;

/// <summary>
/// Page object for the application's main window.
///
/// Replace the AutomationId values with your application's actual
/// element identifiers. Use a tool like FlaUInspect or Accessibility Insights
/// to discover element automation IDs and control types.
///
/// Tool: https://github.com/FlaUI/FlaUInspect
/// </summary>
public class MainWindowPage : BasePage
{
    public MainWindowPage(Window window) : base(window) { }

    // ------------------------------------------------------------------
    // Locators — map to your app's actual AutomationIds
    // ------------------------------------------------------------------

    private AutomationElement MenuBar
        => FindByAutomationId("menuBar");

    private AutomationElement FileMenu
        => FindByName("File");

    private AutomationElement SearchTextBox
        => FindByAutomationId("searchInput");

    private AutomationElement SearchButton
        => FindByAutomationId("btnSearch");

    private AutomationElement ResultsGrid
        => FindByAutomationId("resultsDataGrid");

    private AutomationElement StatusBar
        => FindByAutomationId("statusBar");

    private AutomationElement StatusLabel
        => FindByAutomationId("lblStatus");

    // ------------------------------------------------------------------
    // Actions
    // ------------------------------------------------------------------

    public void OpenFileMenu()
    {
        Click(FileMenu);
    }

    public void Search(string query)
    {
        SetValue(SearchTextBox, query);
        Click(SearchButton);
    }

    public void ClearSearch()
    {
        SetValue(SearchTextBox, string.Empty);
    }

    public string GetStatusText()
        => GetValue(StatusLabel);

    public AutomationElement[] GetGridRows()
        => FindAllByAutomationId("dataGridRow");

    // ------------------------------------------------------------------
    // Assertions
    // ------------------------------------------------------------------

    public void AssertWindowLoaded()
    {
        AssertVisible(MenuBar, "Menu bar");
        AssertVisible(SearchTextBox, "Search input");
        AssertVisible(StatusBar, "Status bar");
    }

    public void AssertResultsDisplayed()
    {
        var rows = GetGridRows();
        if (rows.Length == 0)
            throw new AssertionException("Expected search results to be displayed, but results grid is empty.");
    }

    public void AssertStatusText(string expected)
        => AssertText(StatusLabel, expected);
}
