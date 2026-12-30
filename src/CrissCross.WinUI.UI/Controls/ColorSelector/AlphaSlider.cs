// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Edits the opacity of a color on a slider that previews it.</summary>
/// <seealso cref="PickerControlBase" />
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class AlphaSlider : Control, IColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(AlphaSlider),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(AlphaSlider),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(AlphaSlider),
        new(null));

    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(AlphaSlider),
        new(1.0));

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>Initializes a new instance of the <see cref="AlphaSlider"/> class.</summary>
    public AlphaSlider() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AlphaSlider));

    /// <inheritdoc/>
    ref PickerControlBaseState IColorPickerHost.PickerState => ref _picker;

    /// <inheritdoc/>
    NotifyableColor? IColorPickerHost.ExistingColor => GetValue(ColorProperty) as NotifyableColor;

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
    }

    /// <inheritdoc/>
    void IColorPickerHost.OnComponentsChanged()
    {
        // Nothing but the channel model follows the channels.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));
}
