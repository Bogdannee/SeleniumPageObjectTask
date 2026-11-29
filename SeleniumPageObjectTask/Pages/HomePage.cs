using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class HomePage : BasePage
    {
        public const string Path = "";   // главная = baseUrl
        private static readonly By CareersLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Careers']");

        // ПРОВЕРИТЬ: по аналогии с Careers, текст пункта меню 'Insights'
        private static readonly By InsightsLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Insights']");

        // ПРОВЕРИТЬ: ссылка в футере
        private static readonly By CodeOfConductLink = By.XPath(
            "//footer//a[contains(normalize-space(), 'Code of Ethical Conduct')]");

        public HomePage(IWebDriver driver) : base(driver) { }

        public HomePage Open()
        {
            Navigate(Path);
            return this;
        }

        public CareersPage GoToCareers()
        {
            WaitVisible(CareersLink).Click();
            return new CareersPage(Driver);
        }

        public InsightsPage GoToInsights()
        {
            WaitVisible(InsightsLink).Click();
            return new InsightsPage(Driver);
        }

        // Задание #3, шаги 2-3: прокрутка до футера и клик по ссылке
        public HomePage DownloadCodeOfConduct()
        {
            var link = Wait.Until(d => d.FindElement(CodeOfConductLink));
            ScrollTo(link);
            Wait.Until(d => link.Displayed && link.Enabled);
            link.Click();
            return this;
        }
    }
}