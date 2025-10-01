using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpselinium.Pages
{
    public class inscriptiontry
    {
        public IWebElement SearchBox { get; private set; }
        public IWebElement SearchButton { get; private set; }

        IWebDriver driver;
        public inscriptiontry(IWebDriver driver)
        {
            this.driver = driver;
            SearchBox = driver.FindElement(By.Name("email"));
            SearchButton = driver.FindElement(By.Name("inscription"));
        }
    }
}
