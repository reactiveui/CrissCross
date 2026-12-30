// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which view a <c>DataStreamerXY</c> manages, shown and hidden.</summary>
public sealed partial class DataStreamerXYPropertyTests
{
    /// <summary>Checks a shown item brings its data into view and a hidden one leaves the view where it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateAxisLimits_MovesTheViewOnlyWhenShown()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-MemberCases.Reach, MemberCases.Reach].Array[MemberCases.Two, MemberCases.Ten], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, visible) = input;
            using var plot = new Plot();
            var item = plot.Add.DataStreamerXY(MemberCases.Ten);
            item.IsVisible = visible;
            var far = MemberCases.Reach * MemberCases.Ten;
            plot.Axes.SetLimits(far, far + 1, far, far + 1);
            var before = plot.Axes.GetLimits();
            var lowest = double.MaxValue;
            var highest = double.MinValue;
            for (var i = 0; i < values.Length; i++)
            {
                item.Add(i, values[i]);
                lowest = Math.Min(lowest, values[i]);
                highest = Math.Max(highest, values[i]);
            }

            item.UpdateAxisLimits(plot);
            var direct = plot.Axes.GetLimits();
            using var picture = plot.GetImage(MemberCases.PictureSide, MemberCases.PictureSide);
            var drawn = plot.Axes.GetLimits();
            return visible
                ? drawn.Bottom <= lowest && drawn.Top >= highest
                : direct.Equals(before) && drawn.Equals(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
