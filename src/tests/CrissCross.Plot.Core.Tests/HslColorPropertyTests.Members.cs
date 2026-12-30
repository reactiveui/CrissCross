// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>HslColor</c>.</summary>
public sealed class HslColorPropertyTests
{
    /// <summary>Checks the parts of a color make that color again, to within the rounding of a channel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueSaturationAndLightness_MakeTheColorBack()
    {
        var checks = PropertyCheck.Holds(Tints, static input =>
        {
            var (hue, saturation, lightness) = input.ToHSL();
            var item = new HslColor(hue, saturation, lightness);
            var back = Color.FromHSL(item.H, item.S, item.L);
            return item.H is >= 0 and <= 1 && item.S is >= 0 and <= 1 && item.L is >= 0 and <= 1
                && Math.Abs(back.Red - input.Red) <= 1 && Math.Abs(back.Green - input.Green) <= 1 && Math.Abs(back.Blue - input.Blue) <= 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
