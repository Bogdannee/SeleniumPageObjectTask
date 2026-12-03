using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriverTask.Pages
{
    public abstract class BasePage
    {
        private static readonly By CookieAcceptButton = By.Id("onetrust-accept-btn-handler");
        private static readonly By CookieAcceptBanner = By.Id("onetrust-banner-sdk");

        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly IJavaScriptExecutor Js;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Js = (IJavaScriptExecutor)driver;
            Wait = new WebDriverWait(driver, TestSettings.ExplicitWait);
        }

        public void AcceptCookies()
        {
            Wait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException),
                          typeof(StaleElementReferenceException));

            Wait.Until(d =>
            {
                var button = d.FindElements(CookieAcceptButton)
                    .FirstOrDefault(e => e.Displayed && e.Enabled);
                if (button == null)
                    return false;

                button.Click();
                return true;
            });

            Wait.Until(d => !d.FindElements(CookieAcceptBanner).Any(e => e.Displayed));
        }

        // Opens a page using the base address from the config and the relative path of the page.
        protected void Navigate(string path)
        {
            Driver.Url = new Uri(new Uri(TestSettings.BaseUrl), path).ToString();
        }

        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed));

        protected void ScrollTo(IWebElement element)
        {
            new Actions(Driver).ScrollToElement(element).Perform();
        }
    }
}