using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace Groceries.UITests;

public class ShoppingListTests
{
    private ShoppingListPage _page = null!;

    [SetUp]
    public void StartWithAnEmptyList()
    {
        // Restart the app so every test starts from the same empty list
        AppiumSetup.RestartApp();
        _page = new ShoppingListPage(AppiumSetup.App);
    }

    [TearDown]
    public void SaveScreenshot()
    {
        var test = TestContext.CurrentContext;
        var outcome = test.Result.Outcome.Status == TestStatus.Failed ? "failed" : "passed";
        var folder = Path.Combine(test.WorkDirectory, "screenshots", AppiumSetup.Platform);
        Directory.CreateDirectory(folder);

        var path = Path.Combine(folder, $"{test.Test.Name}-{outcome}.png");
        AppiumSetup.App.GetScreenshot().SaveAsFile(path);
        TestContext.AddTestAttachment(path);
    }

    [Test]
    public void NewListIsEmpty()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_page.ShowsEmptyMessage, Is.True);
            Assert.That(_page.Items, Is.Empty);
        });
    }

    [Test]
    public void AddIsDisabledUntilYouTypeSomething()
    {
        Assert.That(_page.CanAdd, Is.False);

        _page.TypeItem("Milk");

        Assert.That(_page.CanAdd, Is.True);
    }

    [Test]
    public void AddedItemsAppearInOrder()
    {
        _page.AddItem("Milk")
             .AddItem("Eggs")
             .AddItem("Coffee");

        Assert.Multiple(() =>
        {
            Assert.That(_page.Items, Is.EqualTo(new[] { "Milk", "Eggs", "Coffee" }));
            Assert.That(_page.ShowsEmptyMessage, Is.False);
            Assert.That(_page.NewItemIsEmpty, Is.True);
        });
    }
}
