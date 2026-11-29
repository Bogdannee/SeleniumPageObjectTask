using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class ArticlePage : BasePage
    {
        // ПРОВЕРИТЬ: заголовок статьи, обычно h1
        private static readonly By Title = By.TagName("h1");

        public ArticlePage(IWebDriver driver) : base(driver) { }

        public string GetTitle() => WaitVisible(Title).Text.Trim();
    }
}