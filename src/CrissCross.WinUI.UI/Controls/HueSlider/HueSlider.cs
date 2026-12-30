// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Selects a hue on a color circle.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = PartRing, Type = typeof(Microsoft.UI.Xaml.Controls.Image))]
[TemplatePart(Name = PartHitTarget, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartMarkerRotation, Type = typeof(RotateTransform))]
public sealed partial class HueSlider : Control
{
    /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(HueSlider),
        new(0D, static (d, _) => ((HueSlider)d).UpdateMarker()));

    /// <summary>Identifies the <see cref="SmallChange"/> dependency property.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(HueSlider),
        new(1D));

    /// <summary>The template part that shows the colors.</summary>
    private const string PartRing = "PART_Ring";

    /// <summary>The template part that takes the pointer input.</summary>
    private const string PartHitTarget = "PART_HitTarget";

    /// <summary>The template part that turns the marker.</summary>
    private const string PartMarkerRotation = "PART_MarkerRotation";

    /// <summary>The width and the height of the ring picture in pixels.</summary>
    private const int RingSize = 520;

    /// <summary>The mouse wheel delta for one notch.</summary>
    private const double MouseWheelDelta = 120D;

    /// <summary>The factor from a size to its center.</summary>
    private const double Half = 0.5D;

    /// <summary>The pixels of the ring, which are the same for each control.</summary>
    private static readonly Lazy<byte[]> RingPixels = new(static () => HueRing.CreatePixels(RingSize));

    /// <summary>The values that change.</summary>
    private HueSliderState _state;

    /// <summary>Initializes a new instance of the <see cref="HueSlider"/> class.</summary>
    public HueSlider() => DefaultStyleKey = typeof(HueSlider);

    /// <summary>Gets or sets the selected hue angle in degrees, from 0 to 360. The default is zero.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of degrees to move for one mouse wheel notch. The default is one.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Starts a drag and selects the hue under the pointer.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="isCaptured">Whether the pointer was captured, so that it can be dragged.</param>
    /// <param name="size">The size of the ring.</param>
    /// <param name="position">The position of the pointer in the ring.</param>
    internal static void HandlePress(HueSlider slider, bool isCaptured, Size size, Point position)
    {
        slider._state = slider._state with { IsDragging = isCaptured };
        SelectHue(slider, size, position);
    }

    /// <summary>Selects the hue under a pointer that is being dragged.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="size">The size of the ring.</param>
    /// <param name="position">The position of the pointer in the ring.</param>
    /// <returns>True when the pointer is being dragged.</returns>
    internal static bool HandleMove(HueSlider slider, Size size, Point position)
    {
        if (!slider._state.IsDragging)
        {
            return false;
        }

        SelectHue(slider, size, position);
        return true;
    }

    /// <summary>Ends a drag.</summary>
    /// <param name="slider">The slider.</param>
    internal static void EndDrag(HueSlider slider) => slider._state = slider._state with { IsDragging = false };

    /// <summary>Turns the hue by the small change for each notch of the mouse wheel.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="delta">The distance the wheel turned.</param>
    internal static void HandleWheel(HueSlider slider, int delta) =>
        slider.Value = HueRing.Turn(slider.Value, slider.SmallChange * delta / MouseWheelDelta);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.HitTarget is not null)
        {
            _state.HitTarget.PointerPressed -= OnTargetPointerPressed;
            _state.HitTarget.PointerMoved -= OnTargetPointerMoved;
            _state.HitTarget.PointerReleased -= OnTargetPointerReleased;
            _state.HitTarget.PointerCaptureLost -= OnTargetPointerCaptureLost;
            _state.HitTarget.PointerWheelChanged -= OnTargetPointerWheelChanged;
        }

        _state = _state with
        {
            IsDragging = false,
            HitTarget = GetTemplateChild(PartHitTarget) as FrameworkElement,
            MarkerRotation = GetTemplateChild(PartMarkerRotation) as RotateTransform,
        };
        if (_state.HitTarget is not null)
        {
            _state.HitTarget.PointerPressed += OnTargetPointerPressed;
            _state.HitTarget.PointerMoved += OnTargetPointerMoved;
            _state.HitTarget.PointerReleased += OnTargetPointerReleased;
            _state.HitTarget.PointerCaptureLost += OnTargetPointerCaptureLost;
            _state.HitTarget.PointerWheelChanged += OnTargetPointerWheelChanged;
        }

        if (GetTemplateChild(PartRing) is Microsoft.UI.Xaml.Controls.Image ring)
        {
            var bitmap = new WriteableBitmap(RingSize, RingSize);
            RingPixels.Value.CopyTo(bitmap.PixelBuffer);
            ring.Source = bitmap;
        }

        UpdateMarker();
    }

    /// <summary>Selects the hue at a position on the ring. The centre of the ring has none.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="size">The size of the ring.</param>
    /// <param name="position">The position in the ring.</param>
    private static void SelectHue(HueSlider slider, Size size, Point position)
    {
        if (HueRing.GetHue(position.X - (size.Width * Half), position.Y - (size.Height * Half)) is not { } hue)
        {
            return;
        }

        slider.Value = hue;
    }

    /// <summary>Passes on a press.</summary>
    /// <param name="sender">The hit target.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    private void OnTargetPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var target = (FrameworkElement)sender;
        HandlePress(this, target.CapturePointer(e.Pointer), new(target.ActualWidth, target.ActualHeight), e.GetCurrentPoint(target).Position);
        e.Handled = true;
    }

    /// <summary>Passes on a move.</summary>
    /// <param name="sender">The hit target.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    private void OnTargetPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        var target = (FrameworkElement)sender;
        e.Handled = HandleMove(this, new(target.ActualWidth, target.ActualHeight), e.GetCurrentPoint(target).Position);
    }

    /// <summary>Passes on a release.</summary>
    /// <param name="sender">The hit target.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    private void OnTargetPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        EndDrag(this);
        ((UIElement)sender).ReleasePointerCapture(e.Pointer);
    }

    /// <summary>Passes on a lost capture.</summary>
    /// <param name="sender">The hit target.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTargetPointerCaptureLost(object sender, PointerRoutedEventArgs e) => EndDrag(this);

    /// <summary>Passes on a turn of the mouse wheel.</summary>
    /// <param name="sender">The hit target.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    private void OnTargetPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        HandleWheel(this, e.GetCurrentPoint((UIElement)sender).Properties.MouseWheelDelta);
        e.Handled = true;
    }

    /// <summary>Turns the marker to the selected hue.</summary>
    private void UpdateMarker()
    {
        if (_state.MarkerRotation is null)
        {
            return;
        }

        _state.MarkerRotation.Angle = Value;
    }
}
