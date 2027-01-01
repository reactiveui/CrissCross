# MAUI

`CrissCross.Maui` gives a MAUI app a Shell that navigates by view model, with the same API as the desktop hosts.

## Register MAUI

Configure the dispatcher during application window creation, before creating routed pages. Import `ReactiveUI.Primitives.Concurrency` for the lean package, or `ReactiveUI.Primitives.Reactive.Concurrency` for the Reactive package.

```csharp
RxAppBuilder.CreateReactiveUIBuilder()
    .WithMainThreadScheduler(MauiDispatcherSequencer.For(Dispatcher))
    .BuildApp();
```

## NavigationShell

`NavigationShell` derives from `Microsoft.Maui.Controls.Shell` and implements `IViewModelRoutedViewHost`.

To show a page without a navigation animation, implement `INavigationAnimationPreference` from `CrissCross`:

```csharp
public sealed class DetailsPage : ContentPage, INavigationAnimationPreference
{
    public bool AnimatesNavigation => false;
}
```

```xml
<rxNav:NavigationShell
    x:Class="Example.AppShell"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:local="clr-namespace:Example"
    xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
    Name="appShell">

    <ShellContent ContentTemplate="{DataTemplate local:MainView}" />
</rxNav:NavigationShell>
```

Give the shell at least one `ShellContent` before you navigate. A shell with no content records the request in its history but cannot show a page.

```csharp
public partial class AppShell : NavigationShell
{
    public AppShell()
    {
        InitializeComponent();
    }
}
```

Key members:

| Member | Use |
| --- | --- |
| `Name` | Shell name. Setting it registers the shell as a navigation host under that name only. A blank or null name removes the shell from the navigation hosts. |
| `HostName` | Host key used by navigation-aware view models. |
| `NavigationStack` | View-model navigation history. |
| `CanNavigateBack` | Indicates whether back navigation is possible. |
| `CanNavigateBackObservable` | Observable back-navigation state. |
| `NavigateBackIsEnabled` | Enables shell back behavior. |
| `MaximumHistoryDepth` | Most history entries and routed pages kept. Null follows the default of 100. See [History limit](../navigation/README.md#history-limit). |
| `RequiresSetup` | Indicates whether setup is still required. |
| `ViewLocator` | ReactiveUI view locator used to resolve views. |
| `Navigate<TViewModel>(TViewModel)` / `Navigate<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with a supplied view model or resolve one from a typed navigation key. |
| `Navigate(IRxObject)` | Navigate to an existing view model. |
| `NavigateAndReset<TViewModel>(TViewModel)` / `NavigateAndReset<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with an instance or typed key and reset the stack. |
| `NavigateBack()` | Pop shell navigation. |
| `ClearHistory()` | Clear view-model history. |
| `Refresh()` | Re-resolve current route. |
| `Setup()` | Complete setup and register hosted navigation. |
| `Dispose()` | Release subscriptions and host state. |
