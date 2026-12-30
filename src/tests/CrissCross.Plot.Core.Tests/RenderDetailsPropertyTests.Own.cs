// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderDetails</c>.</summary>
public sealed partial class RenderDetailsPropertyTests
{
    /// <summary>Checks the layout kept by a render is the one that placed its data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_HoldsTheDataArea()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Reach, PictureSide], static input =>
        {
            using var plot = new Plot();
            using var picture = plot.GetImage(input, input);
            var details = plot.LastRender;
            return details.Layout.DataRect.Equals(details.DataRect) && details.Layout.FigureRect.Equals(details.FigureRect);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
