// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows a color as a button that opens a full color picker.</summary>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = TogglePart, Type = typeof(NativeToggleButton))]
[TemplatePart(Name = PopupPart, Type = typeof(Popup))]
[TemplatePart(Name = PickerPart, Type = typeof(StandardColorPicker))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class PortableColorPicker : Control, IDualColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PortableColorPicker),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PortableColorPicker),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PortableColorPicker),
        new(null));

    /// <summary>Property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DependencyProperty.Register(
        nameof(SecondColorState),
        typeof(ColorState),
        typeof(PortableColorPicker),
        ColorPickers.SecondColorStateMetadata());

    /// <summary>Property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DependencyProperty.Register(
        nameof(SecondaryColor),
        typeof(Color),
        typeof(PortableColorPicker),
        ColorPickers.SecondaryColorMetadata());

    /// <summary>Property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DependencyProperty.Register(
        nameof(HintColorState),
        typeof(ColorState),
        typeof(PortableColorPicker),
        ColorPickers.HintColorStateMetadata());

    /// <summary>Property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DependencyProperty.Register(
        nameof(HintColor),
        typeof(Color),
        typeof(PortableColorPicker),
        ColorPickers.HintColorMetadata());

    /// <summary>Property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DependencyProperty.Register(
        nameof(UseHintColor),
        typeof(bool),
        typeof(PortableColorPicker),
        ColorPickers.UseHintColorMetadata());

    /// <summary>The name of the button in the template.</summary>
    private const string TogglePart = "PART_Toggle";

    /// <summary>The name of the popup in the template.</summary>
    private const string PopupPart = "PART_Popup";

    /// <summary>The name of the full picker in the template.</summary>
    private const string PickerPart = "PART_Picker";

    /// <summary>Shares the colors with the full picker.</summary>
    private readonly ColorStateLinks _links = new();

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>The values that change.</summary>
    private PortableColorPickerState _state;

    /// <summary>Initializes a new instance of the <see cref="PortableColorPicker"/> class.</summary>
    public PortableColorPicker() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(PortableColorPicker));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
        if (_state.Toggle is not null)
        {
            _state.Toggle.Checked -= OnToggleChecked;
        }

        if (_state.Popup is not null)
        {
            _state.Popup.Closed -= OnPopupClosed;
            _state.Popup.IsOpen = false;
        }

        _state = _state with { Toggle = GetTemplateChild(TogglePart) as NativeToggleButton, Popup = GetTemplateChild(PopupPart) as Popup };
        if (_state.Toggle is not null)
        {
            _state.Toggle.Checked += OnToggleChecked;
        }

        if (_state.Popup is not null)
        {
            _state.Popup.PlacementTarget = this;
            _state.Popup.Closed += OnPopupClosed;
        }

        var picker = GetTemplateChild(PickerPart);
        _links.Clear();
        _links.Add(this, ColorStateProperty, picker, StandardColorPicker.ColorStateProperty);
        _links.Add(this, SecondColorStateProperty, picker, StandardColorPicker.SecondColorStateProperty);
        _links.Add(this, HintColorStateProperty, picker, StandardColorPicker.HintColorStateProperty);
    }

    /// <inheritdoc/>
    void IColorPickerHost.OnComponentsChanged()
    {
        // Nothing but the channel model follows the channels.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));

    /// <inheritdoc/>
    void IDualColorPickerHost.OnUseHintColorChanged()
    {
        // This picker shows nothing for the setting.
    }

    /// <summary>Opens the full picker. The button stays off until it closes.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The check data. The handler does not use it.</param>
    private void OnToggleChecked(object sender, RoutedEventArgs e)
    {
        if (_state.Popup is null)
        {
            return;
        }

        // Only the button of the current template reports here.
        ((NativeToggleButton)sender).IsEnabled = false;
        _state.Popup.IsOpen = true;
    }

    /// <summary>Resets the button when the full picker closes.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data. The handler does not use it.</param>
    private void OnPopupClosed(object? sender, object e)
    {
        if (_state.Toggle is null)
        {
            return;
        }

        _state.Toggle.IsEnabled = true;
        _state.Toggle.IsChecked = false;
    }
}
