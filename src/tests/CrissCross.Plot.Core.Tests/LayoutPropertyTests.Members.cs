// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Layout</c>.</summary>
public sealed partial class LayoutPropertyTests
{
    /// <summary>Checks layouts of the same rectangles are equal and hash alike, whatever their panels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], static (a, b) => new PixelSize(a, b)), static input =>
        {
            var figure = new PixelRect(0, input.Width, input.Height, 0);
            var data = new PixelRect(1, input.Width, input.Height, 1);
            var layout = new Layout(figure, data, [], []);
            var same = new Layout(figure, data, [], []);
            return same == layout && same.GetHashCode() == layout.GetHashCode() && layout != new Layout(figure, figure, [], []);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
