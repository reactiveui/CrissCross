// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
using C = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using C = CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the control theme tests share.</summary>
internal static class ControlThemePropertyFixtures
{
    /// <summary>The number of rows and variants sampled.</summary>
    internal const int Samples = 100;

    /// <summary>Lists the controls that are not as expected in any variant.</summary>
    /// <returns>A line for each.</returns>
    internal static string Failures()
    {
        var failures = new StringBuilder();
        foreach (var (create, expected) in Controls())
        {
            foreach (var variant in Variants())
            {
                var found = Describe(create, variant);
                if (found != expected)
                {
                    _ = failures.Append(create().GetType().Name).Append(" is ").Append(found).Append("; ");
                }
            }
        }

        return failures.ToString();
    }

    /// <summary>Gets the theme variants.</summary>
    /// <returns>Light, dark and high contrast.</returns>
    internal static ThemeVariant[] Variants() => [ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant];

    /// <summary>Shows a control and describes the theme it got.</summary>
    /// <param name="create">Makes the control.</param>
    /// <param name="variant">The theme variant.</param>
    /// <returns>The type whose theme it uses, and whether parts were built.</returns>
    internal static string Describe(Func<Control> create, ThemeVariant variant)
    {
        var control = create();
        var window = control as Window ?? new Window { Content = control };
        window.RequestedThemeVariant = variant;
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var isBuilt = control is TemplatedControl && control.GetVisualChildren().GetEnumerator().MoveNext();
            return $"{control.StyleKey.Name}{(isBuilt ? " built" : string.Empty)}";
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Gets every control with the theme it ought to get.</summary>
    /// <returns>The rows.</returns>
    internal static ThemedControl[] Controls() => [.. Group1(), .. Group2(), .. Group3(), .. Group4()];

    /// <summary>Gets the rows of group 1.</summary>
    /// <returns>Those rows.</returns>
    internal static ThemedControl[] Group1() =>
    [
        new(static () => new C.Alarms(), "Alarms built"),
        new(static () => new C.AlphaSlider(), "AlphaSlider built"),
        new(static () => new C.Anchor(), "Anchor built"),
        new(static () => new C.AppBarButton(), "AppBarButton built"),
        new(static () => new C.Arc(), "Arc"),
        new(static () => new C.AsyncCommandButton(), "AsyncCommandButton built"),
        new(static () => new C.Badge(), "Badge built"),
        new(static () => new C.BezelButton(), "BezelButton built"),
        new(static () => new C.BezelRepeatButton(), "BezelRepeatButton built"),
        new(static () => new C.BezelToggleButton(), "BezelToggleButton built"),
        new(static () => new C.Border(), "Border"),
        new(static () => new C.Button(), "Button built"),
        new(static () => new C.Calendar(), "Calendar built"),
        new(static () => new C.CalendarDatePicker(), "CalendarDatePicker built"),
        new(static () => new C.CardAction(), "CardAction built"),
        new(static () => new C.CardControl(), "CardControl built"),
        new(static () => new C.CardExpander(), "CardExpander built"),
        new(static () => new C.CheckBox(), "CheckBox built"),
        new(static () => new C.CheckBoxModern(), "CheckBoxModern built"),
        new(static () => new C.CircularGauge(), "CircularGauge built"),
        new(static () => new C.ClientAreaBorder(), "ClientAreaBorder"),
        new(static () => new C.ColorDisplay(), "ColorDisplay built"),
        new(static () => new C.ComboBox(), "ComboBox built"),
        new(static () => new C.CommandButton(), "CommandButton built"),
        new(static () => new C.DataGrid(), "DataGrid built"),
    ];

    /// <summary>Gets the rows of group 2.</summary>
    /// <returns>Those rows.</returns>
    internal static ThemedControl[] Group2() =>
    [
        new(static () => new C.DatePicker(), "DatePicker built"),
        new(static () => new C.DateTimePicker(), "DateTimePicker"),
        new(static () => new C.DropDownButton(), "DropDownButton built"),
        new(static () => new C.DynamicScrollBar(), "DynamicScrollBar built"),
        new(static () => new C.DynamicScrollViewer(), "DynamicScrollViewer built"),
        new(static () => new C.Expander(), "Expander built"),
        new(static () => new C.FluentNavigationWindow(), "FluentNavigationWindow built"),
        new(static () => new C.FluentWindow(), "FluentWindow built"),
        new(static () => new C.FontIcon(), "FontIcon"),
        new(static () => new C.Frame(), "Frame built"),
        new(static () => new C.Gauges(), "Gauges"),
        new(static () => new C.GelButton(), "GelButton built"),
        new(static () => new C.GelRepeatButton(), "GelRepeatButton built"),
        new(static () => new C.GelToggleButton(), "GelToggleButton built"),
        new(static () => new C.GifImage(), "GifImage"),
        new(static () => new C.Grid(), "Grid"),
        new(static () => new C.GridView(), "GridView built"),
        new(static () => new C.GroupBox(), "GroupBox built"),
        new(static () => new C.HexColorTextBox(), "HexColorTextBox built"),
        new(static () => new C.HueSlider(), "HueSlider built"),
        new(static () => new C.HyperlinkButton(), "HyperlinkButton built"),
        new(static () => new C.Image(), "Image"),
        new(static () => new C.InfoBadge(), "InfoBadge built"),
        new(static () => new C.InfoBar { IsOpen = true }, "InfoBar built"),
        new(static () => new C.ItemsControl(), "ItemsControl built"),
    ];

    /// <summary>Gets the rows of group 3.</summary>
    /// <returns>Those rows.</returns>
    internal static ThemedControl[] Group3() =>
    [
        new(static () => new C.Label(), "Label"),
        new(static () => new C.ListBox(), "ListBox built"),
        new(static () => new C.ListView(), "ListView built"),
        new(static () => new C.LoadingScreen(), "LoadingScreen built"),
        new(static () => new C.Menu(), "Menu built"),
        new(static () => new C.MessageBox(), "MessageBox built"),
        new(static () => new C.ModernWindow(), "ModernWindow built"),
        new(static () => new C.NavigationControls(), "NavigationControls built"),
        new(static () => new C.NavigationUserControl(), "NavigationUserControl built"),
        new(static () => new C.NavigationViewItemHeader(), "NavigationViewItemHeader built"),
        new(static () => new C.NavigationViewItemSeparator(), "NavigationViewItemSeparator built"),
        new(static () => new C.NumberBox(), "NumberBox built"),
        new(static () => new C.NumericPushButton(), "NumericPushButton built"),
        new(static () => new C.Page(), "Page built"),
        new(static () => new C.PersonPicture(), "PersonPicture built"),
        new(static () => new C.ProgressBar(), "ProgressBar built"),
        new(static () => new C.ProgressRing(), "ProgressRing built"),
        new(static () => new C.PropertyGridLite(), "PropertyGridLite built"),
        new(static () => new C.RadioButton(), "RadioButton built"),
        new(static () => new C.RichTextEditorRibbon(), "RichTextEditorRibbon built"),
        new(static () => new C.ScrollBar(), "ScrollBar built"),
        new(static () => new C.ScrollViewer(), "ScrollViewer built"),
        new(static () => new C.Separator(), "Separator built"),
        new(static () => new C.Slider(), "Slider built"),
        new(static () => new C.Snackbar(), "Snackbar built"),
    ];

    /// <summary>Gets the rows of group 4.</summary>
    /// <returns>Those rows.</returns>
    internal static ThemedControl[] Group4() =>
    [
        new(static () => new C.SplitButton(), "SplitButton built"),
        new(static () => new C.StackPanel(), "StackPanel"),
        new(static () => new C.StatusBar(), "StatusBar"),
        new(static () => new C.TabControl(), "TabControl built"),
        new(static () => new C.TabView(), "TabView built"),
        new(static () => new C.TextBlock(), "TextBlock"),
        new(static () => new C.TimePicker(), "TimePicker built"),
        new(static () => new C.ToggleButton(), "ToggleButton built"),
        new(static () => new C.ToggleSwitch(), "ToggleSwitch built"),
        new(static () => new C.ToolBar(), "ToolBar"),
        new(static () => new C.TreeView(), "TreeView built"),
        new(static () => new C.VirtualizingGridView(), "VirtualizingGridView built"),
        new(static () => new C.VirtualizingItemsControl(), "VirtualizingItemsControl built"),
        new(static () => new C.VirtualizingWrapPanel(), "VirtualizingWrapPanel"),
        new(static () => new C.Window(), "Window built"),
    ];
}
