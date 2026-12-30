// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests keeping the units of a plot square.</summary>
public sealed class SquareAxisRulesTests
{
    /// <summary>Verifies the rule is added once however often it is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_Twice_KeepsOneRule()
    {
        using var plot = new Plot();
        Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };

        SquareAxisRules.Add(plot, axes);
        SquareAxisRules.Add(plot, axes);

        await Assert.That(plot.Axes.Rules.FindAll(static rule => rule is SquareZoomOut).Count).IsEqualTo(1);
    }

    /// <summary>Verifies an absent plot or axes are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AbsentArguments_Throw()
    {
        using var plot = new Plot();
        var target = plot;

        using (Assert.Multiple())
        {
            await Assert.That(static () => SquareAxisRules.Add(null!, new Axes())).Throws<ArgumentNullException>();
            await Assert.That(() => SquareAxisRules.Add(target, null!)).Throws<ArgumentNullException>();
        }
    }
}
