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

        protected void ClickWhenReady(By locator)
        {
            var wait = new WebDriverWait(Driver, TestSettings.ExplicitWait);
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(ElementNotInteractableException));

            wait.Until(d =>
            {
                var element = d.FindElements(locator).FirstOrDefault(e => e.Displayed);
                if (element == null)
                    return false;

                element.Click();
                return true;
            });
        }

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