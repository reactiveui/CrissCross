// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MeasuredText</c>.</summary>
public sealed partial class MeasuredTextPropertyTests
{
    /// <summary>Checks equal measurements hash alike, and measurements of another height are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], static (a, b) => new PixelSize(a, b)), static input =>
        {
            float[] widths = [input.Width];
            var text = new MeasuredText { Size = input, LineHeight = input.Height, LineWidths = widths, VerticalOffset = 1, Bottom = Two };
            var same = new MeasuredText { Size = input, LineHeight = input.Height, LineWidths = widths, VerticalOffset = 1, Bottom = Two };
            return same == text && same.GetHashCode() == text.GetHashCode() && text != same with { LineHeight = input.Height + 1 }
                && Exactly.Same(text.Width, input.Width) && Exactly.Same(text.Height, input.Height);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
