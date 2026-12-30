// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveVerticalLine</c>.</summary>
public sealed partial class InteractiveVerticalLinePropertyTests
{
    /// <summary>Checks the label members pass through to the style, and padding widens what is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelPadding_WidensTheDrawnLabel()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var item = new Plottables.Interactive.InteractiveVerticalLine();
            return LabelFollows(item.LabelStyle, value => item.LabelPadding = value, () => item.LabelPadding, () => item.LabelLastRenderPixelRect, input);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
