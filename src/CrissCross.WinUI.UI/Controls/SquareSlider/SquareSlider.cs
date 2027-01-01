// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets the user pick saturation and either value or lightness from a two-dimensional color gradient.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = PartImage, Type = typeof(Microsoft.UI.Xaml.Controls.Image))]
[TemplatePart(Name = PartSurface, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartHeadOffset, Type = typeof(TranslateTransform))]
public sealed partial class SquareSlider : Control, INotifyPropertyChanged
{
    /// <summary>Identifies the <see cref="Hue"/> dependency property.</summary>
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(
        nameof(Hue),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).RecalculateGradient()));

    /// <summary>Identifies the <see cref="HeadX"/> dependency property.</summary>
    public static readonly DependencyProperty HeadXProperty = DependencyProperty.Register(
        nameof(HeadX),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).UpdateHead()));

    /// <summary>Identifies the <see cref="HeadY"/> dependency property.</summary>
    public static readonly DependencyProperty HeadYProperty = DependencyProperty.Register(
        nameof(HeadY),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).UpdateHead()));

    /// <summary>Identifies the <see cref="PickerType"/> dependency property.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquareSlider),
        new(PickerType.HSV, static (d, _) => ((SquareSlider)d).RecalculateGradient()));

    /// <summary>Identifies the <see cref="RangeX"/> dependency property.</summary>
    public static readonly DependencyProperty RangeXProperty = DependencyProperty.Register(
        nameof(RangeX),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).OnRangeChanged(nameof(RangeX))));

    /// <summary>Identifies the <see cref="RangeY"/> dependency property.</summary>
    public static readonly DependencyProperty RangeYProperty = DependencyProperty.Register(
        nameof(RangeY),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).OnRangeChanged(nameof(RangeY))));

    /// <summary>The template part that shows the colors.</summary>
    private const string PartImage = "PART_Image";

    /// <summary>The template part that takes the pointer input.</summary>
    private const string PartSurface = "PART_Surface";

    /// <summary>The template part that moves the marker.</summary>
    private const string PartHeadOffset = "PART_HeadOffset";

    /// <summary>The distance from the edge of the marker to its center.</summary>
    private const double HeadRadius = 7D;

    /// <summary>The values that change.</summary>
    private SquareSliderState _state;

    /// <summary>Initializes a new instance of the <see cref="SquareSlider"/> class.</summary>
    public SquareSlider()
    {
        DefaultStyleKey = typeof(SquareSlider);
        GradientBitmap = new(GradientBitmapDimension, GradientBitmapDimension);
        SizeChanged += static (sender, _) => ((SquareSlider)sender).UpdateHead();
        RecalculateGradient();
    }

    /// <summary>Gets or sets the horizontal selection value at full saturation.</summary>
    public double RangeX
    {
        get => (double)GetValue(RangeXProperty);
        set => SetValue(RangeXProperty, value);
    }

    /// <summary>Gets or sets the vertical selection value at full value or lightness.</summary>
    public double RangeY
    {
        get => (double)GetValue(RangeYProperty);
        set => SetValue(RangeYProperty, value);
    }

    /// <summary>Gets or sets the bitmap that displays the gradient, with blue, green, red and alpha bytes.</summary>
    /// <value>The bitmap. A change of the hue or the color space draws in it again.</value>
    public WriteableBitmap? GradientBitmap
    {
        get;
        set
        {
            field = value;
            ShowBitmap();
            PropertyChanged?.Invoke(this, new(nameof(GradientBitmap)));
        }
    }

    /// <summary>Starts a drag, if the pointer was captured, and selects the color at the pointer.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="isCaptured">Whether the pointer was captured.</param>
    /// <param name="position">Where the pointer is on the slider.</param>
    /// <returns>Always <see langword="true"/>, as the press is used up.</returns>
    internal static bool Press(SquareSlider slider, bool isCaptured, Windows.Foundation.Point position)
    {
        slider._state = slider._state with { IsDragging = isCaptured };
        SquareSliderPointer.Select(slider, position);
        return true;
    }

    /// <summary>Stops a drag.</summary>
    /// <param name="slider">The slider.</param>
    internal static void EndDrag(SquareSlider slider) => slider._state = slider._state with { IsDragging = false };

    /// <summary>Gets a value indicating whether a drag selects colors.</summary>
    /// <param name="slider">The slider.</param>
    /// <returns><see langword="true"/> while the pointer drags.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsDragging(SquareSlider slider) => slider._state.IsDragging;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.Surface is not null)
        {
            _state.Surface.PointerPressed -= OnSurfacePointerPressed;
            _state.Surface.PointerMoved -= OnSurfacePointerMoved;
            _state.Surface.PointerReleased -= OnSurfacePointerReleased;
            _state.Surface.PointerCaptureLost -= OnSurfacePointerCaptureLost;
        }

        _state = _state with
        {
            IsDragging = false,
            Image = GetTemplateChild(PartImage) as Microsoft.UI.Xaml.Controls.Image,
            Surface = GetTemplateChild(PartSurface) as FrameworkElement,
            HeadOffset = GetTemplateChild(PartHeadOffset) as TranslateTransform,
        };
        if (_state.Surface is not null)
        {
            _state.Surface.PointerPressed += OnSurfacePointerPressed;
            _state.Surface.PointerMoved += OnSurfacePointerMoved;
            _state.Surface.PointerReleased += OnSurfacePointerReleased;
            _state.Surface.PointerCaptureLost += OnSurfacePointerCaptureLost;
        }

        ShowBitmap();
        UpdateHead();
    }

    /// <summary>Moves the marker and tells listeners that a range changed.</summary>
    /// <param name="property">The name of the range.</param>
    private void OnRangeChanged(string property)
    {
        UpdateHead();
        PropertyChanged?.Invoke(this, new(property));
    }

    /// <summary>Shows the bitmap in the template.</summary>
    private void ShowBitmap()
    {
        if (_state.Image is null)
        {
            return;
        }

        _state.Image.Source = GradientBitmap;
    }

    /// <summary>Draws the colors of the current hue in the bitmap.</summary>
    private void RecalculateGradient()
    {
        if (GradientBitmap is not { } bitmap)
        {
            return;
        }

        var length = bitmap.PixelWidth * bitmap.PixelHeight * SquareGradient.BytesPerPixel;
        var pixels = ArrayPool<byte>.Shared.Rent(length);
        SquareGradient.DrawPixels(pixels, bitmap.PixelWidth, bitmap.PixelHeight, Hue, PickerType);
        pixels.CopyTo(0, bitmap.PixelBuffer, 0, length);
        ArrayPool<byte>.Shared.Return(pixels);
        bitmap.Invalidate();
    }

    /// <summary>Puts the marker at the selected coordinates.</summary>
    private void UpdateHead()
    {
        if (_state.HeadOffset is null)
        {
            return;
        }

        _state.HeadOffset.X = SquareGradient.GetOffset(HeadX, RangeX, ActualWidth) - HeadRadius;
        _state.HeadOffset.Y = ActualHeight - SquareGradient.GetOffset(HeadY, RangeY, ActualHeight) - HeadRadius;
    }

    /// <summary>Captures the pointer and selects the color at the pointer.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private void OnSurfacePointerPressed(object sender, PointerRoutedEventArgs e) =>
        e.Handled |= Press(this, ((UIElement)sender).CapturePointer(e.Pointer), e.GetCurrentPoint(this).Position);

    /// <summary>Selects the color at the pointer while the user drags.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private void OnSurfacePointerMoved(object sender, PointerRoutedEventArgs e) =>
        e.Handled |= SquareSliderPointer.Move(this, _state.IsDragging, e.GetCurrentPoint(this).Position);

    /// <summary>Stops the drag.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private void OnSurfacePointerReleased(object sender, PointerRoutedEventArgs e)
    {
        EndDrag(this);
        ((UIElement)sender).ReleasePointerCapture(e.Pointer);
    }

    /// <summary>Stops the drag when another element takes the pointer.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSurfacePointerCaptureLost(object sender, PointerRoutedEventArgs e) => EndDrag(this);
}
