// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using WpfGrid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets the user pick saturation and either value or lightness from a two-dimensional color gradient.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class SquareSlider : UserControl, INotifyPropertyChanged
{
    /// <summary>Identifies the <see cref="Hue"/> dependency property.</summary>
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(
        nameof(Hue),
        typeof(double),
        typeof(SquareSlider),
        new(0.0, OnHueChanged));

    /// <summary>Identifies the <see cref="HeadX"/> dependency property.</summary>
    public static readonly DependencyProperty HeadXProperty = DependencyProperty.Register(
        nameof(HeadX),
        typeof(double),
        typeof(SquareSlider),
        new(0.0));

    /// <summary>Identifies the <see cref="HeadY"/> dependency property.</summary>
    public static readonly DependencyProperty HeadYProperty = DependencyProperty.Register(
        nameof(HeadY),
        typeof(double),
        typeof(SquareSlider),
        new(0.0));

    /// <summary>Identifies the <see cref="PickerType"/> dependency property.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquareSlider),
        new(PickerType.HSV, OnColorSpaceChanged));

    /// <summary>Specifies the resolution of the initial bitmap, in dots per inch.</summary>
    private const double DefaultBitmapDpi = 96D;

    /// <summary>The values that change while the instance is in use.</summary>
    private SquareSliderState _state;

    /// <summary>Initializes a new instance of the <see cref="SquareSlider"/> class.</summary>
    public SquareSlider()
    {
        GradientBitmap = new(
            GradientBitmapDimension,
            GradientBitmapDimension,
            DefaultBitmapDpi,
            DefaultBitmapDpi,
            PixelFormats.Rgb24,
            null);
        InitializeComponent();
        RecalculateGradient();
    }

    /// <summary>Gets or sets the horizontal selection value at full saturation.</summary>
    public double RangeX
    {
        get => _state.RangeX;
        set
        {
            _state = _state with { RangeX = value };
            RaisePropertyChanged(nameof(RangeX));
        }
    }

    /// <summary>Gets or sets the vertical selection value at full value or lightness.</summary>
    public double RangeY
    {
        get => _state.RangeY;
        set
        {
            _state = _state with { RangeY = value };
            RaisePropertyChanged(nameof(RangeY));
        }
    }

    /// <summary>Gets or sets the writable RGB bitmap that displays the gradient.</summary>
    /// <value>The bitmap. Keep it non-null while changing the hue or color space, because those changes redraw it.</value>
    public WriteableBitmap? GradientBitmap
    {
        get => _state.GradientBitmap;
        set
        {
            _state = _state with { GradientBitmap = value };
            RaisePropertyChanged(nameof(GradientBitmap));
        }
    }

    /// <summary>Redraws the gradient in the new color space.</summary>
    /// <param name="d">The slider whose color space changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorSpaceChanged(DependencyObject d, DependencyPropertyChangedEventArgs _) =>
        ((SquareSlider)d).RecalculateGradient();

    /// <summary>Redraws the gradient at the new hue.</summary>
    /// <param name="d">The slider whose hue changed.</param>
    /// <param name="args">The change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnHueChanged(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        OnColorSpaceChanged(d, args);

    /// <summary>Fills the bitmap with RGB colors at the current hue across both selection axes.</summary>
    private void RecalculateGradient()
    {
        var w = GradientBitmap!.PixelWidth;
        var h = GradientBitmap.PixelHeight;
        var pixels = ArrayPool<byte>.Shared.Rent(w * h * SquareGradient.RgbBytesPerPixel);
        SquareGradient.DrawRgbPixels(pixels, w, h, Hue, PickerType);
        GradientBitmap.WritePixels(new(0, 0, w, h), pixels, w * SquareGradient.RgbBytesPerPixel, 0);
        ArrayPool<byte>.Shared.Return(pixels);
    }

    /// <summary>Captures the mouse and selects the color at the pointer.</summary>
    /// <param name="sender">The element that receives the mouse press.</param>
    /// <param name="e">The mouse event with the pointer position.</param>
    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _ = ((UIElement)sender).CaptureMouse();
        UpdatePos(e.GetPosition(this));
    }

    /// <summary>Updates the selection as the pointer moves while the slider has mouse capture.</summary>
    /// <param name="sender">The slider grid that receives the mouse movement.</param>
    /// <param name="e">The mouse event with the pointer position.</param>
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!((WpfGrid)sender).IsMouseCaptured)
        {
            return;
        }

        UpdatePos(e.GetPosition(this));
    }

    /// <summary>Clamps the pointer to the slider and scales its position to both selection ranges.</summary>
    /// <param name="pos">The pointer position relative to the slider.</param>
    private void UpdatePos(Point pos)
    {
        HeadX = MathExtensions.Clamp(pos.X / ActualWidth, 0, 1) * RangeX;
        HeadY = (1 - MathExtensions.Clamp(pos.Y / ActualHeight, 0, 1)) * RangeY;
    }

    /// <summary>Releases mouse capture when the user releases the mouse button.</summary>
    /// <param name="sender">The element that receives the mouse release.</param>
    /// <param name="_">Unused event arguments required by the mouse event handler.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMouseUp(object sender, MouseButtonEventArgs _) => ((UIElement)sender).ReleaseMouseCapture();

    /// <summary>Notifies listeners that a named property changed.</summary>
    /// <param name="property">The name of the property that changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RaisePropertyChanged(string property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
