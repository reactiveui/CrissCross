// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ApplyAxisRulesBeforeLayout</c>.</summary>
public sealed class ApplyAxisRulesBeforeLayoutPropertyTests
{
    /// <summary>Checks <c>Render</c> applies every rule, telling it the layout is still to come.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            List<bool> calls = [];
            for (var rule = 0; rule < scene.Amount; rule++)
            {
                plot.Axes.Rules.Add(new RecordingAxisRule(calls));
            }

            _ = RenderActionChecks.Draw(plot, scene.Side, new ApplyAxisRulesBeforeLayout());
            return calls.Count == scene.Amount && calls.TrueForAll(static before => before);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
