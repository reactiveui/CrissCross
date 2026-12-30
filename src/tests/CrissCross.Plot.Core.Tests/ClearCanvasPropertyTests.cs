// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ClearCanvas</c>.</summary>
public sealed class ClearCanvasPropertyTests
{
    /// <summary>Checks <c>Render</c> empties the canvas only when the plot asks for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var clearing = new Plot();
            using var keeping = new Plot();
            keeping.RenderManager.ClearCanvasBeforeEachRender = false;
            var untouched = RenderActionChecks.Draw(keeping, scene.Side, null);
            return !RenderActionChecks.Draw(clearing, scene.Side, new ClearCanvas()).AsSpan().SequenceEqual(untouched)
                && RenderActionChecks.Draw(keeping, scene.Side, new ClearCanvas()).AsSpan().SequenceEqual(untouched);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
