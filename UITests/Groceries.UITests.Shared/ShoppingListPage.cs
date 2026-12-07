using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Support.UI;

namespace Groceries.UITests;

/// <summary>
/// The shopping list screen: everything a test can see or do there, in one place.
/// </summary>
public class ShoppingListPage(AppiumDriver app)
{
    private const string Placeholder = "Add an item";

    private AppiumElement NewItemEntry => app.WaitForElement("NewItemEntry");
    private AppiumElement AddButton => app.WaitForElement("AddButton");

    public bool CanAdd => AddButton.Enabled;

    public bool ShowsEmptyMessage => app.FindAll("EmptyListMessage").Count > 0;

    public IReadOnlyList<string> Items => app.FindAll("ShoppingListItem").Select(item => item.Text).ToList();

    // An empty Entry reports its placeholder as its text, on Android and on iOS
    public bool NewItemIsEmpty => NewItemEntry.Text is null or "" or Placeholder;

    public ShoppingListPage TypeItem(string name)
    {
        NewItemEntry.Click();
        NewItemEntry.SendKeys(name);
        return this;
    }

    public ShoppingListPage AddItem(string name)
    {
        TypeItem(name);
        AddButton.Click();
        WaitUntil(() => Items.Contains(name));
        return this;
    }

    private void WaitUntil(Func<bool> condition) =>
        new WebDriverWait(app, TimeSpan.FromSeconds(10)).Until(_ => condition());
}
