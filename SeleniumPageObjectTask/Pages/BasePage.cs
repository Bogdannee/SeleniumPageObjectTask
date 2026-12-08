using OpenQA.Selenium;
using SeleniumWebDriverTask.Components;
using SeleniumWebDriverTask.Core;

namespace SeleniumWebDriverTask.Pages
{
    public abstract class BasePage : UiObject
    {
        public CookieBanner Cookies { get; }
        public Header Header { get; }
        public Footer Footer { get; }

        protected BasePage(IWebDriver driver) : base(driver)
        {
            Cookies = new CookieBanner(driver);
            Header = new Header(driver);
            Footer = new Footer(driver);
        }

        protected void Navigate(string path)
        {
            Driver.Url = new Uri(new Uri(TestSettings.BaseUrl), path).ToString();
        }
    }
}