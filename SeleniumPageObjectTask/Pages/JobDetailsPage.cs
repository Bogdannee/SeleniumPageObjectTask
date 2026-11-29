using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class JobDetailsPage : BasePage
    {
        private static readonly By MainContent = By.TagName("main");

        public JobDetailsPage(IWebDriver driver) : base(driver) { }

        // Ждём загрузки страницы вакансии и возвращаем её текст
        public string GetMainText() => WaitVisible(MainContent).Text;
    }
}