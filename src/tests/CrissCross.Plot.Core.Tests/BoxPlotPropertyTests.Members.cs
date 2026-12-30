// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BoxPlot</c>.</summary>
public sealed partial class BoxPlotPropertyTests
{
    /// <summary>Checks boxes are held in the order added, the limits hold them all, and clearing leaves none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddBoxAddBoxesAndClearBoxes_KeepTheListAndLimits()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Reach, Reach].Array[1, Six], static input =>
        {
            var plot = new BoxPlot();
            var boxes = Array.ConvertAll(input, static v => new Box { Position = v, BoxMin = v, BoxMiddle = v + 1, BoxMax = v + Two });
            plot.AddBox(boxes[0]);
            plot.AddBoxes(boxes.AsSpan(1).ToArray());
            var limits = plot.GetAxisLimits();
            var right = plot.Boxes.Count == boxes.Length;
            for (var i = 0; right && i < boxes.Length; i++)
            {
                right = ReferenceEquals(plot.Boxes[i], boxes[i]) && limits.Bottom <= input[i] && limits.Top >= input[i] + Two && limits.Left < input[i] && limits.Right > input[i];
            }

            plot.ClearBoxes();
            return right && plot.Boxes.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
