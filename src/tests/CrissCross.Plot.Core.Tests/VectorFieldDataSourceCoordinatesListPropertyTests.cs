// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VectorFieldDataSourceCoordinatesList</c>.</summary>
public sealed partial class VectorFieldDataSourceCoordinatesListPropertyTests
{
    /// <summary>Checks a vector field source reports the vectors it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VectorSource_HoldsItsVectors()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DataSourceMemberCases.Heights, Gen.Int[0, DataSourceMemberCases.Count - 1], Drawn.Of), static input =>
        {
            var (heights, chosen) = input;
            List<RootedCoordinateVector> vectors = [];
            for (var index = 0; index < DataSourceMemberCases.Count; index++)
            {
                vectors.Add(new(new(index, heights[index]), new(1, 1)));
            }

            using var plot = new Plot();
            _ = plot.Add.ScatterPoints(DataSourceMemberCases.Across, DataSourceMemberCases.Up);
            using var image = plot.GetImage(DataSourceMemberCases.Side, DataSourceMemberCases.Side);
            var ok = true;
            foreach (var source in new IVectorFieldSource[] { new VectorFieldDataSourceCoordinatesList(vectors) })
            {
                var near = source.GetNearest(new(chosen, heights[chosen]), plot.RenderManager.LastRender, DataSourceMemberCases.Side);
                var limits = source.GetLimits();
                source.MinRenderIndex = 0;
                source.MaxRenderIndex = DataSourceMemberCases.Count - 1;
                ok &= source.GetRootedVectors().Count == DataSourceMemberCases.Count && near.Index == chosen && source.MinRenderIndex == 0
                    && source.MaxRenderIndex == DataSourceMemberCases.Count - 1
                    && Math.Abs(source.GetLimitsX().Max - (DataSourceMemberCases.Count - 1)) < DataSourceMemberCases.Tolerance
                    && Math.Abs(limits.Right - source.GetLimitsX().Max) < DataSourceMemberCases.Tolerance
                    && Math.Abs(limits.Top - source.GetLimitsY().Max) < DataSourceMemberCases.Tolerance;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
