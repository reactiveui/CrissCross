// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DraggablePlottableDecorator</c>.</summary>
public sealed partial class DraggablePlottableDecoratorPropertyTests
{
    /// <summary>Checks drawing through the decorator paints the same points as drawing the source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_PaintsWhatItsSourcePaints()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[-Five, Five], static input =>
        {
            using var plot = new Plot();
            var source = plot.Add.Marker(input, input, MarkerShape.FilledSquare, Ten, Colors.Black);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            _ = OwnCases.Bytes(plot);
            source.Axes.DataRect = new(0, Reach, Reach, 0);
            using var decorator = new DraggablePlottableDecorator(source);
            var direct = AxisDrawingChecks.Painted(source.Render);
            var through = AxisDrawingChecks.Painted(decorator.Render);
            var same = direct.Count == through.Count && direct.Count > 0;
            for (var i = 0; same && i < direct.Count; i++)
            {
                same = direct[i].Equals(through[i]);
            }

            return same;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
