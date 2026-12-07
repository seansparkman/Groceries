using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;

namespace Groceries.UITests;

[SetUpFixture]
public class AppiumSetup
{
    private const string AppId = "com.seansparkman.groceries";

    public static AppiumDriver App { get; private set; } = null!;

    public static string Platform => "ios";

    [OneTimeSetUp]
    public void Start()
    {
        var app = RepoPaths.FromEnvironmentOr("GROCERIES_APP",
            Path.Combine(RepoPaths.Root, "Groceries", "bin", "Debug", "net10.0-ios", "iossimulator-arm64", "Groceries.app"));

        var options = new AppiumOptions
        {
            AutomationName = "XCUITest",
            PlatformName = "iOS",
            DeviceName = RepoPaths.FromEnvironmentOr("IOS_SIMULATOR", "iPhone 17 Pro"),
            App = app,
        };

        // Without this, Appium keeps an installed copy with the same version number instead of the build under test
        options.AddAdditionalAppiumOption("appium:enforceAppInstall", true);

        var server = new Uri(RepoPaths.FromEnvironmentOr("APPIUM_URL", "http://127.0.0.1:4723"));
        App = new IOSDriver(server, options, TimeSpan.FromMinutes(5));
    }

    public static void RestartApp()
    {
        App.TerminateApp(AppId);
        App.ActivateApp(AppId);
    }

    [OneTimeTearDown]
    public void Stop() => App?.Quit();
}
