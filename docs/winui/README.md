# WinUI

`CrissCross.WinUI` gives a WinUI 3 desktop app a navigation window, a shell with a menu, and a browser control with content on top.

Install `CrissCross.WinUI` in a WinUI 3 desktop app. Configure the Windows App SDK runtime in the application project and initialize ReactiveUI on the UI thread before creating routed views.

```csharp
using CrissCross;
using CrissCross.WinUI;
using ReactiveUI.Builder;

RxAppBuilder.CreateReactiveUIBuilder()
    .WithWinUI()
    .BuildApp();

// Keep this window in a field on the WinUI Application.
var window = new NavigationWindow { HostName = "Main" };
window.Activate();

// Supply a resolved view, or use the typed host API with a registered IViewLocator.
window.NavigationFrame.Navigate(new NavigationResolution(
    new HomeViewModel(), new HomePage(), null, null, NavigationType.New));
```

`HomePage` is a WinUI element implementing `IViewFor<HomeViewModel>`, for example through ReactiveUI's `ReactivePage<HomeViewModel>`. A `NavigationWindow<TViewModel>` also supports a window-level `ViewModel` and ReactiveUI activation. The window releases its navigation frame once it has closed. If a `Closed` handler cancels the close, the window keeps working.

For a System.Reactive app, install `CrissCross.WinUI.Reactive`. Use `CrissCross.Reactive`, `CrissCross.Reactive.WinUI`, and `ReactiveUI.Reactive.Builder` in the startup example. Use `xmlns:cc="using:CrissCross.Reactive.WinUI"` for the Reactive controls in XAML.

| Component | Use |
| --- | --- |
| `ViewModelRoutedViewHost` | Embed routed content in a page or panel. Register the host with `SetMainNavigationHost`. Use typed requests, a `NavigationRegistry` resolution, or view-locator lookup. |
| `NavigationShell` | Use a native `NavigationView` with a routed content region. Define menu items through the WinUI `MenuItems` and `FooterMenuItems` collections. Route an `ItemInvoked` handler through `NavigationFrame`. The shell registers on load and handles the native back button. |
| `NavigationWebView` | Host native WebView2 under a routed XAML overlay. The overlay registers on load. `GoBack()` moves browser history and `NavigationFrame.NavigateBack()` moves route history. `Source` follows the browser when a page moves to another address. `WebBrowser` and `CoreWebView2` expose the WinUI browser APIs. |
| `Make.SingleInstance(appName, window)` | Use the supplied WinUI window as the activation target when another instance starts. |

WinUI uses `xmlns:cc="using:CrissCross.WinUI"` for XAML controls. `NavigationStack` exposes the route history for display, and `NavigateAndReset` or `ClearHistory` updates it. The host retains the resolved view and view model for each back entry, including the result of contract-specific lookup. Routes support payloads, cancellation, and the existing CrissCross navigation notifications. Customize the host's `NavigationTransitions`, or implement `INavigationAnimationPreference` on a routed view and return false from `AnimatesNavigation` to show it without one.

`NavigationWindow` and `NavigationWindow<TViewModel>` both implement `INavigationHostWindow`.

WinUI WebView2 exposes its own controller APIs. WPF-specific browser properties such as `ZoomFactor` and `AllowExternalDrop` have no corresponding property on the [WinUI WebView2 control](https://learn.microsoft.com/en-us/windows/apps/develop/ui/controls/webview2).
