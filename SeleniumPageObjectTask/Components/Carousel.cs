using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumWebDriverTask.Core;

namespace SeleniumWebDriverTask.Components
{
    public class Carousel : UiObject
    {
        private static readonly By ActiveSlideTitle = By.CssSelector(
            "div.slider.section:first-child div.owl-item.active div.text");
        private static readonly By ActiveSlideReadMore = By.CssSelector(
            "div.slider.section:first-child div.owl-item.active a.link-with-bottom-arrow");
        private static readonly By CarouselContainer = By.CssSelector(
            "div.slider.section:first-child div.owl-stage-outer");

        public Carousel(IWebDriver driver) : base(driver) { }

        public void Swipe(int times)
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
        }

        public string GetActiveSlideTitle() =>
            WaitVisible(ActiveSlideTitle).Text.Trim();

        public void ClickReadMore() =>
            WaitVisible(ActiveSlideReadMore).Click();
    }
}