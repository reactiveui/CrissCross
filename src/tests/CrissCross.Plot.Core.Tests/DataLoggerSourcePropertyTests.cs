// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataLoggerSource</c>.</summary>
public sealed partial class DataLoggerSourcePropertyTests
{
    /// <summary>Checks a logger source lists what it was given, knows what is new, and bounds a range of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoggerSource_BoundsWhatItWasGiven()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataSourceContractCases.Heights, Gen.Int[0, DataSourceContractCases.Maximum - 1], Drawn.Of), static input =>
        {
            var (ys, chosen) = input;
            var source = new DataLoggerSource([]);
            var fresh = !source.HasNewData && !source.WasRendered;
            for (var index = 0; index < ys.Length; index++)
            {
                source.Add(new(index, ys[index]));
            }

            var added = source.HasNewData && source.Coordinates.Count == ys.Length;
            source.OnRendered();
            var drawn = source.WasRendered && !source.HasNewData;
            var from = chosen % ys.Length;
            var (low, high) = DataSourceContractCases.Extremes(ys, from, ys.Length - 1);
            var across = source.CalculateRangeX();
            var up = source.GetRangeY(new(from, ys.Length - 1));
            var found = source.GetIndex(from);
            source.Clear();
            return fresh && added && drawn
                && DataSourceContractCases.Near(across.Min, 0) && DataSourceContractCases.Near(across.Max, ys.Length - 1)
                && DataSourceContractCases.Near(up.Min, low) && DataSourceContractCases.Near(up.Max, high)
                && found == from && source.Coordinates.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger takes only values that do not go back, and bounds what it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_KeepsAscendingPoints()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-RangeStoreCases.Reach, RangeStoreCases.Reach].Array[1, RangeStoreCases.Most],
            Gen.Int[-RangeStoreCases.Reach, RangeStoreCases.Reach],
            Gen.Int[-RangeStoreCases.Reach, RangeStoreCases.Reach],
            Drawn.Of),
            static input =>
        {
            var (positions, x, y) = input;
            var source = new DataLoggerSource([]) { XOffset = x, YOffset = y };
            var none = source.CalculateRangeX();
            List<Coordinates> model = [];
            var same = double.IsNaN(none.Value1) && double.IsNaN(source.GetRangeY(new(0, 1)).Value1);
            foreach (var position in positions)
            {
                Coordinates point = new(position, position + model.Count);
                var goesBack = model.Count > 0 && position < model[^1].X;
                source.HasNewData = false;
                try
                {
                    source.Add(point);
                    model.Add(point);
                    same = same && !goesBack && source.HasNewData;
                }
                catch (ArgumentException)
                {
                    same = same && goesBack && !source.HasNewData;
                }
            }

            var across = source.CalculateRangeX();
            var up = source.GetRangeY(new(across.Value1, across.Value2));
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            foreach (var point in model)
            {
                low = Math.Min(low, point.Y + y);
                high = Math.Max(high, point.Y + y);
            }

            same = same && source.Coordinates.Count == model.Count
                && across.Value1.CompareTo(model[0].X + x) == 0 && across.Value2.CompareTo(model[^1].X + x) == 0
                && up.Value1.CompareTo(low) == 0 && up.Value2.CompareTo(high) == 0;
            source.WasRendered = false;
            source.OnRendered();
            same = same && source.WasRendered && !source.HasNewData;
            source.Clear();
            return same && source.HasNewData && source.Coordinates.Count == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
