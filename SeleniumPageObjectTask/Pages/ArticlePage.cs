using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class ArticlePage : BasePage
    {
        private static readonly By[] TitleLocators =
        {
            By.TagName("h1"),
            By.CssSelector("div.single-section.section:first-child div.text p")
        };

        public ArticlePage(IWebDriver driver) : base(driver) { }

        public string GetTitle()
        {
            return Wait.Until(d =>
            {
                foreach (var locator in TitleLocators)
                {
                    var element = d.FindElements(locator)
                        .FirstOrDefault(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
                    if (element != null)
                        return element.Text.Trim();
                }
                return null;
            });
        }
    }
}