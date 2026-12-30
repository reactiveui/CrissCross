// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Picks a hue on a ring, and saturation with value or lightness in the square inside it.</summary>
/// <seealso cref="PickerControlBase" />
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class SquarePicker : Control, IColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(SquarePicker),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(SquarePicker),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(SquarePicker),
        new(null));

    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(SquarePicker),
        new(1.0));

    /// <summary>Property for <see cref="PickerType"/>.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquarePicker),
        new(PickerType.HSV, static (d, _) => ((SquarePicker)d).ReadSquare()));

    /// <summary>Property for <see cref="SquareX"/>.</summary>
    public static readonly DependencyProperty SquareXProperty = DependencyProperty.Register(
        nameof(SquareX),
        typeof(double),
        typeof(SquarePicker),
        new(0D, static (d, _) => ((SquarePicker)d).WriteSquare()));

    /// <summary>Property for <see cref="SquareY"/>.</summary>
    public static readonly DependencyProperty SquareYProperty = DependencyProperty.Register(
        nameof(SquareY),
        typeof(double),
        typeof(SquarePicker),
        new(0D, static (d, _) => ((SquarePicker)d).WriteSquare()));

    /// <summary>The scale between a component from 0 to 1 and a position in the square.</summary>
    private const double PercentageScale = 100D;

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>The values that change.</summary>
    private SquarePickerState _state;

    /// <summary>Initializes a new instance of the <see cref="SquarePicker"/> class.</summary>
    public SquarePicker() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(SquarePicker));

    /// <summary>Gets or sets the color model of the square. The default is HSV.</summary>
    public PickerType PickerType
    {
        get => (PickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    /// <summary>Gets or sets the hue step of a wheel notch in degrees. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets or sets the horizontal position in the square, which is the saturation from 0 to 100.</summary>
    public double SquareX
    {
        get => (double)GetValue(SquareXProperty);
        set => SetValue(SquareXProperty, value);
    }

    /// <summary>Gets or sets the vertical position in the square, which is the HSV value or the HSL lightness from 0 to 100.</summary>
    public double SquareY
    {
        get => (double)GetValue(SquareYProperty);
        set => SetValue(SquareYProperty, value);
    }

    /// <inheritdoc/>
    ref PickerControlBaseState IColorPickerHost.PickerState => ref _picker;

    /// <inheritdoc/>
    NotifyableColor? IColorPickerHost.ExistingColor => GetValue(ColorProperty) as NotifyableColor;

    /// <summary>Finds the position of a color in the square.</summary>
    /// <param name="state">The color.</param>
    /// <param name="pickerType">The color model of the square.</param>
    /// <returns>The horizontal and vertical positions from 0 to 100.</returns>
    internal static SquarePosition GetSquare(ColorState state, PickerType pickerType) =>
        pickerType == PickerType.HSL
            ? new(state.HSL_S * PercentageScale, state.HSL_L * PercentageScale)
            : new(state.HSV_S * PercentageScale, state.HSV_V * PercentageScale);

    /// <summary>Moves a color to a position in the square.</summary>
    /// <param name="state">The color. Its hue and opacity stay the same.</param>
    /// <param name="pickerType">The color model of the square.</param>
    /// <param name="x">The horizontal position from 0 to 100.</param>
    /// <param name="y">The vertical position from 0 to 100.</param>
    /// <returns>The moved color.</returns>
    internal static ColorState WithSquare(ColorState state, PickerType pickerType, double x, double y)
    {
        var (oldX, oldY) = GetSquare(state, pickerType);
        var moveX = !DoubleComparison.AreClose(oldX, x);
        var moveY = !DoubleComparison.AreClose(oldY, y);
        if (pickerType == PickerType.HSL)
        {
            state.HSL_S = moveX ? x / PercentageScale : state.HSL_S;
            state.HSL_L = moveY ? y / PercentageScale : state.HSL_L;
            return state;
        }

        state.HSV_S = moveX ? x / PercentageScale : state.HSV_S;
        state.HSV_V = moveY ? y / PercentageScale : state.HSV_V;
        return state;
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(SquareLayout.Constrain(availableSize));

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => SquareLayout.Arrange(this, finalSize);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.OnComponentsChanged() => OnComponentsChanged();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));

    /// <summary>Follows a change of the color channels.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnComponentsChanged() => ReadSquare();

    /// <summary>Moves the square to the current color.</summary>
    private void ReadSquare()
    {
        _state = _state with { IsReading = true };
        try
        {
            var square = GetSquare(ColorState, PickerType);
            SquareX = square.X;
            SquareY = square.Y;
        }
        finally
        {
            _state = _state with { IsReading = false };
        }
    }

    /// <summary>Changes the color to the position in the square.</summary>
    private void WriteSquare()
    {
        if (_state.IsReading)
        {
            return;
        }

        ColorState = WithSquare(ColorState, PickerType, SquareX, SquareY);
    }
}
