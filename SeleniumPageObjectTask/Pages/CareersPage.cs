using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class CareersPage : BasePage
    {
        public const string Path = "careers";

        private static readonly By StartSearchButton =
            By.CssSelector("div.pinned-button div[data-gtm-category='job_search_redirect']");

        public CareersPage(IWebDriver driver) : base(driver) { }

        public CareersPage Open()
        {
            Navigate(Path);
            return this;
        }

        public JobSearchPage StartSearch()
        {
            WaitVisible(StartSearchButton).Click();
            return new JobSearchPage(Driver);
        }
    }
}