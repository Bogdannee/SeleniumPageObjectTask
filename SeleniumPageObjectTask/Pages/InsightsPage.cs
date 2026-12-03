using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace SeleniumWebDriverTask.Pages
{
    public class InsightsPage : BasePage
    {
        public const string Path = "insights";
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

        public InsightsPage ClickOnCarouselArrow(int times)
        {
            for (int i = 0; i < times; i++)
            {
                var before = GetActiveSlideTitle();
                WaitVisible(NextArrow).Click();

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
                    .MoveToElement(carousel)
                    .ClickAndHold();

                for (int s = 0; s < steps; s++)
                    actions.MoveByOffset(-stepSize, 0);

                actions.Release().Perform();

                Wait.Until(d => GetActiveSlideTitle() != before);
            }
            return this;
        }

        public string GetActiveSlideTitle() =>
            WaitVisible(ActiveSlideTitle).Text.Trim();

        public ArticlePage OpenActiveArticle()
        {
            WaitVisible(ActiveSlideReadMore).Click();
            return new ArticlePage(Driver);
        }
    }
}