// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.RenderCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SnapToTicksX</c>.</summary>
public sealed class SnapToTicksXPropertyTests
{
    /// <summary>Checks every axis rule leaves the view as its name says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisRules_KeepTheirPromise()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Rules.Length - 1], SampleRange, Drawn.Of), static input =>
        {
            var (kind, (low, high)) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, RenderCases.View, 0, RenderCases.View);
            using SKBitmap bitmap = new(RenderCases.Side, RenderCases.Side);
            using SKCanvas canvas = new(bitmap);
            using RenderPack pack = new(plot, new(0, RenderCases.Side, RenderCases.Side, 0), canvas);
            pack.CalculateLayout();
            var (rule, holds) = Rules[kind](plot, low, high);
            rule.Apply(pack, false);
            return holds(pack);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
