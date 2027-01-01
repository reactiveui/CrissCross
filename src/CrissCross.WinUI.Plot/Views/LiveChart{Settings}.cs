// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.WinUI.UI.Controls.AppBarIcons;
using PortableColorPicker = CrissCross.Reactive.WinUI.UI.PortableColorPicker;
#else
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.WinUI.UI.Controls.AppBarIcons;
using PortableColorPicker = CrissCross.WinUI.UI.PortableColorPicker;
#endif
using Horizontal = Microsoft.UI.Xaml.HorizontalAlignment;
using IYAxis = CrissCross.Plot.IYAxis;
using Vertical = Microsoft.UI.Xaml.VerticalAlignment;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <content>The WinUI controls of the plot settings popup. The list of settings is shared with the other platforms.</content>
public partial class LiveChart
{
    /// <summary>The opaque alpha of the popup background.</summary>
    private const byte Opaque = 255;

    /// <summary>Gets the plot control the settings act on.</summary>
    private WinUiPlot SettingsPlot => ViewModel!.WinUiPlot1vm!;

    /// <summary>Writes the text of an editor to its setting, when the text is valid.</summary>
    /// <param name="binding">The setting.</param>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <returns>Whether the setting took the text.</returns>
    internal static bool Commit(SettingsBinding binding, string? text, CultureInfo culture)
    {
        if (!SettingsBinding.TryParse(binding.Kind, text, culture, out var value))
        {
            return false;
        }

        binding.Write(value);
        return true;
    }

    /// <summary>Keeps a control up to date with its setting while the control is shown.</summary>
    /// <param name="control">The control.</param>
    /// <param name="binding">The setting.</param>
    /// <param name="update">Shows the current value in the control.</param>
    internal static void Follow(FrameworkElement control, SettingsBinding binding, Action update)
    {
        SerialDisposable watch = new();
        update();
        control.Loaded += (_, _) =>
        {
            update();
            watch.Disposable = binding.Watch(update);
        };
        control.Unloaded += (_, _) => watch.Disposable = null;
    }

    /// <summary>Adds a control to the end of a panel.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="child">The control.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Append(Panel panel, UIElement child) => panel.Children.Add(child);

    /// <summary>Makes the list that chooses a vertical axis. Each entry carries its axis.</summary>
    /// <param name="axes">The vertical axes.</param>
    /// <returns>The list.</returns>
    private static ComboBox CreateAxisPicker(List<IYAxis> axes)
    {
        ComboBox picker = new();
        ToolTipService.SetToolTip(picker, "Select the vertical axis whose range will be set.");
        foreach (var axis in axes)
        {
            picker.Items.Add(new ComboBoxItem { Content = axis.Label.Text, Tag = axis });
        }

        return picker;
    }

    /// <summary>Gets the vertical axis chosen in a list made by <see cref="CreateAxisPicker"/>.</summary>
    /// <param name="picker">The list.</param>
    /// <returns>The axis, or <see langword="null"/> when none is chosen.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static IYAxis? SelectedAxis(ComboBox picker) => (picker.SelectedItem as ComboBoxItem)?.Tag as IYAxis;

    /// <summary>Makes a list that chooses one of some values, shown by name.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="choices">The values.</param>
    /// <param name="selected">The value chosen at first.</param>
    /// <returns>The list.</returns>
    private static ComboBox CreateChoicePicker<T>(T[] choices, T selected)
        where T : struct, Enum
    {
        ComboBox picker = new();
        foreach (var choice in choices)
        {
            picker.Items.Add(choice.ToString());
        }

        picker.SelectedIndex = Array.IndexOf(choices, selected);
        return picker;
    }

    /// <summary>Gets the value chosen in a list made by <see cref="CreateChoicePicker{T}"/>.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="picker">The list.</param>
    /// <returns>The value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static T SelectedChoice<T>(ComboBox picker)
        where T : struct, Enum =>
        GetSettingsChoices<T>()[picker.SelectedIndex];

    /// <summary>Adds a labelled box for a number that is read when an action is applied.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <param name="value">The number shown at first.</param>
    /// <returns>The box.</returns>
    private static TextBox AddValueInput(Panel panel, string label, double value)
    {
        panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new(0, InputSpacing, 0, LabelSpacing) });
        TextBox input = new() { Text = value.ToString(CultureInfo.CurrentCulture) };
        ToolTipService.SetToolTip(input, label);
        AutomationProperties.SetName(input, label);
        panel.Children.Add(input);
        return input;
    }

    /// <summary>Adds a heading, when there is one, and a line of help below it.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The heading, or an empty string for none.</param>
    /// <param name="description">The help.</param>
    private static void AddDescription(Panel panel, string label, string description)
    {
        if (label.Length > 0)
        {
            panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, FontWeight = FontWeights.SemiBold, Margin = new(0, SectionSpacing, 0, LabelSpacing) });
        }

        panel.Children.Add(new TextBlock { Text = description, Foreground = Brushes.LightGray, TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, DescriptionSpacing) });
    }

    /// <summary>Adds a check box for an on or off setting. A change applies at once.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <param name="description">The help.</param>
    /// <param name="source">The chart, series settings or chart item that holds the setting.</param>
    /// <param name="property">The name of the property.</param>
    private static void AddBoundToggle(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var binding = SettingsBinding.Create(source, property);
        CheckBox toggle = new() { Content = label, Foreground = Brushes.White };
        ToolTipService.SetToolTip(toggle, description);
        RoutedEventHandler toggled = (_, _) => binding.Write(toggle.IsChecked == true);
        toggle.Checked += toggled;
        toggle.Unchecked += toggled;
        Follow(toggle, binding, () => toggle.IsChecked = (bool)binding.Read()!);
        panel.Children.Add(toggle);
    }

    /// <summary>Adds a text box for a setting. The setting takes the text when the box loses the focus, and text that is not valid is reported below the box.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <param name="description">The help.</param>
    /// <param name="source">The chart, series settings or chart item that holds the setting.</param>
    /// <param name="property">The name of the property.</param>
    private static void AddBoundEditor(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var binding = SettingsBinding.Create(source, property);
        TextBox editor = new() { Margin = new(0, 0, 0, DescriptionSpacing) };
        TextBlock error = new() { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        ToolTipService.SetToolTip(editor, description);
        AutomationProperties.SetName(editor, label);
        editor.LostFocus += (_, _) => error.Text = Commit(binding, editor.Text, CultureInfo.CurrentCulture) ? string.Empty : SettingsBinding.InvalidMessage(binding.Kind);
        Follow(editor, binding, () => editor.Text = SettingsBinding.Format(binding.Read(), CultureInfo.CurrentCulture));
        panel.Children.Add(editor);
        panel.Children.Add(error);
    }

    /// <summary>Adds a color picker for the color of a series. A change applies at once.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="source">The series settings or chart item that holds the color.</param>
    private static void AddBoundColorPicker(Panel panel, object source)
    {
        const string description = "Select the color swatch to choose a series color and transparency. Changes apply immediately.";
        AddDescription(panel, "Color", description);
        var binding = SettingsBinding.Create(source, nameof(ChartObjects.Color));
        PortableColorPicker picker = new() { Height = ColorPickerHeight, Margin = new(0, 0, 0, DescriptionSpacing), ShowAlpha = true };
        ToolTipService.SetToolTip(picker, description);
        AutomationProperties.SetName(picker, "Series color");
        _ = picker.RegisterPropertyChangedCallback(
            PortableColorPicker.SelectedColorProperty,
            (_, _) =>
            {
                // The picker is also set from the setting, and writing that same color back would start a loop.
                if (picker.SelectedColor == Brushes.ToColor((string?)binding.Read()))
                {
                    return;
                }

                binding.Write(Brushes.ToHex(picker.SelectedColor));
            });
        Follow(picker, binding, () => picker.SelectedColor = Brushes.ToColor((string?)binding.Read()));
        panel.Children.Add(picker);
    }

    /// <summary>Adds a list for a setting that is one of some values. A change applies at once.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <param name="description">The help.</param>
    /// <param name="source">The chart, series settings or chart item that holds the setting.</param>
    /// <param name="property">The name of the property.</param>
    /// <param name="choices">The values.</param>
    private static void AddBoundChoice(Panel panel, string label, string description, object source, string property, Array choices)
    {
        AddDescription(panel, label, description);
        var binding = SettingsBinding.Create(source, property);
        ComboBox editor = new();
        ToolTipService.SetToolTip(editor, description);
        AutomationProperties.SetName(editor, label);
        foreach (var choice in choices)
        {
            editor.Items.Add(choice.ToString());
        }

        editor.SelectionChanged += (_, _) =>
        {
            if (editor.SelectedIndex < 0)
            {
                return;
            }

            binding.Write(choices.GetValue(editor.SelectedIndex));
        };
        Follow(editor, binding, () => editor.SelectedIndex = Array.IndexOf(choices, binding.Read()));
        panel.Children.Add(editor);
    }

    /// <summary>Adds a button with a heading and a line of help beside it.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The heading, which also names the button.</param>
    /// <param name="description">The help.</param>
    /// <param name="action">What the button does.</param>
    /// <param name="stateIcon">Gets the icon for the current state, or <see langword="null"/> for an action that shows no state.</param>
    private void AddAction(Panel panel, string label, string description, Action action, Func<AppBarIcons>? stateIcon = null)
    {
        AppBarButton button = new() { Icon = stateIcon?.Invoke() ?? ActionIcon(label), HorizontalAlignment = Horizontal.Left, VerticalAlignment = Vertical.Top };
        ToolTipService.SetToolTip(button, description);
        AutomationProperties.SetName(button, label);
        AutomationProperties.SetHelpText(button, description);
        if (stateIcon is not null)
        {
            _settingsActions.Add(new(button, stateIcon));
        }

        button.Click += (_, _) =>
        {
            action();
            UpdateSettingsActionIcons();
        };

        Grid row = new() { Margin = new(0, DescriptionSpacing, 0, DescriptionSpacing) };
        row.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new());
        row.Children.Add(button);
        StackPanel text = new() { Margin = new(InputSpacing, 0, 0, 0) };
        AddDescription(text, label, description);
        Grid.SetColumn(text, 1);
        row.Children.Add(text);
        panel.Children.Add(row);
    }

    /// <summary>Opens the plot settings below the settings button, or closes them when they are open.</summary>
    private void OpenPlotSettings()
    {
        if (_state.SettingsPopup is { IsOpen: true })
        {
            _state.SettingsPopup.IsOpen = false;
            return;
        }

        _settingsActions.Clear();
        StackPanel panel = new() { Margin = new(PopupPadding), Width = PopupWidth };
        AddDescription(panel, "Plot settings", "Changes apply immediately. Expand a series below to configure its attached feed.");
        AddPlotActions(panel);
        AddPlotEditors(panel);
        AddSeriesEditors(panel);

        Popup popup = new()
        {
            IsLightDismissEnabled = true,
            VerticalOffset = _plotSettings.Margin.Top + _plotSettings.ActualHeight,
            Child = new Border
            {
                Background = new SolidColorBrush(Windows.UI.Color.FromArgb(Opaque, PopupBackgroundRedGreen, PopupBackgroundRedGreen, PopupBackgroundBlue)),
                BorderBrush = Brushes.Gray,
                BorderThickness = new(1),
                Child = new ScrollViewer { MaxHeight = Math.Max(MinimumPopupHeight, ActualHeight - PopupHeightInset), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panel },
            },
        };

        // A closed popup leaves the chart, so the editors in it stop watching their settings.
        popup.Closed += (_, _) => _ = _chartArea.Children.Remove(popup);
        _chartArea.Children.Add(popup);
        _state = _state with { SettingsPopup = popup };
        popup.IsOpen = true;
    }
}
