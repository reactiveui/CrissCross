# WPF controls

`CrissCross.WPF.UI` has themed controls, an app shell, dialogs, notifications and theme services for WPF.

WPF apps cannot be trimmed or published with Native AOT. [Trimming and Native AOT](../aot/README.md) lists the packages that can.

## WPF UI XML namespace

Use the CrissCross UI namespace for CrissCross themed controls:

```xml
xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"
```

The WPF UI assembly maps this namespace to CrissCross controls and common WPF namespaces so application XAML can use a single `ui:` prefix for the themed CrissCross surface. The root `Application` and low-level WPF infrastructure still use the normal WPF XML namespace.

## App resources

Load controls and theme dictionaries once at application startup:

```xml
<Application
    x:Class="Example.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"
    StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ui:ControlsDictionary />
                <ui:ThemesDictionary Theme="Dark" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

`ThemesDictionary` accepts `Light`, `Dark`, and `HighContrast`.

## Host builder setup

`HostBuilderMixins` wires common WPF UI services and navigation hosts into Microsoft.Extensions.Hosting.

```csharp
using CrissCross.WPF.UI;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureCrissCrossForPageNavigation<MainWindow, HomePage>(
        new PageNavigationRegistration<MainWindow, HomePage>())
    .Build();

await host.StartAsync();
```

For view-model navigation:

```csharp
var host = Host.CreateDefaultBuilder(args)
    .ConfigureCrissCrossForViewModelNavigation<MainWindow, ShellViewModel>(
        new ViewModelNavigationRegistration<MainWindow, ShellViewModel>())
    .Build();
```

## Services

| Service | Implementation | Use |
| --- | --- | --- |
| `INavigationService` | `NavigationService` | Navigate `NavigationView` pages by type or string key, go back/forward, and navigate with hierarchy. |
| `IPageService` | `PageService` | Resolve pages from dependency injection. |
| `IContentDialogService` | `ContentDialogService` | Show `ContentDialog` instances from view models or services. |
| `ISnackbarService` | `SnackbarService` | Show transient messages through a registered snackbar presenter. |
| `IThemeService` | `ThemeService` | Read and apply app theme, system theme, and accent color. |
| `ITaskBarService` | `TaskBarService` | Set Windows taskbar progress state and value. |
| hosted app startup | `ApplicationHostService` | Starts the configured WPF main window from the generic host. |

Navigation service example:

```csharp
public sealed class ShellViewModel
{
    private readonly INavigationService navigation;

    public ShellViewModel(INavigationService navigation)
    {
        this.navigation = navigation;
    }

    public void OpenSettings()
    {
        navigation.Navigate(typeof(SettingsPage));
    }
}
```

Snackbar example:

```csharp
snackbarService.Show(
    title: "Saved",
    message: "Changes have been written.",
    appearance: ControlAppearance.Success,
    icon: null,
    timeout: TimeSpan.FromSeconds(3));
```

Theme example:

```csharp
themeService.SetTheme(ApplicationTheme.Dark);
themeService.SetSystemAccent();
```

## Shell and navigation controls

| Control | Use |
| --- | --- |
| `FluentWindow` | Window base with themed chrome and content integration. |
| `FluentNavigationWindow` | Window with navigation layout and Fluent shell behavior. |
| `ModernWindow` | Modern themed WPF window. |
| `Window` | Themed WPF window wrapper. |
| `TitleBar` | Custom title bar/chrome surface. |
| `NavigationView` | Left/top navigation menu, content host, footer items, pane display modes, selection, and hierarchy. |
| `NavigationViewItem` | Selectable navigation item. |
| `NavigationViewItemHeader` | Navigation section header. |
| `NavigationViewItemSeparator` | Navigation separator. |
| `NavigationViewContentPresenter` | Frame-based presenter for selected navigation content. |
| `INavigationView`, `INavigationViewItem`, `INavigationAware`, `INavigableView<T>` | Navigation shell, item, lifecycle, and typed-view contracts. |
| `NavigationViewPaneDisplayMode`, `NavigationViewBackButtonVisible`, `NavigationCacheMode` | Pane, back-button, and page-cache configuration. |
| `BreadcrumbBar` | Hierarchical breadcrumb path with selected item navigation. |
| `ClientAreaBorder` | Themed border used around custom chrome client content. |
| `Frame` | Themed frame for page content. |
| `Page` | Themed WPF page base. |
| `NavigationUserControl` | User control base for navigation-aware content. |
| `AppBar`, `AppBarButton` | Command bar surface and command button. |
| `TabControl`, `TabView` | Themed tabbed navigation and tabbed document surfaces. |
| `LoadingScreen` | Startup or long-running loading surface. |

`ReactivePage<TViewModel>`, `NavigationUserControl<TViewModel>`, `ModernWindow<TViewModel>`, `FluentNavigationWindow<TViewModel>` and `NavigationWindow<TViewModel>` take a view model. Set `ViewModel` in code. WPF markup cannot set it by attribute on a root element that has `x:TypeArguments`.

NavigationView example:

```xml
<ui:FluentNavigationWindow
    x:Class="Example.MainWindow"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:local="clr-namespace:Example.Views"
    xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"
    Title="Example"
    Width="1100"
    Height="750">
    <ui:NavigationView x:Name="RootNavigation">
        <ui:NavigationView.MenuItems>
            <ui:NavigationViewItem Content="Home" TargetPageType="{x:Type local:HomePage}" />
            <ui:NavigationViewItem Content="Settings" TargetPageType="{x:Type local:SettingsPage}" />
        </ui:NavigationView.MenuItems>
    </ui:NavigationView>
</ui:FluentNavigationWindow>
```

## Saved settings

`Tracker` saves and restores properties marked with `[Trackable]`. The attributes are in `CrissCross.WPF.UI.Configuration.Attributes`:

```csharp
public class EditorSettings
{
    [TrackingId]
    public string Name { get; set; } = "editor";

    [Trackable, DefaultValue(14.0)]
    public double FontSize { get; set; }

    [PersistOn]
    public event EventHandler? Changed;
}
```

The package includes a source generator that writes direct property and event access for these types when your project builds. The tracker uses no reflection.

A class that derives from a marked class saves what its base type marks, even when it marks nothing itself.

The generator cannot cover every type. The attributes on such a type have no effect, so it saves only what its closest covered base type marks, if it has one. It cannot cover a type when:

- the type is generic, a struct, or not visible to the rest of its assembly
- a marked property has no setter that your assembly can use, is init-only, is static, or overrides another
- a default value needs a type converter
- the project uses a C# version before 9, or targets .NET Framework without a `ModuleInitializerAttribute`

For those types, and for types you cannot mark, name the properties and events with methods:

```csharp
tracker.Configure(new TrackingRequest<EditorSettings>())
    .Id(static settings => settings.Name)
    .Property("FontSize", static s => s.FontSize, static (s, value) => s.FontSize = value, 14d)
    .PersistOn("Changed", static (settings, save) =>
    {
        EventHandler handler = (_, _) => save();
        settings.Changed += handler;
        return Scope.Create(() => settings.Changed -= handler);
    });
```

`Scope` is in `ReactiveUI.Primitives.Disposables`.

To save and restore the size, position and state of a window, call `TrackWindowPlacement`:

```csharp
tracker.Configure(new TrackingRequest<MainWindow>())
    .Id(static window => window.Name)
    .TrackWindowPlacement();
```

## Pages in a navigation view

A navigation view makes a page from its registration, or else asks your services for it. Register each page once at start up:

```csharp
PageRegistrations.Register(static context => new SettingsPage());
```

A registered factory receives the data context of the navigation. `Design.Background` and `Design.Foreground` set the brushes of controls, panels, borders and text in the XAML designer; implement `IDesignBrushTarget` on other elements.

## Primitive, layout, and text controls

| Control | Use |
| --- | --- |
| `AccessText` | Themed access-key text. |
| `Anchor` | Link-like navigation or command element. |
| `Border` | Themed border wrapper. |
| `Button` | Themed button. |
| `Grid` | Themed grid wrapper. |
| `GroupBox` | Grouped content container. |
| `HyperlinkButton` | Button styled and behaving like a link. |
| `ItemsControl` | Themed item host. |
| `Label` | Themed label. |
| `ScrollBar`, `ScrollViewer` | Themed scrolling controls. |
| `DynamicScrollBar`, `DynamicScrollViewer` | Scroll controls with dynamic visibility and layout behavior. |
| `Separator` | Themed separator line. |
| `StackPanel` | Themed stack panel wrapper. |
| `StatusBar` | Status area container. |
| `TextBlock` | Themed text display. |
| `BBCodeBlock` | Theme-aware BBCode text with safe external links and `cmd:` command links. |
| `ToolBar` | Themed toolbar container. |
| `ToolTip` | Themed tooltip. |

## Input and editor controls

| Control | Use |
| --- | --- |
| `TextBox` | Themed text input with icon and placeholder support where available. |
| `PasswordBox` | Themed password input. |
| `NumberBox` | Numeric input. |
| `NumberPad` | On-screen numeric keypad. |
| `NumericPushButton` | Numeric increment/decrement command button. |
| `ComboBox` | Themed selection drop-down. |
| `AutoSuggestBox` | Text input with suggestion list and query submission. |
| `SearchBox` | Search-specific input bound to `SearchQueryState`. |
| `DatePicker`, `TimePicker`, `DateTimePicker`, `CalendarDatePicker` | Date and time selection controls. On .NET 10 and .NET 11, `DateTimePicker` also has `SelectedDay` (`DateOnly?`) and `SelectedTimeOfDay` (`TimeOnly?`), which follow `SelectedDate` and move it when you set them. `CalendarDatePicker` has `SelectedDay` (`DateOnly?`) in the same way, beside `Date`. |
| `DateTimeRangePicker` | Range and preset selection backed by `DateTimeRange`. On .NET 10 and .NET 11 the picker also has `StartDay` and `EndDay` (`DateOnly?`), which follow `Start` and `End` and move them when you set them: a new day keeps the time of day, a first day with no start begins at midnight, and a last day with no end is covered to its last moment. A range also gives `StartDate`, `EndDate`, `StartTime` and `EndTime`, and can be made from two `DateOnly` values. |
| `Calendar` | Themed calendar. |
| `Slider`, `SquareSlider`, `HueSlider` | Numeric and color-channel sliders. |
| `CheckBox`, `CheckBoxModern` | Boolean selection controls. |
| `RadioButton` | Exclusive option selection. |
| `ToggleButton`, `ToggleSwitch` | Toggle state controls. |
| `ColorPicker`, `ColorSelector` | Color selection UI. |
| `RatingControl` | Rating value selector. |
| `ThumbRate` | Thumb-based rating or preference control. |

`CheckBoxModern` is available in both WPF and Avalonia, including their reactive packages. Both expose `BoxSize`, `CheckBackground` (unchecked fill), `IsCheckedBackground` (checked fill), `Stroke`, and `RadioButtonStyle`. Bind WPF's `Checked` property or Avalonia's native `IsChecked` property; Avalonia also supports an indeterminate state using the checked fill. Avalonia Plot legends use this shared control with a 22-pixel square and the series color for both fills, matching the WPF legend without an extra accent-colored square.

MAUI Plot shares Plot.Core rendering, reactive source contracts, series settings, and plot themes with the desktop versions, but uses native MAUI controls rather than WPF/Avalonia control types. Its boolean settings editors use native `CheckBox`; `CheckBoxModern` and `AppBarButton` are not part of MAUI.UI. MAUI draws its legend inside the plot rather than using the desktop external checkbox legend. All three platforms use a cog for plot settings (WPF `Md_cog`, Avalonia `Settings`, MAUI the native font's gear glyph), with the accessible name "Plot settings". Reactive variants reuse their respective platform implementations.

## Command controls

| Control | Use |
| --- | --- |
| `CommandButton` | Button bound to `CommandButtonState`, including executing and progress states. |
| `AsyncCommandButton` | Async command button surface derived from `CommandButton`. |
| `DropDownButton` | Button with flyout menu/content. |
| `SplitButton` | Primary command plus secondary flyout. |
| `ToggleButton` | Toggle command state. |
| `HyperlinkButton` | Link-styled command. |

`BezelButton`, `BezelRepeatButton`, `BezelToggleButton`, `GelButton`, `GelRepeatButton` and `GelToggleButton` each derive from the matching WPF button and implement `ILayeredButton` (corner radii, outlines, glare and inner border). Use that interface to treat them alike. To write your own, derive from `CommonButtonBase`, `CommonToggleButtonBase` or `CommonRepeatButtonBase`, or implement `ILayeredButton`, add your control as an owner of the `LayeredButtonProperties` and use `LayeredButtonOutline` for the outline. Your template names the outline border `PART_UserHintBorder`.

`NumericPushButton.ValueDoubleObservable` and `ValueSingleObservable` publish `NumberPadReading<double>` and `NumberPadReading<float>`: the value and whether the user entered it.

## Data, lists, and virtualization

| Control | Use |
| --- | --- |
| `DataGrid` | Themed tabular data grid. |
| `DataPager` | Paging command surface backed by `PaginationState`. |
| `DataFilterPanel` | Filter builder and query submission control. |
| `FilterBar` | Active filter chips and clear/remove commands. |
| `GridView` | Grid item presentation. |
| `ListBox`, `ListView` | Themed list selection and display. |
| `TreeView` | Hierarchical item view. |
| `TreeGrid` | Hierarchical tabular data. |
| `VirtualizingItemsControl` | Virtualized items host. |
| `VirtualizingWrapPanel` | Virtualized wrapping panel. |
| `VirtualizingGridView` | Virtualized grid display. |
| `PropertyGridLite` | Property editor generated from `PropertyGridState`. |
| `ReactiveFormField` | Field container driven by validation and form state. |
| `ValidationSummary` | Validation message list backed by `ValidationSummaryState`. |

The default style of `VirtualizingGridView` shows no column header row. To add one to a grid with a `View`, set a `Template` of your own that holds it, such as a scroll viewer with `Template="{DynamicResource GridViewScrollViewerTemplate}"`.

## Feedback, surfaces, and media

| Control | Use |
| --- | --- |
| `AlarmBanner`, `Alarms` | Alarm status and alarm-list presentation controls. |
| `Arc` | Arc shape/control for indicators and visuals. |
| `Badge`, `InfoBadge` | Count/status badges. |
| `BusyOverlay` | Overlay for cancellable or long-running work. |
| `Card`, `CardAction`, `CardColor`, `CardControl`, `CardExpander` | Themed card surfaces and actions. |
| `ContentDialog` | Modal dialog surface. |
| `ContextMenu`, `Menu` | Menu surfaces. |
| `EmptyState` | Empty, loading, error, or success placeholder state. |
| `Expander`, `CardExpander` | Collapsible content. |
| `Flyout` | Lightweight popup/flyout content. |
| `Gauges` | Gauge indicator controls. |
| `GifImage`, `Image`, `PersonPicture` | Media and avatar controls. |
| `InfoBar` | Inline status message with severity. |
| `MessageBox`, `MessageBoxAsync` | Synchronous and asynchronous message dialogs. |
| `ProgressBar`, `ProgressRing` | Progress indicators. |
| `RichTextBox` | Rich text editing/display. |
| `Snackbar` | Transient notification surface. |

## Icons and appearance

| Type | Use |
| --- | --- |
| `IIconElement` | Every icon. Controls take and return this type. |
| `IIconSource` | Creates icons. |
| `IconElement`, `IconSource` | Base classes for your own icons and icon sources. |
| `FontIcon`, `FontIconSource` | Font glyph icons. |
| `SymbolIcon`, `SymbolIconSource` | Symbol icons. |
| `ImageIcon` | Image-backed icon. |
| `SymbolGlyph`, `SymbolRegular`, `SymbolFilled` | Built-in symbol glyph definitions. |
| `IAppearanceControl` | Contract for controls that expose appearance. |
| `IIconControl` | Contract for controls exposing an icon. |
| `IThemeControl` | Contract for theme-aware controls. |
| `ControlAppearance` | Appearance enum used by many controls. |

## BBCodeBlock rich text and links

WPF and Avalonia UI both provide `Controls.BBCodeBlock`. It renders lightweight BBCode including bold, italic, underline, strike-through, color, size, font, paragraph, list, break, code, URL, and email markup. A `[url=cmd:payload]...[/url]` link invokes `Command`; HTTP, HTTPS, and mail links follow `OpenExternalLinks` and raise `ExternalLinkRequested`.

| Member | WPF | Avalonia |
| --- | --- | --- |
| `BBCode` | Dependency property | Styled property |
| `Command`, `CommandParameter` | Supported | Supported |
| `CommandTarget` | Supported for routed commands | Not applicable |
| `OpenExternalLinks` | Supported | Supported |
| `ExternalLinkRequested` | `BBCodeExternalLinkRequestedEventArgs` | `BBCodeLinkRequestedEventArgs` |

```csharp
using System.Diagnostics;
using CrissCross.WPF.UI.Controls;

var command = ReactiveCommand.Create<string>(
    payload => Trace.WriteLine($"BBCode command: {payload}"));

var message = new BBCodeBlock
{
    BBCode = "[b]Status[/b]: [color=#4FC3F7]ready[/color]. "
        + "[url=cmd:refresh]Refresh[/url] or "
        + "[url=https://github.com/reactivemarbles/CrissCross]open documentation[/url].",
    Command = command,
    OpenExternalLinks = false
};

message.ExternalLinkRequested +=
    (_, eventArgs) => Trace.WriteLine(eventArgs);
```

## WPF color pickers

The color pickers ship in `CrissCross.WPF.UI`, in the `CrissCross.WPF.UI` namespace. `CrissCross.WPF.UI.Reactive` has the same controls in `CrissCross.Reactive.WPF.UI`.

| API family | Public types and members |
| --- | --- |
| Picker contracts | `IColorPicker` (`ColorState`, `SelectedColor`, `ColorChanged`) and `IDualColorPicker` (`SecondaryColor`, `HintColor`, `UseHintColor`, `SwapColors()`, `SetMainColorFromHintColor()`). |
| Picker bases | `PickerControlBase` and `DualPickerControlBase`, for your own pickers. |
| Complete pickers | `StandardColorPicker`, `PortableColorPicker`, `SquarePicker`, `ColorSliders`, `ColorDisplay`, `AlphaSlider`, `HexColorTextBox`. |
| Picker configuration | `PickerType` (`HSV`, `HSL`), `SmallChange`, `ShowAlpha`, `ShowHex`, `ShowSliders`, `ShowColorSwap`, `ShowPickerType`. |
| Color models | `NotifyableColor`, `RgbColorComponents`, `HslColorComponents`, `HsvColorComponents`, `ColorRoutedEventArgs`. |
| Storage contracts | Public `IColorStateStorage` and `IHintColorStateStorage`; secondary-color storage remains an internal implementation detail. |
| Channel sliders | `RgbColorSlider`, `HslColorSlider` and `HsvColorSlider`, which implement `IPreviewColorSlider`. `PreviewColorSlider` is the base class for your own. |

C# example:

```csharp
using System.Diagnostics;
using System.Windows.Media;
using CrissCross.WPF.UI;

var picker = new StandardColorPicker
{
    SelectedColor = Colors.CornflowerBlue,
    PickerType = PickerType.HSV,
    ShowAlpha = true
};

picker.ColorChanged += (_, _) => Trace.WriteLine(picker.SelectedColor);
```
