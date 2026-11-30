using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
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
            // Своя папка загрузок на каждый тест: старые файлы не дадут ложный успех
            downloadDir = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "selenium_downloads_" + Guid.NewGuid());
            Directory.CreateDirectory(downloadDir);

            var options = new ChromeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadDir);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            // Скачивать PDF, а не открывать во встроенном просмотрщике
            options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TestSettings.ImplicitWait;
        }

        [TearDown]
        public void TearDown()
        {
            // Закрытие браузера (шаг 6/7 заданий #3 и #4) выполняется даже при падении теста
            driver?.Quit();
            driver?.Dispose();

            if (Directory.Exists(downloadDir))
                Directory.Delete(downloadDir, recursive: true);
        }

        // ---------- Помощники ----------

        // Шаги 1-4: полная цепочка Home -> Careers -> Job search (нужна одному тесту)
        private JobSearchPage OpenJobSearchPageViaNavigation()
        {
            var home = new HomePage(driver).Open();
            home.AcceptCookies();

            var searchPage = home.GoToCareers().StartSearch();
            searchPage.AcceptCookies();   // баннер появляется и на странице поиска
            return searchPage;
        }

        // Прямой вход на страницу поиска: быстрее и не зависит от Home и Careers
        private JobSearchPage OpenJobSearchPage()
        {
            var searchPage = new JobSearchPage(driver).Open();
            searchPage.AcceptCookies();
            return searchPage;
        }

        // ---------- Задания #1-#2: поиск вакансии ----------

        [Test]
        public void Navigation_To_Job_Search_Page_Test()
        {
            var searchPage = OpenJobSearchPageViaNavigation();

            Assert.That(searchPage.GetKeywordValue(), Is.Empty,
                "Job search page should open with an empty keyword field.");
        }

        [TestCase("temporary text", "Automation")]
        public void Keyword_Input_Can_Be_Cleared_Test(string temporaryText, string keyword)
        {
            var searchPage = OpenJobSearchPage();

            // SendKeys -> Clear -> SendKeys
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
                .ScrollToLastJob()     // Actions API: прокрутка колесом мыши
                .OpenLastJob();

            Assert.That(jobPage.GetMainText(), Does.Contain(keyword).IgnoreCase,
                $"Keyword '{keyword}' was not found on the job page.");
        }

        // ---------- Задание #3: скачивание файла ----------

        [TestCase("Code_of_Ethical_Conduct.pdf")]
        public void File_Download_Test(string expectedFileName)
        {
            var home = new HomePage(driver).Open();
            home.AcceptCookies();
            home.DownloadCodeOfConduct();

            var fullPath = System.IO.Path.Combine(downloadDir, expectedFileName);

            // Ждём файл, пока он не появится и не исчезнет временный .crdownload
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.Until(_ => File.Exists(fullPath)
                            && !Directory.GetFiles(downloadDir, "*.crdownload").Any());

            Assert.That(File.Exists(fullPath), Is.True,
                $"File '{expectedFileName}' was not downloaded. Files in folder: " +
                string.Join(", ", Directory.GetFiles(downloadDir).Select(System.IO.Path.GetFileName)));
        }

        // ---------- Задание #4: название статьи и карусель ----------

        [TestCase(1)]
        [TestCase(2)]
        public void Article_Title_Matches_Carousel_Test(int swipes)
        {
            var home = new HomePage(driver).Open();
            home.AcceptCookies();

            var insights = home.GoToInsights().SwipeCarousel(swipes);

            var titleInCarousel = insights.GetActiveSlideTitle();   // запоминаем название
            var article = insights.OpenActiveArticle();

            Assert.That(article.GetTitle(), Is.EqualTo(titleInCarousel).IgnoreCase,
                "Article title does not match the title noted in the carousel.");
        }
    }
}