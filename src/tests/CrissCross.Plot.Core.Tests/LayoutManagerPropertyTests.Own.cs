// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LayoutManager</c>.</summary>
public sealed partial class LayoutManagerPropertyTests
{
    /// <summary>Checks a chosen layout engine places the data, and the default one takes over again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutEngineAndDefault_ChooseWhereTheDataGoes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Ten, Reach / Two], static input =>
        {
            using var plot = new Plot();
            var fixedArea = new PixelRect(input, input + Reach, input + Reach, input);
            plot.Layout.LayoutEngine = new FixedDataArea(fixedArea);
            _ = OwnCases.Bytes(plot);
            var placed = plot.LastRender.DataRect.Equals(fixedArea);
            plot.Layout.Default();
            _ = OwnCases.Bytes(plot);
            return placed && plot.Layout.LayoutEngine is Automatic && !plot.LastRender.DataRect.Equals(fixedArea);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
