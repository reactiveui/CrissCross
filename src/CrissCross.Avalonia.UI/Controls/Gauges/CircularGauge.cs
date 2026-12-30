// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A round dial gauge that shows a value with a pointer on a scale.</summary>
/// <remarks>
/// The control draws the scale ticks and labels on the template canvas named "PART_ScaleCanvas".
/// The scale is centred on the point (100, 100) of that canvas.
/// Angles are in degrees. Zero points to the right, and angles increase clockwise.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("CircularGauge: {Value}")]
public class CircularGauge : TemplatedControl
{
    /// <summary>Identifies the <see cref="Value"/> styled property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(Value),
        0.0);

    /// <summary>Identifies the <see cref="MinValue"/> styled property.</summary>
    public static readonly StyledProperty<double> MinValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(MinValue),
        0.0);

    /// <summary>Identifies the <see cref="MaxValue"/> styled property.</summary>
    public static readonly StyledProperty<double> MaxValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(MaxValue),
        ControlDefaults.GaugeMaximum);

    /// <summary>Identifies the <see cref="Radius"/> styled property.</summary>
    public static readonly StyledProperty<double> RadiusProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(Radius),
        ControlDefaults.GaugeRadius);

    /// <summary>Identifies the <see cref="ScaleStartAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleStartAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleStartAngle), 120.0);

    /// <summary>Identifies the <see cref="ScaleSweepAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleSweepAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleSweepAngle), 300.0);

    /// <summary>Identifies the <see cref="MajorDivisionsCount"/> styled property.</summary>
    public static readonly StyledProperty<int> MajorDivisionsCountProperty = AvaloniaProperty.Register<
        CircularGauge,
        int
    >(nameof(MajorDivisionsCount), 10);

    /// <summary>Identifies the <see cref="MinorDivisionsCount"/> styled property.</summary>
    public static readonly StyledProperty<int> MinorDivisionsCountProperty = AvaloniaProperty.Register<
        CircularGauge,
        int
    >(nameof(MinorDivisionsCount), 5);

    /// <summary>Identifies the <see cref="PointerLength"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerLengthProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerLength), ControlDefaults.GaugePointerLength);

    /// <summary>Identifies the <see cref="PointerCapRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerCapRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerCapRadius), ControlDefaults.GaugePointerCapRadius);

    /// <summary>Identifies the <see cref="PointerColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> PointerColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(PointerColor), Brushes.Red);

    /// <summary>Identifies the <see cref="ScaleColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> ScaleColorProperty = AvaloniaProperty.Register<CircularGauge, IBrush>(
        nameof(ScaleColor),
        Brushes.White);

    /// <summary>Identifies the <see cref="OptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> OptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(OptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="BelowOptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> BelowOptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(BelowOptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="AboveOptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> AboveOptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(AboveOptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="OptimalRangeStartValue"/> styled property.</summary>
    public static readonly StyledProperty<double> OptimalRangeStartValueProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(OptimalRangeStartValue), ControlDefaults.GaugeOptimalStart);

    /// <summary>Identifies the <see cref="OptimalRangeEndValue"/> styled property.</summary>
    public static readonly StyledProperty<double> OptimalRangeEndValueProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(OptimalRangeEndValue), ControlDefaults.GaugeOptimalEnd);

    /// <summary>Identifies the <see cref="DialText"/> styled property.</summary>
    public static readonly StyledProperty<string> DialTextProperty = AvaloniaProperty.Register<CircularGauge, string>(
        nameof(DialText),
        ControlDefaults.GaugeDialText);

    /// <summary>Identifies the <see cref="Unit"/> styled property.</summary>
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<CircularGauge, string>(
        nameof(Unit),
        string.Empty);

    /// <summary>Identifies the <see cref="ShowValue"/> styled property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty = AvaloniaProperty.Register<CircularGauge, bool>(
        nameof(ShowValue),
        true);

    /// <summary>Identifies the <see cref="Decimals"/> styled property.</summary>
    public static readonly StyledProperty<int> DecimalsProperty = AvaloniaProperty.Register<CircularGauge, int>(
        nameof(Decimals),
        ControlDefaults.GaugeDecimals);

    /// <summary>Identifies the <see cref="PointerAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerAngle), 120.0);

    /// <summary>Identifies the <see cref="ScaleRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleRadius), ControlDefaults.GaugeScaleRadius);

    /// <summary>Identifies the <see cref="ScaleLabelRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleLabelRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleLabelRadius), ControlDefaults.GaugeScaleLabelRadius);

    /// <summary>Identifies the <see cref="ScaleValuePrecision"/> styled property.</summary>
    public static readonly StyledProperty<int> ScaleValuePrecisionProperty = AvaloniaProperty.Register<CircularGauge, int>(
        nameof(ScaleValuePrecision),
        ControlDefaults.GaugeScalePrecision);

    /// <summary>Identifies the <see cref="ResourceLimits"/> styled property.</summary>
    public static readonly StyledProperty<ControlResourceLimits?> ResourceLimitsProperty = AvaloniaProperty.Register<
        CircularGauge,
        ControlResourceLimits?
    >(nameof(ResourceLimits));

    /// <summary>Identifies the <see cref="ValueText"/> property.</summary>
    public static readonly DirectProperty<CircularGauge, string> ValueTextProperty = AvaloniaProperty.RegisterDirect<CircularGauge, string>(
        nameof(ValueText),
        static gauge => gauge.ValueText);

    /// <summary>Half the width of the template canvas. The gauge lengths are scaled from <see cref="Radius"/> to this size.</summary>
    private const double CanvasCenter = 100.0;

    /// <summary>The template part.</summary>
    private CircularGaugeState _state;

    /// <summary>
    /// Initializes static members of the <see cref="CircularGauge"/> class.
    /// It registers handlers that update the pointer and redraw the scale when properties change.
    /// </summary>
    static CircularGauge()
    {
        _ = ValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.OnReadingChanged());
        _ = DecimalsProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.UpdateValueText());
        _ = RadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = PointerLengthProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.SizePointer());
        _ = PointerCapRadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.SizePointer());
        _ = ScaleValuePrecisionProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ResourceLimitsProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MinValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MaxValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MajorDivisionsCountProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MinorDivisionsCountProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleStartAngleProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleSweepAngleProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleRadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleLabelRadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleColorProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
    }

    /// <summary>Initializes a new instance of the <see cref="CircularGauge"/> class.</summary>
    public CircularGauge() => ValueText = GaugeText.Reading(Value, Decimals, System.Globalization.CultureInfo.CurrentCulture);

    /// <summary>Gets the value written with <see cref="Decimals"/> places in the current culture.</summary>
    public string ValueText
    {
        get;
        private set => SetAndRaise(ValueTextProperty, ref field!, value);
    }

    /// <summary>Gets or sets the number of decimal places that scale values are rounded to. The default is 5.</summary>
    public int ScaleValuePrecision
    {
        get => GetValue(ScaleValuePrecisionProperty);
        set => SetValue(ScaleValuePrecisionProperty, value);
    }

    /// <summary>Gets or sets the limits on what the gauge draws. <see langword="null"/> uses <see cref="ControlResourceLimits.Default"/>.</summary>
    public ControlResourceLimits? ResourceLimits
    {
        get => GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>
    /// Gets or sets the current value shown by the gauge. The default is 0.
    /// The pointer stays between <see cref="MinValue"/> and <see cref="MaxValue"/>, even if this value is outside them.
    /// The minimum must not be greater than the maximum, or the pointer update fails with an <see cref="ArgumentException"/>.
    /// </summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the lowest value on the gauge scale. The default is 0. Changing it redraws the scale.</summary>
    public double MinValue
    {
        get => GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }

    /// <summary>Gets or sets the highest value on the gauge scale. The default is 1000. Changing it redraws the scale.</summary>
    public double MaxValue
    {
        get => GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    /// <summary>Gets or sets the radius of the dial that the other gauge lengths are measured on. The default is 150.</summary>
    public double Radius
    {
        get => GetValue(RadiusProperty);
        set => SetValue(RadiusProperty, value);
    }

    /// <summary>Gets or sets the angle where the scale starts, in degrees clockwise from the right. The default is 120.</summary>
    public double ScaleStartAngle
    {
        get => GetValue(ScaleStartAngleProperty);
        set => SetValue(ScaleStartAngleProperty, value);
    }

    /// <summary>Gets or sets the sweep angle, which is how far the scale extends from its start angle, in degrees. The default is 300.</summary>
    public double ScaleSweepAngle
    {
        get => GetValue(ScaleSweepAngleProperty);
        set => SetValue(ScaleSweepAngleProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of major divisions on the scale. Use 1 or more. The default is 10.
    /// The scale has one more major tick than this number, and each major tick has a label.
    /// </summary>
    public int MajorDivisionsCount
    {
        get => GetValue(MajorDivisionsCountProperty);
        set => SetValue(MajorDivisionsCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of minor divisions inside each major division. The default is 5.
    /// The control draws one fewer minor tick than this number between two major ticks.
    /// </summary>
    public int MinorDivisionsCount
    {
        get => GetValue(MinorDivisionsCountProperty);
        set => SetValue(MinorDivisionsCountProperty, value);
    }

    /// <summary>Gets or sets the length of the pointer, on a dial of <see cref="Radius"/>. The default is 85.</summary>
    public double PointerLength
    {
        get => GetValue(PointerLengthProperty);
        set => SetValue(PointerLengthProperty, value);
    }

    /// <summary>Gets or sets the radius of the pointer cap, which is the circle at the pivot of the pointer. The default is 35.</summary>
    public double PointerCapRadius
    {
        get => GetValue(PointerCapRadiusProperty);
        set => SetValue(PointerCapRadiusProperty, value);
    }

    /// <summary>Gets or sets the brush for the pointer. The default is red.</summary>
    public IBrush PointerColor
    {
        get => GetValue(PointerColorProperty);
        set => SetValue(PointerColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the scale ticks and labels. The default is white. Changing it redraws the scale.</summary>
    public IBrush ScaleColor
    {
        get => GetValue(ScaleColorProperty);
        set => SetValue(ScaleColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the optimal range, which is the band of preferred values. The default is transparent.</summary>
    public IBrush OptimalRangeColor
    {
        get => GetValue(OptimalRangeColorProperty);
        set => SetValue(OptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the part of the scale below the optimal range. The default is transparent.</summary>
    public IBrush BelowOptimalRangeColor
    {
        get => GetValue(BelowOptimalRangeColorProperty);
        set => SetValue(BelowOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the part of the scale above the optimal range. The default is transparent.</summary>
    public IBrush AboveOptimalRangeColor
    {
        get => GetValue(AboveOptimalRangeColorProperty);
        set => SetValue(AboveOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the scale value where the optimal range starts. The default is 0.1.</summary>
    public double OptimalRangeStartValue
    {
        get => GetValue(OptimalRangeStartValueProperty);
        set => SetValue(OptimalRangeStartValueProperty, value);
    }

    /// <summary>Gets or sets the scale value where the optimal range ends. The default is 0.9.</summary>
    public double OptimalRangeEndValue
    {
        get => GetValue(OptimalRangeEndValueProperty);
        set => SetValue(OptimalRangeEndValueProperty, value);
    }

    /// <summary>Gets or sets the text shown on the dial. The default is "CrissCross".</summary>
    public string DialText
    {
        get => GetValue(DialTextProperty);
        set => SetValue(DialTextProperty, value);
    }

    /// <summary>Gets or sets the text that names the unit of the value. The default is an empty string.</summary>
    public string Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the gauge shows the value. The default is true.</summary>
    public bool ShowValue
    {
        get => GetValue(ShowValueProperty);
        set => SetValue(ShowValueProperty, value);
    }

    /// <summary>Gets or sets the number of decimal places of the shown value. The default is 2.</summary>
    public int Decimals
    {
        get => GetValue(DecimalsProperty);
        set => SetValue(DecimalsProperty, value);
    }

    /// <summary>
    /// Gets or sets the angle of the pointer, in degrees clockwise from the right. The default is 120.
    /// The control calculates it from <see cref="Value"/> and overwrites any value you set when it next updates.
    /// </summary>
    public double PointerAngle
    {
        get => GetValue(PointerAngleProperty);
        set => SetValue(PointerAngleProperty, value);
    }

    /// <summary>Gets or sets the distance from the centre to the outer end of the scale ticks. The default is 110.</summary>
    public double ScaleRadius
    {
        get => GetValue(ScaleRadiusProperty);
        set => SetValue(ScaleRadiusProperty, value);
    }

    /// <summary>Gets or sets the distance from the centre at which the scale labels are placed. The default is 90.</summary>
    public double ScaleLabelRadius
    {
        get => GetValue(ScaleLabelRadiusProperty);
        set => SetValue(ScaleLabelRadiusProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _state = new(
            e.NameScope.Find<Canvas>("PART_ScaleCanvas"),
            e.NameScope.Find<global::Avalonia.Controls.Shapes.Path>("PART_Pointer"),
            e.NameScope.Find<Ellipse>("PART_PointerCap"));

        SizePointer();
        DrawScale();
        UpdatePointerAngle();
    }

    /// <summary>Calculates <see cref="PointerAngle"/> from the value, limited to the scale.</summary>
    private void UpdatePointerAngle() =>
        PointerAngle = ScaleStartAngle + GaugeGeometry.GetSweepOffset(Value, MinValue, MaxValue, ScaleSweepAngle);

    /// <summary>Gets the factor that turns a length on a dial of <see cref="Radius"/> into a length on the template canvas.</summary>
    /// <returns>The factor.</returns>
    private double CanvasScale() => CanvasCenter / (Radius > 0 ? Radius : ControlDefaults.GaugeRadius);

    /// <summary>Moves the pointer and writes the new value.</summary>
    private void OnReadingChanged()
    {
        UpdateValueText();
        UpdatePointerAngle();
    }

    /// <summary>Writes the value with the asked places.</summary>
    private void UpdateValueText() => ValueText = GaugeText.Reading(Value, Decimals, System.Globalization.CultureInfo.CurrentCulture);

    /// <summary>Draws the pointer and its cap at their sizes.</summary>
    private void SizePointer()
    {
        const double halfBase = 5.0;
        var scale = CanvasScale();
        if (_state.Pointer is { } pointer)
        {
            var geometry = new StreamGeometry();
            using (var context = geometry.Open())
            {
                context.BeginFigure(new(0, -halfBase));
                context.LineTo(new(Math.Max(0, PointerLength) * scale, 0));
                context.LineTo(new(0, halfBase));
                context.EndFigure(true);
            }

            pointer.Data = geometry;
        }

        if (_state.PointerCap is not { } cap)
        {
            return;
        }

        var size = Math.Max(0, PointerCapRadius) * scale;
        cap.Width = size;
        cap.Height = size;
    }

    /// <summary>Draws the scale again and then updates the pointer.</summary>
    private void RedrawScale()
    {
        SizePointer();
        DrawScale();
        UpdatePointerAngle();
    }

    /// <summary>Clears the scale canvas and draws the ticks and labels. It does nothing if there is no canvas.</summary>
    private void DrawScale()
    {
        const double majorTickLength = 10.0;
        const double minorTickLength = 5.0;
        const double majorTickStrokeThickness = 2.0;
        const double minorTickStrokeThickness = 1.0;

        if (_state.ScaleCanvas is not { } canvas)
        {
            return;
        }

        canvas.Children.Clear();

        // Without a division there is no angle between ticks, and a tick placed at no angle breaks layout.
        var majorDivisions = GaugeGeometry.GetDivisionCount(MajorDivisionsCount);
        if (majorDivisions <= 0)
        {
            return;
        }

        var minorDivisions = GaugeGeometry.GetDivisionCount(MinorDivisionsCount);
        var left = (ResourceLimits ?? ControlResourceLimits.Default).MaximumGaugeTicks;
        for (var major = 0; major <= GaugeGeometry.CountTicks(majorDivisions) && left > 0; major++)
        {
            left--;
            var angle = ScaleStartAngle + (ScaleSweepAngle * major / majorDivisions);
            DrawTick(canvas, angle, majorTickLength, majorTickStrokeThickness);
            DrawLabel(canvas, angle, GaugeGeometry.GetTickValue(major, majorDivisions, MinValue, MaxValue, ScaleValuePrecision).ToString(System.Globalization.CultureInfo.InvariantCulture));

            var minorTicks = Math.Min(left, GaugeGeometry.CountMinorTicks(major, majorDivisions, minorDivisions));
            left -= minorTicks;
            for (var index = 1; index <= minorTicks; index++)
            {
                DrawTick(canvas, angle + (ScaleSweepAngle * index / (majorDivisions * minorDivisions)), minorTickLength, minorTickStrokeThickness);
            }
        }
    }

    /// <summary>Draws a tick that points from the scale to the center.</summary>
    /// <param name="canvas">The scale canvas.</param>
    /// <param name="angle">The angle in degrees.</param>
    /// <param name="length">The length of the tick.</param>
    /// <param name="thickness">The stroke thickness.</param>
    private void DrawTick(Canvas canvas, double angle, double length, double thickness)
    {
        var radius = ScaleRadius * CanvasScale();
        var outer = GaugeGeometry.GetPoint(CanvasCenter, radius, angle);
        var inner = GaugeGeometry.GetPoint(CanvasCenter, radius - length, angle);
        canvas.Children.Add(new Line { StartPoint = new(outer.X, outer.Y), EndPoint = new(inner.X, inner.Y), Stroke = ScaleColor, StrokeThickness = thickness });
    }

    /// <summary>Draws the value of a major tick.</summary>
    /// <param name="canvas">The scale canvas.</param>
    /// <param name="angle">The angle in degrees.</param>
    /// <param name="text">The text of the value.</param>
    private void DrawLabel(Canvas canvas, double angle, string text)
    {
        const double labelFontSize = 10.0;
        const double labelHorizontalOffset = 12.0;
        const double labelVerticalOffset = 6.0;
        var position = GaugeGeometry.GetPoint(CanvasCenter, ScaleLabelRadius * CanvasScale(), angle);
        var label = new TextBlock { Text = text, FontSize = labelFontSize, Foreground = ScaleColor, TextAlignment = TextAlignment.Center };
        Canvas.SetLeft(label, position.X - labelHorizontalOffset);
        Canvas.SetTop(label, position.Y - labelVerticalOffset);
        canvas.Children.Add(label);
    }
}
