// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive.SubplotPreRenderActions;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SharedVerticalLine</c>.</summary>
public sealed class SharedVerticalLinePropertyTests
{
    /// <summary>Checks moving one linked vertical line moves the others to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SharedVerticalLine_MovesTheOthers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 2], Gen.Int[1, AxisAndPanelCases.Maximum], Drawn.Of), static input =>
        {
            var (moved, target) = input;
            using var plot = new Plot();
            var lines = new[] { plot.Add.InteractiveVerticalLine(0), plot.Add.InteractiveVerticalLine(0), plot.Add.InteractiveVerticalLine(0) };
            var shared = new SharedVerticalLine(lines);
            shared.Invoke();
            var still = Array.TrueForAll(lines, static line => Exactly.Same(line.X, 0));
            lines[moved].X = target;
            shared.Invoke();
            return still && Array.TrueForAll(lines, line => Exactly.Same(line.X, target));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
