// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>The color picker members, added as an owner of the shared properties.</content>
public partial class PortableColorPicker : IDualColorPickerHost
{
    /// <summary>Identifies the dependency property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = PickerControlBase.ColorStateProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.ColorStateMetadata());

    /// <summary>Identifies the dependency property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = PickerControlBase.SelectedColorProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.SelectedColorMetadata());

    /// <summary>Identifies the dependency property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = PickerControlBase.ColorProperty.AddOwner(typeof(PortableColorPicker));

    /// <summary>Identifies the <see cref="ColorChanged"/> event that bubbles up the control tree.</summary>
    public static readonly RoutedEvent ColorChangedEvent = PickerControlBase.ColorChangedEvent.AddOwner(typeof(PortableColorPicker));

    /// <summary>Identifies the dependency property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DualPickerControlBase.SecondColorStateProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.SecondColorStateMetadata());

    /// <summary>Identifies the dependency property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DualPickerControlBase.SecondaryColorProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.SecondaryColorMetadata());

    /// <summary>Identifies the dependency property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DualPickerControlBase.HintColorStateProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.HintColorStateMetadata());

    /// <summary>Identifies the dependency property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DualPickerControlBase.HintColorProperty.AddOwner(typeof(PortableColorPicker), ColorPickers.HintColorMetadata());

    /// <summary>Identifies the dependency property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DualPickerControlBase.UseHintColorProperty.AddOwner(typeof(PortableColorPicker));

    /// <summary>Occurs when the picker reports a different color in <see cref="ColorRoutedEventArgs"/>.</summary>
    public event EventHandler<RoutedEventArgs> ColorChanged
    {
        add => AddHandler(ColorChangedEvent, value);
        remove => RemoveHandler(ColorChangedEvent, value);
    }

    /// <summary>Gets or sets the component values for the picker's color models.</summary>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetCurrentValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color. Changing it updates the opacity and RGB components.</summary>
    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color model that supplies editable components to WPF bindings.</summary>
    public NotifyableColor Color
    {
        get => (NotifyableColor)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <inheritdoc />
    PickerControlBaseState IColorPickerHost.PickerState { get; set; } = ColorPickers.NewState();

    /// <summary>Gets or sets the full picker state for the secondary color.</summary>
    public ColorState SecondColorState
    {
        get => (ColorState)GetValue(SecondColorStateProperty);
        set => SetValue(SecondColorStateProperty, value);
    }

    /// <summary>Gets or sets the secondary color for binding from other controls.</summary>
    public Color SecondaryColor
    {
        get => (Color)GetValue(SecondaryColorProperty);
        set => SetValue(SecondaryColorProperty, value);
    }

    /// <summary>Gets or sets the full picker state for the hint color.</summary>
    public ColorState HintColorState
    {
        get => (ColorState)GetValue(HintColorStateProperty);
        set => SetValue(HintColorStateProperty, value);
    }

    /// <summary>Gets or sets the hint color for binding from other controls.</summary>
    public Color HintColor
    {
        get => (Color)GetValue(HintColorProperty);
        set => SetValue(HintColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the display shows the optional hint swatch.</summary>
    public bool UseHintColor
    {
        get => (bool)GetValue(UseHintColorProperty);
        set => SetValue(UseHintColorProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the secondary color object that reports channel changes.</summary>
    public NotifyableColor SecondColor { get; set; } = null!;

    /// <summary>Gets or sets the hint color object that reports channel changes.</summary>
    public NotifyableColor HintNotifyableColor { get; set; } = null!;

    /// <inheritdoc />
    DualPickerControlBaseState IDualColorPickerHost.DualState { get; set; } = ColorPickers.NewDualState();

    /// <summary>Exchanges the full states of the main and secondary colors. The hint color stays the same.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SwapColors() => ColorPickers.SwapColors(this);

    /// <summary>Copies the full hint color state to the main color.</summary>
    public void SetMainColorFromHintColor() => ColorState = HintColorState;

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        ColorPickers.EnsureColor(this);
        ColorPickers.EnsureSecondaryColors(this);
    }
}
