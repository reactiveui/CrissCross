// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableSettingDrawingCases;
using Checker = CrissCross.Plot.Hatches.Checker;
using Tooltip = CrissCross.Plot.Plottables.Tooltip;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Tooltip"/>.</summary>
public sealed partial class TooltipPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Tooltip(),
                SettingCheck.Of<Tooltip, LinePattern>(
                    nameof(Tooltip.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern),
                SettingCheck.Of<Tooltip, Color>(
                    nameof(Tooltip.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<Tooltip, IHatch?>(
                    nameof(Tooltip.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch)) > 0).IsTrue();

    /// <summary>Checks a tooltip whose tail points at its own middle is just the bubble.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tooltips_DropATailThatPointsNowhere()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, EdgeCases.Most], static size =>
        {
            using SKPathBuilder builder = new();
            builder.AddRect(new(0, 0, size, size));
            using var body = builder.Detach();
            SKPoint center = new(size / (float)EdgeCases.Half, size / (float)EdgeCases.Half);
            using var alone = Plottables.Tooltip.GetShapePath(body, center, center, 1);
            using var pointed = Plottables.Tooltip.GetShapePath(body, new(size + size, size + size), center, 1);
            return alone.Bounds == body.Bounds && pointed.Bounds.Right > body.Bounds.Right;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a tooltip body grows by its padding on every side and is not listed in the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tooltip_PaddingGrowsItsBody()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, PlottableSettingDrawingCases.Span], Gen.Int[1, 20], Drawn.Of), static input =>
        {
            var (padding, more) = input;
            var (width, height, listed) = Body(padding, 0, 0);
            var (wider, taller, _) = Body(padding + more, 0, 0);
            return listed == 0
                && Math.Abs(wider - width - (more + more)) <= PlottableSettingDrawingCases.Rounding
                && Math.Abs(taller - height - (more + more)) <= PlottableSettingDrawingCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a wider tail covers more, and the share is held between none and all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tooltip_TailWidthIsAShareOfTheBody()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 5], Gen.Int[1, 5], Drawn.Of), static input =>
        {
            var (narrow, more) = input;
            var thin = Tail(narrow / PlottableSettingDrawingCases.Tenth);
            var wide = Tail((narrow + more) / PlottableSettingDrawingCases.Tenth);
            return wide > thin && Tail(more) == Tail(1) && Tail(-more) == Tail(0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
