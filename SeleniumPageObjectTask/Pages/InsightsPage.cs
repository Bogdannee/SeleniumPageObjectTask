using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace SeleniumWebDriverTask.Pages
{
    public class InsightsPage : BasePage
    {
        public const string Path = "insights";
        // ПРОВЕРИТЬ все три локатора по реальному HTML карусели
        private static readonly By NextArrow = By.CssSelector(
            "div.slider.section:first-child button.slider__right-arrow");
        private static readonly By ActiveSlideTitle = By.CssSelector(
            "div.slider.section:first-child div.owl-item.active div.text p");
        private static readonly By ActiveSlideReadMore = By.CssSelector(
            "div.slider.section:first-child div.owl-item.active a.link-with-bottom-arrow");
        private static readonly By CarouselContainer = By.CssSelector(
            "div.slider.section:first-child div.owl-stage-outer");

        public InsightsPage(IWebDriver driver) : base(driver) { }

        public InsightsPage Open()
        {
            Navigate(Path);
            return this;
        }

        // "Свайп" карусели: клик по стрелке заданное число раз
        public InsightsPage ClickOnCarouselArrow(int times)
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

        public InsightsPage SwipeCarousel(int times)
        {
            for (int i = 0; i < times; i++)
            {
                var before = GetActiveSlideTitle();
                var carousel = WaitVisible(CarouselContainer);
                int distance = (int)(carousel.Size.Width * 0.4);

                int steps = 8;
                int stepSize = distance / steps;

                var actions = new Actions(Driver)
                    .MoveToElement(carousel)   // курсор в центр карусели
                    .ClickAndHold();           // зажимаем ЛКМ

                // Двигаем мышь маленькими шагами: резкий скачок часто не распознаётся как перетаскивание
                for (int s = 0; s < steps; s++)
                    actions.MoveByOffset(-stepSize, 0);

                actions.Release().Perform();   // отпускаем кнопку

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