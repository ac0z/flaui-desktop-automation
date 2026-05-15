using FlaUI.Core.AutomationElements;
using FlaUI.Desktop.Tests.Config;
using System.Drawing;
using System.Drawing.Imaging;

namespace FlaUI.Desktop.Tests.Utils;

/// <summary>
/// Screenshot capture utility. Captures the bounding rectangle of a UI element
/// or the full screen and saves to the configured reports directory.
/// </summary>
public static class ScreenshotHelper
{
    /// <summary>
    /// Captures a screenshot of the given window and saves it with the test name as filename.
    /// Returns the full path to the saved file.
    /// </summary>
    public static string Capture(AutomationElement element, string testName)
    {
        Directory.CreateDirectory(TestConfig.ScreenshotDir);

        var safeFileName = SanitizeName(testName) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        var fullPath = Path.Combine(TestConfig.ScreenshotDir, safeFileName);

        try
        {
            var bounds = element.BoundingRectangle;

            using var bitmap = new Bitmap(
                (int)bounds.Width,
                (int)bounds.Height,
                PixelFormat.Format32bppArgb);

            using var graphics = Graphics.FromImage(bitmap);
            graphics.CopyFromScreen(
                new Point((int)bounds.X, (int)bounds.Y),
                Point.Empty,
                new Size((int)bounds.Width, (int)bounds.Height));

            bitmap.Save(fullPath, ImageFormat.Png);
        }
        catch (Exception ex)
        {
            // Fall back to full-screen capture if element bounds are not available
            CaptureFullScreen(fullPath);
            Console.WriteLine($"[ScreenshotHelper] Element capture failed ({ex.Message}), used full-screen fallback.");
        }

        return fullPath;
    }

    private static void CaptureFullScreen(string path)
    {
        var bounds = System.Windows.Forms.Screen.PrimaryScreen?.Bounds
            ?? new Rectangle(0, 0, 1920, 1080);

        using var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
        bitmap.Save(path, ImageFormat.Png);
    }

    private static string SanitizeName(string name)
        => string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
}
