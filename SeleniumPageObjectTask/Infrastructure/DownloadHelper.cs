using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriverTask.Infrastructure
{
    public static class DownloadHelper
    {
        private static readonly string[] TempExtensions = { ".crdownload", ".part", ".tmp" };


        public static bool WaitForFile(string downloadDir, string fileName)
        {
            var wait = new DefaultWait<string>(downloadDir)
            {
                Timeout = TestSettings.DownloadWait,
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };

            try
            {
                wait.Until(dir => File.Exists(Path.Combine(dir, fileName)) && !HasTempFiles(dir));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public static string SaveCopy(string downloadDir, string fileName, string targetDir)
        {
            Directory.CreateDirectory(targetDir);
            var target = Path.Combine(targetDir, fileName);
            File.Copy(Path.Combine(downloadDir, fileName), target, overwrite: true);
            return target;
        }

        public static string ListFiles(string downloadDir) =>
            Directory.Exists(downloadDir)
                ? string.Join(", ", Directory.GetFiles(downloadDir).Select(Path.GetFileName))
                : "(folder doesn't exist)";

        private static bool HasTempFiles(string dir) =>
            Directory.GetFiles(dir).Any(f =>
                TempExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase));
    }
}