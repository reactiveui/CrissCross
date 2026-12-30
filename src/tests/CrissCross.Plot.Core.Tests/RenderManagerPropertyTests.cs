// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderManager</c>.</summary>
public sealed partial class RenderManagerPropertyTests
{
    /// <summary>Checks the render manager counts drawings and raises its events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderManager_CountsAndReports()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 3], Gen.Bool, Drawn.Of), static input =>
        {
            var (times, events) = input;
            using var plot = new Plot();
            var manager = plot.RenderManager;
            var started = 0;
            var finished = 0;
            manager.RenderStarting = (_, _) => started++;
            manager.RenderFinished = (_, _) => finished++;
            manager.PreRenderLock = static (_, _) => { };
            manager.SizeChanged = static (_, _) => { };
            manager.AxisLimitsChanged = static (_, _) => { };
            manager.EnableEvents = events;
            manager.EnableRendering = true;
            manager.ClearCanvasBeforeEachRender = events;
            manager.DisableAxisLimitsChangedEventOnNextRender = true;
            _ = manager.RenderActions.RemoveAll(static x => x is Rendering.RenderActions.RenderBenchmark);
            var removed = true;
            foreach (var action in manager.RenderActions)
            {
                removed &= action is not Rendering.RenderActions.RenderBenchmark;
            }

            using SKBitmap bitmap = new(SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side);
            using SKCanvas canvas = new(bitmap);
            for (var index = 0; index < times; index++)
            {
                manager.Render(canvas, new(0, SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side, 0));
            }

            // A drawing that moves the axes is drawn again, so there can be more passes than requests.
            var passes = manager.RenderCount;
            var counted = passes >= times && !manager.IsRendering && manager.LastRender.Count == passes
                && started == passes && finished == (events ? passes : 0);
            manager.ForgetLastRender();
            return removed && counted && manager.LastRender.Count == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
