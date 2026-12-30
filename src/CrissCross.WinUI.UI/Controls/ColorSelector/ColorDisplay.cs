// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ButtonBase = Microsoft.UI.Xaml.Controls.Primitives.ButtonBase;
using CornerRadius = Microsoft.UI.Xaml.CornerRadius;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows the selected and secondary colors, with an optional hint color the user can apply.</summary>
/// <remarks>The inherited corner radius rounds both swatches. The hint swatch uses half of it.</remarks>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = SwapButtonPart, Type = typeof(ButtonBase))]
[TemplatePart(Name = HintColorPart, Type = typeof(Microsoft.UI.Xaml.Controls.Grid))]
[TemplateVisualState(Name = HintVisibleState, GroupName = "HintStates")]
[TemplateVisualState(Name = HintHiddenState, GroupName = "HintStates")]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class ColorDisplay : Control, IDualColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(ColorDisplay),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(ColorDisplay),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(ColorDisplay),
        new(null));

    /// <summary>Property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DependencyProperty.Register(
        nameof(SecondColorState),
        typeof(ColorState),
        typeof(ColorDisplay),
        ColorPickers.SecondColorStateMetadata());

    /// <summary>Property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DependencyProperty.Register(
        nameof(SecondaryColor),
        typeof(Color),
        typeof(ColorDisplay),
        ColorPickers.SecondaryColorMetadata());

    /// <summary>Property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DependencyProperty.Register(
        nameof(HintColorState),
        typeof(ColorState),
        typeof(ColorDisplay),
        ColorPickers.HintColorStateMetadata());

    /// <summary>Property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DependencyProperty.Register(
        nameof(HintColor),
        typeof(Color),
        typeof(ColorDisplay),
        ColorPickers.HintColorMetadata());

    /// <summary>Property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DependencyProperty.Register(
        nameof(UseHintColor),
        typeof(bool),
        typeof(ColorDisplay),
        ColorPickers.UseHintColorMetadata());

    /// <summary>The name of the button that exchanges the colors.</summary>
    private const string SwapButtonPart = "PART_SwapButton";

    /// <summary>The name of the hint swatch.</summary>
    private const string HintColorPart = "PART_HintColor";

    /// <summary>The state that shows the hint swatch.</summary>
    private const string HintVisibleState = "HintVisible";

    /// <summary>The state that hides the hint swatch.</summary>
    private const string HintHiddenState = "HintHidden";

    /// <summary>The part of the corner radius that the hint swatch uses.</summary>
    private const double Half = 0.5D;

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>The values that change.</summary>
    private ColorDisplayState _state;

    /// <summary>Initializes a new instance of the <see cref="ColorDisplay"/> class.</summary>
    public ColorDisplay()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ColorDisplay));
        _ = RegisterPropertyChangedCallback(CornerRadiusProperty, static (d, _) => ((ColorDisplay)d).UpdateHintCorners());
    }

    /// <summary>Halves each corner of a radius.</summary>
    /// <param name="radius">The radius of the large swatches.</param>
    /// <returns>The radius of the hint swatch.</returns>
    internal static CornerRadius GetHintCorners(CornerRadius radius) =>
        new(radius.TopLeft * Half, radius.TopRight * Half, radius.BottomRight * Half, radius.BottomLeft * Half);

    /// <summary>Copies the hint color to the main color when the hint swatch is pressed with the left button.</summary>
    /// <param name="isLeftButton">Whether the left button is down. A right or middle button does nothing.</param>
    /// <returns><see langword="true"/> when the press was used.</returns>
    internal bool PressHint(bool isLeftButton)
    {
        if (!isLeftButton)
        {
            return false;
        }

        SetMainColorFromHintColor();
        return true;
    }

    /// <summary>Exchanges the main and secondary color states when the swap button is clicked.</summary>
    /// <param name="sender">The swap button.</param>
    /// <param name="e">The click notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void SwapButton_Click(object sender, RoutedEventArgs e) => SwapColors();

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(SquareLayout.Constrain(availableSize));

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => SquareLayout.Arrange(this, finalSize);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
        if (_state.SwapButton is not null)
        {
            _state.SwapButton.Click -= SwapButton_Click;
        }

        if (_state.Hint is not null)
        {
            _state.Hint.PointerPressed -= OnHintPressed;
        }

        _state = _state with
        {
            SwapButton = GetTemplateChild(SwapButtonPart) as ButtonBase,
            Hint = GetTemplateChild(HintColorPart) as Microsoft.UI.Xaml.Controls.Grid,
        };
        if (_state.SwapButton is not null)
        {
            _state.SwapButton.Click += SwapButton_Click;
        }

        if (_state.Hint is not null)
        {
            _state.Hint.PointerPressed += OnHintPressed;
        }

        UpdateHintCorners();
        OnUseHintColorChanged();
    }

    /// <summary>Follows a change of the hint color setting.</summary>
    protected virtual void OnUseHintColorChanged() =>
        _ = VisualStateManager.GoToState(this, UseHintColor ? HintVisibleState : HintHiddenState, false);

    /// <inheritdoc/>
    void IColorPickerHost.OnComponentsChanged()
    {
        // Nothing but the channel model follows the channels.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IDualColorPickerHost.OnUseHintColorChanged() => OnUseHintColorChanged();

    /// <summary>Rounds the hint swatch to match the large swatches.</summary>
    private void UpdateHintCorners()
    {
        if (_state.Hint is null)
        {
            return;
        }

        _state.Hint.CornerRadius = GetHintCorners(CornerRadius);
    }

    /// <summary>Passes a press of the hint swatch on.</summary>
    /// <param name="sender">The hint swatch.</param>
    /// <param name="e">The pointer data that tells which button is down.</param>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    private void OnHintPressed(object sender, PointerRoutedEventArgs e) =>
        e.Handled |= PressHint(e.GetCurrentPoint(_state.Hint).Properties.IsLeftButtonPressed);
}
