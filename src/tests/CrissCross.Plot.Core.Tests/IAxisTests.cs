// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnStyleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>IAxis</c>.</summary>
public sealed class IAxisTests
{
    /// <summary>Checks a title is drawn above the data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_IsDrawnAbove()
    {
        using var plot = Framed();
        plot.Axes.Title.Label.Text = "MMM";
        plot.Axes.Title.Label.ForeColor = DrawnStyleCases.Ink;
        var title = Picture.Of(plot).Find(DrawnStyleCases.Ink);
        await Assert.That(title.First).IsGreaterThan(0);
        await Assert.That(title.Fifth).IsLessThan(Picture.Margin);
    }
}
