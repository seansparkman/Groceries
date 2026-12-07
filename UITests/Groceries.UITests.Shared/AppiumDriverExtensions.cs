using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Support.UI;

namespace Groceries.UITests;

public static class AppiumDriverExtensions
{
    /// <summary>
    /// Finds an element by its .NET MAUI AutomationId, waiting until it appears.
    /// </summary>
    public static AppiumElement WaitForElement(this AppiumDriver app, string automationId, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(app, TimeSpan.FromSeconds(timeoutSeconds));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        return wait.Until(driver => (AppiumElement)driver.FindElement(ById(automationId)));
    }

    public static IReadOnlyList<AppiumElement> FindAll(this AppiumDriver app, string automationId) =>
        app.FindElements(ById(automationId)).Cast<AppiumElement>().ToList();

    // MAUI exposes AutomationId as the resource id on Android (com.seansparkman.groceries:id/AddButton)
    // and as the accessibility identifier on iOS. Appium's "id" strategy finds both.
    private static By ById(string automationId) => MobileBy.Id(automationId);
}
