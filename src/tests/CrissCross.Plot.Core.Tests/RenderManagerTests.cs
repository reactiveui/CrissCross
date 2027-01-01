// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Rendering;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableDrawingCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of how often <see cref="RenderManager"/> draws a plot.</summary>
public sealed class RenderManagerTests
{
    /// <summary>How far a view is moved.</summary>
    private const double Step = 0.5;

    /// <summary>
    /// Checks a view that was moved is drawn in one pass, and that pass gives the picture a second one gives, for every kind of
    /// item a plot can hold. A triangular axis adds a rule, so it is drawn again, and the benchmark shows a new time in each picture.
    /// </summary>
    /// <param name="name">The name of the item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(PlottableDrawingCases), nameof(GetNames))]
    [Cultures("en-US")]
    public async Task Render_MovedView_IsDrawnOnce(string name)
    {
        foreach (var add in PlottableCatalogue.Items[name])
        {
            using var plot = new Plot();
            if (add(plot) is IManagesAxisLimits manager)
            {
                manager.ManageAxisLimits = false;
            }

            plot.Axes.SetLimits(Start, End, Start, End);
            _ = Draw(plot);
            plot.Axes.SetLimits(Start + Step, End + Step, Start - Step, End - Step);
            var passes = plot.RenderManager.RenderCount;

            var moved = Draw(plot);
            var needed = plot.RenderManager.RenderCount - passes;
            var again = Draw(plot);

            await Assert.That(needed == 1).IsEqualTo(plot.Axes.Rules.Count == 0);
            await Assert.That(moved.AsSpan().SequenceEqual(again) || name == nameof(Benchmark)).IsTrue();
        }
    }

    /// <summary>Checks a rule gets another pass, because it can look at what was drawn last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithARule_IsDrawnAgain()
    {
        using var plot = new Plot();
        plot.Axes.Rules.Add(new AxisRules.SnapToTicksX(plot.Axes.Bottom));
        plot.Axes.SetLimits(Start, End, Start, End);
        _ = Draw(plot);
        plot.Axes.SetLimits(Start + Step, End + Step, Start, End);
        var passes = plot.RenderManager.RenderCount;
        _ = Draw(plot);

        await Assert.That(plot.RenderManager.RenderCount - passes).IsGreaterThan(1);
    }

    /// <summary>Checks a handler that moves the view gets it drawn again where it ends up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_HandlerMovesTheView_DrawsWhereItEndsUp()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(Start, End, Start, End);
        _ = Draw(plot);
        plot.RenderManager.AxisLimitsChanged = (_, _) => plot.Axes.SetLimitsX(Start, End + Step + Step);
        plot.Axes.SetLimitsX(Start, End + Step);
        _ = Draw(plot);

        await Assert.That(plot.LastRender.AxisLimits.Right).IsEqualTo(End + Step + Step);
    }

    /// <summary>Draws a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The colors of the picture.</returns>
    private static SKColor[] Draw(Plot plot)
    {
        using SKBitmap bitmap = new(Width, Height);
        using (SKCanvas canvas = new(bitmap))
        {
            plot.Render(canvas, new(0, Width, Height, 0));
        }

        return bitmap.Pixels;
    }
}
