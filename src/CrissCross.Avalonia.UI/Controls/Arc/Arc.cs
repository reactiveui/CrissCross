// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A shape that draws a symmetrical arc with rounded ends. Angles are in degrees, and zero degrees is at the top.</summary>
[System.Diagnostics.DebuggerDisplay("Arc: {StartAngle}")]
public class Arc : Shape
{
    /// <summary>Identifies the <see cref="StartAngle"/> dependency property. The default value is 0.</summary>
    public static readonly StyledProperty<double> StartAngleProperty =
        AvaloniaProperty.Register<Arc, double>(nameof(StartAngle), 0.0);

    /// <summary>Identifies the <see cref="EndAngle"/> dependency property. The default value is 0.</summary>
    public static readonly StyledProperty<double> EndAngleProperty =
        AvaloniaProperty.Register<Arc, double>(nameof(EndAngle), 0.0);

    /// <summary>Identifies the <see cref="SweepDirection"/> dependency property. The default value is clockwise.</summary>
    public static readonly StyledProperty<SweepDirection> SweepDirectionProperty =
        AvaloniaProperty.Register<Arc, SweepDirection>(nameof(SweepDirection), SweepDirection.Clockwise);

    /// <summary>What the last drawing worked out.</summary>
    private ArcState _state;

    /// <summary>Initializes static members of the <see cref="Arc"/> class. Angle and direction changes redraw the arc, and line ends are round by default.</summary>
    static Arc()
    {
        AffectsGeometry<Arc>(StartAngleProperty, EndAngleProperty, SweepDirectionProperty);
        StrokeLineCapProperty.OverrideDefaultValue<Arc>(PenLineCap.Round);
    }

    /// <summary>Gets or sets the angle where the arc starts, in degrees. Angles are measured from the top in the sweep direction.</summary>
    public double StartAngle
    {
        get => GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>Gets or sets the angle where the arc ends, in degrees. The arc is drawn from the smaller of the two angles to the larger.</summary>
    public double EndAngle
    {
        get => GetValue(EndAngleProperty);
        set => SetValue(EndAngleProperty, value);
    }

    /// <summary>Gets or sets the direction in which the arc is drawn, clockwise or counterclockwise. The default is clockwise.</summary>
    public SweepDirection SweepDirection
    {
        get => GetValue(SweepDirectionProperty);
        set => SetValue(SweepDirectionProperty, value);
    }

    /// <summary>Gets a value indicating whether the arc covers more than 180 degrees. The value updates when the arc shape is rebuilt.</summary>
    public bool IsLargeArc => _state.IsLargeArc;

    /// <summary>Calculates the point on the arc's ellipse at an angle.</summary>
    /// <param name="angle">The angle in degrees, measured from the top in the sweep direction.</param>
    /// <param name="direction">The sweep direction.</param>
    /// <param name="size">The size of the control.</param>
    /// <param name="strokeThickness">The width of the arc's line.</param>
    /// <returns>The point, before the shape is shifted by half the stroke thickness.</returns>
    internal static Point PointAtAngle(double angle, SweepDirection direction, Size size, double strokeThickness)
    {
        const double half = 2.0;

        var (x, y) = ArcPoints.At(
            angle,
            direction == SweepDirection.CounterClockwise,
            (size.Width - strokeThickness) / half,
            (size.Height - strokeThickness) / half);

        return new(x, y);
    }

    /// <inheritdoc />
    protected override Geometry? CreateDefiningGeometry()
    {
        const double half = 2.0;

        _state = new(ArcPoints.IsLarge(StartAngle, EndAngle));

        var geometryStream = new StreamGeometry();
        var strokeThickness = StrokeThickness;
        var arcSize = new Size(
            Math.Max(0, (Bounds.Width - strokeThickness) / half),
            Math.Max(0, (Bounds.Height - strokeThickness) / half));

        using (var context = geometryStream.Open())
        {
            context.BeginFigure(PointAtAngle(Math.Min(StartAngle, EndAngle), SweepDirection, Bounds.Size, strokeThickness), false);

            context.ArcTo(
                PointAtAngle(Math.Max(StartAngle, EndAngle), SweepDirection, Bounds.Size, strokeThickness),
                arcSize,
                0,
                IsLargeArc,
                SweepDirection);
        }

        geometryStream.Transform = new TranslateTransform(strokeThickness / half, strokeThickness / half);

        return geometryStream;
    }
}
