// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="PlotSeriesData"/>.</summary>
public sealed class PlotSeriesDataPropertyTests
{
    /// <summary>A series name.</summary>
    private const string Name = "Speed";

    /// <summary>The axis of a derived series.</summary>
    private const int DerivedAxis = 5;

    /// <summary>Gets a generator of X and Y values of the same or different lengths.</summary>
    private static Gen<PlotSeriesDataPropertyTestsXAndY> Values { get; } =
        Gen.Select(PlotGenerators.Value.Array[0, 5], PlotGenerators.Value.Array[0, 5], static (x, y) => new PlotSeriesDataPropertyTestsXAndY(x, y));

    /// <summary>Checks a series keeps its values, and is refused when X and Y differ in length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Series_KeepsMatchedValues()
    {
        Gen.Select(PlotGenerators.Name, Gen.Int[0, 3], Values, Gen.Enum<PlotXAxisKind>(), Drawn.Of).Sample(static (name, axis, values, kind) =>
        {
            var (x, y) = values;
            var key = new PlotSeriesKey(name, axis);
            try
            {
                var series = new PlotSeriesData(key, x, y, kind);
                var numeric = PlotSeriesData.Numeric(name, axis, x, y);
                var plain = new PlotSeriesData(key, x, y);
                return x.Length == y.Length && series.Key == key && series.XAxisKind == kind
                    && ReferenceEquals(series.X, x) && ReferenceEquals(series.Y, y)
                    && numeric == plain && numeric.XAxisKind == PlotXAxisKind.Numeric;
            }
            catch (ArgumentException)
            {
                return x.Length != y.Length;
            }
        });

        await Assert.That(static () => new PlotSeriesData(default, null!, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new PlotSeriesData(default, [], null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks dates become OLE Automation dates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_PlotsOleAutomationDates()
    {
        var date = Gen.DateTime[DateTime.UnixEpoch, DateTime.MaxValue];

        Gen.Select(PlotGenerators.Name, Gen.Int[0, 3], date.Array[0, 8], Drawn.Of).Sample(static (name, axis, dates) =>
        {
            var x = new double[dates.Length];
            for (var i = 0; i < dates.Length; i++)
            {
                x[i] = dates[i].ToOADate();
            }

            var series = PlotSeriesData.DateTime(name, axis, dates, x);
            return series.Key == new PlotSeriesKey(name, axis) && series.XAxisKind == PlotXAxisKind.OADate
                && PlotGenerators.Matches(series.X, x) && PlotGenerators.Matches(series.Y, x);
        });

        await Assert.That(static () => PlotSeriesData.DateTime(Name, 0, (IReadOnlyList<DateTime>)null!, [])).Throws<ArgumentNullException>();
    }

    /// <summary>Checks each way of making an update replaces the series with this data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToUpdate_ReplacesTheSeries()
    {
        var style = Gen.Const(static () => new ReactivePlotSeriesStyle { Color = "Red" }).Null();

        Gen.Select(IndicatorModels.Series, Gen.Enum<PlotType>(), Gen.Long, style, Drawn.Of).Sample(static (series, type, sequence, look) =>
        {
            var full = new ReactivePlotUpdate(series.Key, type, ReactivePlotUpdateKind.Replace, series.X, series.Y, series.XAxisKind, sequence, null, look);
            return series.ToUpdate(type, sequence, look) == full
                && series.ToUpdate(type) == full with { Sequence = 0, Style = null }
                && series.ToUpdate(type, look) == full with { Sequence = 0 }
                && series.ToUpdate(type, sequence) == full with { Style = null };
        });

        await Assert.That(PlotSeriesData.Numeric(Name, 0, [], []).ToUpdate(PlotType.Bar).PlotType).IsEqualTo(PlotType.Bar);
    }

    /// <summary>Checks a derived series keeps the X values and has the new key and Y values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Derive_KeepsTheXValues()
    {
        Gen.Select(IndicatorModels.Series, PlotGenerators.Name, Gen.Int[-1, 1], Drawn.Of).Sample(static (series, name, extra) =>
        {
            var key = new PlotSeriesKey(name, DerivedAxis);
            var count = Math.Max(0, series.X.Count + extra);
            var y = IndicatorModels.Positions(count);
            try
            {
                var derived = series.Derive(key, y);
                return count == series.X.Count && derived.Key == key && derived.XAxisKind == series.XAxisKind
                    && ReferenceEquals(derived.X, series.X) && ReferenceEquals(derived.Y, y);
            }
            catch (ArgumentException)
            {
                return count != series.X.Count;
            }
        });

        await Assert.That(static () => PlotSeriesData.Numeric(Name, 0, [], []).Derive(default, null!)).Throws<ArgumentNullException>();
    }
}
