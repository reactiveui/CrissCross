// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains CircularGauge template behavior and value handling.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class CircularGauge
{
    /// <summary>Locates the dial parts, draws the scale and range, and optionally resets the pointer.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Get reference to known elements on the control template
        var rootGrid = GetTemplateChild("LayoutRoot") as System.Windows.Controls.Grid;
        var pointer = GetTemplateChild(Pointer) as Path;
        var pointerCap = GetTemplateChild("PointerCap") as Ellipse;
        var lightIndicator = GetTemplateChild("RangeIndicatorLight") as Ellipse;
        _state = _state with { RootGrid = rootGrid, Pointer = pointer, PointerCap = pointerCap, LightIndicator = lightIndicator };

        // A template without the dial parts has nothing to draw on.
        if (_state.RootGrid is null || _state.Pointer is null || _state.PointerCap is null)
        {
            return;
        }

        // Draw scale and range indicator
        DrawScale();
        DrawRangeIndicator();

        // Set Z index of pointer and pointer cap to a really high number so that it stays on top
        // of the scale and the range indicator
        Panel.SetZIndex(_state.Pointer, PointerZIndex);
        Panel.SetZIndex(_state.PointerCap, PointerCapZIndex);

        // Reset Pointer
        if (!ResetPointerOnStartUp)
        {
            return;
        }

        MovePointer(ScaleStartAngle);
    }

    /// <summary>Moves the pointer to the new reading, limited to the scale range.</summary>
    /// <param name="e">The property change data. The new value must be a double.</param>
    public void OnValueChanged(DependencyPropertyChangedEventArgs e)
    {
        if (_state.Pointer is null)
        {
            return;
        }

        var newcurrRealworldunit = GaugeGeometry.GetSweepOffset((double)e.NewValue, MinValue, MaxValue, ScaleSweepAngle);

        // Animate the pointer from the old value to the new value
        AnimatePointer(ScaleStartAngle + _state.OldcurrRealworldunit, ScaleStartAngle + newcurrRealworldunit);
        _state = _state with { OldcurrRealworldunit = newcurrRealworldunit };
    }

    /// <summary>Replaces the scale ticks and labels using the current dial settings.</summary>
    public void RefreshDialRange()
    {
        try
        {
            foreach (var item in _ht.Values)
            {
                if (item is TextBlock textBlock)
                {
                    _state.RootGrid?.Children.Remove(textBlock);
                }

                if (item is Rectangle element)
                {
                    _state.RootGrid?.Children.Remove(element);
                }
            }

            _ht.Clear();
            DrawScale();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    /// <summary>Replaces the three range segments using the current limits and colors.</summary>
    public void RefreshRangeIndicator()
    {
        try
        {
            if (_state.RangeIndicator1 is not null && _state.RootGrid is not null)
            {
                _state.RootGrid.Children.Remove(_state.RangeIndicator1);
            }

            if (_state.RangeIndicator2 is not null && _state.RootGrid is not null)
            {
                _state.RootGrid.Children.Remove(_state.RangeIndicator2);
            }

            if (_state.RangeIndicator3 is not null && _state.RootGrid is not null)
            {
                _state.RootGrid.Children.Remove(_state.RangeIndicator3);
            }

            DrawRangeIndicator();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    /// <summary>Turns a pointer whose transform is a group that begins with a rotation.</summary>
    /// <param name="pointer">The pointer to turn.</param>
    /// <param name="angle">The angle to set, in degrees.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void TurnPointer(UIElement pointer, double angle) => GetPointerRotation(pointer)?.Angle = angle;

    /// <summary>Gets the rotation that a pointer's transform group begins with, ready to be written to.</summary>
    /// <param name="pointer">The pointer.</param>
    /// <returns>The rotation, or <see langword="null"/> when the pointer has none.</returns>
    internal static RotateTransform? GetPointerRotation(UIElement pointer)
    {
        if (
            pointer.RenderTransform is not TransformGroup transformGroup
            || transformGroup.Children[0] is not RotateTransform rotateTransform)
        {
            return null;
        }

        // A template can share a frozen transform between its gauges, which cannot be written to.
        if (!rotateTransform.IsFrozen)
        {
            return rotateTransform;
        }

        transformGroup = transformGroup.Clone();
        pointer.RenderTransform = transformGroup;
        return (RotateTransform)transformGroup.Children[0];
    }

    /// <summary>Colors the range light, when the template has one.</summary>
    /// <param name="light">The light, or <see langword="null"/> for a template without one.</param>
    /// <param name="color">The brush for the active range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void PaintLight(Ellipse? light, Brush color)
    {
        // The light is repainted after every reading, and the range seldom changes between readings.
        if (light is null || IsLitWith(light.Fill, color))
        {
            return;
        }

        light.Fill = GetRangeIndicatorGradEffect(color);
    }

    /// <summary>Gets whether a fill already is what <see cref="GetRangeIndicatorGradEffect"/> makes from a brush.</summary>
    /// <param name="fill">The fill of the light.</param>
    /// <param name="color">The brush for the active range.</param>
    /// <returns><see langword="true"/> when painting again would change nothing.</returns>
    internal static bool IsLitWith(Brush? fill, Brush color) =>
        color is SolidColorBrush solid
            ? fill is LinearGradientBrush { GradientStops: { Count: RangeGradientStopCount } stops }
                && stops[0].Color == GetHighlight(color)
                && stops[1].Color == solid.Color
            : ReferenceEquals(fill, color);

    /// <summary>Creates the diagonal fill for the range indicator light.</summary>
    /// <param name="gradientColor">The brush for the active range.</param>
    /// <returns>
    /// A gradient with a light gray highlight for a solid brush, or a transparent gradient for the transparent brush.
    /// Any other brush fills the light as it is.
    /// </returns>
    internal static Brush GetRangeIndicatorGradEffect(Brush gradientColor)
    {
        if (gradientColor is not SolidColorBrush solid)
        {
            return gradientColor;
        }

        var gradient = new LinearGradientBrush { StartPoint = new(0, 0), EndPoint = new(1, 1) };

        var color1 = new GradientStop { Offset = RangeGradientStartOffset, Color = GetHighlight(gradientColor), };
        gradient.GradientStops.Add(color1);
        gradient.GradientStops.Add(new GradientStop { Color = solid.Color, Offset = RangeGradientMiddleOffset });
        gradient.GradientStops.Add(new GradientStop { Color = solid.Color, Offset = RangeGradientEndOffset });
        return gradient;
    }

    /// <summary>Gets the color of the highlight at the start of the range light.</summary>
    /// <param name="gradientColor">The brush for the active range.</param>
    /// <returns>Light gray, or transparent for the transparent brush.</returns>
    private static Color GetHighlight(Brush gradientColor) =>
        ReferenceEquals(gradientColor, Brushes.Transparent) ? Colors.Transparent : Colors.LightGray;

    /// <summary>Redraws the dial and updates the pointer when the scale limits or division counts change.</summary>
    /// <param name="d">The gauge whose scale setting changed.</param>
    /// <param name="e">The property change data.</param>
    private static void AMajorValueHasChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        var gauge = (CircularGauge)d;

        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        lock (gauge._lockObject)
        {
            gauge.AnimatePointer(gauge.ScaleStartAngle + gauge._state.OldcurrRealworldunit, gauge.ScaleStartAngle);

            // The pointer position is kept relative to the start angle, so the start of the scale is zero.
            gauge._state = gauge._state with { OldcurrRealworldunit = 0 };

            // The reading itself is left alone: writing it here would replace a binding.
            gauge.OnValueChanged(new(ValueProperty, gauge.MinValue, gauge.Value));
        }
    }

    /// <summary>Starts or stops checking for a reading that has stopped changing.</summary>
    /// <param name="d">The gauge whose detection setting changed.</param>
    /// <param name="e">The property change data containing the new detection setting.</param>
    private static void OnDetectValueOrErrorPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        if ((bool)e.NewValue && gauge.IsLoaded)
        {
            gauge.StartDetection();
            return;
        }

        gauge.StopDetection();
    }

    /// <summary>Redraws the segments when either end of the optimal range changes. The values are left as they were set.</summary>
    /// <param name="d">The gauge whose optimal range changed.</param>
    /// <param name="e">The property change data.</param>
    private static void OnOptimalRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        ((CircularGauge)d).RefreshRangeIndicator();
    }

    /// <summary>Records a reading change for detection and updates the pointer.</summary>
    /// <param name="d">The gauge whose reading changed.</param>
    /// <param name="e">The property change data containing the new reading.</param>
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Get access to the instance of CircularGauge whose property value changed
        var gauge = (CircularGauge)d;

        lock (gauge._lockObject)
        {
            gauge._state = gauge._state with { ValueChanged = true };
            gauge.OnValueChanged(e);
        }
    }

    /// <summary>Redraws the dial when a scale appearance setting changes.</summary>
    /// <param name="d">The gauge whose scale appearance changed.</param>
    /// <param name="e">The property change data.</param>
    private static void ScalePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        ((CircularGauge)d).RefreshDialRange();
    }

    /// <summary>Rotates the pointer using a duration proportional to the angle change.</summary>
    /// <param name="oldValueAngle">The starting angle in degrees.</param>
    /// <param name="newValueAngle">The target angle in degrees.</param>
    private void AnimatePointer(double oldValueAngle, double newValueAngle)
    {
        if (_state.Pointer is null || DoubleComparison.AreClose(newValueAngle, oldValueAngle))
        {
            return;
        }

        if (GetPointerRotation(_state.Pointer) is not { } rotation)
        {
            return;
        }

        var da = new DoubleAnimation { From = oldValueAngle, To = newValueAngle, Duration = new(TimeSpan.FromMilliseconds(Math.Abs(oldValueAngle - newValueAngle) * AnimatingSpeedFactor)), };
        da.Completed += Sb_Completed;
        rotation.BeginAnimation(RotateTransform.AngleProperty, da);
    }

    /// <summary>Starts checking for a reading that stops changing, unless a check is already running.</summary>
    /// <remarks>Only a loaded gauge is checked, because a running timer keeps its gauge alive.</remarks>
    private void StartDetection()
    {
        if (_state.DetectionTimer is not null)
        {
            return;
        }

        var timer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher) { Interval = TimeSpan.FromMilliseconds(DetectionPollIntervalMilliseconds) };
        _state = _state with { UnchangedPolls = 0, DetectionTimer = timer };
        timer.Tick += OnDetectionTick;
        timer.Start();
        CheckReading();
    }

    /// <summary>Stops the check and lets go of its timer.</summary>
    private void StopDetection()
    {
        if (_state.DetectionTimer is null)
        {
            return;
        }

        _state.DetectionTimer.Stop();
        _state.DetectionTimer.Tick -= OnDetectionTick;
        _state = _state with { DetectionTimer = null };
    }

    /// <summary>Checks the reading each time the timer fires.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnDetectionTick(object? sender, EventArgs e) => CheckReading();

    /// <summary>Hides the error when the reading has changed, and shows it once the wait has passed without a change.</summary>
    private void CheckReading()
    {
        var check = GaugeGeometry.CheckReading(_state.ValueChanged, _state.UnchangedPolls, DetectionTimeOut);
        _state = _state with { UnchangedPolls = check.UnchangedChecks, ValueChanged = false };
        if (check.IsError is not { } isError)
        {
            return;
        }

        ShowError = isError ? Visibility.Visible : Visibility.Collapsed;
    }
}
