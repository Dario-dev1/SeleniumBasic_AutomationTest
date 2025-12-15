// See https://aka.ms/new-console-template for more information

//Create a reference for Chrome browser
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

ChromeDriver chromeDriver = new();

IWebDriver driver = chromeDriver;

//Go to a Google Page
driver.Navigate().GoToUrl("https://www.google.com");

//Make the browser full screen
driver.Manage().Window.Maximize();

// Find the element
IWebElement searchBox = driver.FindElement(By.Name("q"));

//Type something in the search bar
searchBox.SendKeys("Este é apenas um teste");

// Close the browser
//
driver.Quit();
