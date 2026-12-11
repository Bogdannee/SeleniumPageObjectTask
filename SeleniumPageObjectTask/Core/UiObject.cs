using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriverTask.Core
{
    public abstract class UiObject
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly IJavaScriptExecutor Js;

        protected UiObject(IWebDriver driver)
        {
            Driver = driver;
            Js = (IJavaScriptExecutor)driver;
            Wait = new WebDriverWait(driver, TestSettings.ExplicitWait);
        }

        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed));

        protected void ScrollTo(IWebElement element)
        {
            new Actions(Driver).ScrollToElement(element).Perform();
        }

        protected IWebElement WaitClickable(By locator) =>
            Wait.Until(d => d.FindElements(locator)
                .FirstOrDefault(e => e.Displayed && e.Enabled));

        protected bool IsVisibleWithin(By locator)
        {
            try
            {
                WaitVisible(locator);
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}