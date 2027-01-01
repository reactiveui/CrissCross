// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.WPF.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
using PortableColorPicker = CrissCross.Reactive.WPF.UI.PortableColorPicker;
#else
using AppBarButton = CrissCross.WPF.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
using PortableColorPicker = CrissCross.WPF.UI.PortableColorPicker;
#endif
using IYAxis = CrissCross.Plot.IYAxis;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The plot settings popup of the live chart control.</summary>
public partial class LiveChart
{
    /// <summary>Gets the plot control that the settings popup changes.</summary>
    private WpfPlot SettingsPlot => ViewModel!.WpfPlot1vm!;

    /// <summary>Checks whether a press closes the settings popup: the left button going down on the button that opens it.</summary>
    /// <param name="isOpen">Whether the popup is open.</param>
    /// <param name="button">The button that changed.</param>
    /// <param name="state">The state of the button.</param>
    /// <param name="routedEvent">The event that reported it.</param>
    /// <param name="triggerSize">The size of the settings button.</param>
    /// <param name="position">The pointer position within the settings button.</param>
    /// <returns><see langword="true"/> if the popup must close and the press must go no further.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool ClosesSettings(bool isOpen, MouseButton button, MouseButtonState state, RoutedEvent? routedEvent, Size triggerSize, Point position) =>
        isOpen
        && button == MouseButton.Left
        && state == MouseButtonState.Pressed
        && routedEvent == Mouse.PreviewMouseDownEvent
        && new Rect(default(Point), triggerSize).Contains(position);

    /// <summary>Adds a control to the end of a panel.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="child">The control.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Append(Panel panel, UIElement child) => _ = panel.Children.Add(child);

    /// <summary>Creates the list that picks a vertical axis.</summary>
    /// <param name="axes">The axes to offer.</param>
    /// <returns>The list, which shows each axis by its label.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ComboBox CreateAxisPicker(List<IYAxis> axes) =>
        new() { ItemsSource = axes, DisplayMemberPath = "Label.Text", ToolTip = "Select the vertical axis whose range will be set." };

    /// <summary>Adds an unbound numeric value input.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The value label.</param>
    /// <param name="value">The initial value.</param>
    /// <returns>The value editor.</returns>
    private static TextBox AddValueInput(Panel panel, string label, double value)
    {
        _ = panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new(0, InputSpacing, 0, LabelSpacing) });
        var input = new TextBox { Text = value.ToString(CultureInfo.CurrentCulture), ToolTip = label };
        _ = panel.Children.Add(input);
        return input;
    }

    /// <summary>Adds a control description.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The control label.</param>
    /// <param name="description">The control description.</param>
    private static void AddDescription(Panel panel, string label, string description)
    {
        if (label.Length > 0)
        {
            _ = panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, FontWeight = FontWeights.SemiBold, Margin = new(0, SectionSpacing, 0, LabelSpacing) });
        }

        _ = panel.Children.Add(new TextBlock { Text = description, Foreground = Brushes.LightGray, TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, DescriptionSpacing) });
    }

    /// <summary>Adds a bound toggle.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The toggle label.</param>
    /// <param name="description">The toggle description.</param>
    /// <param name="source">The settings source.</param>
    /// <param name="property">The source property.</param>
    private static void AddBoundToggle(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var toggle = new CheckBox { Content = label, Foreground = Brushes.White, ToolTip = description };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = toggle.SetBinding(ToggleButton.IsCheckedProperty, binding);
        _ = panel.Children.Add(toggle);
    }

    /// <summary>Adds a bound value editor.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The editor label.</param>
    /// <param name="description">The editor description.</param>
    /// <param name="source">The settings source.</param>
    /// <param name="property">The source property.</param>
    private static void AddBoundEditor(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var editor = new TextBox { ToolTip = description, Margin = new(0, 0, 0, DescriptionSpacing) };
        _ = editor.SetBinding(TextBox.TextProperty, CreateSettingsBinding(source, property));
        _ = panel.Children.Add(editor);
    }

    /// <summary>Adds a color swatch that opens the portable color picker.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="source">The series settings.</param>
    private static void AddBoundColorPicker(Panel panel, object source)
    {
        const string description = "Select the color swatch to choose a series color and transparency. Changes apply immediately.";
        AddDescription(panel, "Color", description);
        var picker = new PortableColorPicker { Height = ColorPickerHeight, ToolTip = description, Margin = new(0, 0, 0, DescriptionSpacing), ShowAlpha = true };
        System.Windows.Automation.AutomationProperties.SetName(picker, "Series color");
        var binding = new Binding(nameof(ChartObjects.Color))
        {
            Source = source,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            Converter = new PlotSettingsColorConverter(),
        };
        _ = picker.SetBinding(PortableColorPicker.SelectedColorProperty, binding);
        _ = panel.Children.Add(picker);
    }

    /// <summary>Adds a bound choice editor.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The choice label.</param>
    /// <param name="description">The choice description.</param>
    /// <param name="source">The settings source.</param>
    /// <param name="property">The source property.</param>
    /// <param name="choices">The available choices.</param>
    private static void AddBoundChoice(Panel panel, string label, string description, object source, string property, Array choices)
    {
        AddDescription(panel, label, description);
        var editor = new ComboBox { ItemsSource = choices, ToolTip = description };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = editor.SetBinding(Selector.SelectedItemProperty, binding);
        _ = panel.Children.Add(editor);
    }

    /// <summary>Creates an immediate, validated settings binding.</summary>
    /// <param name="source">The settings source.</param>
    /// <param name="property">The source property.</param>
    /// <returns>The settings binding.</returns>
    private static Binding CreateSettingsBinding(object source, string property)
    {
        var binding = new Binding(property)
        {
            Source = source,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
            ValidatesOnExceptions = true,
            ValidatesOnDataErrors = true,
        };
        if (property is nameof(NumberPointsPlotted) or nameof(ChartObjects.LineWidth))
        {
            binding.ValidationRules.Add(new SettingsValueValidationRule(property));
        }

        return binding;
    }

    /// <summary>Adds a described AppBar action.</summary>
    /// <param name="panel">The target panel.</param>
    /// <param name="label">The action label.</param>
    /// <param name="description">The action description.</param>
    /// <param name="action">The action to execute.</param>
    /// <param name="stateIcon">The icon for the current feature state.</param>
    private void AddAction(Panel panel, string label, string description, Action action, Func<AppBarIcons>? stateIcon = null)
    {
        var button = new AppBarButton { Icon = stateIcon?.Invoke() ?? ActionIcon(label), ToolTip = description, HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
        System.Windows.Automation.AutomationProperties.SetName(button, label);
        System.Windows.Automation.AutomationProperties.SetHelpText(button, description);
        if (stateIcon is not null)
        {
            _settingsActions.Add(new(button, stateIcon));
        }

        button.Click += (_, _) =>
        {
            action();
            UpdateSettingsActionIcons();
        };
        var row = new DockPanel { Margin = new(0, DescriptionSpacing, 0, DescriptionSpacing) };
        DockPanel.SetDock(button, Dock.Left);
        _ = row.Children.Add(button);
        var text = new StackPanel { Margin = new(InputSpacing, 0, 0, 0) };
        AddDescription(text, label, description);
        _ = row.Children.Add(text);
        _ = panel.Children.Add(row);
    }

    /// <summary>Opens an editor for plot-wide and attached-series settings.</summary>
    private void OpenPlotSettings()
    {
        if (_state.SettingsPopup is { IsOpen: true })
        {
            _state.SettingsPopup.IsOpen = false;
            return;
        }

        _settingsActions.Clear();
        var panel = new StackPanel { Margin = new(PopupPadding), Width = PopupWidth };
        AddDescription(panel, "Plot settings", "Changes apply immediately. Expand a series below to configure its attached feed.");
        AddPlotActions(panel);
        AddPlotEditors(panel);
        AddSeriesEditors(panel);

        var nextSettingsPopup = new Popup
        {
            PlacementTarget = PlotSettings,
            Placement = PlacementMode.Bottom,
            StaysOpen = false,
            AllowsTransparency = true,
            Child = new Border
            {
                Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(PopupBackgroundRedGreen, PopupBackgroundRedGreen, PopupBackgroundBlue)),
                BorderBrush = Brushes.Gray,
                BorderThickness = new(1),
                Child = new ScrollViewer { MaxHeight = Math.Max(MinimumPopupHeight, ActualHeight - PopupHeightInset), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panel },
            },
        };
        _state = _state with { SettingsPopup = nextSettingsPopup };
        _state.SettingsPopup.Opened += SettingsPopup_Opened;
        _state.SettingsPopup.Closed += SettingsPopup_Closed;
        _state.SettingsPopup.IsOpen = true;
    }

    /// <summary>Observes input before automatic popup dismissal.</summary>
    /// <param name="sender">The opened popup.</param>
    /// <param name="e">The popup event.</param>
    private void SettingsPopup_Opened(object? sender, EventArgs e) => InputManager.Current.PreProcessInput += SettingsPopup_PreProcessInput;

    /// <summary>Releases the popup input observer when the popup closes.</summary>
    /// <param name="sender">The closed popup.</param>
    /// <param name="e">The popup event.</param>
    private void SettingsPopup_Closed(object? sender, EventArgs e) => InputManager.Current.PreProcessInput -= SettingsPopup_PreProcessInput;

    /// <summary>Closes the popup when its trigger is pressed without reopening it on the subsequent click.</summary>
    /// <param name="sender">The input manager.</param>
    /// <param name="e">The pending input.</param>
    [ExcludeFromCodeCoverage]
    private void SettingsPopup_PreProcessInput(object sender, PreProcessInputEventArgs e)
    {
        if (e.StagingItem.Input is not MouseButtonEventArgs mouse
            || !ClosesSettings(_state.SettingsPopup is { IsOpen: true }, mouse.ChangedButton, mouse.ButtonState, mouse.RoutedEvent, PlotSettings.RenderSize, mouse.GetPosition(PlotSettings)))
        {
            return;
        }

        _state.SettingsPopup!.IsOpen = false;
        e.Cancel();
    }

    /// <summary>Rejects an invalid point count or line width before the chart changes.</summary>
    /// <param name="property">The property being edited.</param>
    internal sealed class SettingsValueValidationRule(string property) : ValidationRule
    {
        /// <inheritdoc />
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var text = value as string ?? string.Empty;
            if (property == nameof(NumberPointsPlotted))
            {
                return ChartInputValidation.IsPointCount(text, cultureInfo)
                    ? ValidationResult.ValidResult
                    : new ValidationResult(false, "Enter a positive integer point count.");
            }

            return ChartInputValidation.IsLineWidth(text, cultureInfo)
                ? ValidationResult.ValidResult
                : new(false, "Enter a finite, nonnegative line width.");
        }
    }
}
