using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;

public static class Actions
{
    private static T Execute<T>(Func<T> action, string actionName)
    {
        try
        {
            Log.Information("{Action}", actionName);
            return action();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "{Action} failed", actionName);
            throw;
        }
    }

    private static void Execute(Action action, string actionName)
    {
        try
        {
            Log.Information("{Action}", actionName);
            action();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "{Action} failed", actionName);
            throw;
        }
    }

    public static IWebElement Find(IWebDriver driver, By by) =>
        Execute(() => driver.FindElement(by), $"Find: {by}");

    public static IWebElement WaitFind(WebDriverWait wait, By by) =>
        Execute(() => wait.Until(d => d.FindElement(by)), $"WaitFind: {by}");

    public static void WaitLoadingDisappear(WebDriverWait wait, By by) =>
        Execute(() =>
        {
            wait.Until(d =>
            {
                var elements = d.FindElements(by);
                return elements.Count == 0 || !elements[0].Displayed;
            });
        }, $"WaitLoadingDisappear: {by}");

    public static void Click(IWebElement element) =>
        Execute(() => element.Click(), "Click");

    public static void Type(IWebElement element, string text) =>
        Execute(() => element.SendKeys(text), $"Type: {text}");
}