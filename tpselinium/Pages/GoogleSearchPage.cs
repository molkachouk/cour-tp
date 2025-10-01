using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace tpselinium.Pages
{
    public class GoogleSearchPage
    {

        public IWebElement SearchBox { get; private set; }
        public IWebElement SearchButton { get; private set; }

        IWebDriver driver;
        public GoogleSearchPage(IWebDriver driver)
        {
            this.driver = driver;
            SearchBox = driver.FindElement(By.Name("q"));
            SearchButton = driver.FindElement(By.Name("btnK"));
        }
    }
}
