// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PartCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StoreGLState</c>.</summary>
public sealed class StoreGLStatePropertyTests
{
    /// <summary>The most plottables.</summary>
    private const int Maximum = 6;

    /// <summary>Checks the plottable picked is the first one that draws with OpenGL.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstGL_IsTheFirstOfThem()
    {
        var checks = PropertyCheck.Holds(Gen.Bool.Array[0, Maximum], static isGraphics =>
        {
            using var plot = new Plot();
            var marker = plot.Add.Marker(0, 0);
            List<IPlottable> plottables = [];
            IPlottable? expected = null;
            foreach (var graphics in isGraphics)
            {
                IPlottable added = graphics ? new StoreGLStateTests.GLStandIn() : marker;
                plottables.Add(added);
                expected ??= graphics ? added : null;
            }

            return ReferenceEquals(StoreGLState.FirstGL(plottables), expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>Render</c> asks the first graphics card item to store its state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            List<string> first = [];
            List<string> second = [];
            _ = plot.Add.Marker(scene.Amount, scene.Amount);
            plot.PlottableList.Add(new RecordingGraphics(null!, first));
            plot.PlottableList.Add(new RecordingGraphics(null!, second));
            for (var run = 0; run < scene.Amount; run++)
            {
                _ = RenderActionChecks.Draw(plot, scene.Side, new StoreGLState());
            }

            return first.Count == scene.Amount && first.TrueForAll(static name => name == "StoreGLState") && second.Count == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
