using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace Groceries.UITests;

[SetUpFixture]
public class AppiumSetup
{
    private const string AppId = "com.seansparkman.groceries";

    public static AppiumDriver App { get; private set; } = null!;

    public static string Platform => "android";

    [OneTimeSetUp]
    public void Start()
    {
        // A Release build, because Appium doesn't handle Debug fast deployment well
        var apk = RepoPaths.FromEnvironmentOr("GROCERIES_APK",
            Path.Combine(RepoPaths.Root, "Groceries", "bin", "Release", "net10.0-android", "publish", $"{AppId}-Signed.apk"));

        var options = new AppiumOptions
        {
            AutomationName = "UIAutomator2",
            PlatformName = "Android",
            App = apk,
        };

        // Without this, Appium keeps an installed copy with the same version number instead of the build under test
        options.AddAdditionalAppiumOption("appium:enforceAppInstall", true);

        var server = new Uri(RepoPaths.FromEnvironmentOr("APPIUM_URL", "http://127.0.0.1:4723"));
        App = new AndroidDriver(server, options, TimeSpan.FromMinutes(3));
    }

    public static void RestartApp()
    {
        App.TerminateApp(AppId);
        App.ActivateApp(AppId);
    }

    [OneTimeTearDown]
    public void Stop() => App?.Quit();
}
