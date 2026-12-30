// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IPlotControlExtensions</c>.</summary>
public sealed class IPlotControlExtensionsPropertyTests
{
    /// <summary>Checks a control finds its plot inside the drawn figure and nothing outside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPlotAtPixel_AnswersFromTheLastDrawing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-Reach, 300], Gen.Int[-Reach, 300], static (a, b) => new Pixel(a, b)), static input =>
        {
            var control = Testing.MockPlotControl.Create();
            control.Multiplot.Render(PictureSide, PictureSide).Dispose();
            var inside = input.X is >= 0 and <= PictureSide && input.Y is >= 0 and <= PictureSide;
            return ReferenceEquals(control.GetPlotAtPixel(input), control.Multiplot.GetPlot(0)) == inside;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
