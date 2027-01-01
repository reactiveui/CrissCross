// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.Avalonia.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.Avalonia.UI.Controls.SymbolRegular;
using PortableColorPicker = CrissCross.Reactive.Avalonia.UI.Controls.ColorPicker;
#else
using AppBarButton = CrissCross.Avalonia.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Avalonia.UI.Controls.SymbolRegular;
using PortableColorPicker = CrissCross.Avalonia.UI.Controls.ColorPicker;
#endif
using IYAxis = CrissCross.Plot.IYAxis;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Builds the popup where the user changes plot and data series settings.</summary>
public partial class LiveChart
{
    /// <summary>Gets the icon of the button that fits the axes.</summary>
    private static Func<AppBarIcons> FitIcon => static () => AppBarIcons.Zoom;

    /// <summary>Gets the icon of the button that adds a crosshair.</summary>
    private static Func<AppBarIcons> AddCrosshairIcon => static () => AppBarIcons.Add;

    /// <summary>Gets the icon of the button that clears the annotations.</summary>
    private static Func<AppBarIcons> ClearIcon => static () => AppBarIcons.Delete;

    /// <summary>Gets the icon of the button that applies the fixed ranges.</summary>
    private static Func<AppBarIcons> ApplyRangeIcon => static () => AppBarIcons.Zoom;

    /// <summary>Gets the icon of the button that reconnects the feeds.</summary>
    private static Func<AppBarIcons> ReconnectIcon => static () => AppBarIcons.Refresh;

    /// <summary>Gets the plot control that the settings popup changes.</summary>
    private AvaPlot SettingsPlot => ViewModel!.AvaPlot1vm!;

    /// <summary>Gets a value indicating whether the series selector outside the plot is shown.</summary>
    private bool IsSeriesSelectorShown => TopLegend.IsVisible || RightLegend.IsVisible;

    /// <summary>Adds a control to the end of a panel.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="child">The control.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Append(Panel panel, Control child) => panel.Children.Add(child);

    /// <summary>Creates the list that picks a vertical axis.</summary>
    /// <param name="axes">The axes to offer.</param>
    /// <returns>The list, which shows each axis by its label.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ComboBox CreateAxisPicker(List<IYAxis> axes) =>
        new() { ItemsSource = axes, ItemTemplate = new global::Avalonia.Controls.Templates.FuncDataTemplate<IYAxis>(static (item, _) => new TextBlock { Text = item?.Label.Text }) };

    /// <summary>Chooses the icon of the theme button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static AppBarIcons ThemeIcon() => AppBarIcons.FontColor;

    /// <summary>Adds a labelled text box for a number. The text box is not bound to a setting.</summary>
    /// <param name="panel">The panel that receives the label and text box.</param>
    /// <param name="label">The text shown above the text box.</param>
    /// <param name="value">The starting number, written in the current culture's format.</param>
    /// <returns>The new text box, so the caller can read what the user types.</returns>
    private static TextBox AddValueInput(Panel panel, string label, double value)
    {
        panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new(0, InputSpacing, 0, LabelSpacing) });
        var input = new TextBox { Text = value.ToString(CultureInfo.CurrentCulture), };
        panel.Children.Add(input);
        return input;
    }

    /// <summary>Adds a heading and an explanation for a setting.</summary>
    /// <param name="panel">The panel that receives the text.</param>
    /// <param name="label">The heading text. An empty string adds no heading.</param>
    /// <param name="description">The explanation, which wraps onto more lines as needed.</param>
    private static void AddDescription(Panel panel, string label, string description)
    {
        if (label.Length > 0)
        {
            panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, FontWeight = FontWeight.SemiBold, Margin = new(0, SectionSpacing, 0, LabelSpacing) });
        }

        panel.Children.Add(new TextBlock { Text = description, Foreground = Brushes.LightGray, TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, DescriptionSpacing) });
    }

    /// <summary>Adds a described check box that is bound both ways to a setting and writes each change at once.</summary>
    /// <param name="panel">The panel that receives the check box.</param>
    /// <param name="label">The heading and check box text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    private static void AddBoundToggle(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var toggle = new CheckBox { Content = label, Foreground = Brushes.White, };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = toggle.Bind(CheckBox.IsCheckedProperty, binding);
        panel.Children.Add(toggle);
    }

    /// <summary>Adds a described text box bound both ways to a setting. It checks and writes the value when it loses focus.</summary>
    /// <param name="panel">The panel that receives the text box.</param>
    /// <param name="label">The heading text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    private static void AddBoundEditor(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var editor = new TextBox { Margin = new(0, 0, 0, DescriptionSpacing) };
        _ = editor.Bind(TextBox.TextProperty, CreateSettingsBinding(source, property));
        panel.Children.Add(editor);
    }

    /// <summary>Adds a color swatch that opens a color picker with transparency control. The picker works on all platforms.</summary>
    /// <param name="panel">The panel that receives the swatch.</param>
    /// <param name="source">The series settings object. Its color property is updated as soon as the user picks a color.</param>
    private static void AddBoundColorPicker(Panel panel, object source)
    {
        const string description = "Select the color swatch to choose a series color and transparency. Changes apply immediately.";
        AddDescription(panel, "Color", description);
        var picker = new PortableColorPicker { MinHeight = ColorPickerHeight, Margin = new(0, 0, 0, DescriptionSpacing), IsAlphaEnabled = true };
        AutomationProperties.SetName(picker, "Series color");
        var binding = SettingsBinding.Create(source, nameof(ChartObjects.Color));
        binding.Mode = BindingMode.TwoWay;
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        binding.Converter = new PlotSettingsColorConverter();
        _ = picker.Bind(PortableColorPicker.ColorProperty, binding);
        var swatch = new Button { Height = ColorPickerHeight, HorizontalAlignment = HorizontalAlignment.Stretch };
        AutomationProperties.SetName(swatch, "Series color");
        ToolTip.SetTip(swatch, description);
        swatch.Flyout = new Flyout { Content = picker };
        _ = picker.GetObservable(PortableColorPicker.ColorProperty).Subscribe(color => swatch.Background = new SolidColorBrush(color));
        panel.Children.Add(swatch);
    }

    /// <summary>Adds a described drop-down list that is bound both ways to a setting and writes each choice at once.</summary>
    /// <param name="panel">The panel that receives the list.</param>
    /// <param name="label">The heading text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    /// <param name="choices">The values that the user can pick from.</param>
    private static void AddBoundChoice(Panel panel, string label, string description, object source, string property, Array choices)
    {
        AddDescription(panel, label, description);
        var editor = new ComboBox { ItemsSource = choices, };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = editor.Bind(SelectingItemsControl.SelectedItemProperty, binding);
        panel.Children.Add(editor);
    }

    /// <summary>Creates a two-way binding to a setting that checks the value before writing it.</summary>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    /// <returns>A binding that writes when the control loses focus. The caller may change that trigger.</returns>
    private static global::Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindingExtension CreateSettingsBinding(object source, string property)
    {
        var binding = SettingsBinding.Create(source, property);
        binding.Mode = BindingMode.TwoWay;
        binding.UpdateSourceTrigger = UpdateSourceTrigger.LostFocus;
        binding.Converter = new SettingsValueConverter(property);
        return binding;
    }

    /// <summary>Shows or hides each of the two series selectors.</summary>
    /// <param name="top">Whether the selector above the plot is shown.</param>
    /// <param name="right">Whether the selector beside the plot is shown.</param>
    private void ShowSeriesSelector(bool top, bool right)
    {
        TopLegend.IsVisible = top;
        RightLegend.IsVisible = right;
    }

    /// <summary>Chooses the icon of the follow or explore button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons FollowIcon() => _state.Locked ? AppBarIcons.Lock : AppBarIcons.View;

    /// <summary>Chooses the icon of the pointer values button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons PointerValuesIcon() => ViewModel!.CrossHairEnabled ? AppBarIcons.Target : AppBarIcons.Cancel;

    /// <summary>Chooses the icon of the plot legend button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons LegendIcon() => SettingsPlot.Plot.Legend.IsVisible ? AppBarIcons.List : AppBarIcons.Cancel;

    /// <summary>Chooses the icon of the grid lines button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons GridIcon() => SettingsPlot.Plot.Grid.XAxisStyle.MajorLineStyle.Width > 0 ? AppBarIcons.Grid : AppBarIcons.Cancel;

    /// <summary>Chooses the icon of the series selector button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons SeriesSelectorIcon() => IsSeriesSelectorShown ? AppBarIcons.View : AppBarIcons.Cancel;

    /// <summary>Chooses the icon of the Y-axis visibility button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons YAxisIcon() => HasVisibleYAxis() ? AppBarIcons.ArrowUp : AppBarIcons.Cancel;

    /// <summary>Adds an app bar button with a heading and explanation. A click runs the action and then refreshes the state icons.</summary>
    /// <param name="panel">The panel that receives the button row.</param>
    /// <param name="label">The heading and accessible name.</param>
    /// <param name="description">The explanation shown beside the button and used as its accessible help text.</param>
    /// <param name="action">The work to run when the user clicks the button.</param>
    /// <param name="stateIcon">A function that returns the icon for the feature's current state.</param>
    private void AddAction(Panel panel, string label, string description, Action action, Func<AppBarIcons> stateIcon)
    {
        var button = new AppBarButton { Icon = stateIcon(), HorizontalAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(button, label);
        AutomationProperties.SetHelpText(button, description);
        _settingsActions.Add(new(button, stateIcon));

        button.Click += (_, _) =>
        {
            action();
            UpdateSettingsActionIcons();
        };
        var row = new DockPanel { Margin = new(0, DescriptionSpacing, 0, DescriptionSpacing) };
        DockPanel.SetDock(button, Dock.Left);
        row.Children.Add(button);
        var text = new StackPanel { Margin = new(InputSpacing, 0, 0, 0) };
        AddDescription(text, label, description);
        row.Children.Add(text);
        panel.Children.Add(row);
    }

    /// <summary>Opens the popup for settings of the whole plot and of each data series. If the popup is open, this method closes it instead.</summary>
    private void OpenPlotSettings()
    {
        if (_state.SettingsPopup is { IsOpen: true })
        {
            _state.SettingsPopup.IsOpen = false;
            return;
        }

        if (_state.SettingsPopup is { } previousPopup)
        {
            _ = LayoutRoot.Children.Remove(previousPopup);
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
            IsLightDismissEnabled = true,
            Child = new Border
            {
                Background = new SolidColorBrush(global::Avalonia.Media.Color.FromRgb(PopupBackgroundRedGreen, PopupBackgroundRedGreen, PopupBackgroundBlue)),
                BorderBrush = Brushes.Gray,
                BorderThickness = new(1),
                Child = new ScrollViewer { MaxHeight = Math.Max(MinimumPopupHeight, Bounds.Height - PopupHeightInset), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panel },
            },
        };
        _state = _state with { SettingsPopup = nextSettingsPopup };
        LayoutRoot.Children.Add(_state.SettingsPopup);
        _state.SettingsPopup.IsOpen = true;
    }

    /// <summary>Checks and converts text typed by the user before the binding writes it to a setting.</summary>
    /// <param name="property">The name of the edited property, which decides the allowed number range.</param>
    private sealed class SettingsValueConverter(string property) : global::Avalonia.Data.Converters.IValueConverter
    {
        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value;

        /// <inheritdoc />
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string text)
            {
                return value;
            }

            if (targetType == typeof(string))
            {
                return text;
            }

            if (string.IsNullOrWhiteSpace(text) && Nullable.GetUnderlyingType(targetType) is not null)
            {
                return null;
            }

            if (!double.TryParse(text, NumberStyles.Float, culture, out var number) || !IsValidNumber(number))
            {
                return InvalidValue();
            }

            var type = Nullable.GetUnderlyingType(targetType) ?? targetType;
            return type == typeof(int) ? ConvertInteger(number) : number;
        }

        /// <summary>Converts a number to a 32-bit integer if it is within the integer range. Any fraction is cut off.</summary>
        /// <param name="number">The number read from the text.</param>
        /// <returns>The integer, or a data validation error notification when the number is out of range.</returns>
        private static object ConvertInteger(double number) => number is >= int.MinValue and <= int.MaxValue
            ? (object)(int)number
            : InvalidValue();

        /// <summary>Creates the error that tells the user the typed value is not allowed.</summary>
        /// <returns>A binding notification that holds a <see cref="FormatException"/> as a data validation error.</returns>
        private static BindingNotification InvalidValue() => new(new FormatException("Enter a finite value within the supported range."), BindingErrorType.DataValidationError);

        /// <summary>Checks that a number is finite and within the range allowed for the edited property.</summary>
        /// <param name="number">The number read from the text.</param>
        /// <returns><see langword="true"/> if the property accepts the number; otherwise, <see langword="false"/>.</returns>
        private bool IsValidNumber(double number)
        {
            if (!double.IsFinite(number))
            {
                return false;
            }

            return property switch
            {
                nameof(NumberPointsPlotted) or nameof(ReactivePlotSeriesSettings.MaxPoints) => number >= 1 && Math.Abs(number - Math.Truncate(number)) <= double.Epsilon,
                nameof(ChartObjects.LineWidth) or nameof(ReactivePlotSeriesSettings.MarkerSize) => number is >= 0 and <= float.MaxValue,
                nameof(ReactivePlotSeriesSettings.SamplePeriod) => number > 0,
                _ => true,
            };
        }
    }
}
