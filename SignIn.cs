using System;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class SignIn
{
    public static void Run()
    {
        Logger.Info("========== Start Test ==========");

        try
        {
            using var driver = new ChromeDriver();

            Logger.Info("Open Chrome");

            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            Logger.Info("Navigate to Login Page");
            driver.Navigate().GoToUrl("https://uat.hoasensteel.vn/sign-in");

            Logger.Info("Click tab 'Tài khoản'");
            driver.FindElement(By.XPath("//*[contains(text(), 'Tài khoản')]")).Click();

            Logger.Info("Enter Email");
            driver.FindElement(By.XPath("//input[@name='email' or @type='email' or contains(@placeholder, 'Email')]"))
                  .SendKeys("0909890099");

            Logger.Info("Enter Password");
            driver.FindElement(By.XPath("//input[@type='password' or @name='password' or contains(@placeholder, 'Mật khẩu')]"))
                  .SendKeys("D123456789");

            Thread.Sleep(500);

            Logger.Info("Click Login");
            driver.FindElement(By.XPath("//*[@id='root']/main/div[2]/div/div/div/div[2]/div/form/div[3]"))
                  .Click();

            Logger.Info("Waiting for login result...");
            Thread.Sleep(5000);

            Logger.Info("Login completed");
        }
        catch (Exception ex)
        {
            Logger.Error(ex.ToString());
            throw;
        }
        finally
        {
            Logger.Info("========== End Test ==========");
        }
    }
}