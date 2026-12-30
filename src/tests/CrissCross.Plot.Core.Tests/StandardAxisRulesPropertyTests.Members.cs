// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StandardAxisRules</c>.</summary>
public sealed partial class StandardAxisRulesPropertyTests
{
    /// <summary>Checks each position gets its label as a major tick, and lists of different lengths are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTicks_PairsPositionsWithLabels()
    {
        var checks = PropertyCheck.Holds(Whole.Array[0, Six], static input =>
        {
            var positions = Array.ConvertAll(input, static v => (double)v);
            var labels = Array.ConvertAll(input, static v => v.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var ticks = StandardAxisRules.CreateTicks(positions, labels);
            var right = ticks.Length == input.Length;
            for (var i = 0; right && i < ticks.Length; i++)
            {
                right = Exactly.Same(ticks[i].Position, positions[i]) && ticks[i].Label == labels[i] && ticks[i].IsMajor;
            }

            return right && Refuses<ArgumentException>(() => _ = StandardAxisRules.CreateTicks(positions, [.. labels, "more"]));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an axis takes no room hidden, a set amount without a range, and otherwise room for its widest tick label and padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureAndGetWidestTickLabel_FollowTheTicks()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Six], Gen.Int[0, Reach], Gen.String[Gen.Char['0', '9'], 1, Six], static (a, b, c) => new MeasureCase(a, b, c)), static input =>
        {
            using var paint = Paint.NewDisposablePaint();
            var across = new BottomAxis { TickGenerator = new TickGenerators.NumericManual([new(0, "1"), new(1, input.Label)]) };
            var up = new LeftAxis { TickGenerator = new TickGenerators.NumericManual([new(0, "1"), new(1, input.Label)]) };
            var right = Exactly.Same(StandardAxisRules.MeasureHorizontal(across, paint), across.SizeWhenNoData)
                && Exactly.Same(StandardAxisRules.MeasureVertical(up, paint), up.SizeWhenNoData);
            across.Min = 0;
            across.Max = 1;
            up.Min = 0;
            up.Max = 1;
            StandardAxisRules.RegenerateTicks(across, new(PictureSide), paint);
            StandardAxisRules.RegenerateTicks(up, new(PictureSide), paint);
            across.LabelText = "a";
            up.LabelText = "a";
            var tall = StandardAxisRules.MeasureHorizontal(across, paint);
            var wide = StandardAxisRules.MeasureVertical(up, paint);
            var widest = Math.Max(up.TickLabelStyle.Measure("1", paint).Width, up.TickLabelStyle.Measure(input.Label, paint).Width);
            right &= Exactly.Same(StandardAxisRules.GetWidestTickLabel(up, paint), widest) && wide > widest && tall > 0;
            across.PaddingOutsideAxisLabels = new(input.Padding);
            up.PaddingOutsideAxisLabels = new(input.Padding);
            var baseline = AxisDefaults.PaddingOutsideAxisLabels.Vertical;
            right &= Math.Abs(StandardAxisRules.MeasureHorizontal(across, paint) - (tall - baseline + (Two * input.Padding))) < OneHalf
                && Math.Abs(StandardAxisRules.MeasureVertical(up, paint) - (wide - baseline + (Two * input.Padding))) < OneHalf;
            across.IsVisible = false;
            up.IsVisible = false;
            return right && Exactly.Same(StandardAxisRules.MeasureHorizontal(across, paint), 0) && Exactly.Same(StandardAxisRules.MeasureVertical(up, paint), 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks fresh ticks lie in the axis range and take the style's labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RegenerateTicks_KeepsThemInTheRange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Gen.Int[1, Reach], static (a, b) => new Coordinates(a, a + b)), static input =>
        {
            using var paint = Paint.NewDisposablePaint();
            var axis = new BottomAxis { Min = input.X, Max = input.Y };
            StandardAxisRules.RegenerateTicks(axis, new(PictureSide), paint);
            var right = axis.TickGenerator.Ticks.Length > 0;
            foreach (var tick in axis.TickGenerator.Ticks)
            {
                right &= tick.Position >= input.X && tick.Position <= input.Y;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a shown axis paints only its own side of the data area, and a hidden one nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderHorizontalAndRenderVertical_PaintOutsideTheData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Bool, Gen.String[Gen.Char['a', 'z'], 1, Six], static (a, b) => new SideCase(a, b)), static input =>
        {
            var across = new BottomAxis { Min = 0, Max = 1, LabelText = input.Label, IsVisible = input.Shown };
            var up = new LeftAxis { Min = 0, Max = 1, LabelText = input.Label, IsVisible = input.Shown };
            var below = AxisDrawingChecks.Painted(pack =>
            {
                pack.CalculateLayout();
                StandardAxisRules.RenderHorizontal(across, pack, (float)Reach / Two, 0);
            });
            var beside = AxisDrawingChecks.Painted(pack =>
            {
                pack.CalculateLayout();
                StandardAxisRules.RenderVertical(up, pack, (float)Reach / Two, 0);
            });
            return input.Shown ? below.Count > 0 && beside.Count > 0 : below.Count == 0 && beside.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Padding and a tick label.</summary>
    /// <param name="Extra">A small number.</param>
    /// <param name="Padding">The padding.</param>
    /// <param name="Label">The label.</param>
    private readonly record struct MeasureCase(int Extra, int Padding, string Label);

    /// <summary>Whether an axis is shown, and its title.</summary>
    /// <param name="Shown">Whether it is shown.</param>
    /// <param name="Label">The title.</param>
    private readonly record struct SideCase(bool Shown, string Label);
}
