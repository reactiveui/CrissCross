// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MultiplotSharedAxisManager</c>.</summary>
public sealed partial class MultiplotSharedAxisManagerPropertyTests
{
    /// <summary>Checks the linked plots take the range of the one that changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShareXAndInvoke_CopyTheChangedRange()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Whole, Gen.Int[1, Reach], Gen.Bool, static (a, b, c) => new ShareCase(a, b, c)), static input =>
        {
            using var first = new Plot();
            using var second = new Plot();
            var manager = new MultiplotSharedAxisManager();
            manager.ShareX([first, second]);
            _ = first.GetImage(PictureSide, PictureSide);
            _ = second.GetImage(PictureSide, PictureSide);
            var kept = first.Axes.GetLimits();
            (input.SecondChanged ? second : first).Axes.SetLimitsX(input.Left, input.Left + input.Width);
            manager.Invoke();
            var one = first.Axes.GetLimits();
            var two = second.Axes.GetLimits();
            return Exactly.Same(one.Left, input.Left) && Exactly.Same(two.Left, input.Left) && Exactly.Same(one.Right, input.Left + input.Width)
                && Exactly.Same(two.Right, input.Left + input.Width) && Exactly.Same(one.Bottom, kept.Bottom) && Exactly.Same(one.Top, kept.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A range and which plot takes it first.</summary>
    /// <param name="Left">The low end.</param>
    /// <param name="Width">The width.</param>
    /// <param name="SecondChanged">Whether the second plot changed.</param>
    private readonly record struct ShareCase(int Left, int Width, bool SecondChanged);
}
