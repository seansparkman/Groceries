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
