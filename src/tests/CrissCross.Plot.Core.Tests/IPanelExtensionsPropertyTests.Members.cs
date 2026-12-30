// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IPanelExtensions</c>.</summary>
public sealed class IPanelExtensionsPropertyTests
{
    /// <summary>Checks a panel is horizontal exactly on the top and bottom edges, and its size locks and frees.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHorizontal_AndSizeLocks_FollowTheEdge()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Three], Gen.Int[0, 300], static (a, b) => new PanelCase(a, b)), static input =>
        {
            using var plot = new Plot();
            IPanel[] panels = [plot.Axes.Bottom, plot.Axes.Left, plot.Axes.Top, plot.Axes.Right];
            var panel = panels[input.Side];
            var flat = panel.Edge is Edge.Bottom or Edge.Top;
            var right = panel.IsHorizontal() == flat && panel.IsVertical() != flat;
            panel.LockSize(input.Size);
            right &= Exactly.Same(panel.MinimumSize, input.Size) && Exactly.Same(panel.MaximumSize, input.Size);
            panel.ResetSize();
            return right && Exactly.Same(panel.MinimumSize, 0) && Exactly.Same(panel.MaximumSize, float.MaxValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A side of a plot and a size for its panel.</summary>
    /// <param name="Side">The side.</param>
    /// <param name="Size">The size.</param>
    private readonly record struct PanelCase(int Side, int Size);
}
