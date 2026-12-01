using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriverTask.Pages
{
    public abstract class BasePage
    {
        private static readonly By CookieAcceptButton = By.Id("onetrust-accept-btn-handler");
        private static readonly By CookieAcceptBanner = By.Id("onetrust-banner-sdk");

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
            Wait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException),
                          typeof(StaleElementReferenceException));

            Wait.Until(d =>
            {
                var button = d.FindElements(CookieAcceptButton)
                    .FirstOrDefault(e => e.Displayed && e.Enabled);
                if (button == null)
                    return false;       // баннер ещё не появился

                button.Click();         // если перехвачен, исключение игнорируется и будет повтор
                return true;
            });

            // Ждём, пока баннер реально исчезнет: иначе его скрипт может забрать фокус или он перекроет элементы внизу страницы
            Wait.Until(d => !d.FindElements(CookieAcceptBanner).Any(e => e.Displayed));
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