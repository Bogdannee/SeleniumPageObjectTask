using OpenQA.Selenium;

namespace SeleniumWebDriverTask.Pages
{
    public class InsightsPage : BasePage
    {
        public const string Path = "insights";
        // ПРОВЕРИТЬ все три локатора по реальному HTML карусели
        private static readonly By NextArrow = By.CssSelector(
            "[class*='carousel'] button[aria-label*='Next' i], [class*='slider'] button[aria-label*='Next' i]");
        private static readonly By ActiveSlideTitle = By.CssSelector(
            "[class*='slide'][class*='active'] h2, [class*='slide'][class*='active'] h3");
        private static readonly By ActiveSlideReadMore = By.XPath(
            "//*[contains(@class,'slide') and contains(@class,'active')]//a[contains(., 'Read More') or contains(., 'Read more')]");

        public InsightsPage(IWebDriver driver) : base(driver) { }

        public InsightsPage Open()
        {
            Navigate(Path);
            return this;
        }

        // "Свайп" карусели: клик по стрелке заданное число раз
        public InsightsPage SwipeCarousel(int times)
        {
            for (int i = 0; i < times; i++)
            {
                var before = GetActiveSlideTitle();
                WaitVisible(NextArrow).Click();

                // Ждём, пока слайд реально сменился, а не спим фиксированное время
                Wait.Until(d => GetActiveSlideTitle() != before);
            }
            return this;
        }

        // Название статьи в текущем слайде (шаг 4)
        public string GetActiveSlideTitle() =>
            WaitVisible(ActiveSlideTitle).Text.Trim();

        // Клик по Read More (шаг 5)
        public ArticlePage OpenActiveArticle()
        {
            WaitVisible(ActiveSlideReadMore).Click();
            return new ArticlePage(Driver);
        }
    }
}