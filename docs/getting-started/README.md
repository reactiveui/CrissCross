# Getting started

This guide helps you pick packages, start ReactiveUI in your app, and lay out a solution that shares its view models.

## Pick your packages

Every app needs the navigation package for its UI framework.
Add the controls and chart packages only if you use them.

| UI framework | Navigation | Themed controls | Live charts |
| --- | --- | --- | --- |
| WPF | `CrissCross.WPF` | `CrissCross.WPF.UI` | `CrissCross.WPF.Plot` |
| Avalonia | `CrissCross.Avalonia` | `CrissCross.Avalonia.UI` | `CrissCross.Avalonia.Plot` |
| MAUI | `CrissCross.Maui` | `CrissCross.Maui.UI` | `CrissCross.Maui.Plot` |
| WinUI | `CrissCross.WinUI` | `CrissCross.WinUI.UI` | `CrissCross.WinUI.Plot` |
| WinForms | `CrissCross.WinForms` | | |

A project that holds only view models needs just `CrissCross`.
Use the same version of every CrissCross package in an app.

### Apps that use System.Reactive

Each package except `CrissCross.Plot.Core` has a `.Reactive` version, for apps that use the `ReactiveUI.*.Reactive` packages.
The API is the same. Three things differ:

- The package name ends in `.Reactive`, for example `CrissCross.WPF.Reactive`.
- `Reactive` comes second in the namespace, for example `CrissCross.Reactive.WPF`.
- A command with no value uses `Unit` from `System.Reactive`. The other packages use `RxVoid` from `ReactiveUI.Primitives`, as the samples in these guides do.

Use one family in an app, not both.

## Start ReactiveUI

Do this once, on the UI thread, before you create any view.

### WPF

```csharp
using System.Windows;
using ReactiveUI.Builder;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        base.OnStartup(e);
    }
}
```

### Avalonia

```csharp
using Avalonia;
using ReactiveUI.Avalonia;

internal static class Program
{
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI(_ => { });
}
```

### MAUI

Set the scheduler from the dispatcher of the app, before you create a page:

```csharp
using ReactiveUI.Builder;
using ReactiveUI.Primitives.Concurrency;

public partial class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder()
            .WithMainThreadScheduler(MauiDispatcherSequencer.For(Dispatcher))
            .BuildApp();
        return new Window(new AppShell());
    }
}
```

With the `.Reactive` packages, import `ReactiveUI.Primitives.Reactive.Concurrency` instead.
The [controls](../controls/maui.md) and [chart](../charts/README.md#add-a-chart) packages each add one call to `MauiProgram`.

### WinUI

```csharp
using ReactiveUI.Builder;

_ = RxAppBuilder.CreateReactiveUIBuilder().WithWinUI().BuildApp();
```

### WinForms

```csharp
using ReactiveUI.Builder;

ApplicationConfiguration.Initialize();
_ = RxAppBuilder.CreateReactiveUIBuilder().WithWinForms().BuildApp();
Application.Run(new MainForm());
```

## Register your views

Register each view with its view model, then call `SetupComplete` once.
It runs the work that view models put off with `BuildComplete`.

```csharp
using CrissCross;
using ReactiveUI.Binding;
using Splat;

AppLocator.CurrentMutable.RegisterConstant(new HomeViewModel());
AppLocator.CurrentMutable.Register<IViewFor<HomeViewModel>>(static () => new HomeView());
AppLocator.CurrentMutable.SetupComplete();
```

You can now [navigate](../navigation/README.md) to `HomeViewModel` from anywhere in the app.

## Lay out a solution

Keep view models in a project with no UI framework, and give each UI its own project:

```text
src/
  Example.Core/        View models and state. References CrissCross.
  Example.Wpf/         WPF views. References CrissCross.WPF.
  Example.Avalonia/    Avalonia views. References CrissCross.Avalonia.
  Example.Maui/        MAUI pages. References CrissCross.Maui.
```

Each UI project registers its own views for the same view models.

## See it running

The [examples folder](../../src/examples) has a sample for each framework, and galleries that show every control.
[Building and testing](../contributing/building-and-testing.md#run-a-gallery) has the commands.
