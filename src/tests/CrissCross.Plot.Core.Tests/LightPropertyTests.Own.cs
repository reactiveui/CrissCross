// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Light</c>.</summary>
public sealed partial class LightPropertyTests
{
    /// <summary>Checks the result holds the colors this style does not share with the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhereDifferentFrom_KeepsOnlyWhatDiffers()
    {
        var checks = PropertyCheck.Holds(Tints, static input =>
        {
            var style = new CrissCross.Plot.PlotStyles.Light();
            var other = new CrissCross.Plot.PlotStyles.Light();
            var none = style.WhereDifferentFrom(other);
            other.DataBackgroundColor = input;
            var some = style.WhereDifferentFrom(other);
            return none.DataBackgroundColor is null && some.DataBackgroundColor == (input == style.DataBackgroundColor ? null : style.DataBackgroundColor) && some.AxisColor is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
