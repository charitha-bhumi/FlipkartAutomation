using NUnit.Framework;
using FlipkartAutomation.Base;
using FlipkartAutomation.Pages;
using System.Threading;

namespace FlipkartAutomation.Tests
{
    public class LoginTest : BaseClass
    {
        [Test]
        public void Flipkart_Login_Test()
        {
            LoginPage login = new LoginPage(driver);

            login.EnterMobile("7670944470");
            login.ClickRequestOTP();

            
            Thread.Sleep(3000);

           
        }
    }
}