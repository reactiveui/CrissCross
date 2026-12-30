// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VectorFieldDataSourceCoordinatesList</c>.</summary>
public sealed partial class VectorFieldDataSourceCoordinatesListPropertyTests
{
    /// <summary>Checks the vector found is the one rooted nearest the pointer across, when one is near enough.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearestX_FindsTheVectorClosestAcross()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Six], Gen.Int[0, Five], static (count, at) => new NearCase(count, at)), static input =>
        {
            var vectors = new List<RootedCoordinateVector>();
            for (var i = 0; i < input.Count; i++)
            {
                vectors.Add(new(new(i * Ten, i), new(1, 1)));
            }

            using var plot = new Plot();
            plot.Axes.SetLimits(-Ten, Reach, -Ten, Reach);
            _ = OwnCases.Bytes(plot);
            var found = new VectorFieldDataSourceCoordinatesList(vectors).GetNearestX(new(input.At * Ten, Reach * OneHalf), plot.LastRender, Five);
            return input.At < input.Count ? found.Index == input.At && Exactly.Same(found.X, input.At * Ten) : !found.IsReal;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A number of vectors and where the pointer is.</summary>
    /// <param name="Count">The number.</param>
    /// <param name="At">The place.</param>
    private readonly record struct NearCase(int Count, int At);
}
