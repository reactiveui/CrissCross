// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PartCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IPlottableGL</c>.</summary>
public sealed class IPlottableGLPropertyTests
{
    /// <summary>Checks a plot tells a graphics card plot when to store, finish and restore its state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GraphicsPlottables_AreToldTheOrder()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, PartCases.Most], static count =>
        {
            using var plot = new Plot();
            var control = MockPlotControl.Create();
            List<string> calls = [];
            _ = plot.Add.Marker(0, 0);
            _ = plot.Add.Plottable(new RecordingGraphics(control, calls));
            for (var index = 0; index < count; index++)
            {
                plot.RenderInMemory(PartCases.Side, PartCases.Side);
            }

            var graphics = (IPlottableGL)plot.PlottableList[^1];
            graphics.GLFinish();
            return ReferenceEquals(graphics.PlotControl, control) && calls.Count >= count * (PartCases.Half + PartCases.Half) && calls[0] == nameof(IPlottableGL.StoreGLState)
                && calls[1] == nameof(IPlottableGL.RestoreGLState);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
