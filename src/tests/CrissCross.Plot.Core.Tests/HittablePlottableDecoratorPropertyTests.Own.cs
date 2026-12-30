// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>HittablePlottableDecorator</c>.</summary>
public sealed partial class HittablePlottableDecoratorPropertyTests
{
    /// <summary>Checks the picture through the decorator is that of its source alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsItsSource()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[-Ten, Ten], static input =>
        {
            using var bare = new Plot();
            using var wrapped = new Plot();
            _ = bare.Add.Marker(input, input, MarkerShape.FilledSquare, Ten, Colors.Black);
            var other = wrapped.Add.Marker(input, input, MarkerShape.FilledSquare, Ten, Colors.Black);
            _ = wrapped.PlottableList.Remove(other);
            _ = wrapped.Add.Plottable(new HittablePlottableDecorator(other));
            bare.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            wrapped.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            return OwnCases.SamePicture(bare, wrapped);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
