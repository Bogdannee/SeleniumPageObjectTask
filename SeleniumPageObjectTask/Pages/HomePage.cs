using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class HomePage : BasePage
    {
        public const string Path = "";

        public HomePage(IWebDriver driver) : base(driver) { }

        public HomePage Open()
        {
            Navigate(Path);
            return this;
        }
    }
}