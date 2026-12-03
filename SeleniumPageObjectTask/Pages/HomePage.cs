using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class HomePage : BasePage
    {
        public const string Path = "";
        private static readonly By CareersLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Careers']");

        private static readonly By InsightsLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Insights']");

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