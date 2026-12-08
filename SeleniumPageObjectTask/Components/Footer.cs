using OpenQA.Selenium;
using SeleniumWebDriverTask.Core;

namespace SeleniumWebDriverTask.Components
{
    public class Footer : UiObject
    {
        private static readonly By CodeOfConductLink = By.XPath(
            "//footer//a[contains(normalize-space(), 'Code of Ethical Conduct')]");

        public Footer(IWebDriver driver) : base(driver) { }

        public void ClickCodeOfConduct()
        {
            var link = Wait.Until(d => d.FindElement(CodeOfConductLink));
            ScrollTo(link);

            WaitVisible(CodeOfConductLink).Click();
        }
    }
}