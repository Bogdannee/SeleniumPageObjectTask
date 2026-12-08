using OpenQA.Selenium;
using SeleniumWebDriverTask.Components;

namespace SeleniumWebDriverTask.Pages
{
    public class InsightsPage : BasePage
    {
        public const string Path = "insights";

        public Carousel Carousel { get; }

        public InsightsPage(IWebDriver driver) : base(driver)
        {
            Carousel = new Carousel(driver);
        }

        public InsightsPage Open()
        {
            Navigate(Path);
            return this;
        }

        public InsightsPage SwipeCarousel(int times)
        {
            Carousel.Swipe(times);
            return this;
        }

        public string GetActiveSlideTitle() => Carousel.GetActiveSlideTitle();

        public ArticlePage OpenActiveArticle()
        {
            Carousel.ClickReadMore();
            return new ArticlePage(Driver);
        }
    }
}