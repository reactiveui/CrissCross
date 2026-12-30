// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where the shared parts of axes paint.</summary>
internal static class AxisDrawingChecks
{
    /// <summary>The side of the figure.</summary>
    private const int Side = 120;

    /// <summary>The smallest panel side.</summary>
    private const int Smallest = 20;

    /// <summary>How far from a line its pixels can be.</summary>
    private const int Blur = 1;

    /// <summary>Gets an edge and the place and size of a panel inside the figure.</summary>
    internal static Gen<Panel> Panels { get; } = Gen.Select(
        Gen.Int[0, (int)Edge.Top],
        Gen.Int[Smallest, Smallest + Smallest],
        Gen.Int[Smallest, Smallest + Smallest],
        Gen.Int[Smallest, Smallest + Smallest],
        static (edge, left, top, size) => new Panel((Edge)edge, new(left, left + size, top + size, top)));

    /// <summary>Draws on a clear figure and gathers the painted points.</summary>
    /// <param name="draw">Draws with a render pack.</param>
    /// <returns>The painted points.</returns>
    internal static List<Pixel> Painted(Action<RenderPack> draw)
    {
        using var plot = new Plot();
        using SKBitmap bitmap = new(Side, Side);
        using SKCanvas canvas = new(bitmap);
        canvas.Clear(SKColors.Transparent);
        using (RenderPack pack = new(plot, new(0, Side, Side, 0), canvas))
        {
            draw(pack);
        }

        List<Pixel> painted = [];
        for (var x = 0; x < Side; x++)
        {
            for (var y = 0; y < Side; y++)
            {
                if (bitmap.GetPixel(x, y).Alpha != 0)
                {
                    painted.Add(new(x, y));
                }
            }
        }

        return painted;
    }

    /// <summary>Checks a frame is painted along the side of the panel that faces the data.</summary>
    /// <param name="panel">The edge and place.</param>
    /// <param name="draw">Draws the frame.</param>
    /// <returns>Whether it is.</returns>
    internal static bool FrameRunsAlong(Panel panel, Action<RenderPack, PixelRect, Edge, LineStyle> draw)
    {
        LineStyle style = new() { Width = 1, Color = Colors.Black, AntiAlias = false };
        var painted = Painted(pack => draw(pack, panel.Area, panel.Edge, style));
        var vertical = panel.Edge is Edge.Left or Edge.Right;
        var side = InnerSide(panel);
        foreach (var point in painted)
        {
            var seen = vertical ? point : Swapped(point);
            var across = seen.X;
            var along = seen.Y;
            var from = vertical ? panel.Area.Top : panel.Area.Left;
            var to = vertical ? panel.Area.Bottom : panel.Area.Right;
            if (Math.Abs(across - side) > Blur || along < from - Blur || along > to + Blur)
            {
                return false;
            }
        }

        return painted.Count >= panel.Area.Width - Blur;
    }

    /// <summary>Checks a tick mark is painted out from the panel's inner side at its position, as long as its style says.</summary>
    /// <param name="panel">The edge and place.</param>
    /// <param name="draw">Draws the ticks.</param>
    /// <returns>Whether it is.</returns>
    internal static bool TickStandsAtItsPosition(Panel panel, Action<RenderPack, LabelStyle, PixelRect, IEnumerable<Tick>, IAxis, TickMarkStyle, TickMarkStyle> draw)
    {
        using var plot = new Plot();
        var vertical = panel.Edge is Edge.Left or Edge.Right;
        IAxis axis = panel.Edge switch
        {
            Edge.Left => new LeftAxis(),
            Edge.Right => new RightAxis(),
            Edge.Bottom => new BottomAxis(),
            _ => new TopAxis(),
        };
        axis.Min = 0;
        axis.Max = 1;
        var major = AxisDefaults.CreateMajorTickStyle();
        var minor = AxisDefaults.CreateMinorTickStyle();
        const double Middle = 1.0 / (1 + 1);
        var painted = Painted(pack => draw(pack, new() { IsVisible = false }, panel.Area, [Tick.Major(Middle, "a")], axis, major, minor));
        var side = InnerSide(panel);
        var outward = panel.Edge is Edge.Left or Edge.Top ? -1 : 1;
        var along = axis.GetPixel(Middle, panel.Area);
        foreach (var point in painted)
        {
            var seen = vertical ? point : Swapped(point);
            var across = seen.X;
            var place = seen.Y;
            var reach = (across - side) * outward;
            if (reach < -Blur || reach > major.Length + Blur || Math.Abs(place - along) > Blur)
            {
                return false;
            }
        }

        return painted.Count >= major.Length - Blur;
    }

    /// <summary>Exchanges the two coordinates of a point.</summary>
    /// <param name="point">The point.</param>
    /// <returns>The point turned over.</returns>
    private static Pixel Swapped(Pixel point) => new(point.Y, point.X);

    /// <summary>Gets the position of the side of a panel that faces the data.</summary>
    /// <param name="panel">The edge and place.</param>
    /// <returns>The position across the side.</returns>
    private static float InnerSide(Panel panel) => panel.Edge switch
    {
        Edge.Left => panel.Area.Right,
        Edge.Right => panel.Area.Left,
        Edge.Bottom => panel.Area.Top,
        _ => panel.Area.Bottom,
    };

    /// <summary>An edge and the place of its panel.</summary>
    /// <param name="Edge">The edge.</param>
    /// <param name="Area">The place.</param>
    internal readonly record struct Panel(Edge Edge, PixelRect Area);
}
