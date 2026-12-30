// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Pie</c>.</summary>
public sealed partial class PiePropertyTests
{
    /// <summary>Checks a derived pie is asked for slices whose angles are in proportion and make a whole turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderSlice_GivesEachValueItsShareOfTheCircle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten].Array[1, Six], static input =>
        {
            var slices = new List<PieSlice>();
            var total = 0;
            foreach (var value in input)
            {
                slices.Add(new() { Value = value, FillColor = Colors.Black });
                total += value;
            }

            using var plot = new Plot();
            var pie = new RecordingPie(slices);
            _ = plot.Add.Plottable(pie);
            _ = OwnCases.Bytes(plot);
            var right = pie.Sweeps.Count >= input.Length && pie.Donut == 0;
            for (var i = 0; right && i < input.Length; i++)
            {
                right = Math.Abs(Math.Abs(pie.Sweeps[i]) - ((float)FullTurn * input[i] / total)) < OneHalf;
            }

            pie.Sweeps.Clear();
            pie.DonutFraction = OneHalf;
            _ = OwnCases.Bytes(plot);
            return right && pie.Donut >= input.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A pie a user might add, which records what it is asked to draw.</summary>
    /// <param name="slices">The values to draw.</param>
    private sealed class RecordingPie(IList<PieSlice> slices) : Pie(slices)
    {
        /// <summary>Gets the sweep of each whole slice drawn.</summary>
        public List<float> Sweeps { get; } = [];

        /// <summary>Gets the number of donut slices drawn.</summary>
        public int Donut { get; private set; }

        /// <inheritdoc/>
        protected override void RenderSlice(RenderPack rp, Paint paint, LineStyle lineStyle, FillStyle fillStyle, float radius, float sliceAngle, float startAngle)
        {
            Sweeps.Add(sliceAngle);
            base.RenderSlice(rp, paint, lineStyle, fillStyle, radius, sliceAngle, startAngle);
        }

        /// <inheritdoc/>
        protected override void RenderDonutSlice(RenderPack rp, Paint paint, LineStyle lineStyle, FillStyle fillStyle, float radius, float sliceAngle, float startAngle)
        {
            Donut++;
            base.RenderDonutSlice(rp, paint, lineStyle, fillStyle, radius, sliceAngle, startAngle);
        }
    }
}
