// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using static CrissCross.Plot.Core.Tests.TickGeneratorCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>FinancialTickGenerator</c>.</summary>
public sealed class FinancialTickGeneratorTests
{
    /// <summary>Checks a price axis has no ticks without prices or without two prices in view, and a year over many years.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceAxis_CanBeEmpty()
    {
        const int ManyYears = 3_000;
        var dates = MakeDates([1, 1]);

        await Assert.That(TickGeneratorCases.Regenerate(new FinancialTickGenerator((DateTimeOffset[])[]), new(0, 1)).Length).IsEqualTo(0);
        await Assert.That(TickGeneratorCases.Regenerate(new FinancialTickGenerator(dates), new(TickGeneratorCases.MaximumPosition, TickGeneratorCases.MaximumPosition + 1)).Length).IsEqualTo(0);
        await Assert.That(RegeneratePrices(new(MakeDates([ManyYears])), new(0, 1)).Length).IsEqualTo(1);
    }

    /// <summary>Checks the same question keeps the ticks it had, and a view, a length or a text size that changes makes new ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SameQuestion_KeepsItsTicks()
    {
        const int Days = 30;
        const int AxisLength = 800;
        const float LargeText = 40;

        // The first date never has a tick, so the view has to start after the second to lose one.
        const int Later = 2;
        var dates = Generate.ConsecutiveDays(Days, new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero));
        using var paint = Paint.NewDisposablePaint();
        FinancialTickGenerator generator = new(dates);

        generator.Regenerate(new(0, Days - 1), Edge.Bottom, new(AxisLength), paint, new());
        var first = generator.Ticks;
        generator.Regenerate(new(0, Days - 1), Edge.Bottom, new(AxisLength), paint, new());
        var again = generator.Ticks;
        generator.Regenerate(new(Later, Days - 1), Edge.Bottom, new(AxisLength), paint, new());
        var moved = generator.Ticks;
        generator.Regenerate(new(Later, Days - 1), Edge.Bottom, new(AxisLength), paint, new() { FontSize = LargeText });
        var larger = generator.Ticks;
        generator.Regenerate(new(Days, Days), Edge.Bottom, new(AxisLength), paint, new() { FontSize = LargeText });
        var outOfView = generator.Ticks;

        await Assert.That(again).IsSameReferenceAs(first);
        await Assert.That(moved).IsNotSameReferenceAs(first);
        await Assert.That(moved.Length).IsEqualTo(first.Length - 1);
        await Assert.That(larger.Length).IsLessThan(moved.Length);
        await Assert.That(outOfView.Length).IsEqualTo(0);
    }

    /// <summary>Checks an axis that runs up the side fits its ticks by the height of a line, in each view it is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UprightAxis_FitsByTheHeightOfALine()
    {
        const int Days = 30;
        const int AxisLength = 200;
        var dates = Generate.ConsecutiveDays(Days, new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero));
        using var paint = Paint.NewDisposablePaint();
        LabelStyle style = new();
        var lineHeight = style.Measure("1", paint).Size.Height;
        FinancialTickGenerator generator = new(dates);

        generator.Regenerate(new(0, Days - 1), Edge.Left, new(AxisLength), paint, style);
        var whole = generator.Ticks.Length;
        generator.Regenerate(new(1, Days - 1), Edge.Left, new(AxisLength), paint, style);
        var moved = generator.Ticks.Length;

        await Assert.That(whole).IsGreaterThan(1);
        await Assert.That(whole * lineHeight).IsLessThanOrEqualTo(AxisLength);
        await Assert.That(moved).IsGreaterThan(1);
        await Assert.That(moved * lineHeight).IsLessThanOrEqualTo(AxisLength);
    }

    /// <summary>Checks the same month of two years side by side has the year on the second, and is measured with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SameMonthOfTwoYears_SaysTheYearOfTheSecond()
    {
        const int AxisLength = 800;
        const int Narrow = 60;
        const int LastDate = 2;
        DateTimeOffset[] dates =
        [
            new(2019, 12, 31, 0, 0, 0, TimeSpan.Zero),
            new(2020, 1, 15, 0, 0, 0, TimeSpan.Zero),
            new(2021, 1, 10, 0, 0, 0, TimeSpan.Zero),
        ];
        using var paint = Paint.NewDisposablePaint();
        FinancialTickGenerator generator = new(dates);

        generator.Regenerate(new(0, LastDate), Edge.Bottom, new(AxisLength), paint, new());
        var wide = generator.Ticks;
        generator.Regenerate(new(0, LastDate), Edge.Bottom, new(Narrow), paint, new());
        var narrow = generator.Ticks;

        await Assert.That(wide.Length).IsEqualTo(LastDate);
        await Assert.That(wide[1].Label).StartsWith(wide[0].Label);
        await Assert.That(wide[1].Label.Length).IsGreaterThan(wide[0].Label.Length);
        await Assert.That(narrow.Length).IsEqualTo(1);
    }

    /// <summary>Checks an image that stands in for the labels sets how many ticks fit, whatever the labels say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelsDrawnAsAnImage_FitByTheSizeOfTheImage()
    {
        const int Days = 30;
        const int Small = 4;
        const int Large = 200;
        const int AxisLength = 800;
        var dates = Generate.ConsecutiveDays(Days, new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero));
        using var paint = Paint.NewDisposablePaint();
        using Image small = new(Small, Small, Colors.Red);
        using Image large = new(Large, Large, Colors.Red);
        FinancialTickGenerator generator = new(dates);

        generator.Regenerate(new(0, Days - 1), Edge.Bottom, new(AxisLength), paint, new() { Image = small });
        var many = generator.Ticks.Length;
        generator.Regenerate(new(0, Days - 1), Edge.Bottom, new(AxisLength), paint, new() { Image = large });
        var few = generator.Ticks.Length;
        generator.Regenerate(new(0, Days - 1), Edge.Left, new(AxisLength), paint, new() { Image = large });
        var fewUpright = generator.Ticks.Length;

        await Assert.That(many).IsEqualTo(Days - 1);
        await Assert.That(few).IsLessThan(many);
        await Assert.That(few * Large).IsLessThanOrEqualTo(AxisLength);
        await Assert.That(fewUpright).IsEqualTo(few);
    }
}
