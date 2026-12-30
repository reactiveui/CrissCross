// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DateTickCases;
using static CrissCross.Plot.Core.Tests.LimitCases;
using Automatic = CrissCross.Plot.LayoutEngines.Automatic;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Automatic"/>.</summary>
public sealed partial class AutomaticPropertyTests
{
    /// <summary>Checks automatic date ticks choose the unit and step the calendar as written out here.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AutomaticDateTicks_StepTheChosenUnit()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DateTickCases.SampleDates, DateTickCases.Spans, Gen.Int[50, 2000], Gen.Int[0, LabelKinds - 1], Drawn.Of), static input =>
        {
            var (start, span, size, kind) = input;
            var view = new CoordinateRange(start.ToOADate(), (start + span).ToOADate());
            DateTimeAutomatic generator = new();
            if (kind > 0)
            {
                var text = kind == 1 ? "x" : "a label much wider than expected";
                generator.LabelFormatter = _ => text;
            }

            using var paint = Paint.NewDisposablePaint();
            LabelStyle style = new();
            generator.Regenerate(view, Edge.Bottom, new(size), paint, style);
            var (unit, expected) = DateTickCases.Model(view, size, generator.LabelFormatter, paint, style);
            return generator.TimeUnit?.GetType() == DateTickCases.Units[unit].Kind && generator.Ticks.AsSpan().SequenceEqual(expected.ToArray());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an axis with room for more labels than a plot draws stops at the most it draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AutomaticDateTicks_StopAtTheMostDrawn()
    {
        // A span of this many seconds is marked in seconds, and has more of them than are drawn.
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DateTickCases.SampleDates, Gen.Int[MostTicks + DateTickCases.Padding, MostTicks + (MostTicks / Either)], Drawn.Of), static input =>
        {
            var (start, seconds) = input;
            var view = new CoordinateRange(start.ToOADate(), start.AddSeconds(seconds).ToOADate());
            DateTimeAutomatic generator = new() { LabelFormatter = static _ => "x" };
            using var paint = Paint.NewDisposablePaint();
            LabelStyle style = new();
            var size = seconds * LeastWidth * DateTickCases.Padding;
            generator.Regenerate(view, Edge.Bottom, new(size), paint, style);
            var (_, expected) = DateTickCases.Model(view, size, generator.LabelFormatter, paint, style);
            return generator.Ticks.Length > MostTicks - DateTickCases.Most - DateTickCases.Most && generator.Ticks.Length <= MostTicks
                && generator.Ticks.AsSpan().SequenceEqual(expected.ToArray());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks automatic date ticks are absent where there is no room or the range is beyond the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task AutomaticDateTicks_AreAbsentWithoutRoom()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-DateTickCases.Most, 0], Gen.Int[0, 2], Drawn.Of), static input =>
        {
            var (size, which) = input;
            var endless = Endless[which];
            using var paint = Paint.NewDisposablePaint();
            DateTimeAutomatic generator = new();
            generator.Regenerate(new(0, DateTickCases.Most), Edge.Bottom, new(MostTicks), paint, new());
            var had = generator.Ticks.Length > 0;
            generator.Regenerate(new(0, DateTickCases.Most), Edge.Bottom, new(size), paint, new());
            var narrow = generator.Ticks.Length;
            generator.Regenerate(new(0, endless), Edge.Bottom, new(DateTickCases.Padding * DateTickCases.Padding), paint, new());
            return had && narrow == 0 && generator.Ticks.Length == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a panel makes room for the labels of the view it is about to draw.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layouts_MeasureTheLabelsOfTheNewView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 9], Gen.Bool, Drawn.Of), static input =>
        {
            var (digit, padded) = input;
            using var plot = new Plot();
            ILayoutEngine engine = padded ? new FixedPadding(new(LimitCases.Far)) : new Automatic();
            using var paint = Paint.NewDisposablePaint();
            PixelRect figure = new(0, LimitCases.Width, LimitCases.Height, 0);
            plot.Axes.SetLimits(0, digit, 0, digit);
            var narrow = engine.GetLayout(figure, plot, paint).PanelSizes[plot.Axes.Left];
            plot.Axes.SetLimits(0, digit * Billion, 0, digit * Billion);
            var wide = engine.GetLayout(figure, plot, paint).PanelSizes[plot.Axes.Left];
            return wide > narrow;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Automatic(),
                SettingCheck.Of<Automatic, float>(
                    nameof(Automatic.SizeForAxisPanelsWithoutData),
                    ValidValues.Number.Select(static value => (float)value),
                    static (owner, value) => owner.SizeForAxisPanelsWithoutData = value,
                    static owner => owner.SizeForAxisPanelsWithoutData)) > 0).IsTrue();
}
