// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DataSourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VectorField</c>.</summary>
public sealed partial class VectorFieldPropertyTests
{
    /// <summary>Checks a vector field source shows the vectors of its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VectorFieldSource_ShowsItsRange()
    {
        var checks = PropertyCheck.Holds(DataSourceCases.Sorted, static input =>
        {
            var (points, first, last) = input;
            var vectors = Array.ConvertAll(points, static point => new RootedCoordinateVector(point, new(1, 1)));
            var source = new VectorFieldDataSourceCoordinatesList(vectors);
            var data = (IDataSource)source;
            var reads = ReadsPoints(data, points, 1, 0);
            source.MinRenderIndex = first;
            source.MaxRenderIndex = last;
            var shown = points[first..(last + 1)];
            var rooted = source.GetRootedVectors();
            var matches = reads && rooted.Count == shown.Length && DataSourceCases.Holds(source.GetLimits(), shown)
                && source.GetLimitsX() == source.GetLimits().Rect.XRange && source.GetLimitsY() == source.GetLimits().Rect.YRange
                && data.GetXClosestIndex(points[last]) is var found && points[found].X.CompareTo(points[last].X) == 0;
            for (var i = 0; matches && i < shown.Length; i++)
            {
                matches = rooted[i].Point == shown[i];
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the longest arrow of a vector field is as long as the maximum in pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VectorField_LongestArrowHasTheMaximumLength()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[20, 100], static length =>
        {
            using var plot = Picture.Blank();
            RootedCoordinateVector[] vectors = [new(new(0, PlottableSettingDrawingCases.Span), new(1, 0)), new(
                new(0, -PlottableSettingDrawingCases.Span),
                new(PlottableSettingDrawingCases.Rounding, 0))];
            var field = plot.Add.VectorField(vectors, PlottableSettingDrawingCases.Ink);
            field.MaximumArrowLength = length;
            var picture = Picture.Of(plot);

            var left = Picture.Side;
            var right = 0;
            for (var column = 0; column < Picture.Side; column++)
            {
                for (var row = Picture.Side / PlottableSettingDrawingCases.Rounding; row < Picture.Side; row++)
                {
                    if (picture.At(column, row).Green >= byte.MaxValue / PlottableSettingDrawingCases.Rounding
                        || picture.At(column, row).Red <= byte.MaxValue / PlottableSettingDrawingCases.Rounding)
                    {
                        continue;
                    }

                    left = Math.Min(left, column);
                    right = Math.Max(right, column);
                }
            }

            return Math.Abs(right - left - length) <= PlottableSettingDrawingCases.Thick;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
