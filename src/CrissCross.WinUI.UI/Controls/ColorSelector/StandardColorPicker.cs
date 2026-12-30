// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Combines a square, a color display, hexadecimal text and sliders to edit two colors.</summary>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = SquarePart, Type = typeof(SquarePicker))]
[TemplatePart(Name = DisplayPart, Type = typeof(ColorDisplay))]
[TemplatePart(Name = HexPart, Type = typeof(HexColorTextBox))]
[TemplatePart(Name = SlidersPart, Type = typeof(ColorSliders))]
[TemplatePart(Name = PickerTypePart, Type = typeof(NativeComboBox))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class StandardColorPicker : Control, IDualColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(StandardColorPicker),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(StandardColorPicker),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(StandardColorPicker),
        new(null));

    /// <summary>Property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DependencyProperty.Register(
        nameof(SecondColorState),
        typeof(ColorState),
        typeof(StandardColorPicker),
        ColorPickers.SecondColorStateMetadata());

    /// <summary>Property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DependencyProperty.Register(
        nameof(SecondaryColor),
        typeof(Color),
        typeof(StandardColorPicker),
        ColorPickers.SecondaryColorMetadata());

    /// <summary>Property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DependencyProperty.Register(
        nameof(HintColorState),
        typeof(ColorState),
        typeof(StandardColorPicker),
        ColorPickers.HintColorStateMetadata());

    /// <summary>Property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DependencyProperty.Register(
        nameof(HintColor),
        typeof(Color),
        typeof(StandardColorPicker),
        ColorPickers.HintColorMetadata());

    /// <summary>Property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DependencyProperty.Register(
        nameof(UseHintColor),
        typeof(bool),
        typeof(StandardColorPicker),
        ColorPickers.UseHintColorMetadata());

    /// <summary>Property for <see cref="PickerType"/>.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(StandardColorPicker),
        new(PickerType.HSV, static (d, _) => ((StandardColorPicker)d).ShowSelectedType()));

    /// <summary>The name of the square in the template.</summary>
    private const string SquarePart = "PART_Square";

    /// <summary>The name of the color display in the template.</summary>
    private const string DisplayPart = "PART_Display";

    /// <summary>The name of the hexadecimal text box in the template.</summary>
    private const string HexPart = "PART_Hex";

    /// <summary>The name of the sliders in the template.</summary>
    private const string SlidersPart = "PART_Sliders";

    /// <summary>The name of the color model list in the template.</summary>
    private const string PickerTypePart = "PART_PickerType";

    /// <summary>Shares the colors with the parts.</summary>
    private readonly ColorStateLinks _links = new();

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>The values that change.</summary>
    private StandardColorPickerState _state;

    /// <summary>Initializes a new instance of the <see cref="StandardColorPicker"/> class.</summary>
    public StandardColorPicker() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(StandardColorPicker));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
        var display = GetTemplateChild(DisplayPart);
        _links.Clear();
        _links.Add(this, ColorStateProperty, GetTemplateChild(SquarePart), SquarePicker.ColorStateProperty);
        _links.Add(this, ColorStateProperty, display, ColorDisplay.ColorStateProperty);
        _links.Add(this, SecondColorStateProperty, display, ColorDisplay.SecondColorStateProperty);
        _links.Add(this, HintColorStateProperty, display, ColorDisplay.HintColorStateProperty);
        _links.Add(this, ColorStateProperty, GetTemplateChild(HexPart), HexColorTextBox.ColorStateProperty);
        _links.Add(this, ColorStateProperty, GetTemplateChild(SlidersPart), ColorSliders.ColorStateProperty);
        if (_state.PickerTypes is not null)
        {
            _state.PickerTypes.SelectionChanged -= OnPickerTypeSelected;
        }

        _state = _state with { PickerTypes = GetTemplateChild(PickerTypePart) as NativeComboBox };
        ShowSelectedType();
        if (_state.PickerTypes is not null)
        {
            _state.PickerTypes.SelectionChanged += OnPickerTypeSelected;
        }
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

    /// <summary>Selects the current color model in the list.</summary>
    private void ShowSelectedType()
    {
        if (_state.PickerTypes is null)
        {
            return;
        }

        _state.PickerTypes.SelectedIndex = (int)PickerType;
    }

    /// <summary>Uses the color model that the user selects.</summary>
    /// <param name="sender">The color model list.</param>
    /// <param name="e">The selection data. The handler does not use it.</param>
    private void OnPickerTypeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (_state.PickerTypes is not { SelectedIndex: >= 0 } pickerTypes)
        {
            return;
        }

        PickerType = (PickerType)pickerTypes.SelectedIndex;
    }
}
