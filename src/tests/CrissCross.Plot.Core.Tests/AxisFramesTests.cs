// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests changing the frame lines of axes.</summary>
public sealed class AxisFramesTests
{
    /// <summary>The width given to the frame lines.</summary>
    private const float Width = 5;

    /// <summary>Verifies every standard axis takes the setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_SetsEveryStandardAxis()
    {
        using var plot = new Plot();
        var first = plot.Axes.AddLeftAxis();
        var second = plot.Axes.AddBottomAxis();

        AxisFrames.Apply([first, second], Width, static (line, width) => line.Width = width);

        using (Assert.Multiple())
        {
            await Assert.That(first.FrameLineStyle.Width).IsEqualTo(Width);
            await Assert.That(second.FrameLineStyle.Width).IsEqualTo(Width);
        }
    }
}
