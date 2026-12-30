// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that hidden things draw nothing and that impossible settings and empty data are refused.</summary>
internal static class GuardCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 100;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 20;

    /// <summary>A value no enumeration here has.</summary>
    internal const int NoSuchValue = 99;

    /// <summary>Backs <see cref="Names"/>.</summary>
    private static readonly string[] _names = Sorted();

    /// <summary>Backs <see cref="Impossible"/>.</summary>
    private static readonly Action<Plot, Paint>[] _impossible = [
        static (plot, paint) =>
        {
            var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[0, 1], [1, 0]]));
            _ = new Panels.ColorBar(heatmap) { Edge = (Edge)NoSuchValue }.GetPanelRect(PixelRect.Zero, 1, 0, paint);
        },
        static (plot, paint) => _ = new Panels.LegendPanel(plot.Legend) { Edge = (Edge)NoSuchValue }.GetPanelRect(PixelRect.Zero, 1, 0, paint),
        static (_, _) => ((ArrowShape)NoSuchValue).CreateShape(),
        static (_, _) => ((MarkerShape)NoSuchValue).CreateMarker(),
        static (_, paint) => new LabelStyle { Text = "x" }.GetRenderLocation(PixelRect.Zero, (Alignment)NoSuchValue, 0, 0, paint),
        static (plot, _) => plot.Save("unused.bin", Side, Side, (ImageFormat)NoSuchValue),
    ];

    /// <summary>Backs <see cref="Empty"/>.</summary>
    private static readonly Action<Plot>[] _empty = [
        static unused => _ = unused.Add.Population([]),
        static _ => new ContourLines().Update((Coordinates3d[])[]),
        static plot =>
        {
            plot.Axes.Bottom.TickGenerator = new TickGenerators.EmptyTickGenerator();
            new TickModifierLabel(plot.Axes.Bottom).UpdateTickLabels();
        },
        static plot =>
        {
            using var surface = Drawing.CreateSurface(Side, Side);
            using RenderPack pack = new(plot, new(0, Side, Side, 0), surface.Canvas);
            pack.CalculateLayout();
            pack.CalculateLayout();
        },
    ];

    /// <summary>Gets the names of everything in the catalogue, in a fixed order.</summary>
    internal static string[] Names => [.. _names];

    /// <summary>Gets the things that look at their own visibility when asked to draw.</summary>
    internal static HashSet<Type> HidesItself { get; } = [
        typeof(Annotation), typeof(Crosshair), typeof(Ellipse), typeof(ImageMarker), typeof(ImageRect), typeof(VectorField), typeof(VerticalLine),
        typeof(Plottables.Interactive.InteractiveHorizontalLine), typeof(Plottables.Interactive.InteractiveHorizontalLineSegment),
        typeof(Plottables.Interactive.InteractiveHorizontalSpan), typeof(Plottables.Interactive.InteractiveLineSegment),
        typeof(Plottables.Interactive.InteractiveMarker), typeof(Plottables.Interactive.InteractiveRectangle),
        typeof(Plottables.Interactive.InteractiveTrendLine), typeof(Plottables.Interactive.InteractiveVerticalLine),
        typeof(Plottables.Interactive.InteractiveVerticalLineSegment), typeof(Plottables.Interactive.InteractiveVerticalSpan),
    ];

    /// <summary>Gets makes each request with a setting that does not exist.</summary>
    internal static Action<Plot, Paint>[] Impossible => [.. _impossible];

    /// <summary>Gets makes each request for something from no data, or a second time when once is all there is.</summary>
    internal static Action<Plot>[] Empty => [.. _empty];

    /// <summary>Gets the names in the catalogue in a fixed order.</summary>
    /// <returns>The names.</returns>
    internal static string[] Sorted()
    {
        string[] names = [.. PlottableCatalogue.GetNames()];
        Array.Sort(names, StringComparer.Ordinal);
        return names;
    }

    /// <summary>Calls the obsolete line drawing method, which can only be named at run time without a warning.</summary>
    /// <param name="style">The style.</param>
    /// <param name="pack">The drawing.</param>
    /// <param name="line">The line.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void RenderLine(LineStyle style, RenderPack pack, PixelLine line) =>
        style.Render(pack.Canvas, line, pack.Paint);

    /// <summary>Gets whether drawing leaves any mark on a clear canvas.</summary>
    /// <param name="plot">A plot that has been drawn once.</param>
    /// <param name="draw">What to draw.</param>
    /// <returns>Whether any pixel was painted.</returns>
    internal static bool Paints(Plot plot, Action<RenderPack> draw)
    {
        using SKBitmap bitmap = new(Side, Side);
        bitmap.Erase(SKColors.Transparent);
        using (SKCanvas canvas = new(bitmap))
        {
            using RenderPack pack = new(plot, new(0, Side, Side, 0), canvas);
            pack.CalculateLayout();
            draw(pack);
        }

        foreach (var value in bitmap.GetPixelSpan())
        {
            if (value != 0)
            {
                return true;
            }
        }

        return false;
    }
}
