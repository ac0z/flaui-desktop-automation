using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Desktop.Tests.Config;
using Polly;
using Polly.Retry;

namespace FlaUI.Desktop.Tests.Pages;

/// <summary>
/// Base class for all desktop page/screen objects.
///
/// Provides:
/// - Retry-wrapped element interactions via Polly
/// - Typed element finders with meaningful error messages
/// - Common assertion helpers
/// </summary>
public abstract class BasePage
{
    protected Window Window { get; }
    protected ConditionFactory Cf { get; }

    private readonly RetryPolicy _retryPolicy;

    protected BasePage(Window window)
    {
        Window = window;
        Cf = new ConditionFactory(window.FrameworkAutomationElement.PatternFactory);

        _retryPolicy = Policy
            .Handle<Exception>(ex =>
                ex is FlaUI.Core.Exceptions.ElementNotFoundException
                || ex is InvalidOperationException
                || ex is TimeoutException)
            .WaitAndRetry(
                TestConfig.RetryAttempts,
                _ => TimeSpan.FromMilliseconds(TestConfig.RetryDelayMs));
    }

    // ------------------------------------------------------------------
    // Element finders
    // ------------------------------------------------------------------

    /// <summary>Find a single element by automation ID. Throws with a clear message if not found.</summary>
    protected AutomationElement FindByAutomationId(string automationId)
    {
        var element = Window.FindFirstDescendant(cf => cf.ByAutomationId(automationId));
        if (element is null)
            throw new InvalidOperationException(
                $"Element with AutomationId '{automationId}' not found in '{Window.Title}'.");
        return element;
    }

    /// <summary>Find a single element by name.</summary>
    protected AutomationElement FindByName(string name, ControlType? controlType = null)
    {
        var condition = controlType.HasValue
            ? Window.ConditionFactory.ByName(name).And(Window.ConditionFactory.ByControlType(controlType.Value))
            : Window.ConditionFactory.ByName(name);

        var element = Window.FindFirstDescendant(condition);
        if (element is null)
            throw new InvalidOperationException(
                $"Element with Name '{name}' not found in '{Window.Title}'.");
        return element;
    }

    /// <summary>Find all descendants matching a condition.</summary>
    protected AutomationElement[] FindAllByAutomationId(string automationId)
        => Window.FindAllDescendants(cf => cf.ByAutomationId(automationId));

    // ------------------------------------------------------------------
    // Retry-wrapped interactions
    // ------------------------------------------------------------------

    protected void Click(AutomationElement element)
        => _retryPolicy.Execute(() =>
        {
            element.WaitUntilEnabled(TimeSpan.FromMilliseconds(TestConfig.DefaultTimeoutMs));
            element.AsButton()?.Invoke();
        });

    protected void SetValue(AutomationElement element, string value)
        => _retryPolicy.Execute(() =>
        {
            element.WaitUntilEnabled(TimeSpan.FromMilliseconds(TestConfig.DefaultTimeoutMs));
            var valuePattern = element.Patterns.Value.Pattern;
            if (valuePattern is null)
                throw new InvalidOperationException(
                    $"Element '{element.AutomationId}' does not support the Value pattern.");
            valuePattern.SetValue(value);
        });

    protected string GetValue(AutomationElement element)
    {
        var valuePattern = element.Patterns.Value.Pattern;
        return valuePattern?.Value ?? string.Empty;
    }

    protected void SelectComboBoxItem(AutomationElement comboBox, string itemName)
        => _retryPolicy.Execute(() =>
        {
            var cb = comboBox.AsComboBox();
            cb.Expand();
            var item = cb.Items.FirstOrDefault(i => i.Text == itemName)
                ?? throw new InvalidOperationException(
                    $"ComboBox item '{itemName}' not found.");
            item.Select();
        });

    // ------------------------------------------------------------------
    // Assertions
    // ------------------------------------------------------------------

    protected void AssertVisible(AutomationElement element, string description = "")
    {
        if (!element.IsAvailable || element.IsOffscreen)
            throw new AssertionException(
                $"Expected element to be visible: {description ?? element.AutomationId}");
    }

    protected void AssertEnabled(AutomationElement element, string description = "")
    {
        if (!element.IsEnabled)
            throw new AssertionException(
                $"Expected element to be enabled: {description ?? element.AutomationId}");
    }

    protected void AssertText(AutomationElement element, string expected)
    {
        var actual = element.AsLabel()?.Text ?? GetValue(element);
        if (actual != expected)
            throw new AssertionException(
                $"Expected text '{expected}', got '{actual}' for element '{element.AutomationId}'.");
    }
}
