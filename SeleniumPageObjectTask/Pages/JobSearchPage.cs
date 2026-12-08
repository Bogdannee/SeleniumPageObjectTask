using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumWebDriverTask.Components;

namespace SeleniumWebDriverTask.Pages
{
    public class JobSearchPage : BasePage
    {
        public const string Path = "https://careers.epam.com/en/jobs";
        private const string PathSuffix = "/jobs";
        private static readonly By KeywordInput = By.XPath("//input[@data-testid='search-input']");
        private static readonly By RemoteLabel = By.XPath(
            "//div[not(@data-testid = 'mobile-filter-item')]/fieldset[@aria-labelledby='Workplace type-filter-title']//label[contains(@for, 'checkbox-vacancy_type-Remote')]");
        private static readonly By SearchButton = By.Name("submit_search_box_button");
        private static readonly By LastJobLink = By.CssSelector(
            "div[class^='JobCard_panel_']:last-child a[data-testid='job-card-link']");

        public LocationDropdown Location { get; }

        public JobSearchPage(IWebDriver driver) : base(driver)
        {
            Location = new LocationDropdown(driver);
        }

        public JobSearchPage Open()
        {
            Navigate(Path);
            return this;
        }

        public JobSearchPage SelectLocation(string location)
        {
            Location.Select(location);
            return this;
        }

        public JobSearchPage SelectRemote()
        {
            ClickWhenReady(RemoteLabel);
            return this;
        }

        public JobSearchPage EnterKeyword(string keyword)
        {
            WaitVisible(KeywordInput).SendKeys(keyword);
            return this;
        }

        public JobSearchPage ClearKeyword()
        {
            WaitVisible(KeywordInput).Clear();
            return this;
        }

        public string GetKeywordValue() =>
            WaitVisible(KeywordInput).GetAttribute("value");

        public JobSearchPage ClickSearch()
        {
            WaitVisible(SearchButton).Click();
            return this;
        }

        public bool IsLastJobDisplayed() => IsVisibleWithin(LastJobLink);

        public JobSearchPage ScrollToLastJob()
        {
            ScrollTo(WaitVisible(LastJobLink));
            return this;
        }

        public JobDetailsPage OpenLastJob()
        {
            var lastJob = WaitVisible(LastJobLink);
            new Actions(Driver).MoveToElement(lastJob).Click().Perform();
            return new JobDetailsPage(Driver);
        }

        public bool IsOpened()
        {
            try
            {
                Wait.Until(d => new Uri(d.Url).AbsolutePath
                    .TrimEnd('/')
                    .EndsWith(PathSuffix, StringComparison.OrdinalIgnoreCase));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }

            return IsVisibleWithin(KeywordInput);
        }
    }
}