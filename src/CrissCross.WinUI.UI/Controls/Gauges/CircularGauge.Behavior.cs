// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
#if REACTIVELIST_REACTIVE
using DecimalConverter = CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#else
using DecimalConverter = CrissCross.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Handles the template, the pointer and the reading of the gauge.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public sealed partial class CircularGauge
{
    /// <summary>The name of the pointer path in the gauge template.</summary>
    private const string Pointer = nameof(Pointer);

    /// <summary>The layer that keeps the pointer above ticks and range segments.</summary>
    private const int PointerZIndex = 100_000;

    /// <summary>The layer just above the pointer where its cap appears.</summary>
    private const int PointerCapZIndex = PointerZIndex + 1;

    /// <summary>The divisor that finds the middle of the pointer.</summary>
    private const double PointerCenterDivisor = 2.0;

    /// <summary>The delay between reading change checks, in milliseconds.</summary>
    private const int DetectionIntervalMilliseconds = 500;

    /// <summary>Turns the pointer around the dial center.</summary>
    private readonly RotateTransform _pointerRotation = new();

    /// <summary>Moves the pivot of the pointer to the dial center.</summary>
    private readonly TranslateTransform _pointerTranslation = new();

    /// <summary>The values that change.</summary>
    private CircularGaugeState _state;

    /// <summary>Initializes a new instance of the <see cref="CircularGauge"/> class.</summary>
    public CircularGauge()
    {
        DefaultStyleKey = typeof(CircularGauge);
        Loaded += OnWindowChanged;
        Unloaded += OnWindowChanged;
    }

    /// <summary>Moves the pointer to the new reading, limited to the scale range.</summary>
    /// <param name="e">The property change data. The new value must be a double.</param>
    public void OnValueChanged(DependencyPropertyChangedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        MovePointer(ScaleStartAngle + GetSweepOffset((double)e.NewValue));
    }

    /// <summary>Locates the dial parts, draws the scale and range, and shows the reading.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        RemoveElements(_scaleElements);
        RemoveElements(_rangeElements);
        _state = _state with
        {
            RootGrid = GetTemplateChild("LayoutRoot") as Microsoft.UI.Xaml.Controls.Grid,
            LightIndicator = GetTemplateChild("RangeIndicatorLight") as Ellipse,
        };
        if (GetTemplateChild(Pointer) is UIElement pointer)
        {
            var transform = new TransformGroup();
            transform.Children.Add(_pointerRotation);
            transform.Children.Add(_pointerTranslation);
            pointer.RenderTransform = transform;
            Canvas.SetZIndex(pointer, PointerZIndex);
        }

        if (GetTemplateChild("PointerCap") is UIElement cap)
        {
            Canvas.SetZIndex(cap, PointerCapZIndex);
        }

        UpdatePointerTranslation();
        DrawScale();
        DrawRangeIndicator();

        var readingAngle = ScaleStartAngle + GetSweepOffset(Value);
        SetPointer(ResetPointerOnStartUp ? ScaleStartAngle : readingAngle);
        MovePointer(readingAngle);
    }

    /// <summary>Redraws the scale when a setting of its ticks or labels changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnScalePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CircularGauge)d).RefreshDialRange();

    /// <summary>Redraws the ranges and updates the light when a range setting changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    private static void OnRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge.RefreshRangeIndicator();
        gauge.UpdateLight();
    }

    /// <summary>Redraws the whole dial and moves the pointer when a limit or an angle of the scale changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    private static void OnDialPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        gauge.MovePointer(gauge.ScaleStartAngle + gauge.GetSweepOffset(gauge.Value));
    }

    /// <summary>Keeps the pivot of the pointer in the dial center when its length changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPointerLengthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CircularGauge)d).UpdatePointerTranslation();

    /// <summary>Formats the reading again when the number of decimal places changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnDecimalsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CircularGauge)d).UpdateValueText();

    /// <summary>Records a reading change for detection, and updates the text and the pointer.</summary>
    /// <param name="d">The gauge whose reading changed.</param>
    /// <param name="e">The property change data containing the new reading.</param>
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge._state = gauge._state with { HasReading = true };
        gauge._state = gauge._state with { HasReadingChanged = true };
        gauge.UpdateValueText();
        gauge.OnValueChanged(e);
    }

    /// <summary>Starts or stops checking for a reading that has stopped changing.</summary>
    /// <param name="d">The gauge whose detection setting changed.</param>
    /// <param name="e">The property change data containing the new detection setting.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnDetectValueOrErrorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CircularGauge)d).UpdateDetection();

    /// <summary>Runs the reading checks only while the gauge is in a window, so that the timer does not keep it alive.</summary>
    /// <param name="sender">The gauge.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowChanged(object sender, RoutedEventArgs e) => UpdateDetection();

    /// <summary>Finds how far a value is along the scale.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The angle from the start of the scale.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetSweepOffset(double value) => GaugeGeometry.GetSweepOffset(value, MinValue, MaxValue, ScaleSweepAngle);

    /// <summary>Formats the reading for display.</summary>
    private void UpdateValueText() => ValueText = DecimalConverter.Format(Value, Decimals, CultureInfo.CurrentCulture);

    /// <summary>Moves the pivot of the pointer to the dial center.</summary>
    private void UpdatePointerTranslation() => _pointerTranslation.X = PointerLength / PointerCenterDivisor;

    /// <summary>Points the pointer at an angle without an animation.</summary>
    /// <param name="angle">The angle in degrees.</param>
    private void SetPointer(double angle)
    {
        if (_state.PointerStoryboard is { } storyboard)
        {
            _state = _state with { PointerStoryboard = null };
            storyboard.Completed -= OnPointerArrived;
            storyboard.Stop();
        }

        _state = _state with { PointerAngle = angle };
        _pointerRotation.Angle = angle;
    }

    /// <summary>Turns the pointer to an angle. The time grows with the distance.</summary>
    /// <param name="angle">The target angle in degrees.</param>
    private void MovePointer(double angle)
    {
        if (_state.RootGrid is null)
        {
            return;
        }

        var from = _state.PointerAngle;
        if (DoubleComparison.AreClose(angle, from))
        {
            UpdateLight();
            return;
        }

        SetPointer(from);
        _state = _state with { PointerAngle = angle };
        var animation = new DoubleAnimation { From = from, To = angle, Duration = new(GaugeGeometry.GetPointerDuration(from, angle)) };
        Storyboard.SetTarget(animation, _pointerRotation);
        Storyboard.SetTargetProperty(animation, nameof(RotateTransform.Angle));
        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);
        storyboard.Completed += OnPointerArrived;
        _state = _state with { PointerStoryboard = storyboard };
        storyboard.Begin();
    }

    /// <summary>Keeps the pointer at its target and updates the range light when the animation ends.</summary>
    /// <param name="sender">The animation.</param>
    /// <param name="e">The event data.</param>
    private void OnPointerArrived(object? sender, object e)
    {
        SetPointer(_state.PointerAngle);
        UpdateLight();
    }

    /// <summary>Gives the range light the color of the range that holds the reading, unless the pointer still moves.</summary>
    private void UpdateLight()
    {
        if (_state.LightIndicator is null || !_state.HasReading || _state.PointerStoryboard is not null)
        {
            return;
        }

        var optimalRange = GaugeGeometry.GetOptimalRange(MinValue, MaxValue, OptimalRangeStartValue, OptimalRangeEndValue);
        var rangeBrush = GaugeGeometry.GetRange(Value, optimalRange) switch
        {
            GaugeRange.Above => AboveOptimalRangeColor,
            GaugeRange.Below => BelowOptimalRangeColor,
            _ => OptimalRangeColor,
        };

        // Every reading comes through here, and the range seldom changes between readings.
        if (IsLitWith(_state.LightIndicator.Fill, rangeBrush))
        {
            return;
        }

        _state.LightIndicator.Fill = CreateLightBrush(rangeBrush);
    }

    /// <summary>Runs the detection timer only while detection is on and the gauge is in a window.</summary>
    private void UpdateDetection()
    {
        if (!DetectValueOrError || !IsLoaded)
        {
            _state.DetectionTimer?.Stop();
            return;
        }

        if (_state.DetectionTimer is null)
        {
            var detectionTimer = DispatcherQueue.CreateTimer();
            _state = _state with { DetectionTimer = detectionTimer };
            _state.DetectionTimer.Interval = TimeSpan.FromMilliseconds(DetectionIntervalMilliseconds);
            _state.DetectionTimer.Tick += OnDetectionTick;
        }

        _state = _state with { UnchangedChecks = 0 };
        _state.DetectionTimer.Start();
    }

    /// <summary>Shows an error when the reading has not changed for too long, and hides it after a change.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="args">The event data.</param>
    private void OnDetectionTick(DispatcherQueueTimer sender, object args)
    {
        var (unchangedChecks, isError) = GaugeGeometry.CheckReading(_state.HasReadingChanged, _state.UnchangedChecks, DetectionTimeOut);
        _state = _state with { UnchangedChecks = unchangedChecks, HasReadingChanged = false };
        if (isError is not { } showError)
        {
            return;
        }

        ShowError = showError ? Visibility.Visible : Visibility.Collapsed;
    }
}
