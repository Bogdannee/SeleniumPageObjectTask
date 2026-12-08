using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Infrastructure
{
    public static class ScreenshotHelper
    {
        public static void Save(IWebDriver driver, string testName)
        {
            try
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(dir);

                var invalid = Path.GetInvalidFileNameChars();
                var safeName = string.Concat(testName.Select(c => invalid.Contains(c) ? '_' : c));

                var path = Path.Combine(dir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);

                TestContext.AddTestAttachment(path, "Screenshot on failure");
                TestContext.WriteLine($"URL in exception: {driver.Url}");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Cannot save screenshot: {ex.Message}");
            }
        }
    }
}