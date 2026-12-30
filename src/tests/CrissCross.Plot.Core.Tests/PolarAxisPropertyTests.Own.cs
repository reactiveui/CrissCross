// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PolarAxis</c>.</summary>
public sealed partial class PolarAxisPropertyTests
{
    /// <summary>Checks a filled chart shows its fill color, and a derived chart is asked to draw it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderBackgroundColor_FillsBehindTheCircles()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var polar = new RecordingPolar();
            for (var i = 0; i < input; i++)
            {
                polar.Circles.Add(new(i + 1));
            }

            polar.FillStyle.Color = Colors.Red;
            _ = plot.Add.Plottable(polar);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            using var picture = plot.GetImage(PictureSide, PictureSide);
            return polar.Fills > 0 && OwnCases.Shows(picture, Colors.Red);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A polar chart a user might add, which counts its fills.</summary>
    private sealed class RecordingPolar : PolarAxis
    {
        /// <summary>Gets the number of fills drawn.</summary>
        public int Fills { get; private set; }

        /// <inheritdoc/>
        protected override void RenderBackgroundColor(RenderPack rp, Paint paint)
        {
            Fills++;
            base.RenderBackgroundColor(rp, paint);
        }
    }
}
