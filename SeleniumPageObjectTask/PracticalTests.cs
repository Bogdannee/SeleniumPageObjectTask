using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumWebDriverTask.Infrastructure;
using SeleniumWebDriverTask.Pages;

namespace SeleniumWebDriverTask
{
    [TestFixture]
    public class PracticalTests
    {
        private IWebDriver driver;
        private string downloadDir;

        [SetUp]
        public void SetUp()
        {
            downloadDir = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "selenium_downloads_" + Guid.NewGuid());
            Directory.CreateDirectory(downloadDir);

            driver = DriverFactory.Create(TestSettings.Browser, downloadDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null && TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                ScreenshotHelper.Save(driver, TestContext.CurrentContext.Test.Name);

            driver?.Quit();
            driver?.Dispose();

            if (Directory.Exists(downloadDir))
                Directory.Delete(downloadDir, recursive: true);
        }

        private JobSearchPage OpenJobSearchPageViaNavigation()
        {
            var home = new HomePage(driver).Open();
            home.Cookies.Accept();

            var searchPage = home.Header.GoToCareers().StartSearch();
            searchPage.Cookies.Accept();
            return searchPage;
        }

        private JobSearchPage OpenJobSearchPage()
        {
            var searchPage = new JobSearchPage(driver).Open();
            searchPage.Cookies.Accept();
            return searchPage;
        }

        // Task 1-2
        [Test]
        public void Navigation_To_Job_Search_Page_Test()
        {
            var searchPage = OpenJobSearchPageViaNavigation();

            Assert.That(searchPage.IsOpened(), Is.True,
                $"Job search page was not opened. Actual URL: {driver.Url}");
        }

        [TestCase("temporary text", "Automation")]
        public void Keyword_Input_Can_Be_Cleared_Test(string temporaryText, string keyword)
        {
            var searchPage = OpenJobSearchPage();

            searchPage.EnterKeyword(temporaryText).ClearKeyword();
            Assert.That(searchPage.GetKeywordValue(), Is.Empty, "Keyword field was not cleared.");

            searchPage.EnterKeyword(keyword);
            Assert.That(searchPage.GetKeywordValue(), Is.EqualTo(keyword),
                "Keyword field does not contain the typed keyword.");
        }

        [TestCase("Ukraine", "C#")]
        public void Job_Search_Shows_Results_Test(string location, string keyword)
        {
            var searchPage = OpenJobSearchPage()
                .SelectLocation(location)
                .SelectRemote()
                .EnterKeyword(keyword)
                .ClickSearch();

            Assert.That(searchPage.IsLastJobDisplayed(), Is.True,
                "Filtered job cards should be displayed.");
        }

        [TestCase("All", "Automation")]
        public void All_Steps_Test(string location, string keyword)
        {
            var jobPage = OpenJobSearchPage()
                .SelectLocation(location)
                .SelectRemote()
                .EnterKeyword(keyword)
                .ClickSearch()
                .ScrollToLastJob()
                .OpenLastJob();

            Assert.That(jobPage.GetMainText(), Does.Contain(keyword).IgnoreCase,
                $"Keyword '{keyword}' was not found on the job page.");
        }

        // Task 3

        [TestCase("Code_of_Ethical_Conduct.pdf")]
        public void File_Download_Test(string expectedFileName)
        {
            var home = new HomePage(driver).Open();
            home.Cookies.Accept();
            home.Footer.ClickCodeOfConduct();

            var downloaded = DownloadHelper.WaitForFile(downloadDir, expectedFileName);

            Assert.That(downloaded, Is.True,
                $"File '{expectedFileName}' was not downloaded. " +
                $"Files in folder: {DownloadHelper.ListFiles(downloadDir)}");

            var savedPath = DownloadHelper.SaveCopy(
                downloadDir, expectedFileName,
                System.IO.Path.Combine(TestContext.CurrentContext.WorkDirectory, "Downloads"));

            var size = new FileInfo(savedPath).Length;
            TestContext.WriteLine($"File downloaded: {savedPath} ({size} bytes)");

            Assert.That(size, Is.GreaterThan(0), "Downloaded file is empty.");
        }

        // Task 4
        [TestCase(1)]
        [TestCase(2)]
        public void Article_Title_Matches_Carousel_Test(int swipes)
        {
            var home = new HomePage(driver).Open();
            home.Cookies.Accept();

            var insights = home.Header.GoToInsights().SwipeCarousel(swipes);

            var titleInCarousel = insights.GetActiveSlideTitle();
            var article = insights.OpenActiveArticle();

            Assert.That(article.GetTitle(), Is.EqualTo(titleInCarousel).IgnoreCase,
                "Article title does not match the title noted in the carousel.");
        }
    }
}