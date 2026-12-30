// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MatchedDataRect</c>.</summary>
public sealed class MatchedDataRectPropertyTests
{
    /// <summary>Checks the data area is that last drawn by the other plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLayout_UsesTheOtherPlotsDataArea()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Reach, PictureSide], static input =>
        {
            using var reference = new Plot();
            using var plot = new Plot();
            using var picture = reference.GetImage(input, input);
            using var paint = Paint.NewDisposablePaint();
            var layout = new MatchedDataRect(reference).GetLayout(new(0, PictureSide, PictureSide, 0), plot, paint);
            return layout.DataRect.Equals(reference.LastRender.DataRect);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
