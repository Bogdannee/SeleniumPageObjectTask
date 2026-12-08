using OpenQA.Selenium;
using SeleniumWebDriverTask.Core;

namespace SeleniumWebDriverTask.Components
{
    public class CookieBanner : UiObject
    {
        private static readonly By AcceptButton = By.Id("onetrust-accept-btn-handler");
        private static readonly By Banner = By.Id("onetrust-banner-sdk");

        public CookieBanner(IWebDriver driver) : base(driver) { }

        public void Accept()
        {
            Wait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException),
                                      typeof(StaleElementReferenceException));

            Wait.Until(d =>
            {
                var button = d.FindElements(AcceptButton)
                    .FirstOrDefault(e => e.Displayed && e.Enabled);
                if (button == null)
                    return false;

                button.Click();
                return true;
            });

            Wait.Until(d => !d.FindElements(Banner).Any(e => e.Displayed));
        }
    }
}