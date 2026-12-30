// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DataSourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateDataSource</c>.</summary>
public sealed partial class CoordinateDataSourcePropertyTests
{
    /// <summary>Checks a source over a list of points gives each point and its scaled and shifted place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateSource_GivesEachPoint()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataSourceContractCases.Heights, Gen.Int[0, DataSourceContractCases.Maximum - 1], Gen.Bool, Drawn.Of), static input =>
        {
            var (ys, chosen, reversed) = input;
            var xs = DataSourceContractCases.Counting(ys.Length);
            if (reversed)
            {
                Array.Reverse(xs);
            }

            var source = new CoordinateDataSource(DataSourceContractCases.Points(xs, ys));
            var index = chosen % ys.Length;
            Coordinates wanted = new(xs[index], ys[index]);
            return source.Length == ys.Length
                && source.GetCoordinate(index).Equals(wanted)
                && DataSourceContractCases.Near(source.GetX(index), xs[index]) && DataSourceContractCases.Near(source.GetY(index), ys[index])
                && source.GetCoordinateScaled(index).Equals(source.GetCoordinate(index))
                && DataSourceContractCases.Near(source.GetXScaled(index), xs[index]) && DataSourceContractCases.Near(source.GetYScaled(index), ys[index])
                && source.IsSorted() != reversed;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new coordinate source draws from its first point to its last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateDataSource_StartsWithEveryPointToRender()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, byte.MaxValue], static length =>
        {
            CoordinateDataSource source = new(new Coordinates[length]);
            return source.MinRenderIndex == 0 && source.MaxRenderIndex == length - 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a coordinate list source gives its points, shifted and stretched when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateSource_ScalesItsPoints()
    {
        var scale = Gen.Int[1, DataSourceCases.Maximum];
        var inputs = Gen.Select(DataSourceCases.Sorted, scale, Gen.Int[-DataSourceCases.Maximum, DataSourceCases.Maximum], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var ((points, first, last), scale, offset) = input;
            var fromArray = new CoordinateDataSource(points) { XScale = scale, YScale = scale, XOffset = offset, YOffset = offset };
            var fromList = new CoordinateDataSource(new List<Coordinates>(points)) { XScale = scale, YScale = scale, XOffset = offset, YOffset = offset };
            var matches = fromArray.PreferCoordinates;
            foreach (var source in (CoordinateDataSource[])[fromArray, fromList])
            {
                matches &= ReadsPoints(source, points, scale, offset);
                source.MinRenderIndex = first;
                source.MaxRenderIndex = last;
                matches &= source.GetXClosestIndex(new((points[last].X * scale) + offset, (points[last].Y * scale) + offset)) is var found
                    && points[found].X.CompareTo(points[last].X) == 0;
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
