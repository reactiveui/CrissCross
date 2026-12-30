// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using CsCheck;
using SkiaSharp;
using Multiplot = CrissCross.Plot.Multiplot;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks <see cref="WpfPlotOperations"/> over generated input.</summary>
public sealed class WpfPlotOperationsPropertyTests
{
    /// <summary>The smallest painted side.</summary>
    private const int SmallestSide = 40;

    /// <summary>The largest painted side.</summary>
    private const int LargestSide = 300;

    /// <summary>The most requests in one case.</summary>
    private const int MostRequests = 20;

    /// <summary>Checks painting lays the plot out at the size of any canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_UsesTheSizeOfTheCanvas()
    {
        var done = await ChartGen.Holds(
            Gen.Int[SmallestSide, LargestSide].Array[2],
            static sides =>
            {
                using var plot = new PlotModel();
                using var surface = SKSurface.Create(new SKImageInfo(sides[0], sides[1]));
                WpfPlotOperations.Paint(new Multiplot(plot), surface.Canvas);
                return (int)plot.LastRender.FigureRect.Width == sides[0] && (int)plot.LastRender.FigureRect.Height == sides[1];
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks any number of requests made before the dispatcher runs draws once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRedraw_CoalescesAnyNumberOfRequests()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, MostRequests],
            static requests =>
            {
                var count = 0;
                var redraw = WpfPlotOperations.CreateRedraw(Dispatcher.CurrentDispatcher, () => count++);
                for (var i = 0; i < requests; i++)
                {
                    redraw.Request();
                }

                Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.Background);
                return count == 1;
            });

        await Assert.That(done).IsTrue();
    }
}
