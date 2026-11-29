using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriverTask.Pages
{
    public abstract class BasePage
    {
        private static readonly By CookieAcceptButton = By.Id("onetrust-accept-btn-handler");

        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly IJavaScriptExecutor Js;

        // Драйвер передаётся через конструктор: страницы сами его не создают
        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Js = (IJavaScriptExecutor)driver;
            Wait = new WebDriverWait(driver, TestSettings.ExplicitWait);
        }

        // Cookie-баннер появляется на нескольких страницах, поэтому метод в базовом классе
        public void AcceptCookies()
        {
            var button = Wait.Until(d => d.FindElements(CookieAcceptButton)
                .FirstOrDefault(e => e.Displayed && e.Enabled));
            Js.ExecuteScript("arguments[0].click();", button);
        }

        // Открывает страницу по базовому адресу из конфига и относительному пути страницы
        protected void Navigate(string path)
        {
            Driver.Url = new Uri(new Uri(TestSettings.BaseUrl), path).ToString();
        }

        // Ждём, пока элемент появится и станет видимым
        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed));

        // Прокрутка колесом мыши до элемента через Actions API
        protected void ScrollTo(IWebElement element)
        {
            new Actions(Driver).ScrollToElement(element).Perform();
        }
    }
}