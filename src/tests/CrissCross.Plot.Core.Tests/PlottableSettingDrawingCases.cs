// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that settings which only matter when something is drawn change the drawing the way they say.</summary>
internal static class PlottableSettingDrawingCases
{
    /// <summary>The pixels an edge may be out by.</summary>
    internal const int Rounding = 2;

    /// <summary>The width of measured lines.</summary>
    internal const int Thick = 4;

    /// <summary>The furthest a part is placed from the middle, in units.</summary>
    internal const int Span = 7;

    /// <summary>A quarter turn in degrees.</summary>
    internal const int QuarterTurn = 90;

    /// <summary>A full turn in degrees.</summary>
    internal const int FullTurn = 360;

    /// <summary>The radius of a radial gauge drawn in a view reaching two units, in pixels.</summary>
    internal const int GaugeRadius = 50;

    /// <summary>The reach of the view a radial gauge is drawn in, in units.</summary>
    internal const int GaugeReach = 2;

    /// <summary>The number of tenths in one.</summary>
    internal const double Tenth = 10;

    /// <summary>The largest error of a calculated point.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>The size of a label large enough to be found.</summary>
    internal const int LargeText = 30;

    /// <summary>The number of points of a streamer.</summary>
    internal const int Streamed = 11;

    /// <summary>The angle past an end of an arc that a round cap still covers.</summary>
    internal const int Beyond = 10;

    /// <summary>A share of a gauge width too small for large text.</summary>
    internal const double SmallFont = 0.5;

    /// <summary>A larger share of a gauge width.</summary>
    internal const double LargeFont = 0.9;

    /// <summary>The color looked for.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>A second color.</summary>
    internal static readonly Color Other = new(0, 255, 0);

    /// <summary>Measures the filled body of a tooltip.</summary>
    /// <param name="padding">The padding.</param>
    /// <param name="tail">The tail width share.</param>
    /// <param name="drop">How far the tip is below the label, in units.</param>
    /// <returns>The size of the body and the number of legend entries.</returns>
    internal static Drawn<int, int, int> Body(float padding, double tail, int drop)
    {
        using var plot = Picture.Blank();
        var tip = plot.Add.Tooltip(new(0, -drop), "MM", new(0, 0));
        tip.Padding = padding;
        tip.TailWidthPercentage = tail;
        tip.FillColor = Ink;
        tip.LineWidth = 0;
        tip.LineColor = Ink;
        var ink = Picture.Of(plot).Find(Ink);
        LegendItem[] listed = [.. tip.LegendItems];
        return new(ink.Third - ink.Second, ink.Fifth - ink.Fourth, listed.Length);
    }

    /// <summary>Counts the filled pixels of a tooltip with a long tail.</summary>
    /// <param name="share">The tail width share.</param>
    /// <returns>The count.</returns>
    internal static int Tail(double share)
    {
        using var plot = Picture.Blank();
        var tip = plot.Add.Tooltip(new(0, -Span), "MM", new(0, Span));
        tip.TailWidthPercentage = share;
        tip.FillColor = Ink;
        tip.LineWidth = 0;
        tip.LineColor = Ink;
        return Picture.Of(plot).Find(Ink).First;
    }

    /// <summary>Adds a gauge of one level covering a quarter turn, in a view five times closer.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="start">The starting angle.</param>
    /// <returns>The gauge.</returns>
    internal static RadialGaugePlot Gauge(Plot plot, int start)
    {
        var gauge = plot.Add.RadialGaugePlot([1.0]);
        gauge.Colors = [Ink];
        gauge.GaugeMode = RadialGaugeMode.Sequential;
        gauge.Clockwise = true;
        gauge.MaximumAngle = QuarterTurn;
        gauge.StartingAngle = start;
        gauge.ShowLevels = false;
        plot.Axes.SetLimits(-GaugeReach, GaugeReach, -GaugeReach, GaugeReach);
        return gauge;
    }

    /// <summary>Gets the pixel on the arc of the gauge at an angle, measured clockwise on the screen.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="degrees">The angle.</param>
    /// <returns>The pixel.</returns>
    internal static SKColor At(Picture picture, int degrees)
    {
        var angle = Angle.FromDegrees(degrees).Radians;
        const int Center = Picture.Side / Rounding;
        return picture.At(Center + (int)Math.Round(GaugeRadius * Math.Cos(angle)), Center + (int)Math.Round(GaugeRadius * Math.Sin(angle)));
    }

    /// <summary>Counts the pixels of the level written on a gauge.</summary>
    /// <param name="start">The starting angle.</param>
    /// <param name="shown">Whether levels are written.</param>
    /// <param name="size">The font size share.</param>
    /// <param name="format">The number format.</param>
    /// <returns>The count.</returns>
    internal static int Written(int start, bool shown, double size, string format)
    {
        using var plot = Picture.Blank();
        var gauge = Gauge(plot, start);
        gauge.ShowLevels = shown;
        gauge.FontSizeFraction = size;
        gauge.LevelTextFormat = format;
        gauge.Font.Color = Other;
        return Picture.Of(plot).Find(Other).First;
    }

    /// <summary>Finds the middle of the label of one phasor along the horizontal axis.</summary>
    /// <param name="radius">The length of the phasor.</param>
    /// <param name="fraction">The padding share.</param>
    /// <param name="arc">The padding arc.</param>
    /// <returns>The middle of the label, in pixels.</returns>
    internal static Drawn<double, double> Label(int radius, double fraction, double arc)
    {
        using var plot = Picture.Blank();
        var phasor = plot.Add.Phasor([new(radius, Angle.FromDegrees(0))]);
        phasor.Labels.Add("H");
        phasor.LabelStyle.ForeColor = Other;
        phasor.LabelStyle.FontSize = LargeText;
        phasor.LabelStyle.Bold = true;
        phasor.PaddingFraction = fraction;
        phasor.PaddingArc = arc;
        var ink = Picture.Of(plot).Find(Other);
        return new((ink.Second + ink.Third) / (double)Rounding, (ink.Fourth + ink.Fifth) / (double)Rounding);
    }

    /// <summary>Gets whether a picture holds a color between the two of the stretched image.</summary>
    /// <param name="picture">The picture.</param>
    /// <returns>Whether any pixel is a blend.</returns>
    internal static bool Blends(Picture picture)
    {
        for (var column = 0; column < Picture.Side; column++)
        {
            var pixel = picture.At(column, Picture.Side / Rounding);
            if (pixel.Red == pixel.Blue && pixel.Red + pixel.Green == byte.MaxValue && pixel.Red is not (0 or byte.MaxValue))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds the top of the horizontal label of a scale bar.</summary>
    /// <param name="padding">The label padding above it.</param>
    /// <returns>The row.</returns>
    internal static int Caption(float padding)
    {
        using var plot = Picture.Blank();
        var bar = plot.Add.ScaleBar(1, 1);
        bar.EdgePadding = new(Picture.Margin + Picture.Margin);
        bar.XLabel = "H";
        bar.XLabelStyle.ForeColor = Other;
        bar.XLabelStyle.FontSize = LargeText;
        bar.LabelPadding = new(0, 0, 0, padding);
        return Picture.Of(plot).Find(Other).Fourth;
    }

    /// <summary>Counts the pixels of a short signal with a marker limit.</summary>
    /// <param name="maximum">The limit.</param>
    /// <returns>The count.</returns>
    internal static int Marked(float maximum)
    {
        using var plot = Picture.Blank();
        var signal = plot.Add.Signal([0.0, 0.0, 0.0], Span / (double)Rounding);
        signal.Color = Ink;
        signal.MaximumMarkerSize = maximum;
        _ = Picture.Of(plot);
        return Picture.Of(plot).Find(Ink).First;
    }

    /// <summary>A render strategy that counts its calls.</summary>
    internal sealed class Counting : Heatmap.IRenderStrategy
    {
        /// <summary>Gets the number of calls.</summary>
        public int Calls { get; private set; }

        /// <summary>Gets the map of the latest call.</summary>
        public Heatmap? Last { get; private set; }

        /// <inheritdoc/>
        public void Render(RenderPack rp, Heatmap hm)
        {
            Calls++;
            Last = hm;
        }
    }
}
