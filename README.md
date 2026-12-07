# Groceries

A small .NET MAUI shopping list app that runs on Android, iOS and macOS from one project. It's the sample for the blog post [Building your first .NET MAUI app](https://seansparkman.codes/blog/building-your-first-dotnet-maui-app/).

It shows the first things to learn in MAUI:

- The single project layout, with `Platforms/` and `Resources/`
- One SVG image (`Resources/Images/cart.svg`) used on every platform
- MVVM with [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/): `[ObservableProperty]` and `[RelayCommand]`
- Pages and view models created through dependency injection
- Compiled bindings with `x:DataType`

| Android | iOS | macOS |
| --- | --- | --- |
| <img src="docs/android.png" width="240" alt="Groceries on Android"> | <img src="docs/ios.png" width="240" alt="Groceries on iOS"> | <img src="docs/macos.png" width="360" alt="Groceries on macOS"> |

## The code that matters

- [`MainViewModel.cs`](Groceries/MainViewModel.cs): the list and the Add command
- [`MainPage.xaml`](Groceries/MainPage.xaml): the screen, bound to the view model
- [`MauiProgram.cs`](Groceries/MauiProgram.cs): registers the page and view model

## Run it

You need the .NET 10 SDK and the MAUI workload (`dotnet workload install maui`). iOS and macOS builds need a Mac with Xcode.

```bash
cd Groceries
dotnet build -t:Run -f net10.0-android
dotnet build -t:Run -f net10.0-ios
dotnet build -t:Run -f net10.0-maccatalyst
```

`global.json` pins the SDK to 10.0.103 with `rollForward: latestPatch`. Delete it, or change it, if your MAUI workload is installed for a different SDK.

## UI tests

`UITests/` has Appium and NUnit UI tests for the shopping list, written up in [Automated UI testing for mobile apps](https://seansparkman.codes/blog/automated-ui-testing-for-mobile-apps/). The same three tests run on Android and iOS:

- `NewListIsEmpty`: a new list shows the empty message
- `AddIsDisabledUntilYouTypeSomething`: Add is disabled until the entry has text
- `AddedItemsAppearInOrder`: added items appear in order, and the entry clears

`Groceries.UITests.Shared/` holds the tests and the `ShoppingListPage` page object. The Android and iOS projects each add an `AppiumSetup` class that starts the driver.

| Android | iOS |
| --- | --- |
| <img src="docs/ui-test-android.png" width="240" alt="Groceries on Android after the AddedItemsAppearInOrder test"> | <img src="docs/ui-test-ios.png" width="240" alt="Groceries on iOS after the AddedItemsAppearInOrder test"> |

### Run them

You need Node.js, Appium 3 and its drivers:

```bash
npm install -g appium@3
appium driver install uiautomator2
appium driver install xcuitest
```

Start Appium in its own terminal with `appium`. Then, for Android, start an emulator and run:

```bash
dotnet publish Groceries/Groceries.csproj -f net10.0-android -c Release
dotnet test UITests/Groceries.UITests.Android
```

For iOS, build for the simulator and run:

```bash
dotnet build Groceries/Groceries.csproj -f net10.0-ios -p:RuntimeIdentifier=iossimulator-arm64
dotnet test UITests/Groceries.UITests.iOS
```

The iOS tests use the "iPhone 17 Pro" simulator. Set `IOS_SIMULATOR` to use another. `APPIUM_URL`, `GROCERIES_APK` and `GROCERIES_APP` override the server address and app paths. Each test saves a screenshot to `screenshots/` in the test output folder and attaches it to the result.
