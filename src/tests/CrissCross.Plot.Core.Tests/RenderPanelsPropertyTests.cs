// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderPanels</c>.</summary>
public sealed class RenderPanelsPropertyTests
{
    /// <summary>Checks <c>Render</c> draws each panel, so a title shows and an empty one does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var titled = new Plot();
            using var plain = new Plot();
            titled.Axes.Title.Label.Text = new('a', scene.Amount);
            return !RenderActionChecks.Draw(titled, scene.Side, new RenderPanels()).AsSpan().SequenceEqual(RenderActionChecks.Draw(titled, scene.Side, null))
                && !RenderActionChecks.Draw(titled, scene.Side, new RenderPanels()).AsSpan().SequenceEqual(RenderActionChecks.Draw(plain, scene.Side, new RenderPanels()));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
