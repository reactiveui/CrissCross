// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXY</c>.</summary>
public sealed partial class SignalXYPropertyTests
{
    /// <summary>Checks sources of paired positions keep their settings and find the nearest sample.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalXYSources_KeepTheirSettings()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(DataSourceMemberCases.Heights, Gen.Int[0, DataSourceMemberCases.Count - 1], Gen.Int[1, DataSourceMemberCases.Highest], Drawn.Of),
            static input =>
        {
            var (heights, chosen, shift) = input;
            var xs = new double[DataSourceMemberCases.Count];
            var ys = new double[DataSourceMemberCases.Count];
            for (var index = 0; index < DataSourceMemberCases.Count; index++)
            {
                xs[index] = index;
                ys[index] = heights[index];
            }

            using var plot = new Plot();
            var signal = plot.Add.SignalXY(xs, ys);
            using var image = plot.GetImage(DataSourceMemberCases.Side, DataSourceMemberCases.Side);
            var source = signal.Data;
            var details = plot.RenderManager.LastRender;
            var near = source.GetNearest(new(chosen, heights[chosen]), details);
            var across = source.GetNearestX(new(chosen, heights[chosen]), details);
            using SKBitmap bitmap = new(DataSourceMemberCases.Side, DataSourceMemberCases.Side);
            using SKCanvas canvas = new(bitmap);
            using RenderPack pack = new(plot, new(0, DataSourceMemberCases.Side, DataSourceMemberCases.Side, 0), canvas);
            pack.CalculateLayout();
            var pixels = source.GetPixelsToDraw(pack, signal.Axes, ConnectStyle.Straight);
            var ok = near.Index == chosen && across.Index == chosen && pixels.Count > 0 && !source.Rotated
                && source.MinimumIndex == 0 && source.MaximumIndex >= DataSourceMemberCases.Count - 1;
            source.XOffset = shift;
            source.YOffset = shift;
            source.XScale = DataSourceMemberCases.Period;
            source.YScale = DataSourceMemberCases.Period;
            var moved = source.GetAxisLimits();
            return ok && Math.Abs(source.XOffset - shift) < DataSourceMemberCases.Tolerance && Math.Abs(source.YOffset - shift) < DataSourceMemberCases.Tolerance
                && Math.Abs(source.XScale - DataSourceMemberCases.Period) < DataSourceMemberCases.Tolerance
                && Math.Abs(source.YScale - DataSourceMemberCases.Period) < DataSourceMemberCases.Tolerance
                && Math.Abs(moved.Left - shift) < DataSourceMemberCases.Tolerance
                && Math.Abs(moved.Right - (shift + ((DataSourceMemberCases.Count - 1) * DataSourceMemberCases.Period))) < DataSourceMemberCases.Tolerance;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the last point drawn can be no later than the last point there is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalXYRenderIndex_StaysInTheData()
    {
        using var plot = new Plot();
        double[] values = [1, 2, 3];
        var signal = plot.Add.SignalXY(values, values);

        var checks = PropertyCheck.Holds(Gen.Int[0, PlottableSettingsCases.Maximum], index =>
        {
            signal.MaxRenderIndex = index;
            return signal.MaxRenderIndex == Math.Min(index, values.Length - 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
