// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="CappedSeriesValues"/>.</summary>
public sealed class CappedSeriesValuesPropertyTests
{
    /// <summary>Checks the record holds what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_Values_Axis_MaximumPoints_AreTheOnesGiven()
    {
        static void Check() => Gen.Select(Gen.String, Gen.Double.Array[0, 4], Gen.Int, Gen.Int, Drawn.Of).Sample(
            static (name, values, axis, maximumPoints) =>
            {
                CappedSeriesValues series = new(name, values, axis, maximumPoints);
                return series.Name == name
                    && ReferenceEquals(series.Values, values)
                    && series.Axis == axis
                    && series.MaximumPoints == maximumPoints;
            });

        await Assert.That(Check).ThrowsNothing();
    }
}
