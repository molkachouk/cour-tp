using OpenQA.Selenium.Edge;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpselinium
{
    public class SystemTestSelinium
    {

        [SetUp]
        public void Setup()
        {

        }

        [Category("ViewTest")]
        [Test]
        public void FirstTestOfSelenium()
        {
            var driver = new EdgeDriver();
            driver.Navigate().GoToUrl("https://www.google.com");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(1500);
            var searchBox = driver.FindElement(By.Name("q"));
            var searchButton = driver.FindElement(By.Name("btnK"));
            searchBox.SendKeys("Selenium");
            searchButton.Click();
            var searchQuery = driver.FindElement(By.Name("q")).GetAttribute("value"); // => "Selenium"
            driver.Quit();
            Console.WriteLine(searchQuery);
            Assert.Pass();
        }
    }
}
