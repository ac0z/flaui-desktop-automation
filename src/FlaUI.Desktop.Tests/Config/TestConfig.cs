namespace FlaUI.Desktop.Tests.Config;

/// <summary>
/// Framework configuration. Values are read from environment variables
/// with safe fallbacks for local development.
/// </summary>
public static class TestConfig
{
    /// <summary>Full path to the application under test.</summary>
    public static string AppPath =>
        Environment.GetEnvironmentVariable("APP_PATH")
        ?? throw new InvalidOperationException(
            "APP_PATH environment variable is not set. "
            + "Set it to the full path of the application executable.");

    /// <summary>Working directory for the application process. Defaults to app directory.</summary>
    public static string? AppWorkingDirectory =>
        Environment.GetEnvironmentVariable("APP_WORKING_DIR");

    /// <summary>How long to wait for UI elements before failing (milliseconds).</summary>
    public static int DefaultTimeoutMs =>
        int.TryParse(Environment.GetEnvironmentVariable("DEFAULT_TIMEOUT_MS"), out var t)
            ? t
            : 10_000;

    /// <summary>Additional wait after application launch (milliseconds).</summary>
    public static int LaunchWaitMs =>
        int.TryParse(Environment.GetEnvironmentVariable("LAUNCH_WAIT_MS"), out var t)
            ? t
            : 2_000;

    /// <summary>Number of retry attempts for flaky element interactions.</summary>
    public static int RetryAttempts =>
        int.TryParse(Environment.GetEnvironmentVariable("RETRY_ATTEMPTS"), out var r)
            ? r
            : 3;

    /// <summary>Delay between retry attempts (milliseconds).</summary>
    public static int RetryDelayMs =>
        int.TryParse(Environment.GetEnvironmentVariable("RETRY_DELAY_MS"), out var d)
            ? d
            : 500;

    /// <summary>Directory where screenshots are saved on failure.</summary>
    public static string ScreenshotDir =>
        Environment.GetEnvironmentVariable("SCREENSHOT_DIR")
        ?? Path.Combine(AppContext.BaseDirectory, "reports", "screenshots");

    /// <summary>Whether to capture screenshots on every test failure.</summary>
    public static bool ScreenshotOnFailure =>
        !bool.TryParse(Environment.GetEnvironmentVariable("SCREENSHOT_ON_FAILURE"), out var s)
        || s;
}
