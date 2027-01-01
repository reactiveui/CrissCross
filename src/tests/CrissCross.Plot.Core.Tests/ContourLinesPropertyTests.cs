// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using ContourLines = CrissCross.Plot.Plottables.ContourLines;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how contour lines are drawn.</summary>
public sealed partial class ContourLinesPropertyTests
{
    /// <summary>The width and height of the drawing.</summary>
    private const int Size = 120;

    /// <summary>The number of points along each side of the surface.</summary>
    private const int Side = 5;

    /// <summary>The most pixels that rounding changes.</summary>
    private const int RoundedPixels = 3;

    /// <summary>The largest height of the surface.</summary>
    private const int MaximumHeight = 20;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new ContourLines(),
                SettingCheck.Of<ContourLines, LinePattern>(
                    nameof(ContourLines.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern)) > 0).IsTrue();

    /// <summary>
    /// Checks contour lines cover the same pixels as drawing each line on its own. The edges are not smoothed, because the smooth
    /// edges of two lines that meet are drawn once together and twice apart. A pixel on the end of a line can still be rounded away.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Render_MatchesDrawingEachLineOnItsOwn() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MaximumHeight].Array[Side * Side], Gen.Bool, Drawn.Of).Sample(static input =>
        {
            var (heights, colored) = input;
            using var plot = new Plot();
            var contours = plot.Add.ContourLines(CreateSurface(heights));
            contours.Colormap = colored ? new Colormaps.Viridis() : null;
            contours.LineStyle.AntiAlias = false;
            using var actual = Draw(plot, contours, static (contours, pack) => contours.Render(pack));
            using var expected = Draw(plot, contours, static (contours, pack) =>
            {
                foreach (var line in contours.Lines)
                {
                    contours.LineStyle.Color = contours.Colormap?.GetColor((line.Z - contours.MinZ) / (contours.MaxZ - contours.MinZ)) ?? contours.LineStyle.Color;
                    Drawing.DrawPath(pack.Canvas, pack.Paint, contours.Axes.GetPixelPath(line.Path), contours.LineStyle);
                }
            });
            var colors = actual.Pixels;
            var others = expected.Pixels;
            var different = 0;
            for (var index = 0; index < colors.Length; index++)
            {
                different += colors[index] == others[index] ? 0 : 1;
            }

            return different <= RoundedPixels;
        })).ThrowsNothing();

    /// <summary>Checks every contour line has points, whatever the heights of the corners.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLines_AlwaysHavePoints()
    {
        var checks = PropertyCheck.Holds(Gen.Select(AbsentInputCases.Heights, AbsentInputCases.Heights, AbsentInputCases.Heights, AbsentInputCases.Heights, Drawn.Of), static input =>
        {
            var (first, second, third, level) = input;
            TriangulatedIrregularNetwork network = new([new(0, 0, first), new(1, 0, second), new(0, 1, third)]);
            var ok = true;
            foreach (var line in network.GetContourLines([level]))
            {
                ok &= line.Path.Points.Count > 0;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks contour lines follow new points and chosen levels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLines_FollowTheirPoints()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Drawn.Of), static input =>
        {
            var (low, rise) = input;
            var high = low + rise + PlottableMemberCases.Few;
            using var plot = new Plot();
            const int Edge = PlottableMemberCases.Largest;
            var corners = new Coordinates3d[] { new(0, 0, low), new(Edge, 0, high), new(0, Edge, low), new(Edge, Edge, high) };
            var lines = plot.Add.ContourLines(corners, PlottableMemberCases.Few);
            var ranged = PlottableMemberCases.Near(lines.MinZ, low) && PlottableMemberCases.Near(lines.MaxZ, high);
            var chosen = lines.ContourLineLevels is null;
            double[] levels = [low + 1, low + PlottableMemberCases.Two];
            lines.SetContourLineLevels(levels);
            chosen &= lines.ContourLineLevels is { Count: PlottableMemberCases.Two } set && PlottableMemberCases.Near(set[1], low + PlottableMemberCases.Two);
            lines.Colormap = new Colormaps.Viridis();
            lines.LabelStyle.ForeColor = Colors.Red;
            lines.Update(corners);
            var updated = lines.Lines.Count;
            lines.Update(new RectangularGrid<Coordinates3d>([[corners[0], corners[1]], [corners[PlottableMemberCases.Two], corners[PlottableMemberCases.Two + 1]]]));
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            return ranged && chosen && updated > 0 && lines.Colormap is Colormaps.Viridis && lines.LabelStyle.ForeColor == Colors.Red;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Draws something with the layout of a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="contours">The contour lines.</param>
    /// <param name="draw">Draws the contour lines.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Plot plot, ContourLines contours, Action<ContourLines, RenderPack> draw)
    {
        SKBitmap bitmap = new(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        using var pack = new RenderPack(plot, new(0, Size, Size, 0), canvas);
        plot.Axes.SetLimits(0, Side - 1, 0, Side - 1);
        pack.CalculateLayout();
        contours.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect };
        draw(contours, pack);
        return bitmap;
    }

    /// <summary>Places heights on a square grid.</summary>
    /// <param name="heights">The heights.</param>
    /// <returns>The points of the surface.</returns>
    private static Coordinates3d[] CreateSurface(int[] heights)
    {
        var points = new Coordinates3d[heights.Length];
        for (var index = 0; index < points.Length; index++)
        {
            var row = Math.DivRem(index, Side, out var column);
            points[index] = new(column, row, heights[index]);
        }

        return points;
    }
}
