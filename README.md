<div align="center">

<a href="https://github.com/reactiveui/CrissCross"><img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/CrissCrossLogoIcon_256.png" alt="CrissCross" width="128"></a>

# CrissCross

**View model navigation, themed controls and live charts for ReactiveUI apps on WPF, WinForms, WinUI, Avalonia and MAUI.**

[![Build](https://img.shields.io/github/actions/workflow/status/reactiveui/CrissCross/ci-build.yml?branch=main&label=build&logo=githubactions&logoColor=white)](https://github.com/reactiveui/CrissCross/actions/workflows/ci-build.yml)
[![Coverage](https://img.shields.io/codecov/c/github/reactiveui/CrissCross?label=coverage&logo=codecov&logoColor=white)](https://codecov.io/gh/reactiveui/CrissCross)
[![NuGet](https://img.shields.io/nuget/v/CrissCross?label=nuget&logo=nuget&logoColor=white&color=004880)](https://www.nuget.org/packages?q=CrissCross)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/reactiveui/CrissCross/blob/main/LICENSE)
[![Discussions](https://img.shields.io/badge/discussions-ask%20a%20question-8A2BE2?logo=github&logoColor=white)](https://github.com/reactiveui/CrissCross/discussions)

<img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/readme-hero.jpg" alt="One app shared by a desktop, a laptop, a tablet and a phone" width="100%">

</div>

CrissCross moves an app between screens by view model.
A view model asks for another view model. CrissCross finds its view, shows it, and remembers the way back.
Your view models never name a view, so one shared project can drive every UI framework.

**[Quick start](#quick-start)** · **[Examples](#examples)** · **[Packages](#packages)** · **[Documentation](https://github.com/reactiveui/CrissCross/blob/main/docs/README.md)** · **[Upgrade from version 6](https://github.com/reactiveui/CrissCross/blob/main/docs/migration/v6-to-v7.md)**

## What you get

| | |
| --- | --- |
| **Navigation** | Go to a view model, go back, pass data along, and stop a move that should not happen. Run several navigation areas side by side, each with its own history. |
| **Controls** | App shells, inputs, lists, dialogs, gauges and notifications for WPF, WinUI and Avalonia, and native controls for MAUI, in light, dark and high contrast. |
| **Charts** | Live charts that draw straight from your observables, with history, studies and settings that users can change. |
| **Shared state** | Ready-made models for search, filters, paging, forms and steps that work with every framework. |

## Quick start

This makes a WPF app with one view and a back button.
[Getting started](https://github.com/reactiveui/CrissCross/blob/main/docs/getting-started/README.md) has the start-up code for the other frameworks.

**1. Install the package.** For another framework, replace `WPF` with `Avalonia`, `Maui`, `WinUI` or `WinForms`.

```bash
dotnet add package CrissCross.WPF
```

**2. Start ReactiveUI** in `App.xaml.cs`:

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

**3. Register each view** with its view model, then call `SetupComplete` once:

```csharp
using CrissCross;
using ReactiveUI.Binding;
using Splat;

public class MainWindowViewModel : RxObject
{
    public MainWindowViewModel()
    {
        AppLocator.CurrentMutable.RegisterConstant(new MainViewModel());
        AppLocator.CurrentMutable.Register<IViewFor<MainViewModel>>(static () => new MainView());
        AppLocator.CurrentMutable.SetupComplete();
    }
}
```

**4. Make the main window a `NavigationWindow`.** CrissCross finds it by its name:

```xml
<rxNav:NavigationWindow
  x:Class="Contoso.MainWindow"
  xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
  xmlns:local="clr-namespace:Contoso"
  xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
  x:Name="mainWindow"
  x:TypeArguments="local:MainWindowViewModel">
  <Button x:Name="NavBack" Height="30" Content="Back" />
</rxNav:NavigationWindow>
```

The `xmlns:rxNav` address is a fixed name, not a link. Use it exactly as shown.

**5. Go to the first view**, and connect the back button:

```csharp
using CrissCross;
using ReactiveUI;
using ReactiveUI.Primitives;

public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();
        _ = this.WhenActivated(d =>
        {
            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            NavBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(d);
            this.NavigateToView(new NavigationKeyRequest<MainViewModel>());
        });
    }
}
```

The [WPF sample](https://github.com/reactiveui/CrissCross/tree/main/src/examples/CrissCross.WPF.Test) is a full app built this way.

## Examples

### Move between screens

<img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/readme-navigation.jpg" alt="Three app screens joined by a path forward and a path back" width="100%">

Navigate from a command in any view model:

```csharp
public sealed class ShellViewModel : RxObject, IUseHostedNavigation
{
    public ShellViewModel() =>
        OpenSettings = ReactiveCommand.Create(() =>
            this.NavigateToView(new NavigationKeyRequest<SettingsViewModel>()));

    public ReactiveCommand<RxVoid, RxVoid> OpenSettings { get; }
}
```

A view or view model can run code when navigation arrives or leaves, and can cancel it.
See [Navigation](https://github.com/reactiveui/CrissCross/blob/main/docs/navigation/README.md).

### Use themed controls

<img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/readme-controls.jpg" alt="App controls in a light theme and a dark theme" width="100%">

Bind a control to a state model, and the same view model works on WPF, Avalonia and MAUI:

```xml
<ui:DataPager
    PaginationState="{Binding Paging}"
    PageRequestCommand="{Binding PageRequested}" />
```

See the [controls overview](https://github.com/reactiveui/CrissCross/blob/main/docs/controls/README.md).

### Draw live data

<img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/readme-charts.jpg" alt="Line, area, bar and scatter charts" width="100%">

Turn any observable into a series:

```csharp
Sources = [ReactivePlotSource.FromDateTimeLive(new PlotSeriesKey("Temperature", 0), temperature)];
```

```xml
<plot:LiveChart TitleContent="Live measurements" ReactivePlotSources="{Binding Sources}" />
```

See [Live charts](https://github.com/reactiveui/CrissCross/blob/main/docs/charts/README.md).

### See more

The [examples folder](https://github.com/reactiveui/CrissCross/tree/main/src/examples) has a sample for each framework, and galleries that show every control.

## Packages

| UI framework | Navigation | Themed controls | Live charts |
| --- | --- | --- | --- |
| WPF | [CrissCross.WPF](https://www.nuget.org/packages/CrissCross.WPF/) | [CrissCross.WPF.UI](https://www.nuget.org/packages/CrissCross.WPF.UI/) | [CrissCross.WPF.Plot](https://www.nuget.org/packages/CrissCross.WPF.Plot/) |
| Avalonia | [CrissCross.Avalonia](https://www.nuget.org/packages/CrissCross.Avalonia/) | [CrissCross.Avalonia.UI](https://www.nuget.org/packages/CrissCross.Avalonia.UI/) | [CrissCross.Avalonia.Plot](https://www.nuget.org/packages/CrissCross.Avalonia.Plot/) |
| MAUI | [CrissCross.Maui](https://www.nuget.org/packages/CrissCross.Maui/) | [CrissCross.Maui.UI](https://www.nuget.org/packages/CrissCross.Maui.UI/) | [CrissCross.Maui.Plot](https://www.nuget.org/packages/CrissCross.Maui.Plot/) |
| WinUI | [CrissCross.WinUI](https://www.nuget.org/packages/CrissCross.WinUI/) | [CrissCross.WinUI.UI](https://www.nuget.org/packages/CrissCross.WinUI.UI/) | [CrissCross.WinUI.Plot](https://www.nuget.org/packages/CrissCross.WinUI.Plot/) |
| WinForms | [CrissCross.WinForms](https://www.nuget.org/packages/CrissCross.WinForms/) | | |

These work without a navigation package:

- [CrissCross](https://www.nuget.org/packages/CrissCross/) has the navigation contracts, `RxObject` and the state models. Use it in shared view model projects.
- [CrissCross.WPF.WebView2](https://www.nuget.org/packages/CrissCross.WPF.WebView2/) is a browser control that WPF content can sit on top of.
- [CrissCross.Plot.Core](https://www.nuget.org/packages/CrissCross.Plot.Core/) draws plots to image files, with no UI.

Does your app use the `ReactiveUI.*.Reactive` packages? Add `.Reactive` to the package name, such as `CrissCross.WPF.Reactive`.
[Getting started](https://github.com/reactiveui/CrissCross/blob/main/docs/getting-started/README.md#apps-that-use-systemreactive) explains the difference.

## Documentation

| I want to | Guide |
| --- | --- |
| Set up an app | [Getting started](https://github.com/reactiveui/CrissCross/blob/main/docs/getting-started/README.md) |
| Upgrade from version 6 | [Upgrade guide](https://github.com/reactiveui/CrissCross/blob/main/docs/migration/v6-to-v7.md) |
| Move between screens | [Navigation](https://github.com/reactiveui/CrissCross/blob/main/docs/navigation/README.md) |
| Build windows for my framework | [WPF](https://github.com/reactiveui/CrissCross/blob/main/docs/wpf/README.md), [WinForms](https://github.com/reactiveui/CrissCross/blob/main/docs/winforms/README.md), [WinUI](https://github.com/reactiveui/CrissCross/blob/main/docs/winui/README.md), [Avalonia](https://github.com/reactiveui/CrissCross/blob/main/docs/avalonia/README.md), [MAUI](https://github.com/reactiveui/CrissCross/blob/main/docs/maui/README.md) |
| Pick and theme controls | [Controls](https://github.com/reactiveui/CrissCross/blob/main/docs/controls/README.md), [themes](https://github.com/reactiveui/CrissCross/blob/main/docs/controls/themes.md) |
| Share search, paging and form logic | [State models](https://github.com/reactiveui/CrissCross/blob/main/docs/state-models/README.md) |
| Edit rich text and Word files | [Rich text editor](https://github.com/reactiveui/CrissCross/blob/main/docs/controls/rich-text-editor.md) |
| Chart live or historic data | [Live charts](https://github.com/reactiveui/CrissCross/blob/main/docs/charts/README.md), [plotting engine](https://github.com/reactiveui/CrissCross/blob/main/docs/plotting-engine/README.md) |
| Control memory use | [Limits](https://github.com/reactiveui/CrissCross/blob/main/docs/limits/README.md) |
| Publish a trimmed or Native AOT app | [Trimming and Native AOT](https://github.com/reactiveui/CrissCross/blob/main/docs/aot/README.md) |
| Fix a problem | [Troubleshooting](https://github.com/reactiveui/CrissCross/blob/main/docs/troubleshooting/README.md) |

## Supported platforms

| Packages | Target frameworks |
| --- | --- |
| Core, plotting engine | .NET Framework 4.7 to 4.8.1, .NET 10, .NET 11 |
| WPF, WinForms | .NET Framework 4.7 to 4.8.1, .NET 10, .NET 11, on Windows |
| WinUI | .NET 10, .NET 11, on Windows 10 version 2004 or later |
| Avalonia | .NET 10, .NET 11 |
| MAUI navigation and controls | .NET 10, .NET 11, on Android, iOS, tvOS, Mac Catalyst, macOS and Windows |
| MAUI charts | .NET 10, .NET 11, on Android, iOS, Mac Catalyst and Windows |

## Contribute

CrissCross is part of [ReactiveUI](https://github.com/reactiveui), and is released under the [MIT license](https://github.com/reactiveui/CrissCross/blob/main/LICENSE).
The [third-party notices](https://github.com/reactiveui/CrissCross/blob/main/LICENSE_THIRDPARTY) cover included code and assets.

- **Ask a question** in [GitHub Discussions](https://github.com/reactiveui/CrissCross/discussions).
- **Report a bug or ask for a feature** in a [GitHub issue](https://github.com/reactiveui/CrissCross/issues/new/choose).
- **Send a change.** The [contributing guide](https://github.com/reactiveui/CrissCross/blob/main/CONTRIBUTING.md) has the steps and the rules.
- **Report a security problem** in private, as the [security policy](https://github.com/reactiveui/CrissCross/blob/main/SECURITY.md) says.
- **Sponsor the maintainers:** [reactivemarbles](https://github.com/sponsors/reactivemarbles), [glennawatson](https://github.com/sponsors/glennawatson) and [chrispulman](https://github.com/sponsors/chrispulman).

## Core team

<table>
  <tbody>
    <tr>
      <td align="center" valign="top">
        <img width="100" height="100" src="https://github.com/ChrisPulman.png?s=150" alt="Chris Pulman">
        <br>
        <a href="https://github.com/ChrisPulman">Chris Pulman</a>
        <p>London, UK</p>
      </td>
      <td align="center" valign="top">
        <img width="100" height="100" src="https://github.com/glennawatson.png?s=150" alt="Glenn Watson">
        <br>
        <a href="https://github.com/glennawatson">Glenn Watson</a>
        <p>Melbourne, Australia</p>
      </td>
    </tr>
  </tbody>
</table>

## Sponsors

[JetBrains](https://www.jetbrains.com/) gives ReactiveUI's maintainers licences for its tools through its
[open source support programme](https://www.jetbrains.com/community/opensource/).
[Anthropic](https://www.anthropic.com/) supports them with [Claude](https://claude.com/) through
[Claude for Open Source](https://claude.com/contact-sales/claude-for-oss).
[OpenAI](https://openai.com/) supports them with [Codex](https://openai.com/codex/) through
[Codex for Open Source](https://developers.openai.com/community/codex-for-oss).
[Snyk](https://snyk.io/) gives the maintainers access to security tools through its
[Secure Developer Program](https://snyk.io/open-source/).

[![JetBrains](https://raw.githubusercontent.com/reactiveui/website/main/docs/images/sponsors/jetbrains.svg)](https://www.jetbrains.com/)
[![Claude by Anthropic](https://raw.githubusercontent.com/reactiveui/website/main/docs/images/sponsors/claude.svg)](https://claude.com/)
[![OpenAI](https://raw.githubusercontent.com/reactiveui/website/main/docs/images/sponsors/openai.svg)](https://openai.com/codex/)
[![Sponsored by Snyk](https://raw.githubusercontent.com/reactiveui/website/e37a112f97ea2e9ea54b21bb7ed9e56df034d618/docs/images/sponsors/snyk.svg)](https://snyk.io/)

See [our sponsors](https://www.reactiveui.net/sponsors/) for more information.
JetBrains, Claude, Anthropic, OpenAI and Codex names and logos are trademarks of their respective owners.
Snyk and the Snyk logo are trademarks of Snyk Ltd.
