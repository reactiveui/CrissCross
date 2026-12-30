// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisPanels.Experimental;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the parts around the data: axes, panels, the color bar, the title and the grid.</summary>
internal static class AxisPanelCases
{
    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 100;

    /// <summary>The largest number of pixels.</summary>
    internal const int Wide = 40;

    /// <summary>The number of kinds of axis.</summary>
    internal const int Kinds = 8;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-2;

    /// <summary>Makes an axis of a kind; the last two mirror another.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The axis.</returns>
    internal static IStandardAxis Make(int kind) => kind switch
    {
        0 => new LeftAxis(),
        1 => new RightAxis(),
        Two => new BottomAxis(),
        Two + 1 => new TopAxis(),
        Two + Two => new DateTimeXAxis(),
        Two + Two + 1 => new LeftAxisWithSubtitle(),
        Kinds - Two => new MirroredXAxis(new BottomAxis(), Edge.Top),
        _ => new MirroredYAxis(new LeftAxis(), Edge.Right),
    };

    /// <summary>Checks a mirrored axis shows the range of the axis it mirrors, on its own side.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="axis">An axis of the kind.</param>
    /// <param name="low">The start of the range.</param>
    /// <param name="span">The size of the range.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Mirrors(Plot plot, int kind, IStandardAxis axis, int low, int span)
    {
        var horizontal = kind == Kinds - Two;
        IAxis source = horizontal ? plot.Axes.Bottom : plot.Axes.Left;
        source.Min = low;
        source.Max = low + span;
        IStandardAxis same = horizontal ? new MirroredXAxis(plot.Axes.Bottom, null) : new MirroredYAxis(plot.Axes.Left, null);
        var opposite = horizontal ? Edge.Top : Edge.Right;
        var shown = horizontal
            ? new MirroredXAxis(plot.Axes.Bottom, opposite).Range.Span
            : new MirroredYAxis(plot.Axes.Left, opposite).Range.Span;
        return Near(same.Range.Value1, low) && Near(same.Range.Value2, low + span) && Near(shown, span)
            && axis.Edge == opposite && same.Edge == source.Edge;
    }

    /// <summary>Checks a distance in coordinates and in pixels turn into each other.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="area">The data area.</param>
    /// <param name="span">The size of the range.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Distances(IStandardAxis axis, PixelRect area, int span)
    {
        if (axis is IXAxis x)
        {
            return Near(x.Width, span) && Near(x.GetPixelDistance(span, area), area.Width)
                && Near(x.GetCoordinateDistance(area.Width, area), span);
        }

        var y = (IYAxis)axis;
        return Near(y.Height, span) && Near(y.GetPixelDistance(span, area), area.Height)
            && Near(y.GetCoordinateDistance(area.Height, area), span);
    }

    /// <summary>Checks an axis takes the room it measures and draws its ticks there.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="area">The data area.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Draws(Plot plot, IStandardAxis axis, PixelRect area)
    {
        using var paint = Paint.NewDisposablePaint();
        float size;
        PixelRect panel;
        int ticks;
        if (axis is IXAxis x)
        {
            x.RegenerateTicks(new(area.Width), paint);
            size = x.Measure(paint);
            panel = x.GetPanelRect(area, size, 0, paint);
            ticks = x.TickGenerator.Ticks.Length;
        }
        else
        {
            var y = (IYAxis)axis;
            y.RegenerateTicks(new(area.Height), paint);
            size = y.Measure(paint);
            panel = y.GetPanelRect(area, size, 0, paint);
            ticks = y.TickGenerator.Ticks.Length;
        }

        using SKBitmap bitmap = new(Size, Size);
        using SKCanvas canvas = new(bitmap);
        PixelRect figure = new(0, Size, Size, 0);
        using var pack = new RenderPack(plot, figure, canvas);
        pack.CalculateLayout();
        RenderAxis(pack, axis, size);
        var thickness = axis.Edge is Edge.Left or Edge.Right ? panel.Width : panel.Height;

        // A date axis narrower than its spacing between dates has none to show.
        return size > 0 && (ticks > 0 || axis is DateTimeXAxis) && Near(thickness, size) && Painted(bitmap);
    }

    /// <summary>Checks a panel's room is on its side of the data and as thick as it asked.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="size">The thickness.</param>
    /// <param name="paint">The paint.</param>
    /// <returns>Whether it is.</returns>
    internal static bool Room(IPanel panel, float size, Paint paint)
    {
        PixelRect data = new(Size, Size + Size, Size + Size, Size);
        var rect = panel.GetPanelRect(data, size, 0, paint);
        return panel.Edge switch
        {
            Edge.Left => Near(rect.Right, data.Left) && Near(rect.Width, size),
            Edge.Right => Near(rect.Left, data.Right) && Near(rect.Width, size),
            Edge.Top => Near(rect.Bottom, data.Top) && Near(rect.Height, size),
            _ => Near(rect.Top, data.Bottom) && Near(rect.Height, size),
        };
    }

    /// <summary>Checks the layout keeps a panel within its smallest and largest sizes.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="panel">The panel.</param>
    /// <param name="minimum">The smallest size.</param>
    /// <param name="maximum">The largest size.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Laid(Plot plot, IPanel panel, float minimum, float maximum)
    {
        panel.MinimumSize = minimum;
        panel.MaximumSize = maximum;
        if (Array.IndexOf(plot.Axes.GetPanels(), panel) < 0)
        {
            plot.Axes.AddPanel(panel);
        }

        _ = plot.GetImage(Size + Size, Size + Size);
        var size = plot.RenderManager.LastRender.Layout.PanelSizes[panel];
        return size >= minimum && size <= maximum;
    }

    /// <summary>Draws a panel on an empty canvas after laying the plot out.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="panel">The panel.</param>
    /// <param name="size">The thickness.</param>
    /// <returns>Whether anything was drawn.</returns>
    internal static bool Renders(Plot plot, IPanel panel, float size)
    {
        using SKBitmap bitmap = new(Size, Size);
        using SKCanvas canvas = new(bitmap);
        PixelRect figure = new(0, Size, Size, 0);
        using var pack = new RenderPack(plot, figure, canvas);
        pack.CalculateLayout();
        panel.Render(pack, size, 0);
        return Painted(bitmap);
    }

    /// <summary>Checks anything was drawn on a bitmap.</summary>
    /// <param name="bitmap">The bitmap.</param>
    /// <returns>Whether it was.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Painted(SKBitmap bitmap) => bitmap.GetPixelSpan().ContainsAnyExcept((byte)0);

    /// <summary>Draws an axis of either direction.</summary>
    /// <param name="pack">The render pack.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="size">The thickness.</param>
    internal static void RenderAxis(RenderPack pack, IStandardAxis axis, float size)
    {
        if (axis is IXAxis across)
        {
            across.Render(pack, size, 0);
            return;
        }

        ((IYAxis)axis).Render(pack, size, 0);
    }

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>A horizontal axis that adds nothing of its own.</summary>
    internal sealed class PlainAxis : XAxisBase
    {
        /// <inheritdoc/>
        public override Edge Edge => Edge.Bottom;
    }
}
