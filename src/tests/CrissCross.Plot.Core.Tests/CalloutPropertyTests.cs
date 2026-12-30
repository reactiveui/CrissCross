// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Callout</c>.</summary>
public sealed partial class CalloutPropertyTests
{
    /// <summary>Checks a callout joins its text to its tip and reports where both were drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Callout_JoinsTextAndTip()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Gen.String[Gen.Char.AlphaNumeric, 1, PlottableMemberCases.Few], Drawn.Of), static input =>
        {
            var (x, y, text) = input;
            using var plot = new Plot();
            Coordinates from = new(x, y);
            Coordinates to = new(x + PlottableMemberCases.Largest, y + PlottableMemberCases.Largest);
            var callout = plot.Add.Callout(text, from, to);
            ArrowStyle style = new();
            callout.ArrowStyle = style;
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            using var paint = Paint.NewDisposablePaint();
            var attach = callout.CalculateClosestAttachPoint(paint);
            return callout.TextCoordinates.Equals(from) && callout.TipCoordinates.Equals(to)
                && callout.LabelPlottable.LabelStyle.Text == text && callout.ArrowPlottable.ArrowStyle == style && callout.ArrowStyle == style
                && callout.TextPixel != callout.TipPixel && callout.LastRenderRect.HasArea
                && attach.X >= x - PlottableMemberCases.Largest && attach.Y >= y - PlottableMemberCases.Largest;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the arrow shortcuts of a callout are its arrow style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Callout_ArrowShortcutsAreItsArrowStyle()
    {
        var checks = PropertyCheck.Holds(
            PlottableAliasCases.SampleValues,
            static v =>
        {
            using var plot = new Plot();
            var callout = plot.Add.Callout("Peak", 0, 0, 1, 1);
            var style = callout.ArrowStyle;
            var anchor = v.Flags.First ? ArrowAnchor.Center : ArrowAnchor.Tip;
            return PlottableAliasCases.Same(new(() => callout.ArrowLineColor, x => callout.ArrowLineColor = x), new(() => style.LineStyle.Color, x => style.LineStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => callout.ArrowFillColor, x => callout.ArrowFillColor = x), new(() => style.FillStyle.Color, x => style.FillStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => callout.ArrowLineWidth, x => callout.ArrowLineWidth = x), new(() => style.LineStyle.Width, x => style.LineStyle.Width = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowMinimumLength, x => callout.ArrowMinimumLength = x), new(() => style.MinimumLength, x => style.MinimumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowMaximumLength, x => callout.ArrowMaximumLength = x), new(() => style.MaximumLength, x => style.MaximumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowOffset, x => callout.ArrowOffset = x), new(() => style.Offset, x => style.Offset = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowWidth, x => callout.ArrowWidth = x), new(() => style.ArrowWidth, x => style.ArrowWidth = x), v.Sizes)
                && PlottableAliasCases.Same(
                new(() => callout.ArrowheadAxisLength, x => callout.ArrowheadAxisLength = x),
                new(
                () => style.ArrowheadAxisLength,
                x => style.ArrowheadAxisLength = x),
                v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowheadLength, x => callout.ArrowheadLength = x), new(() => style.ArrowheadLength, x => style.ArrowheadLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowheadWidth, x => callout.ArrowheadWidth = x), new(() => style.ArrowheadWidth, x => style.ArrowheadWidth = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.ArrowAnchor, x => callout.ArrowAnchor = x), new(() => style.Anchor, x => style.Anchor = x), Drawn.Of(anchor, ArrowAnchor.Tail));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the text shortcuts of a callout are its label style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Callout_TextShortcutsAreItsLabelStyle()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            using var plot = new Plot();
            var callout = plot.Add.Callout("Peak", 0, 0, 1, 1);
            var style = callout.LabelStyle;
            return PlottableAliasCases.Same(new(() => callout.TextColor, x => callout.TextColor = x), new(() => style.ForeColor, x => style.ForeColor = x), v.Colors)
                && PlottableAliasCases.Same(
                new(() => callout.TextBackgroundColor, x => callout.TextBackgroundColor = x),
                new(() => style.BackgroundColor, x => style.BackgroundColor = x),
                v.Colors)
                && PlottableAliasCases.Same(new(() => callout.TextBorderColor, x => callout.TextBorderColor = x), new(() => style.BorderColor, x => style.BorderColor = x), v.Colors)
                && PlottableAliasCases.Same(new(() => callout.TextBorderWidth, x => callout.TextBorderWidth = x), new(() => style.BorderWidth, x => style.BorderWidth = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.FontSize, x => callout.FontSize = x), new(() => style.FontSize, x => style.FontSize = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => callout.Bold, x => callout.Bold = x), new(() => style.Bold, x => style.Bold = x), v.Flags);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
