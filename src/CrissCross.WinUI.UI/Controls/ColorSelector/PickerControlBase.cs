// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Keeps a color picker's selected color and editable components in sync.</summary>
/// <seealso cref="IColorStateStorage" />
[DebuggerDisplay("PickerControlBase: {SelectedColor}")]
public partial class PickerControlBase : Control, IColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PickerControlBase),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PickerControlBase),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PickerControlBase),
        new(null));

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <inheritdoc/>
    public event EventHandler<ColorRoutedEventArgs>? ColorChanged;

    /// <summary>Gets or sets the state of the color.</summary>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color.</summary>
    public Windows.UI.Color SelectedColor
    {
        get => (Windows.UI.Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color as channels that a template can bind.</summary>
    public NotifyableColor Color
    {
        get
        {
            if (GetValue(ColorProperty) is NotifyableColor color)
            {
                return color;
            }

            color = new(this);
            SetValue(ColorProperty, color);
            return color;
        }

        set => SetValue(ColorProperty, value);
    }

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

    /// <summary>Follows a change of the color channels.</summary>
    protected virtual void OnComponentsChanged()
    {
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.OnComponentsChanged() => OnComponentsChanged();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));
}
