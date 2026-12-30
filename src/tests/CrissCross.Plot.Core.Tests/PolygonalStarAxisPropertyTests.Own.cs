// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.StarAxes;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PolygonalStarAxis</c>.</summary>
public sealed partial class PolygonalStarAxisPropertyTests
{
    /// <summary>Checks the spokes are painted, and the whole web paints more than the spokes alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderAndRenderSpokes_DrawTheWeb()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Three, Ten], static input =>
        {
            var star = new PolygonalStarAxis { LineStyle = new() { Color = Colors.Black, Width = 1 } };
            var spokes = AxisDrawingChecks.Painted(pack =>
            {
                pack.Plot.Axes.SetLimits(-1, 1, -1, 1);
                pack.CalculateLayout();
                star.RenderSpokes(pack, new Axes { XAxis = pack.Plot.Axes.Bottom, YAxis = pack.Plot.Axes.Left, DataRect = pack.DataRect }, Ten, input);
            });
            var web = AxisDrawingChecks.Painted(pack =>
            {
                pack.Plot.Axes.SetLimits(-1, 1, -1, 1);
                pack.CalculateLayout();
                star.Render(pack, new Axes { XAxis = pack.Plot.Axes.Bottom, YAxis = pack.Plot.Axes.Left, DataRect = pack.DataRect }, OneHalf, input);
            });
            return spokes.Count > 0 && web.Count > spokes.Count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
