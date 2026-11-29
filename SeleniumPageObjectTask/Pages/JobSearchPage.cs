using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace SeleniumWebDriverTask.Pages
{
    public class JobSearchPage : BasePage
    {
        public const string Path = "careers/job-listings";

        private static readonly By LocationInput =
            By.CssSelector("div[data-testid='country-dropdown'] input.dropdown__input");
        private static readonly By KeywordInput = By.XPath("//input[@data-testid='search-input']");
        private static readonly By RemoteLabel = By.XPath(
            "//div[not(@data-testid = 'mobile-filter-item')]/fieldset[@aria-labelledby='Workplace type-filter-title']//label[contains(@for, 'checkbox-vacancy_type-Remote')]");
        private static readonly By SearchButton = By.Name("submit_search_box_button");
        private static readonly By LastJobLink = By.CssSelector(
            "div[class^='JobCard_panel_']:last-child a[data-testid='job-card-link']");

        public JobSearchPage(IWebDriver driver) : base(driver) { }

        public JobSearchPage Open()
        {
            Navigate(Path);
            return this;
        }

        public JobSearchPage SelectLocation(string location)
        {
            var input = Wait.Until(d => d.FindElement(LocationInput));

            // Ставим поле в центр экрана: иначе при открытии меню страница прокручивается,
            // и react-select сразу закрывает меню (подтверждено логом событий)
            Js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", input);

            input.SendKeys(location);

            var option = Wait.Until(d => d.FindElement(
                By.XPath($"//div[@role='listbox']//div[contains(., '{location}')]")));
            option.Click();
            return this;
        }

        public JobSearchPage SelectRemote()
        {
            WaitVisible(RemoteLabel).Click();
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

        public bool IsLastJobDisplayed() => WaitVisible(LastJobLink).Displayed;

        // Прокрутка колесом мыши через Actions API
        public JobSearchPage ScrollToLastJob()
        {
            ScrollTo(WaitVisible(LastJobLink));
            return this;
        }

        public JobDetailsPage OpenLastJob()
        {
            // Элемент ищем заново: после прокрутки список мог подгрузиться
            var lastJob = WaitVisible(LastJobLink);
            new Actions(Driver).MoveToElement(lastJob).Click().Perform();
            return new JobDetailsPage(Driver);
        }
    }
}