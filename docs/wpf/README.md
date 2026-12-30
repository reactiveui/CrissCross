# WPF

`CrissCross.WPF` gives a WPF app navigation windows and hosts. `CrissCross.WPF.WebView2` adds a browser control that WPF content can sit on top of.

## WPF XML namespace

```xml
xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
```

## App resources

Load the base WPF resource dictionary when using WPF navigation controls:

```xml
<Application
    x:Class="Example.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
    StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <rxNav:CrissCrossWpfDictionary />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

## NavigationWindow

Use `NavigationWindow` as a XAML shell that hosts view-model navigation. `NavigationWindow<TViewModel>` is available when the shell type itself should carry a strongly typed view model. Both implement `INavigationHostWindow`, so write code that takes either against that interface.

```xml
<rxNav:NavigationWindow
    x:Class="Example.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
    Title="Example"
    Width="1000"
    Height="700"
    NavigateBackIsEnabled="True" />
```

```csharp
using CrissCross;
using CrissCross.WPF;

public partial class MainWindow : NavigationWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
```

Key members:

| Member | Use |
| --- | --- |
| `NavigationFrame` | The contained `ViewModelRoutedViewHost`. |
| `NavigateBackIsEnabled` | Shows or enables back navigation integration. |
| `CanNavigateBack` | Indicates whether history contains a previous view model. |
| `Transition` | Controls host transition behavior where supported. |

## ViewModelRoutedViewHost

`ViewModelRoutedViewHost` is the WPF control that displays the view located for the current view model.

```xml
<rxNav:ViewModelRoutedViewHost
    HostName="Main"
    NavigateBackIsEnabled="True" />
```

Key members:

| Member | Use |
| --- | --- |
| `HostName` | Names the host when multiple navigation surfaces exist. |
| `NavigationStack` | Read-only navigation journal. |
| `CanNavigateBack` | Returns whether back navigation is possible. |
| `ViewLocator` | ReactiveUI view locator used to resolve views. |
| `Navigate<TViewModel>(TViewModel)` / `Navigate<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with a supplied view model or resolve one from a typed navigation key. |
| `Navigate(IRxObject)` | Navigate to an existing view model. |
| `NavigateAndReset<TViewModel>(TViewModel)` / `NavigateAndReset<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with an instance or typed key and reset history. |
| `NavigateBack()` | Pop history and show the previous view. |
| `ClearHistory()` | Clear host history. |
| `Refresh()` | Re-resolve current view. |
| `Setup()` | Complete host setup and notify view models. |

## Single instance helper

`Make.SingleInstance` prevents multiple copies of an application from running and activates the existing main window when a second instance starts.

```csharp
using System.Windows;

public partial class App
{
    protected override void OnStartup(StartupEventArgs e)
    {
        if (!Make.SingleInstance("ExampleApp"))
        {
            return;
        }

        base.OnStartup(e);
    }
}
```

## NavigationWebView

`NavigationWebView` combines a WebView2 browser surface with a WPF navigation overlay. Use it when a WPF app needs web content plus CrissCross view-model navigation hosted over the browser.

```xml
<rxNav:NavigationWebView
    Source="https://example.com"
    NavigateBackIsEnabled="True" />
```

Important members:

| Member | Use |
| --- | --- |
| `Source` | WebView2 URI source. It follows the browser when a page moves to another address. |
| `ZoomFactor` | Browser zoom factor. It follows the browser when the user zooms. |
| `Content` | Overlay WPF content. |
| `NavigationFrame` | CrissCross navigation host. |
| `NavigateBackIsEnabled` | Enables overlay back navigation. |
| `EnsureCoreWebView2Async()` | Initializes WebView2. |
| `ExecuteScriptAsync(string)` | Runs JavaScript in WebView2. |
| `NavigateToString(string)` | Loads HTML content. |
| `GoBack()`, `GoForward()`, `Reload()`, `Stop()` | Browser navigation commands. |

## CrissCross.WPF.WebView2

`CrissCross.WPF.WebView2` provides a WPF `ContentControl` wrapper around Microsoft WebView2 plus an overlay host that can attach WPF windows above the browser HWND. It depends on `CrissCross.WPF`, which provides the overlay host.

Use the CrissCross WPF XML namespace for WebView2 controls:

```xml
xmlns:web="https://github.com/reactivemarbles/CrissCross"
```

### WebView2Wpf

```xml
<web:WebView2Wpf
    x:Name="Browser"
    Source="https://example.com"
    ZoomFactor="1.0"
    AutoDispose="True"
    AllowExternalDrop="False" />
```

Key members:

| Member | Use |
| --- | --- |
| `Source` | Current browser URI. It follows the browser when a page moves to another address. |
| `ZoomFactor` | Browser zoom. It follows the browser when the user zooms. |
| `CreationProperties` | WebView2 creation settings. |
| `DefaultBackgroundColor` | Browser background color. |
| `DesignModeForegroundColor` | Design-time foreground color. |
| `AllowExternalDrop` | Enables external drag/drop into the browser. |
| `AutoDispose` | Disposes WebView2 when the control is disposed. |
| `CanGoBack`, `CanGoForward` | Browser history state. |
| `CoreWebView2` | Underlying WebView2 instance. |
| `Content` | WPF overlay content. |
| `EnsureCoreWebView2Async(CoreWebView2Environment, CoreWebView2ControllerOptions?)` | Initializes WebView2 with an environment and optional controller options. |
| `ExecuteScriptAsync(string)` | Runs JavaScript. |
| `NavigateToString(string)` | Loads HTML. |
| `GoBack()`, `GoForward()`, `Reload()`, `Stop()` | Browser commands. |
| `Dispose()` | Releases browser resources. |

Events:

```text
ContentLoading
CoreWebView2InitializationCompleted
NavigationStarting
NavigationCompleted
SourceChanged
WebMessageReceived
ZoomFactorChanged
```

### WindowHost

`WindowHost<TWindow>` hosts a transparent WPF `Window` as a child HWND. It is used internally by overlay scenarios and can be used directly when a WebView-hosted surface needs WPF controls above web content.

```csharp
using CrissCross.WPF;

var host = new WindowHost<OverlayWindow>("Overlay");
HostContainer.Children.Add(host);

var overlayWindow = host.Window;
var overlayHandle = host.WindowHandle;

// Later
host.Close();
```

| Member | Use |
| --- | --- |
| `Window` | The hosted `TWindow` instance. |
| `WindowHandle` | Safe handle for the hosted child HWND. |
| `Close()` | Closes the hosted window and releases the host handle. |
