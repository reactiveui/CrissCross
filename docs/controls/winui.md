# WinUI controls

`CrissCross.WinUI.UI` has themed controls, an app shell, dialogs, notifications and theme services for WinUI 3.
It has the same controls and services as [`CrissCross.WPF.UI`](wpf.md), under the same names, and builds on [`CrissCross.WinUI`](../winui/README.md).

## App resources

Load the WinUI resources first, then the themes and the controls:

```xml
<Application
    x:Class="Example.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:markup="using:CrissCross.WinUI.UI.Markup">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls" />
                <markup:ThemesDictionary Theme="Dark" />
                <markup:ControlsDictionary />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

## XML namespaces

WinUI maps each XAML prefix to one namespace:

| Prefix | Contents |
| --- | --- |
| `xmlns:ui="using:CrissCross.WinUI.UI.Controls"` | The controls. |
| `xmlns:pickers="using:CrissCross.WinUI.UI"` | The color pickers and their sliders. |
| `xmlns:markup="using:CrissCross.WinUI.UI.Markup"` | `ControlsDictionary` and `ThemesDictionary`. |

For a System.Reactive app, install `CrissCross.WinUI.UI.Reactive` and use `CrissCross.Reactive.WinUI.UI` in place of `CrissCross.WinUI.UI`.

## Services and settings

The [services](wpf.md#services), [host builder setup](wpf.md#host-builder-setup) and [saved settings](wpf.md#saved-settings) work as they do in WPF.
Replace the `CrissCross.WPF.UI` namespace with `CrissCross.WinUI.UI`.
[Control limits](../limits/README.md#control-limits) lists how much the controls load and keep, and how to change it.

An `AppBar` releases its command listeners when it leaves the visual tree, and registers them again when it loads.
The same window can load another `AppBar` and route commands to it.

`NavigationView` creates a page from an `IPageService`, from `PageRegistrations` or from your services.
It never builds a page by looking at its constructors.
Register a page that needs no services once at start up:

```csharp
PageRegistrations.Register<HomePage>(static _ => new HomePage());
```

The settings store saves simple values and enums on its own.
Call `AllowType` with a `JsonTypeInfo` for any other type.
[Trimming and Native AOT](../aot/README.md) has the other calls to use.
## Where WinUI differs from WPF

WinUI seals some of the types that the WPF controls derive from, and has no counterpart for others.

| Control | On WinUI |
| --- | --- |
| `TextBlock`, `PasswordBox`, `Border`, `Image` | Contain the native element. They do not derive from it. |
| `CommandButton`, `DropDownButton`, `HyperlinkButton`, `SplitButton`, `Anchor` and the other button controls | Derive from the WinUI `Button` or `ToggleButton`, not from the CrissCross `Button`. Treat them alike through `IIconControl`, `IAppearanceControl`, `ICommandStateControl` or `ILayeredButton`. |
| `RichTextBox` | Uses the `RichEditBox` document. |
| `BBCodeBlock`, `CheckBoxModern` | Have no `CommandTarget`. |
| `Menu`, `ContextMenu`, `ToolBar` | Derive from `MenuBar`, `MenuFlyout` and `CommandBar`. There is no `ToolBarTray`. |
| `Calendar` | Uses `CalendarView`, so it has no `DisplayDate` or `BlackoutDates`. `SelectedDay` (`DateOnly?`) follows `SelectedDate` and moves it when you set it: a new day keeps the time of day, or starts at midnight. |
| `DatePicker`, `TimePicker` | Open the native flyouts. |
| `DataGrid` | Uses the grid of the Windows Community Toolkit. |
| `VirtualizingItemsControl` and the virtualizing panels | Use `ItemsRepeater`. They have no grouping. `ItemContainerStyle`, `DisplayMemberPath` and `ItemsPanel` have no effect. |
| `ProgressBar` | Has no vertical orientation. |
| `ModernWindow` | Uses the native caption buttons and resize borders. |
| `MessageBox` | Has no `WindowStartupLocation`. |
| `ContentDialog` | Uses the native `ContentDialogButton`. `DialogWidth` and `DialogHeight` are read-only. |
| `Frame` extensions | The `DataContext` of the page is `ContentDataContext`, because the native `Frame` has its own `DataContext`. |
| Routed events | Are ordinary .NET events. |

### Column headers of `VirtualizingGridView`

The default style of `VirtualizingGridView` shows no column header row, on WinUI as on WPF. `ListView` shows one. To add it to a grid with a `View`, set `GridViewTemplate`. Name the presenter `PART_HeaderRow` and the scroll viewer `ScrollViewer`, so that the headers follow the rows sideways:

```xml
<ControlTemplate x:Key="ColumnGridTemplate" TargetType="ListViewBase">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition />
        </Grid.RowDefinitions>
        <controls:GridViewHeaderRowPresenter x:Name="PART_HeaderRow" />
        <ScrollViewer x:Name="ScrollViewer"
                      Grid.Row="1"
                      HorizontalScrollBarVisibility="{TemplateBinding ScrollViewer.HorizontalScrollBarVisibility}"
                      HorizontalScrollMode="{TemplateBinding ScrollViewer.HorizontalScrollMode}">
            <ItemsPresenter />
        </ScrollViewer>
    </Grid>
</ControlTemplate>
```

## Trimming and member paths

The library's own templates are safe to trim. A path that names a member of your own type is read at run time:
`DisplayMemberPath` on a list, a combo box or an `AutoSuggestBox`, and `{Binding}` in your templates.
Mark such a type with `[Microsoft.UI.Xaml.Data.Bindable]` or `[WinRT.GeneratedBindableCustomProperty]`
so that trimming keeps its members.

## Deriving from a themed control

A subclass shows with the themed style and template of the control it derives from.
It makes no difference whether you create it in code or name it in XAML, and you do not have to mark it.

```csharp
public partial class DueDatePicker : DateTimePicker;
```

`partial` matters in a Native AOT app. CsWinRT then writes the interfaces that WinUI calls on your class, and without them
WinUI fails with `No such interface supported`. This is so for a subclass of any WinUI class, such as `Button`.

To change the look, add a style for your type and base it on the style of the library:

```xml
<Style TargetType="local:DueDatePicker" BasedOn="{StaticResource DefaultDateTimePickerStyle}">
    <Setter Property="MinHeight" Value="40" />
</Style>
```

Leave `DefaultStyleKey` as the library set it.
If you set it to your own type, WinUI takes the default style of that type from your `Themes/Generic.xaml`,
as it does for any control that you write.

A few controls get their themed look from an implicit style, because the WinUI control under them reads its default
style from WinUI only. These are `CardExpander`, `DataGrid`, `Menu`, `MenuBarItem`, `MenuItem`, `ReactiveTreeView`,
`TabView`, `TabViewItem`, `ToolBar`, `TreeView` and `TreeViewItem`. A subclass of one of these takes the library style
when it loads, unless it has a style of its own: one set on the control, or an implicit style for your type in the
resources of the control, of a parent or of the application.

WinUI asks the application what a type derives from. The library answers for your subclasses through
`CrissCross.WinUI.UI.Markup.DerivedControlMetadataProvider`, and the XAML compiler adds it to an app that has `App.xaml`.
If your app implements `IXamlMetadataProvider` by hand, ask a `DerivedControlMetadataProvider` after your other providers.
