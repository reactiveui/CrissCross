# Avalonia controls

`CrissCross.Avalonia.UI` has themed controls, an app shell, dialogs, notifications and theme services for Avalonia.

## Avalonia UI XML namespace

```xml
xmlns:ui="https://github.com/reactivemarbles/CrissCross.Avalonia.UI"
```

## App styles

Load Avalonia Fluent theme plus CrissCross UI styles:

```xml
<Application
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    x:Class="Example.App">
    <Application.Styles>
        <FluentTheme />
        <StyleInclude Source="avares://CrissCross.Avalonia/Themes/Index.axaml" />
        <StyleInclude Source="avares://CrissCross.Avalonia.UI/Themes/Index.axaml" />
    </Application.Styles>
</Application>
```

## Services

| Service | Implementation | Use |
| --- | --- | --- |
| `INavigationService` | `NavigationService` | Navigate pages by type or string key, and move back/forward. |
| `IPageService` | `PageService` | Resolve pages from dependency injection. |
| `IContentDialogService` | `ContentDialogService` | Show content dialogs through a registered presenter. |
| `ISnackbarService` | `SnackbarService` | Show transient notifications. |
| `IThemeService` | `ThemeService` | Apply application, system, and accent themes. |
| settings persistence | `IStore`, `JsonFileStore` | Store and retrieve JSON-backed app settings. |

Theme helpers:

| Type | Use |
| --- | --- |
| `ApplicationThemeManager` | Reads and applies app theme and accent color. |
| `SystemThemeManager` | Tells you whether the operating system uses a light, dark or high contrast theme, and follows changes. |

`JsonFileStore` saves simple values and Avalonia's own sizes, points and thicknesses with no set-up. For your own types,
give it the JSON details that `System.Text.Json` generates. See [Saved settings](../aot/README.md#saved-settings).

## Interfaces for families of controls

Each control derives from an Avalonia control. Where several controls share members, use the interface. A style selector that
names an Avalonia type, such as `Button`, does not match a CrissCross control with its own style key, so name each control.

| Interface | Controls |
| --- | --- |
| `IInteractiveButton` | Buttons with an appearance and state brushes. |
| `ICommandStateButton` | `CommandButton` and `AsyncCommandButton`. |
| `ITypographyTextControl` | Text blocks with a type style and appearance, such as `BBCodeBlock`. |
| `IIconTextBox` | Text boxes with an icon and a clear button. |
| `IHyperlinkControl` | Controls that open a link. |
| `IFluentWindow` | `FluentWindow`, `FluentNavigationWindow`, `ModernWindow` and `MessageBox`. |
| `IIconElement` | Every icon. Snackbars and navigation items take an `IIconElement`. |
| `IFlowBlock`, `IFlowInline` | The blocks and inlines of a `FlowDocument`. |

## Avalonia control catalog

`CrissCross.Avalonia.UI` contains Avalonia implementations of the same WPF UI control set, including:

```text
AccessText
AlarmBanner
Alarms
Anchor
AppBar
Arc
AutoSuggestBox
Badge
BBCodeBlock
Border
BreadcrumbBar
BusyOverlay
Button
Calendar
CalendarDatePicker
Card
CardAction
CardColor
CardControl
CardExpander
CheckBox
CheckBoxModern
Chip
ChipGroup
ClientAreaBorder
ColorPicker
ColorSelector
ComboBox
CommandButton
ContentDialog
ContextMenu
DataFilterPanel
DataGrid
DataPager
DatePicker
DateTimePicker
DateTimeRangePicker
DropDownButton
DynamicScrollBar
DynamicScrollViewer
EmptyState
Expander
FilterBar
FluentNavigationWindow
FluentWindow
Flyout
Frame
Gauges
GifImage
Grid
GridView
GroupBox
HueSlider
HyperlinkButton
IconElement
IconSource
Image
InfoBadge
InfoBar
ItemsControl
Label
ListBox
ListView
LoadingScreen
Menu
MenuItem
MessageBox
MessageBoxAsync
ModernWindow
NavigationControls
NavigationUserControl
NavigationView
NumberBox
NumberPad
NumericPushButton
Page
PasswordBox
PersonPicture
ProgressBar
ProgressRing
PropertyGridLite
RadioButton
RatingControl
ReactiveFormField
RichTextBox
ScrollBar
ScrollViewer
SearchBox
SegmentedControl
Separator
Slider
Snackbar
SplitButton
SquareSlider
StackPanel
StatusBar
Stepper
TabControl
TabView
TextBlock
TextBox
ThemeSwitcher
ThumbRate
TimePicker
TitleBar
ToggleButton
ToggleSwitch
ToolBar
ToolTip
TreeGrid
TreeView
ValidationSummary
VirtualizingGridView
VirtualizingItemsControl
VirtualizingWrapPanel
Window
```

`DateTimePicker` has `SelectedDate` (`DateTimeOffset?`), and also `SelectedDay` (`DateOnly?`) and `SelectedTimeOfDay` (`TimeOnly?`). The last two follow `SelectedDate` and move it when you set them: a new day keeps the time, and a new time keeps the day. `CalendarDatePicker` has `SelectedDay` beside `Date` in the same way. `DateTimeRangePicker` has `StartDay` and `EndDay` (`DateOnly?`) beside `Start` and `End`: a first day with no start begins at midnight, and a last day with no end is covered to its last moment. Set `TimeProvider` to choose the clock that gives today and the local time zone.

## Avalonia HSV color selector

`CrissCross.Avalonia.UI.Controls.ColorSelector` exposes two-way Avalonia styled properties for `SelectedColor`, `Hue` (0–360), `Saturation` (0–1), `Brightness` (0–1), `Alpha` (0–1), and the derived full-saturation `HueColor`.

```csharp
using Avalonia.Media;
using CrissCross.Avalonia.UI.Controls;

var selector = new ColorSelector
{
    Hue = 205,
    Saturation = 0.68,
    Brightness = 0.92,
    Alpha = 1
};

Color selected = selector.SelectedColor;
```

## Avalonia examples

Auto suggest input:

```xml
<ui:AutoSuggestBox
    ItemsSource="{Binding Suggestions}"
    Text="{Binding SearchText}"
    PlaceholderText="Start typing..." />
```

Split button:

```xml
<ui:SplitButton Content="Run" Command="{Binding RunCommand}">
    <ui:SplitButton.Flyout>
        <MenuFlyout>
            <MenuItem Header="Run all" Command="{Binding RunAllCommand}" />
            <MenuItem Header="Run selected" Command="{Binding RunSelectedCommand}" />
        </MenuFlyout>
    </ui:SplitButton.Flyout>
</ui:SplitButton>
```

Date picker:

```xml
<ui:DatePicker SelectedDate="{Binding DueDate}" />
```
