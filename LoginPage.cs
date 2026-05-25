using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FlipkartAutomation.Pages
{
    public class LoginPage
    {
        IWebDriver driver;
        WebDriverWait wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        IWebElement MobileBox => wait.Until(
            ExpectedConditions.ElementToBeClickable(
                By.XPath("//label[text()='Enter Email/Mobile number']/preceding-sibling::input")));

        IWebElement RequestOtpBtn => wait.Until(
            ExpectedConditions.ElementToBeClickable(
                By.XPath("//button[contains(text(),'Request OTP')]")));



        public void EnterMobile(string mobile)
        {
            MobileBox.Click();
            MobileBox.Clear();
            MobileBox.SendKeys(mobile);
        }

        public void ClickRequestOTP()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", RequestOtpBtn);
        }
    }
}