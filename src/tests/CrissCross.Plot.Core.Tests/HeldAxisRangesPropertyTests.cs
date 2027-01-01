// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the axis ranges held while a plot is drawn.</summary>
public sealed class HeldAxisRangesPropertyTests
{
    /// <summary>The furthest an axis starts from nought.</summary>
    private const int Reach = 100;

    /// <summary>The most axes added.</summary>
    private const int MostAxes = 3;

    /// <summary>Checks the ranges stay current until one axis moves, is added or is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreCurrent_UntilSomethingChanges()
    {
        var inputs = Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[1, Reach], Gen.Int[0, MostAxes], Gen.Bool, Drawn.Of);
        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (start, length, added, horizontal) = input;
            using var plot = new Plot();
            for (var index = 0; index < added; index++)
            {
                _ = plot.Axes.AddLeftAxis();
            }

            plot.Axes.SetLimits(start, start + length, start, start + length);
            using var held = HeldAxisRanges.Of(plot.Axes);
            var same = HeldAxisRanges.AreCurrent(in held, plot.Axes);

            IAxis moved = horizontal ? plot.Axes.Bottom : plot.Axes.Left;
            var range = moved.Range;
            moved.Range = new(start, start + length + 1);
            var afterMove = HeldAxisRanges.AreCurrent(in held, plot.Axes);
            moved.Range = range;
            var movedBack = HeldAxisRanges.AreCurrent(in held, plot.Axes);
            var another = plot.Axes.AddRightAxis();
            var afterAdd = HeldAxisRanges.AreCurrent(in held, plot.Axes);
            plot.Axes.Remove(another);

            return same && !afterMove && movedBack && !afterAdd && HeldAxisRanges.AreCurrent(in held, plot.Axes)
                && held.Count == plot.Axes.XAxes.Count + plot.Axes.YAxes.Count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
