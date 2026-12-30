// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains CircularGauge scale and range rendering operations.</summary>
public sealed partial class CircularGauge
{
    /// <summary>Creates a scale translation at the specified radius and angle.</summary>
    /// <param name="radius">The distance from the dial center.</param>
    /// <param name="angleRadians">The angle in radians.</param>
    /// <returns>The horizontal and vertical offsets, truncated to whole units.</returns>
    private static TranslateTransform CreateScaleTranslation(double radius, double angleRadians) =>
        new() { X = (int)(radius * Math.Cos(angleRadians)), Y = (int)(radius * Math.Sin(angleRadians)) };

    /// <summary>Draws the range arcs below, within and above the optimal range.</summary>
    private void DrawRangeIndicator()
    {
        var realworldunit = ScaleSweepAngle / (MaxValue - MinValue);

        // The optimal range is placed by how far its ends are from the start of the scale.
        var optimal = GaugeGeometry.GetOptimalRange(MinValue, MaxValue, OptimalRangeStartValue, OptimalRangeEndValue);
        var optimalStartAngleFromStart = ScaleStartAngle + ((optimal.Start - MinValue) * realworldunit);
        var optimalEndAngleFromStart = ScaleStartAngle + ((optimal.End - MinValue) * realworldunit);

        // Calculating the Radius of the two arc for segment
        _state = _state with { Arcradius1 = RangeIndicatorRadius + RangeIndicatorThickness, Arcradius2 = RangeIndicatorRadius };
        var endAngle = ScaleStartAngle + ScaleSweepAngle;

        // Calculating the Points for the below Optimal Range segment from the center of the gauge
        var isReflexAngle = Math.Abs(optimalStartAngleFromStart - ScaleStartAngle) > SemiCircleDegrees;
        var rangeIndicator1 = DrawSegment(
            GetCircumferencePoint(ScaleStartAngle, _state.Arcradius1),
            GetCircumferencePoint(ScaleStartAngle, _state.Arcradius2),
            GetCircumferencePoint(optimalStartAngleFromStart, _state.Arcradius2),
            GetCircumferencePoint(optimalStartAngleFromStart, _state.Arcradius1),
            isReflexAngle,
            BelowOptimalRangeColor);
        _state = _state with { RangeIndicator1 = rangeIndicator1 };

        // Calculating the Points for the Optimal Range segment from the center of the gauge
        var isReflexAngle1 = Math.Abs(optimalEndAngleFromStart - optimalStartAngleFromStart) > SemiCircleDegrees;
        var rangeIndicator2 = DrawSegment(
            GetCircumferencePoint(optimalStartAngleFromStart, _state.Arcradius1),
            GetCircumferencePoint(optimalStartAngleFromStart, _state.Arcradius2),
            GetCircumferencePoint(optimalEndAngleFromStart, _state.Arcradius2),
            GetCircumferencePoint(optimalEndAngleFromStart, _state.Arcradius1),
            isReflexAngle1,
            OptimalRangeColor);
        _state = _state with { RangeIndicator2 = rangeIndicator2 };

        // Calculating the Points for the Above Optimal Range segment from the center of the gauge
        var isReflexAngle2 = Math.Abs(endAngle - optimalEndAngleFromStart) > SemiCircleDegrees;
        var rangeIndicator3 = DrawSegment(
            GetCircumferencePoint(optimalEndAngleFromStart, _state.Arcradius1),
            GetCircumferencePoint(optimalEndAngleFromStart, _state.Arcradius2),
            GetCircumferencePoint(endAngle, _state.Arcradius2),
            GetCircumferencePoint(endAngle, _state.Arcradius1),
            isReflexAngle2,
            AboveOptimalRangeColor);
        _state = _state with { RangeIndicator3 = rangeIndicator3 };
    }

    /// <summary>Draws the major ticks, labels and minor ticks around the dial.</summary>
    private void DrawScale()
    {
        if (_state.RootGrid is null)
        {
            return;
        }

        var settings = new GaugeScaleSettings(
            ScaleStartAngle,
            ScaleSweepAngle,
            MinValue,
            MaxValue,
            MajorDivisionsCount,
            MinorDivisionsCount,
            ScaleValuePrecision,
            (ResourceLimits ?? ControlResourceLimits.Default).MaximumGaugeTicks);
        foreach (var tick in GaugeScale.Ticks(settings))
        {
            if (tick.IsMajor)
            {
                DrawMajorTick(tick);
                continue;
            }

            DrawMinorTick(tick.Angle);
        }
    }

    /// <summary>Draws one major tick and its value label.</summary>
    /// <param name="major">The tick.</param>
    private void DrawMajorTick(GaugeTick major)
    {
        var indicatorRadians = major.Angle * Math.PI / SemiCircleDegrees;
        var tickTransform = new TransformGroup();
        tickTransform.Children.Add(new RotateTransform { Angle = major.Angle });
        tickTransform.Children.Add(CreateScaleTranslation(ScaleRadius, indicatorRadians));

        var label = new TextBlock
        {
            Height = ScaleLabelSize.Height,
            Width = ScaleLabelSize.Width,
            FontSize = ScaleLabelFontSize,
            Foreground = ScaleForeground,
            TextAlignment = TextAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            RenderTransform = CreateScaleTranslation(ScaleLabelRadius, indicatorRadians),
            Text = major.Value.ToString(CultureInfo.InvariantCulture),
        };
        var tick = new Rectangle
        {
            Height = MajorTickSize.Height,
            Width = MajorTickSize.Width,
            Fill = ScaleForeground,
            RenderTransformOrigin = new(CenterOrigin, CenterOrigin),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransform = tickTransform,
        };
        _ = _state.RootGrid!.Children.Add(tick);
        _ = _state.RootGrid.Children.Add(label);
        _ht.Add($"tb_{_state.NumberOfpoints}", label);
        _ht.Add($"rec_{_state.NumberOfpoints}", tick);
        _state = _state with { NumberOfpoints = _state.NumberOfpoints + 1 };
    }

    /// <summary>Draws one minor tick.</summary>
    /// <param name="angle">Where the tick is.</param>
    private void DrawMinorTick(double angle)
    {
        var radians = angle * Math.PI / SemiCircleDegrees;
        var transform = new TransformGroup();
        transform.Children.Add(new RotateTransform { Angle = angle });
        transform.Children.Add(CreateScaleTranslation(ScaleRadius, radians));

        var tick = new Rectangle
        {
            Height = MinorTickSize.Height,
            Width = MinorTickSize.Width,
            Fill = ScaleForeground,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransformOrigin = new(CenterOrigin, CenterOrigin),
            RenderTransform = transform,
        };
        _ = _state.RootGrid!.Children.Add(tick);
        _ht.Add($"mr_{_state.NumberOfpoints}_{_state.NumberOfMinorpoints}", tick);
        _state = _state with { NumberOfMinorpoints = _state.NumberOfMinorpoints + 1 };
    }

    /// <summary>Builds a closed range segment between two concentric arcs.</summary>
    /// <param name="p1">The start of the segment on the outer arc.</param>
    /// <param name="p2">The start of the segment on the inner arc.</param>
    /// <param name="p3">The end of the segment on the inner arc.</param>
    /// <param name="p4">The end of the segment on the outer arc.</param>
    /// <param name="reflexangle"><c>true</c> for a sweep over 180 degrees; otherwise, <c>false</c>.</param>
    /// <param name="clr">The fill brush. A transparent fill also makes the stroke transparent.</param>
    /// <returns>The new path, added to the template grid if the grid is available.</returns>
    private Path DrawSegment(Point p1, Point p2, Point p3, Point p4, bool reflexangle, Brush clr)
    {
        // Segment Geometry
        var segments = new PathSegmentCollection
        {
            new LineSegment { Point = p2 },
            new ArcSegment { Size = new(_state.Arcradius2, _state.Arcradius2), Point = p3, SweepDirection = SweepDirection.Clockwise, IsLargeArc = reflexangle, },
            new LineSegment { Point = p4 },
            new ArcSegment { Size = new(_state.Arcradius1, _state.Arcradius1), Point = p1, SweepDirection = SweepDirection.Counterclockwise, IsLargeArc = reflexangle, },
        };

        // First line segment from pt p1 - pt p2
        // Arc drawn from pt p2 - pt p3 with the RangeIndicatorRadius
        // Second line segment from pt p3 - pt p4
        // Arc drawn from pt p4 - pt p1 with the Radius of arcradius1
        // Defining the segment path properties
        var rangestrokecolor = Equals(clr, Brushes.Transparent) ? clr : Brushes.White;
        var range = new Path
        {
            StrokeLineJoin = PenLineJoin.Round,
            Stroke = rangestrokecolor,
            Fill = clr,
            Opacity = RangeSegmentOpacity,
            StrokeThickness = RangeSegmentStrokeThickness,
            Data = new PathGeometry { Figures = [ new PathFigure { IsClosed = true, StartPoint = p1, Segments = segments, },], },
        };

        // Set Z index of range indicator
        range.SetValue(Panel.ZIndexProperty, RangeSegmentZIndex);

        // Adding the segment to the root grid
        _state.RootGrid?.Children.Add(range);

        return range;
    }

    /// <summary>Finds a point at a given angle and distance from the dial center.</summary>
    /// <param name="angle">The angle in degrees, measured clockwise from the right.</param>
    /// <param name="radius">The distance from the center to the point.</param>
    /// <returns>The point in the gauge's local coordinates.</returns>
    private Point GetCircumferencePoint(double angle, double radius)
    {
        var angleRadian = angle * Math.PI / SemiCircleDegrees;

        // Radius-- is the Radius of the gauge
        return new(Radius + (radius * Math.Cos(angleRadian)), Radius + (radius * Math.Sin(angleRadian)));
    }

    /// <summary>Sets the pointer's rotation without animation when its transform is available.</summary>
    /// <param name="angleValue">The angle to set, in degrees.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void MovePointer(double angleValue) => TurnPointer(_state.Pointer!, angleValue);

    /// <summary>Updates the range light based on the current reading when pointer animation ends.</summary>
    /// <param name="sender">The source of the animation completion event.</param>
    /// <param name="e">The completion event data.</param>
    private void Sb_Completed(object? sender, EventArgs e)
    {
        var optimal = GaugeGeometry.GetOptimalRange(MinValue, MaxValue, OptimalRangeStartValue, OptimalRangeEndValue);
        var color = GaugeGeometry.GetRange(Value, optimal) switch
        {
            GaugeRange.Above => AboveOptimalRangeColor,
            GaugeRange.Below => BelowOptimalRangeColor,
            _ => OptimalRangeColor,
        };
        PaintLight(_state.LightIndicator, color);
    }
}
