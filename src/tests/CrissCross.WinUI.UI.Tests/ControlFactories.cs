// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Makes each control of the library that a user can create without arguments, without reflection.</summary>
internal static class ControlFactories
{
    /// <summary>Gets the names of the controls that show content.</summary>
    internal static SortedSet<string> ContentNames { get; } = new(StringComparer.Ordinal);

    /// <summary>Gets the factory of each control, by the full name of its type.</summary>
    internal static SortedDictionary<string, Func<Control>> All { get; } = Create();

    /// <summary>Builds the list.</summary>
    /// <returns>The factories.</returns>
    private static SortedDictionary<string, Func<Control>> Create()
    {
        var factories = new SortedDictionary<string, Func<Control>>(StringComparer.Ordinal);
        AddFromAlphaSlider(factories);
        AddFromDateTimeRangePicker(factories);
        AddFromPasswordBox(factories);
        AddFromVirtualizingItemsControl(factories);
        return factories;
    }

    /// <summary>Adds the controls from AlphaSlider to DataPager.</summary>
    /// <param name="factories">The list to add to.</param>
    private static void AddFromAlphaSlider(SortedDictionary<string, Func<Control>> factories)
    {
        Add<AlphaSlider>(factories);
        Add<AppBar>(factories);
        Add<ColorDisplay>(factories);
        Add<ColorSliders>(factories);
        Add<Controls.AccessText>(factories);
        AddContent<Controls.AlarmBanner>(factories);
        Add<Controls.Alarms>(factories);
        AddContent<Controls.Anchor>(factories);
        AddContent<Controls.AppBarButton>(factories);
        AddContent<Controls.AsyncCommandButton>(factories);
        Add<Controls.AutoSuggestBox>(factories);
        Add<Controls.BBCodeBlock>(factories);
        AddContent<Controls.Badge>(factories);
        AddContent<Controls.BezelButton>(factories);
        AddContent<Controls.BezelRepeatButton>(factories);
        AddContent<Controls.BezelToggleButton>(factories);
        Add<Controls.BreadcrumbBar>(factories);
        AddContent<Controls.BreadcrumbBarItem>(factories);
        AddContent<Controls.BusyOverlay>(factories);
        AddContent<Controls.Button>(factories);
        Add<Controls.Calendar>(factories);
        AddContent<Controls.CalendarDatePicker>(factories);
        AddContent<Controls.Card>(factories);
        AddContent<Controls.CardAction>(factories);
        Add<Controls.CardColor>(factories);
        AddContent<Controls.CardControl>(factories);
        AddContent<Controls.CardExpander>(factories);
        AddContent<Controls.CheckBox>(factories);
        Add<Controls.CheckBoxModern>(factories);
        Add<Controls.Chip>(factories);
        Add<Controls.ChipGroup>(factories);
        Add<Controls.CircularGauge>(factories);
        AddContent<Controls.ClientAreaBorder>(factories);
        Add<Controls.ColorPicker>(factories);
        Add<Controls.ComboBox>(factories);
        AddContent<Controls.CommandButton>(factories);
        AddContent<Controls.ContentDialog>(factories);
        Add<Controls.DataFilterPanel>(factories);
        Add<Controls.DataGrid>(factories);
        Add<Controls.DataPager>(factories);
    }

    /// <summary>Adds the controls from DateTimeRangePicker to PassiveScrollViewer.</summary>
    /// <param name="factories">The list to add to.</param>
    private static void AddFromDateTimeRangePicker(SortedDictionary<string, Func<Control>> factories)
    {
        Add<Controls.DateTimeRangePicker>(factories);
        AddContent<Controls.DropDownButton>(factories);
        Add<Controls.DynamicScrollBar>(factories);
        AddContent<Controls.DynamicScrollViewer>(factories);
        AddContent<Controls.EmptyState>(factories);
        Add<Controls.FilterBar>(factories);
        AddContent<Controls.FluentNavigationWindowChrome>(factories);
        AddContent<Controls.FluentWindowChrome>(factories);
        AddContent<Controls.Flyout>(factories);
        AddContent<Controls.GelButton>(factories);
        AddContent<Controls.GelRepeatButton>(factories);
        AddContent<Controls.GelToggleButton>(factories);
        Add<Controls.GifImage>(factories);
        AddContent<Controls.GridViewColumnHeader>(factories);
        AddContent<Controls.GroupBox>(factories);
        AddContent<Controls.HyperlinkButton>(factories);
        Add<Controls.Image>(factories);
        Add<Controls.InfoBadge>(factories);
        AddContent<Controls.InfoBar>(factories);
        AddContent<Controls.Label>(factories);
        Add<Controls.ListView>(factories);
        AddContent<Controls.ListViewItem>(factories);
        AddContent<Controls.LoadingScreen>(factories);
        Add<Controls.Menu>(factories);
        Add<Controls.MenuBarItem>(factories);
        Add<Controls.MenuItem>(factories);
        AddContent<Controls.MessageBoxChrome>(factories);
        Add<Controls.NavigationUserControl>(factories);
        Add<Controls.NavigationVMBase>(factories);
        Add<Controls.NavigationVMLeft>(factories);
        Add<Controls.NavigationVMTop>(factories);
        Add<Controls.NavigationView>(factories);
        AddContent<Controls.NavigationViewContentPresenter>(factories);
        AddContent<Controls.NavigationViewItem>(factories);
        Add<Controls.NavigationViewItemHeader>(factories);
        Add<Controls.NavigationViewItemSeparator>(factories);
        Add<Controls.NumberBox>(factories);
        AddContent<Controls.NumericPushButton>(factories);
        Add<Controls.Page>(factories);
        AddContent<Controls.PassiveScrollViewer>(factories);
    }

    /// <summary>Adds the controls from PasswordBox to VirtualizingGridView.</summary>
    /// <param name="factories">The list to add to.</param>
    private static void AddFromPasswordBox(SortedDictionary<string, Func<Control>> factories)
    {
        Add<Controls.PasswordBox>(factories);
        Add<Controls.PersonPicture>(factories);
        Add<Controls.ProcessValueIndicator>(factories);
        Add<Controls.ProgressRing>(factories);
        Add<Controls.PropertyGridLite>(factories);
        AddContent<Controls.RadioButton>(factories);
        AddContent<Controls.RaisedBorder>(factories);
        AddContent<Controls.RatingControl>(factories);
        AddContent<Controls.ReactiveFormField>(factories);
        AddContent<Controls.ReactiveTreeItemHost>(factories);
        Add<Controls.ReactiveTreeView>(factories);
        Add<Controls.RichTextBox>(factories);
        Add<Controls.SearchBox>(factories);
        Add<Controls.SegmentedControl>(factories);
        Add<Controls.Separator>(factories);
        AddContent<Controls.SnackbarPresenter>(factories);
        AddContent<Controls.SplitButton>(factories);
        Add<Controls.StatusBar>(factories);
        AddContent<Controls.StatusBarItem>(factories);
        Add<Controls.StatusBarSeparator>(factories);
        Add<Controls.Stepper>(factories);
        Add<Controls.TabView>(factories);
        AddContent<Controls.TabViewItem>(factories);
        Add<Controls.TextBlock>(factories);
        Add<Controls.TextBox>(factories);
        Add<Controls.ThemeSwitcher>(factories);
        Add<Controls.ThumbRate>(factories);
        AddContent<Controls.TimePicker>(factories);
        Add<Controls.TitleBar>(factories);
        AddContent<Controls.TitleBarButton>(factories);
        AddContent<Controls.ToggleButton>(factories);
        AddContent<Controls.ToggleSwitch>(factories);
        AddContent<Controls.ToolBar>(factories);
        Add<Controls.TreeGrid>(factories);
        Add<Controls.TreeGridHeader>(factories);
        AddContent<Controls.TreeGridItem>(factories);
        Add<Controls.TreeView>(factories);
        AddContent<Controls.TreeViewItem>(factories);
        Add<Controls.ValidationSummary>(factories);
        Add<Controls.VirtualizingGridView>(factories);
    }

    /// <summary>Adds the controls from VirtualizingItemsControl to RgbColorSlider.</summary>
    /// <param name="factories">The list to add to.</param>
    private static void AddFromVirtualizingItemsControl(SortedDictionary<string, Func<Control>> factories)
    {
        Add<Controls.VirtualizingItemsControl>(factories);
        AddContent<Controls.WindowChrome>(factories);
        Add<DateTimePicker>(factories);
        Add<DualPickerControlBase>(factories);
        Add<HexColorTextBox>(factories);
        Add<HueSlider>(factories);
        Add<MessageBoxAsync>(factories);
        AddContent<ModernWindowChrome>(factories);
        Add<PickerControlBase>(factories);
        Add<PortableColorPicker>(factories);
        Add<SquarePicker>(factories);
        Add<SquareSlider>(factories);
        Add<StandardColorPicker>(factories);
        Add<UIExtensions.HslColorSlider>(factories);
        Add<UIExtensions.HsvColorSlider>(factories);
        Add<UIExtensions.RgbColorSlider>(factories);
    }

    /// <summary>Adds the factory of one control.</summary>
    /// <typeparam name="T">The control.</typeparam>
    /// <param name="factories">The list to add to.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Add<T>(SortedDictionary<string, Func<Control>> factories)
        where T : Control, new() =>factories.Add(typeof(T).FullName!, static () => new T());

    /// <summary>Adds the factory of a control that shows content.</summary>
    /// <typeparam name="T">The control.</typeparam>
    /// <param name="factories">The list to add to.</param>
    private static void AddContent<T>(SortedDictionary<string, Func<Control>> factories)
        where T : ContentControl, new()
    {
        Add<T>(factories);
        _ = ContentNames.Add(typeof(T).FullName!);
    }
}
