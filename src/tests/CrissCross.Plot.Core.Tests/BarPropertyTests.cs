// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableOptionCases;
using static CrissCross.Plot.Core.Tests.PriceItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Bar"/>.</summary>
public sealed partial class BarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Bar(),
                SettingCheck.Of<Bar, double>(
                    nameof(Bar.LabelInvertWhenValueBelow),
                    ValidValues.Number,
                    static (owner, value) => owner.LabelInvertWhenValueBelow = value,
                    static owner => owner.LabelInvertWhenValueBelow),
                SettingCheck.Of<Bar, double>(nameof(Bar.ValueBase), ValidValues.Number, static (owner, value) => owner.ValueBase = value, static owner => owner.ValueBase),
                SettingCheck.Of<Bar, double>(nameof(Bar.ErrorSize), ValidValues.Length, static (owner, value) => owner.ErrorSize = value, static owner => owner.ErrorSize),
                SettingCheck.Of<Bar, bool>(nameof(Bar.ErrorPositive), Gen.Bool, static (owner, value) => owner.ErrorPositive = value, static owner => owner.ErrorPositive),
                SettingCheck.Of<Bar, bool>(nameof(Bar.ErrorNegative), Gen.Bool, static (owner, value) => owner.ErrorNegative = value, static owner => owner.ErrorNegative),
                SettingCheck.Of<Bar, float>(
                    nameof(Bar.LabelOffset),
                    ValidValues.Number.Select(static value => (float)value),
                    static (owner, value) => owner.LabelOffset = value,
                    static owner => owner.LabelOffset)) > 0).IsTrue();

    /// <summary>Checks the value label of a bar is its label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueLabel_IsTheLabel()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.String, Gen.String, Drawn.Of), static input =>
        {
            var (first, second) = input;
            Bar bar = new() { ValueLabel = first };
            var written = bar.Label == first;
            bar.Label = second;
            return written && bar.ValueLabel == second;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks bar labels and error bars are drawn whichever way the bars run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bars_ShowLabelsAndErrors()
    {
        var inputs = Gen.Select(Gen.Int[-PlottableOptionCases.Maximum, PlottableOptionCases.Maximum], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (value, across, centred, onTop) = input;
            var height = value == 0 ? 1 : value;
            var bare = DrawBar(height, across, static _ => { });
            var labelled = DrawBar(height, across, bar =>
            {
                bar.Label = "label";
                bar.CenterLabel = centred;
                bar.LabelOnTop = onTop;
            });
            var uncertain = DrawBar(height, across, static bar => bar.Error = 1);
            return !bare.AsSpan().SequenceEqual(labelled) && !bare.AsSpan().SequenceEqual(uncertain);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a bar spans its own width about its time, or about its place in the list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bars_SpanTheirWidthAboutTheirCenter()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Bars.Where(static bars => bars.Length > 0), Gen.Int[0, Widths], Gen.Bool, Drawn.Of), static input =>
        {
            var (made, width, sequential) = input;
            var bars = PriceItemCases.Make(made);
            for (var index = 0; index < bars.Length; index++)
            {
                var (left, right) = PriceItemCases.Span(bars, index, sequential, width * PriceItemCases.Half);
                var range = bars[index].GetItemRange(index, sequential, width * PriceItemCases.Half);
                if (!PriceItemCases.Near(range.Min, left) || !PriceItemCases.Near(range.Max, right))
                {
                    return false;
                }
            }

            return true;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of a source cover every bar and price.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemLimits_CoverEveryBar()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Bars, Gen.Bool, Drawn.Of), static input =>
        {
            var (made, sequential) = input;
            var bars = PriceItemCases.Make(made);
            var limits = new OHLCSourceArray(bars).GetItemLimits(sequential);
            if (bars.Length == 0)
            {
                return !limits.IsReal;
            }

            var (left, right, bottom, top) = Cover(bars, sequential);
            return PriceItemCases.Near(limits.Left, left) && PriceItemCases.Near(limits.Right, right) && PriceItemCases.Near(limits.Bottom, bottom) && PriceItemCases.Near(limits.Top, top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a bar reports the area it covers and draws there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bars_CoverTheirArea()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(ValueCases.Numbers, Gen.Bool, Drawn.Of), static input =>
        {
            var ((position, value, error, _), upright) = input;
            Bar bar = new() { Position = position, Value = value, Error = error, Orientation = upright ? Orientation.Vertical : Orientation.Horizontal, Label = "bar" };
            var rect = bar.Rect;
            var limits = bar.AxisLimits;
            var ends = 0;
            foreach (var line in bar.ErrorLines)
            {
                ends += line.Start.Equals(line.End) ? 0 : 1;
            }

            using var plot = new Plot();
            var axes = plot.Add.Marker(0, 0).Axes;
            axes.XAxis = plot.Axes.Bottom;
            axes.YAxis = plot.Axes.Left;
            plot.Axes.SetLimits(0, ValueCases.Side, 0, ValueCases.Side);
            plot.RenderInMemory(ValueCases.Side, ValueCases.Side);
            using SKBitmap bitmap = new(ValueCases.Side, ValueCases.Side);
            bitmap.Erase(SKColors.Transparent);
            using (SKCanvas canvas = new(bitmap))
            {
                using RenderPack pack = new(plot, new(0, ValueCases.Side, ValueCases.Side, 0), canvas);
                pack.CalculateLayout();
                LabelStyle labels = new();
                bar.Render(pack, axes, labels);
                bar.RenderBody(pack, axes);
                bar.RenderText(pack, axes, labels);
            }

            var across = upright ? rect.Right - rect.Left : rect.Top - rect.Bottom;
            var along = upright ? rect.Top - rect.Bottom : rect.Right - rect.Left;
            var reach = upright ? limits.Top : limits.Right;
            return ValueCases.Near(across, bar.Size) && ValueCases.Near(along, value) && reach >= value + error - ValueCases.Tolerance && ends > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
