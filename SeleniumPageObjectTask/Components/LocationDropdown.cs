using OpenQA.Selenium;
using SeleniumWebDriverTask.Core;

namespace SeleniumWebDriverTask.Components
{
    public class LocationDropdown : UiObject
    {
        private static readonly By Input =
            By.CssSelector("div[data-testid='country-dropdown'] input.dropdown__input");

        public LocationDropdown(IWebDriver driver) : base(driver) { }

        public void Select(string location)
        {
            var input = Wait.Until(d => d.FindElement(Input));

            Js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", input);

            input.SendKeys(location);

            var option = Wait.Until(d => d.FindElement(
                By.XPath($"//div[@role='listbox']//div[contains(., '{location}')]")));
            option.Click();
            Wait.Until(d => d.FindElements(By.CssSelector("[data-testid='country-dropdown'] [data-testid='dropdown-value']"))
            .Any(e => e.Text.Contains(location, StringComparison.OrdinalIgnoreCase)));
        }
    }
}