// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks plots that share an axis follow each other.</summary>
public sealed partial class MultiplotSharedAxisManagerPropertyTests
{
    /// <summary>The largest limit.</summary>
    private const int Maximum = 100;

    /// <summary>Checks linking any number of plots keeps them in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_KeepsTheOrder()
    {
        const int Most = 4;
        var checks = PropertyCheck.Holds(Gen.Int[0, Most], static count =>
        {
            var plots = new Plot[count];
            for (var i = 0; i < count; i++)
            {
                plots[i] = new();
            }

            var isSame = MultiplotSharedAxisManager.Link(plots).AsSpan().SequenceEqual(plots);
            foreach (var plot in plots)
            {
                plot.Dispose();
            }

            return isSame;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a change to the vertical limits of one plot reaches the other, and leaves the horizontal ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShareY_CopiesTheVerticalLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Int[1, Maximum], Gen.Bool, Drawn.Of), static input =>
        {
            var (low, span, firstMoves) = input;
            using var first = new Plot();
            using var second = new Plot();
            MultiplotSharedAxisManager manager = new();
            first.RenderInMemory();
            second.RenderInMemory();
            manager.ShareY([first, second]);
            first.RenderInMemory();
            second.RenderInMemory();
            var mover = firstMoves ? first : second;
            var follower = firstMoves ? second : first;
            var across = follower.Axes.GetLimits().HorizontalRange;
            mover.Axes.SetLimitsY(low, low + span);

            manager.UpdateSharedPlotAxisLimits();

            var limits = follower.Axes.GetLimits();
            return Exactly.Same(limits.Bottom, low) && Exactly.Same(limits.Top, low + span) && limits.HorizontalRange == across;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
