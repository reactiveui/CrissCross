// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.FamilyCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using static CrissCross.Plot.Core.Tests.ShapeCatalogueCases;
using static CrissCross.Plot.Core.Tests.StyleCases;
using Arrow = CrissCross.Plot.Plottables.Arrow;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Arrow</c>.</summary>
public sealed partial class ArrowPropertyTests
{
    /// <summary>Checks every arrow shape draws something between the ends it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowShapes_DrawAnArrow()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, SampleArrows.Length - 1], Gen.Int[FamilyCases.Far, Farthest], Gen.Int[FamilyCases.Far, Farthest], Drawn.Of), static input =>
        {
            var (which, x, y) = input;
            using var shown = new Plot();
            using var hidden = new Plot();
            shown.Add.Arrow(FamilyCases.Near, FamilyCases.Near, x, y).ArrowShape = SampleArrows[which];
            hidden.Add.Arrow(FamilyCases.Near, FamilyCases.Near, x, y).IsVisible = false;
            return !shown.GetImage(FamilyCases.Size, FamilyCases.Size).GetImageBytes().AsSpan().SequenceEqual(hidden.GetImage(FamilyCases.Size, FamilyCases.Size).GetImageBytes());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the shortcuts of an arrow are its arrow style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrow_ShortcutsAreItsArrowStyle()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            var arrow = new Arrow();
            var style = arrow.ArrowStyle;
            var anchor = v.Flags.First ? ArrowAnchor.Center : ArrowAnchor.Tip;
            return PlottableAliasCases.Same(new(() => arrow.ArrowLineColor, x => arrow.ArrowLineColor = x), new(() => style.LineStyle.Color, x => style.LineStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => arrow.ArrowFillColor, x => arrow.ArrowFillColor = x), new(() => style.FillStyle.Color, x => style.FillStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => arrow.ArrowLineWidth, x => arrow.ArrowLineWidth = x), new(() => style.LineStyle.Width, x => style.LineStyle.Width = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => arrow.ArrowMinimumLength, x => arrow.ArrowMinimumLength = x), new(() => style.MinimumLength, x => style.MinimumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => arrow.ArrowMaximumLength, x => arrow.ArrowMaximumLength = x), new(() => style.MaximumLength, x => style.MaximumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => arrow.ArrowWidth, x => arrow.ArrowWidth = x), new(() => style.ArrowWidth, x => style.ArrowWidth = x), v.Sizes)
                && PlottableAliasCases.Same(
                new(() => arrow.ArrowheadAxisLength, x => arrow.ArrowheadAxisLength = x),
                new(() => style.ArrowheadAxisLength, x => style.ArrowheadAxisLength = x),
                v.Sizes)
                && PlottableAliasCases.Same(new(() => arrow.ArrowAnchor, x => arrow.ArrowAnchor = x), new(() => style.Anchor, x => style.Anchor = x), Drawn.Of(anchor, ArrowAnchor.Tail));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each arrow shape draws along its line in any direction, and leaves the canvas as it found it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrows_DrawAlongTheirLine()
    {
        var end = Gen.Int[0, ShapeCatalogueCases.Size];
        var inputs = Gen.Select(Gen.Enum<ArrowShape>(), end, end, end, end, Drawn.Of)
            .Where(static input => Math.Abs(input.Second - input.Fourth) + Math.Abs(input.Third - input.Fifth) >= ShortestArrow);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (shape, x1, y1, x2, y2) = input;
            var isRestored = false;
            var picture = ShapeCatalogueCases.Draw((canvas, _) =>
            {
                using var plot = new Plot();
                using var pack = new RenderPack(plot, new(0, ShapeCatalogueCases.Size, ShapeCatalogueCases.Size, 0), canvas);
                var before = canvas.SaveCount;
                var style = new ArrowStyle { FillColor = Colors.Black, LineColor = Colors.Black, LineWidth = 1 };
                shape.CreateShape().Render(pack, new(x1, y1, x2, y2), style);
                isRestored = canvas.SaveCount == before;
            });
            return isRestored && Measure(picture).First > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an arrow keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Arrows_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            if (Subject(plot, input.Subject) is not IHasArrow item)
            {
                return true;
            }

            var style = new ArrowStyle();
            item.ArrowStyle = style;
            item.ArrowLineColor = StyleCases.SampleColors[input.First];
            item.ArrowFillColor = StyleCases.SampleColors[input.Second];
            item.ArrowLineWidth = input.Number;
            item.ArrowMinimumLength = input.Number;
            item.ArrowMaximumLength = input.Number + StyleCases.Most;
            item.ArrowOffset = input.Number;
            item.ArrowAnchor = ArrowAnchor.Tip;
            item.ArrowWidth = input.Number;
            item.ArrowheadAxisLength = input.Number;
            item.ArrowheadLength = input.Number;
            item.ArrowheadWidth = input.Number;
            return ReferenceEquals(item.ArrowStyle, style) && item.ArrowLineColor.Equals(StyleCases.SampleColors[input.First]) && item.ArrowFillColor.Equals(StyleCases.SampleColors[input.Second])
                && StyleCases.Near(item.ArrowLineWidth, input.Number) && StyleCases.Near(item.ArrowMinimumLength, input.Number)
                && StyleCases.Near(item.ArrowMaximumLength, input.Number + StyleCases.Most)
                && StyleCases.Near(item.ArrowOffset, input.Number) && item.ArrowAnchor == ArrowAnchor.Tip && style.Anchor == ArrowAnchor.Tip && StyleCases.Near(item.ArrowWidth, input.Number)
                && StyleCases.Near(item.ArrowheadAxisLength, input.Number) && StyleCases.Near(item.ArrowheadLength, input.Number) && StyleCases.Near(item.ArrowheadWidth, input.Number);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Arrow>(ApplySettings)).IsGreaterThan(0);
}
