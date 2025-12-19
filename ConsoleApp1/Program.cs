using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace ConsoleApp1
{
    class Program
    {
        //Create a reference for Chrome browser
        IWebDriver driver = new ChromeDriver();
        static void Main(string[] args)
        {
        }

        [SetUp]
        public void Initialize()
        {
            //Go to a Google Page
            driver.Navigate().GoToUrl("https://www.google.com");
        }

        [Test]
        public void ExecuteTest()
        {
            //Make the browser full screen
            driver.Manage().Window.Maximize();

            // Find the element
            IWebElement searchBox = driver.FindElement(By.Name("q"));

            //Type something in the search bar
            searchBox.SendKeys("Este é apenas um teste");
        }

        [TearDown]
        public void CloseTest()
        {
            // Close the browser
            driver.Quit();
        }
    }
}


