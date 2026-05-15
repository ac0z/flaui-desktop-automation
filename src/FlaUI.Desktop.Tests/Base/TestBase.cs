using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Desktop.Tests.Config;
using FlaUI.Desktop.Tests.Utils;
using FlaUI.UIA3;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Serilog;
using System.Diagnostics;

namespace FlaUI.Desktop.Tests.Base;

/// <summary>
/// Base test class. All test classes inherit from this.
///
/// Responsibilities:
/// - Launch and close the application under test per test
/// - Initialize FlaUI automation and UIA3 backend
/// - Capture screenshots on failure
/// - Provide a shared logger instance
/// - Expose the Application and AutomationBase to subclasses
/// </summary>
[TestFixture]
public abstract class TestBase
{
    protected Application App { get; private set; } = null!;
    protected UIA3Automation Automation { get; private set; } = null!;
    protected Window MainWindow { get; private set; } = null!;
    protected ILogger Logger { get; private set; } = null!;

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(TestConfig.ScreenshotDir, "..", "logs", "test-.log"),
                rollingInterval: RollingInterval.Day,
                outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }

    [SetUp]
    public void Setup()
    {
        Logger = Log.ForContext(GetType());
        Logger.Information("Starting test: {TestName}", TestContext.CurrentContext.Test.FullName);

        Automation = new UIA3Automation();

        App = Application.Launch(new ProcessStartInfo
        {
            FileName = TestConfig.AppPath,
            WorkingDirectory = TestConfig.AppWorkingDirectory
                               ?? Path.GetDirectoryName(TestConfig.AppPath)
                               ?? string.Empty,
            UseShellExecute = true,
        });

        Thread.Sleep(TestConfig.LaunchWaitMs);

        MainWindow = App.GetMainWindow(Automation, TimeSpan.FromMilliseconds(TestConfig.DefaultTimeoutMs));

        if (MainWindow is null)
        {
            throw new InvalidOperationException(
                $"Could not find the main window of '{TestConfig.AppPath}' "
                + $"within {TestConfig.DefaultTimeoutMs}ms.");
        }

        Logger.Information("Application launched. Main window title: '{Title}'", MainWindow.Title);
    }

    [TearDown]
    public void TearDown()
    {
        var result = TestContext.CurrentContext.Result.Outcome;

        if (result.Status == TestStatus.Failed && TestConfig.ScreenshotOnFailure)
        {
            try
            {
                var screenshotPath = ScreenshotHelper.Capture(
                    MainWindow,
                    TestContext.CurrentContext.Test.Name);

                Logger.Warning("Test failed. Screenshot saved: {Path}", screenshotPath);
                TestContext.AddTestAttachment(screenshotPath, "Screenshot on failure");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to capture screenshot");
            }
        }

        Logger.Information(
            "Test finished: {TestName} — {Status}",
            TestContext.CurrentContext.Test.FullName,
            result.Status);

        try
        {
            App?.Close();
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "Error closing application");
        }
        finally
        {
            App?.Dispose();
            Automation?.Dispose();
        }
    }

    [OneTimeTearDown]
    public void GlobalTeardown()
    {
        Log.CloseAndFlush();
    }
}
