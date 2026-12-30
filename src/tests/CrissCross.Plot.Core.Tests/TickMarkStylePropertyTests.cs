// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SharedBranchContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="TickMarkStyle"/>.</summary>
public sealed partial class TickMarkStylePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new TickMarkStyle(),
                SettingCheck.Of<TickMarkStyle, LinePattern>(
                    nameof(TickMarkStyle.Pattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.Pattern = value,
                    static owner => owner.Pattern)) > 0).IsTrue();

    /// <summary>Checks direct drawing calls handle hairlines, hidden labels and empty fills.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DirectDrawing_HandlesHairlinesAndNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            using var surface = Drawing.CreateSurface(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
            using var paint = Paint.NewDisposablePaint();
            using SKPathBuilder builder = new();
            builder.AddRect(new(0, 0, size, size));
            using var path = builder.Detach();
            LineStyle hairline = new() { Width = 1, Hairline = true };
            Drawing.DrawLines(surface.Canvas, paint, path, hairline);
            var width = paint.StrokeWidth;
            Pixel[] pixels = [new(0, 0), new(size, size)];
            Drawing.DrawPath(surface.Canvas, paint, pixels, hairline, "name", new LabelStyle { IsVisible = false });
            FillStyle nothing = new() { Color = Colors.Transparent };
            Drawing.FillPath(surface.Canvas, paint, path, nothing);
            TickMarkStyle tick = new() { Width = size, Hairline = true };
            tick.ApplyToPaint(paint);
            tick.Render(surface.Canvas, paint, new(0, 0, size, size));

            using var plot = new Plot();
            Legend legend = new(plot) { DisplayPlottableLegendItems = false };
            legend.Render(surface.Canvas, paint, new(0, SharedBranchContractCases.Side, SharedBranchContractCases.Side, 0), Alignment.UpperLeft);
            return width > 0 && ((IHasLabel)new Text()).LabelStyle is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
