using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumWebDriverTask.Infrastructure
{
    public static class DriverFactory
    {
        public static IWebDriver Create(string browser, string downloadDir)
        {
            IWebDriver driver = browser.Trim().ToLowerInvariant() switch
            {
                "chrome" => new ChromeDriver(ChromeSettings(downloadDir)),
                "edge" => new EdgeDriver(EdgeSettings(downloadDir)),
                "firefox" => new FirefoxDriver(FirefoxSettings(downloadDir)),
                _ => throw new ArgumentException(
                    $"Unsupported browser '{browser}'. Use Chrome, Edge or Firefox.")
            };

            try
            {
                driver.Manage().Window.Maximize();
                driver.Manage().Timeouts().ImplicitWait = TestSettings.ImplicitWait;
            }
            catch
            {
                driver.Quit();
                throw;
            }

            return driver;
        }

        private static ChromeOptions ChromeSettings(string downloadDir)
        {
            var options = new ChromeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadDir);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            return options;
        }

        private static EdgeOptions EdgeSettings(string downloadDir)
        {
            var options = new EdgeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadDir);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            return options;
        }

        private static FirefoxOptions FirefoxSettings(string downloadDir)
        {
            var options = new FirefoxOptions();
            options.SetPreference("browser.download.folderList", 2);
            options.SetPreference("browser.download.dir", downloadDir);
            options.SetPreference("browser.download.useDownloadDir", true);
            options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf");
            options.SetPreference("pdfjs.disabled", true);
            return options;
        }
    }
}