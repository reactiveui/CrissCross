# Avalonia

`CrissCross.Avalonia` gives an Avalonia app navigation windows, user controls and hosts, and content that fades when it changes.

## Avalonia XML namespace

```xml
xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
```

## App styles

```xml
<Application
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    x:Class="Example.App">
    <Application.Styles>
        <FluentTheme />
        <StyleInclude Source="avares://CrissCross.Avalonia/Themes/Index.axaml" />
    </Application.Styles>
</Application>
```

## NavigationWindow

```xml
<rxNav:NavigationWindow
    x:Class="Example.MainWindow"
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
    Width="1000"
    Height="700"
    Title="Example" />
```

```csharp
using CrissCross.Avalonia;

public partial class MainWindow : NavigationWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
```

A `NavigationWindow<TViewModel>` that opens without a view model takes the registered one, or creates one. Closing the window disposes its navigation frame, so setting `HostName` after that only stores the name.

## NavigationUserControl

Use `NavigationUserControl` or `NavigationUserControl<TViewModel>` for nested navigation surfaces:

```xml
<rxNav:NavigationUserControl
    x:Class="Example.Views.WorkspaceView"
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:rxNav="https://github.com/reactivemarbles/CrissCross">
    <rxNav:ViewModelRoutedViewHost HostName="Workspace" />
</rxNav:NavigationUserControl>
```

The windows and user controls implement `INavigationHostControl`, and the windows also implement `INavigationHostWindow`.

## ViewModelRoutedViewHost

`ViewModelRoutedViewHost` is a `ContentControl` that cross-fades its views. It is the Avalonia equivalent of the WPF host. It exposes the same core navigation surface:

| Member | Use |
| --- | --- |
| `HostName` | Names the host. |
| `NavigationStack` | Navigation journal. |
| `CanNavigateBack` | Indicates whether back navigation is available. |
| `Navigate<TViewModel>(TViewModel)` / `Navigate<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with a supplied view model or resolve one from a typed navigation key. |
| `Navigate(IRxObject)` | Navigate to an existing view model. |
| `NavigateAndReset<TViewModel>(TViewModel)` / `NavigateAndReset<TViewModel>(NavigationKeyRequest<TViewModel>)` | Navigate with an instance or typed key and clear history. |
| `NavigateBack()` | Navigate back. |
| `ClearHistory()` | Clear journal history. |
| `Refresh()` | Re-resolve current view. |
| `Setup()` | Complete setup. |

## ReactiveTransitioningContentControl

`ReactiveTransitioningContentControl` cross-fades between presenters when content changes. Use it for animated route or panel transitions.

```xml
<rxNav:ReactiveTransitioningContentControl Content="{Binding CurrentPage}" />
```
