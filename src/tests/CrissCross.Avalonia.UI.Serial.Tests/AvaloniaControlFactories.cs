// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The public controls that markup can create. A new public control is added here by hand.</summary>
public static class AvaloniaControlFactories
{
    /// <summary>Lists every control that is not a window.</summary>
    /// <returns>The factories.</returns>
    public static IEnumerable<ControlFactory> All() => [.. Group1(), .. Group2(), .. Group3(), .. Group4(), .. Group5()];

    /// <summary>Lists every window.</summary>
    /// <returns>The factories.</returns>
    public static IEnumerable<ControlFactory> Windows() =>
    [
        new(nameof(Library.FluentNavigationWindow), static () => new Library.FluentNavigationWindow()),
        new(nameof(Library.FluentWindow), static () => new Library.FluentWindow()),
        new(nameof(Library.MessageBox), static () => new Library.MessageBox()),
        new(nameof(Library.ModernWindow), static () => new Library.ModernWindow()),
        new(nameof(Library.Window), static () => new Library.Window()),
    ];

    /// <summary>Lists group 1 of the controls.</summary>
    /// <returns>The factories.</returns>
    private static ControlFactory[] Group1() =>
    [
        new(nameof(Library.AlarmBanner), static () => new Library.AlarmBanner()),
        new(nameof(Library.Alarms), static () => new Library.Alarms()),
        new(nameof(Library.AlphaSlider), static () => new Library.AlphaSlider()),
        new(nameof(Library.Anchor), static () => new Library.Anchor()),
        new(nameof(Library.AppBar), static () => new Library.AppBar()),
        new(nameof(Library.AppBarButton), static () => new Library.AppBarButton()),
        new(nameof(Library.Arc), static () => new Library.Arc()),
        new(nameof(Library.AsyncCommandButton), static () => new Library.AsyncCommandButton()),
        new(nameof(Library.AutoSuggestBox), static () => new Library.AutoSuggestBox()),
        new(nameof(Library.BBCodeBlock), static () => new Library.BBCodeBlock()),
        new(nameof(Library.Badge), static () => new Library.Badge()),
        new(nameof(Library.BezelButton), static () => new Library.BezelButton()),
        new(nameof(Library.BezelRepeatButton), static () => new Library.BezelRepeatButton()),
        new(nameof(Library.BezelToggleButton), static () => new Library.BezelToggleButton()),
        new(nameof(Library.Border), static () => new Library.Border()),
        new(nameof(Library.BreadcrumbBar), static () => new Library.BreadcrumbBar()),
        new(nameof(Library.BreadcrumbBarItem), static () => new Library.BreadcrumbBarItem()),
        new(nameof(Library.BusyOverlay), static () => new Library.BusyOverlay()),
        new(nameof(Library.Button), static () => new Library.Button()),
        new(nameof(Library.Calendar), static () => new Library.Calendar()),
        new(nameof(Library.CalendarDatePicker), static () => new Library.CalendarDatePicker()),
        new(nameof(Library.Card), static () => new Library.Card()),
        new(nameof(Library.CardAction), static () => new Library.CardAction()),
        new(nameof(Library.CardColor), static () => new Library.CardColor()),
        new(nameof(Library.CardControl), static () => new Library.CardControl()),
        new(nameof(Library.CardExpander), static () => new Library.CardExpander()),
        new(nameof(Library.CheckBox), static () => new Library.CheckBox()),
        new(nameof(Library.CheckBoxModern), static () => new Library.CheckBoxModern()),
        new(nameof(Library.Chip), static () => new Library.Chip()),
        new(nameof(Library.ChipGroup), static () => new Library.ChipGroup()),
    ];

    /// <summary>Lists group 2 of the controls.</summary>
    /// <returns>The factories.</returns>
    private static ControlFactory[] Group2() =>
    [
        new(nameof(Library.CircularGauge), static () => new Library.CircularGauge()),
        new(nameof(Library.ClientAreaBorder), static () => new Library.ClientAreaBorder()),
        new(nameof(Library.ColorDisplay), static () => new Library.ColorDisplay()),
        new(nameof(Library.ColorPicker), static () => new Library.ColorPicker()),
        new(nameof(Library.ColorSelector), static () => new Library.ColorSelector()),
        new(nameof(Library.ComboBox), static () => new Library.ComboBox()),
        new(nameof(Library.CommandButton), static () => new Library.CommandButton()),
        new(nameof(Library.ContentDialog), static () => new Library.ContentDialog()),
        new(nameof(Library.ContextMenu), static () => new Library.ContextMenu()),
        new(nameof(Library.DataFilterPanel), static () => new Library.DataFilterPanel()),
        new(nameof(Library.DataGrid), static () => new Library.DataGrid()),
        new(nameof(Library.DataPager), static () => new Library.DataPager()),
        new(nameof(Library.DatePicker), static () => new Library.DatePicker()),
        new(nameof(Library.DateTimePicker), static () => new Library.DateTimePicker()),
        new(nameof(Library.DateTimeRangePicker), static () => new Library.DateTimeRangePicker()),
        new(nameof(Library.DropDownButton), static () => new Library.DropDownButton()),
        new(nameof(Library.DynamicScrollBar), static () => new Library.DynamicScrollBar()),
        new(nameof(Library.DynamicScrollViewer), static () => new Library.DynamicScrollViewer()),
        new(nameof(Library.EmptyState), static () => new Library.EmptyState()),
        new(nameof(Library.Expander), static () => new Library.Expander()),
        new(nameof(Library.FilterBar), static () => new Library.FilterBar()),
        new(nameof(Library.FontIcon), static () => new Library.FontIcon()),
        new(nameof(Library.FormattedTextPresenter), static () => new Library.FormattedTextPresenter()),
        new(nameof(Library.Frame), static () => new Library.Frame()),
        new(nameof(Library.Gauges), static () => new Library.Gauges()),
        new(nameof(Library.GelButton), static () => new Library.GelButton()),
        new(nameof(Library.GelRepeatButton), static () => new Library.GelRepeatButton()),
        new(nameof(Library.GelToggleButton), static () => new Library.GelToggleButton()),
        new(nameof(Library.GifImage), static () => new Library.GifImage()),
        new(nameof(Library.Grid), static () => new Library.Grid()),
    ];

    /// <summary>Lists group 3 of the controls.</summary>
    /// <returns>The factories.</returns>
    private static ControlFactory[] Group3() =>
    [
        new(nameof(Library.GridView), static () => new Library.GridView()),
        new(nameof(Library.GroupBox), static () => new Library.GroupBox()),
        new(nameof(Library.HexColorTextBox), static () => new Library.HexColorTextBox()),
        new(nameof(Library.HueSlider), static () => new Library.HueSlider()),
        new(nameof(Library.HyperlinkButton), static () => new Library.HyperlinkButton()),
        new(nameof(Library.IconElement), static () => new Library.IconElement()),
        new(nameof(Library.IconSourceElement), static () => new Library.IconSourceElement()),
        new(nameof(Library.Image), static () => new Library.Image()),
        new(nameof(Library.ImageIcon), static () => new Library.ImageIcon()),
        new(nameof(Library.InfoBadge), static () => new Library.InfoBadge()),
        new(nameof(Library.InfoBar), static () => new Library.InfoBar()),
        new(nameof(Library.ItemsControl), static () => new Library.ItemsControl()),
        new(nameof(Library.Label), static () => new Library.Label()),
        new(nameof(Library.ListBox), static () => new Library.ListBox()),
        new(nameof(Library.ListView), static () => new Library.ListView()),
        new(nameof(Library.LoadingScreen), static () => new Library.LoadingScreen()),
        new(nameof(Library.Menu), static () => new Library.Menu()),
        new(nameof(Library.MenuItem), static () => new Library.MenuItem()),
        new(nameof(Library.NavigationControls), static () => new Library.NavigationControls()),
        new(nameof(Library.NavigationUserControl), static () => new Library.NavigationUserControl()),
        new(nameof(Library.NavigationView), static () => new Library.NavigationView()),
        new(nameof(Library.NavigationViewItem), static () => new Library.NavigationViewItem()),
        new(nameof(Library.NavigationViewItemHeader), static () => new Library.NavigationViewItemHeader()),
        new(nameof(Library.NavigationViewItemSeparator), static () => new Library.NavigationViewItemSeparator()),
        new(nameof(Library.NumberBox), static () => new Library.NumberBox()),
        new(nameof(Library.NumberPad), static () => new Library.NumberPad()),
        new(nameof(Library.NumericPushButton), static () => new Library.NumericPushButton()),
        new(nameof(Library.Page), static () => new Library.Page()),
        new(nameof(Library.PagedDocumentPresenter), static () => new Library.PagedDocumentPresenter()),
        new(nameof(Library.PasswordBox), static () => new Library.PasswordBox()),
    ];

    /// <summary>Lists group 4 of the controls.</summary>
    /// <returns>The factories.</returns>
    private static ControlFactory[] Group4() =>
    [
        new(nameof(Library.PathIcon), static () => new Library.PathIcon()),
        new(nameof(Library.PersonPicture), static () => new Library.PersonPicture()),
        new(nameof(Library.ProcessValueIndicator), static () => new Library.ProcessValueIndicator()),
        new(nameof(Library.ProgressBar), static () => new Library.ProgressBar()),
        new(nameof(Library.ProgressRing), static () => new Library.ProgressRing()),
        new(nameof(Library.PropertyGridLite), static () => new Library.PropertyGridLite()),
        new(nameof(Library.RadioButton), static () => new Library.RadioButton()),
        new(nameof(Library.RatingControl), static () => new Library.RatingControl()),
        new(nameof(Library.ReactiveFormField), static () => new Library.ReactiveFormField()),
        new(nameof(Library.RichTextBox), static () => new Library.RichTextBox()),
        new(nameof(Library.RichTextEditorRibbon), static () => new Library.RichTextEditorRibbon()),
        new(nameof(Library.ScrollBar), static () => new Library.ScrollBar()),
        new(nameof(Library.ScrollViewer), static () => new Library.ScrollViewer()),
        new(nameof(Library.SearchBox), static () => new Library.SearchBox()),
        new(nameof(Library.SegmentedControl), static () => new Library.SegmentedControl()),
        new(nameof(Library.Separator), static () => new Library.Separator()),
        new(nameof(Library.Slider), static () => new Library.Slider()),
        new(nameof(Library.Snackbar), static () => new Library.Snackbar()),
        new(nameof(Library.SnackbarPresenter), static () => new Library.SnackbarPresenter()),
        new(nameof(Library.SplitButton), static () => new Library.SplitButton()),
        new(nameof(Library.SquareSlider), static () => new Library.SquareSlider()),
        new(nameof(Library.StackPanel), static () => new Library.StackPanel()),
        new(nameof(Library.StatusBar), static () => new Library.StatusBar()),
        new(nameof(Library.Stepper), static () => new Library.Stepper()),
        new(nameof(Library.SymbolIcon), static () => new Library.SymbolIcon()),
        new(nameof(Library.TabControl), static () => new Library.TabControl()),
        new(nameof(Library.TabView), static () => new Library.TabView()),
        new(nameof(Library.TextBlock), static () => new Library.TextBlock()),
        new(nameof(Library.TextBox), static () => new Library.TextBox()),
        new(nameof(Library.ThemeSwitcher), static () => new Library.ThemeSwitcher()),
    ];

    /// <summary>Lists group 5 of the controls.</summary>
    /// <returns>The factories.</returns>
    private static ControlFactory[] Group5() =>
    [
        new(nameof(Library.ThumbRate), static () => new Library.ThumbRate()),
        new(nameof(Library.TimePicker), static () => new Library.TimePicker()),
        new(nameof(Library.TitleBar), static () => new Library.TitleBar()),
        new(nameof(Library.ToggleButton), static () => new Library.ToggleButton()),
        new(nameof(Library.ToggleSwitch), static () => new Library.ToggleSwitch()),
        new(nameof(Library.ToolBar), static () => new Library.ToolBar()),
        new(nameof(Library.ToolTip), static () => new Library.ToolTip()),
        new(nameof(Library.TreeGrid), static () => new Library.TreeGrid()),
        new(nameof(Library.TreeView), static () => new Library.TreeView()),
        new(nameof(Library.ValidationSummary), static () => new Library.ValidationSummary()),
        new(nameof(Library.VirtualizingGridView), static () => new Library.VirtualizingGridView()),
        new(nameof(Library.VirtualizingItemsControl), static () => new Library.VirtualizingItemsControl()),
        new(nameof(Library.VirtualizingWrapPanel), static () => new Library.VirtualizingWrapPanel()),
    ];
}
