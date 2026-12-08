using OpenQA.Selenium;
using SeleniumWebDriverTask.Core;
using SeleniumWebDriverTask.Pages;

namespace SeleniumWebDriverTask.Components
{
    public class Header : UiObject
    {
        private static readonly By CareersLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Careers']");

        private static readonly By InsightsLink = By.XPath(
            "//ul[contains(@class, 'top-navigation__row')]//descendant::a[contains(@class, 'top-navigation__item-link') and text()='Insights']");

        public Header(IWebDriver driver) : base(driver) { }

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
    }
}