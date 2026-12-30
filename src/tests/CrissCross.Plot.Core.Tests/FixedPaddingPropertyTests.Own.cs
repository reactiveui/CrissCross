// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FixedPadding</c>.</summary>
public sealed class FixedPaddingPropertyTests
{
    /// <summary>Checks the data area is the figure less the padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLayout_LeavesThePaddingAroundTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach / Two].Array[Four], static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            var layout = new FixedPadding(new(input[0], input[1], input[Two], input[Three])).GetLayout(new(0, PictureSide * Two, PictureSide * Two, 0), plot, paint);
            const float side = (float)PictureSide * Two;
            return Exactly.Same(layout.DataRect.Left, input[0]) && Exactly.Same(layout.DataRect.Right, side - input[1])
                && Exactly.Same(layout.DataRect.Bottom, side - input[Two]) && Exactly.Same(layout.DataRect.Top, input[Three]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
