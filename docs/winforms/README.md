# WinForms

`CrissCross.WinForms` gives a WinForms app a navigation form and a host control.

## NavigationForm

Use `NavigationForm` or `NavigationForm<TViewModel>` as the main form. Both implement `INavigationHostForm`.

```csharp
using CrissCross.WinForms;

public sealed class MainForm : NavigationForm<MainViewModel>
{
    public MainForm()
    {
        Text = "Example";
        Width = 1000;
        Height = 700;

        NavigateBackIsEnabled = true;
    }
}
```

Key members:

| Member | Use |
| --- | --- |
| `NavigationFrame` | Contained `ViewModelRoutedViewHost`. |
| `HostName` | Name that navigation requests use to find the form. Changing it on an open form registers the form under the new name. |
| `NavigationFrameDock` | WinForms docking mode for the host. |
| `NavigateBackIsEnabled` | Enables hosted back behavior. |
| `CanNavigateBack` | Indicates whether the host can go back. |

## ViewModelRoutedViewHost

The WinForms host exposes the same core navigation methods as WPF and Avalonia. It resolves ReactiveUI views and places them into the host control.

```csharp
var host = new ViewModelRoutedViewHost
{
    Dock = DockStyle.Fill,
    HostName = "Main"
};

Controls.Add(host);
host.Setup();
host.Navigate(new HomeViewModel());
```
