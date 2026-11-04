namespace Selenium_NUnit_Project_
{
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Chrome;

    namespace Selenium_NUnit_Project
    {
        public class UnitTest1
        {
            [Test]
            public void TestGoogle()
            {
                IWebDriver driver = new ChromeDriver();

                try
                {
                    driver.Navigate().GoToUrl("https://www.google.com");

                    string title = driver.Title;

                    Console.WriteLine("Title: " + title);

                    Assert.That(title, Is.EqualTo("Google"));
                }
                finally
                {
                    driver.Quit();
                }
            }
        }
    }
}
