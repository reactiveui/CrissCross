// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MarkerStyle</c>.</summary>
public sealed partial class MarkerStylePropertyTests
{
    /// <summary>Checks an outline with a width is painted in its color, and one without is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutlineStyle_DrawsAroundTheMarker()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Two, Six], static input =>
        {
            using var plot = new Plot();
            var marker = plot.Add.Marker(0, 0, MarkerShape.FilledSquare, Ten + Ten, Colors.Black);
            marker.MarkerStyle.OutlineStyle.Color = Colors.Red;
            var without = OwnCases.Bytes(plot);
            marker.MarkerStyle.OutlineStyle.Width = input;
            using var picture = plot.GetImage(PictureSide, PictureSide);
            return OwnCases.Shows(picture, Colors.Red) && !picture.GetImageBytes().AsSpan().SequenceEqual(without);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
