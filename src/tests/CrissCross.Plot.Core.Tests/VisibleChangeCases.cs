// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that each setting which decides how something looks changes the picture.</summary>
internal static class VisibleChangeCases
{
    /// <summary>The smallest width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The wide line or large marker used to make a change easy to see.</summary>
    internal const int Wide = 9;

    /// <summary>A position near the start.</summary>
    internal const int Near = 2;

    /// <summary>A position near the end.</summary>
    internal const int Far = 8;

    /// <summary>A position in the middle.</summary>
    internal const int Middle = 5;

    /// <summary>A quarter turn in degrees.</summary>
    internal const int QuarterTurn = 90;

    /// <summary>A gentle turn in degrees.</summary>
    internal const int Tilt = 30;

    /// <summary>Backs <see cref="SampleValues"/>.</summary>
    private static readonly double[] _sampleValues = [2, 7, 3, 8, 4];

    /// <summary>Backs <see cref="Positions"/>.</summary>
    private static readonly double[] _positions = [1, 2, 3, 4, 5];

    /// <summary>Backs <see cref="Errors"/>.</summary>
    private static readonly double[] _errors = [1, 1, 1, 1, 1];

    /// <summary>Backs <see cref="Rising"/>.</summary>
    private static readonly OHLC[] _rising = [new(Near, Far, 1, Middle, DateTime.FromOADate(1), TimeSpan.FromDays(1))];

    /// <summary>Backs <see cref="Falling"/>.</summary>
    private static readonly OHLC[] _falling = [new(Middle, Far, 1, Near, DateTime.FromOADate(1), TimeSpan.FromDays(1))];

    /// <summary>Backs <see cref="Cases"/>.</summary>
    private static readonly Func<Plot, Action>[] _cases = [
        static plot =>
        {
            var item = plot.Add.Ellipse(Middle, Middle, Far - Middle, 1);
            return () => item.Rotation = Angle.FromDegrees(Tilt);
        },
        static plot =>
        {
            var item = plot.Add.CircleSector(new(Middle, Middle), Near, Angle.FromDegrees(0), Angle.FromDegrees(QuarterTurn));
            return () => item.StartAngle = Angle.FromDegrees(QuarterTurn + Tilt);
        },
        static plot =>
        {
            var item = plot.Add.CircleSector(new(Middle, Middle), Near, Angle.FromDegrees(0), Angle.FromDegrees(QuarterTurn));
            return () => item.SweepAngle = Angle.FromDegrees(QuarterTurn + QuarterTurn);
        },
        static plot =>
        {
            var item = plot.Add.Circle(Middle, Middle, Near);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Center = new(Near, Near);
        },
        static plot =>
        {
            var item = plot.Add.Circle(Middle, Middle, Near);
            item.FillColor = Colors.Red;
            return () =>
            {
                item.InnerRadiusX = 1;
                item.InnerRadiusY = 1;
            };
        },
        static plot =>
        {
            var item = plot.Add.Arrow(Near, Near, Far, Far);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Base = new(Far, Near);
        },
        static plot =>
        {
            var item = plot.Add.Arrow(Near, Near, Far, Far);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Tip = new(Far, Near);
        },
        static plot =>
        {
            var item = plot.Add.Arrow(Near, Near, Far, Far);
            return () => item.ArrowStyle = new() { ArrowheadLength = Wide + Wide, ArrowheadWidth = Wide + Wide };
        },
        static plot =>
        {
            var item = plot.Add.Arrow(Near, Near, Far, Far);
            return () => item.ArrowStyle.LineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Marker(Middle, Middle);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Position = new(Near, Near);
        },
        static plot =>
        {
            var item = plot.Add.Marker(Middle, Middle);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Coordinates = new(Near, Near);
        },
        static plot =>
        {
            var item = plot.Add.ImageMarker(new(Middle, Middle), new(Wide, Wide, Colors.Red));
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Location = new(Near, Near);
        },
        static plot =>
        {
            var item = plot.Add.ImageMarker(new(Middle, Middle), new(Wide, Wide, Colors.Red));
            return () => item.Image = new(Wide + Wide, Wide, Colors.Blue);
        },
        static plot =>
        {
            var item = plot.Add.ImageRect(new(Wide, Wide, Colors.Red), new(Near, Far, Near, Far));
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Rect = new(Near, Middle, Near, Middle);
        },
        static plot =>
        {
            var item = plot.Add.ImageRect(new(Wide, Wide, Colors.Red), new(Near, Far, Near, Far));
            return () => item.Image = new(Wide, Wide, Colors.Blue);
        },
        static plot =>
        {
            var item = plot.Add.Annotation("note");
            return () => item.FractionRect = FractionRect.Row(1, 1 + 1);
        },
        static plot =>
        {
            var item = plot.Add.Crosshair(Middle, Middle);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Position = new(Near, Near);
        },
        static plot =>
        {
            var item = plot.Add.Crosshair(Middle, Middle);
            return () => item.LineWidth = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Crosshair(Middle, Middle);
            return () => item.HorizontalLine.IsVisible = false;
        },
        static plot =>
        {
            var item = plot.Add.Bracket(new(Near, Near), new(Far, Near), "width");
            return () => item.LineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Bracket(new(Near, Near), new(Far, Near), "width");
            return () => item.LabelStyle.FontSize = Wide + Wide + Wide;
        },
        static plot =>
        {
            var item = plot.Add.ScaleBar(1, 1);
            item.XLabel = "across";
            return () => item.XLabelStyle.FontSize = Wide + Wide + Wide;
        },
        static plot =>
        {
            var item = plot.Add.ScaleBar(1, 1);
            item.YLabel = "up";
            return () => item.YLabelStyle.FontSize = Wide + Wide + Wide;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Xs = Errors;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Ys = Errors;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.YErrorPositive = SampleValues;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.YErrorNegative = SampleValues;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.XErrorPositive = Errors;
        },
        static plot =>
        {
            var item = plot.Add.ErrorBar(Positions, SampleValues, Errors);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.XErrorNegative = Errors;
        },
        static plot =>
        {
            var item = plot.Add.Lollipop(SampleValues);
            plot.Axes.SetLimits(0, Far, 0, Far);
            return () => item.Coordinates = [new(1, 1), new(Far, Far)];
        },
        static plot =>
        {
            var item = plot.Add.Candlestick(Rising);
            return () => item.RisingLineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Candlestick(Rising);
            return () => item.RisingFillStyle.Color = Colors.Black;
        },
        static plot =>
        {
            var item = plot.Add.Candlestick(Falling);
            return () => item.FallingLineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Candlestick(Falling);
            return () => item.FallingFillStyle.Color = Colors.Black;
        },
        static plot =>
        {
            var item = plot.Add.OHLC([new(Near, Far, 1, Middle, DateTime.FromOADate(1), TimeSpan.FromDays(1))]);
            return () => item.RisingStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.OHLC([new(Middle, Far, 1, Near, DateTime.FromOADate(1), TimeSpan.FromDays(1))]);
            return () => item.FallingStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.TriangularAxis();
            return () => item.FillStyle.Color = Colors.Red;
        },
        static plot =>
        {
            var item = plot.Add.TriangularAxis();
            return () => item.GridLineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.SmithChartAxis();
            return () => item.RealTicks[1].LineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Phasor([new(Near, Angle.FromDegrees(Tilt))]);
            return () => item.ArrowStyle.LineStyle.Width = Wide;
        },
        static plot =>
        {
            var item = plot.Add.Phasor([new(Near, Angle.FromDegrees(Tilt))]);
            return () => item.ArrowShape = new ArrowShapes.Chevron();
        },
        static plot =>
        {
            var item = plot.Add.Pie(SampleValues);
            return () => item.Rotation = Angle.FromDegrees(Tilt);
        },
        static plot =>
        {
            var item = plot.Add.Coxcomb(SampleValues);
            return () => item.StarAxis = new StarAxes.PolygonalStarAxis();
        },
        static plot =>
        {
            var item = plot.Add.Function(Math.Sin);
            return () => item.LinePattern = LinePattern.Dotted;
        },
    ];

    /// <summary>Gets the values of the sample data.</summary>
    internal static double[] SampleValues => [.. _sampleValues];

    /// <summary>Gets the positions of the sample data.</summary>
    internal static double[] Positions => [.. _positions];

    /// <summary>Gets errors of the sample data.</summary>
    internal static double[] Errors => [.. _errors];

    /// <summary>Gets a day that closed above its open.</summary>
    internal static OHLC[] Rising => [.. _rising];

    /// <summary>Gets a day that closed below its open.</summary>
    internal static OHLC[] Falling => [.. _falling];

    /// <summary>Gets each case: how to set something up, and the change that must show.</summary>
    internal static Func<Plot, Action>[] Cases => [.. _cases];

    /// <summary>Draws a case before and after its change.</summary>
    /// <param name="which">The case.</param>
    /// <param name="size">The width and height.</param>
    /// <returns>Whether the pictures differ.</returns>
    internal static bool Shows(int which, int size)
    {
        using var plot = new Plot();
        var change = Cases[which](plot);
        var before = plot.GetImage(size, size).GetImageBytes();
        change();
        return !plot.GetImage(size, size).GetImageBytes().AsSpan().SequenceEqual(before);
    }
}
