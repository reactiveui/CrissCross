// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IAxisExtensions</c>.</summary>
public sealed class IAxisExtensionsPropertyTests
{
    /// <summary>Checks an axis reports its range and direction, and collapsing takes away its size and ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToRange_AndCollapse_FollowTheAxis()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new EndsCase(a, b)), static input =>
        {
            using var plot = new Plot();
            var axis = plot.Axes.Bottom;
            axis.Min = input.From;
            axis.Max = input.To;
            var range = axis.ToRange();
            var right = Exactly.Same(range.Value1, input.From) && Exactly.Same(range.Value2, input.To) && range.IsInverted == axis.IsInverted() && axis.IsInverted() == (input.From > input.To);
            axis.RemoveTickGenerator();
            right &= axis.TickGenerator is TickGenerators.EmptyTickGenerator;
            axis.TickGenerator = new TickGenerators.NumericAutomatic();
            axis.Collapse();
            return right && Exactly.Same(axis.MaximumSize, 0) && axis.TickGenerator is TickGenerators.EmptyTickGenerator;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The two ends of an axis.</summary>
    /// <param name="From">The first end.</param>
    /// <param name="To">The second end.</param>
    private readonly record struct EndsCase(int From, int To);
}
