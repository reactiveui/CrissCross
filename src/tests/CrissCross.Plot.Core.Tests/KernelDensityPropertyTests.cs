// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.StatisticsCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>KernelDensity</c>.</summary>
public sealed class KernelDensityPropertyTests
{
    /// <summary>Checks a density estimate against the kernels written out, with the bandwidth of Scott's rule.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DensityEstimates_FollowTheKernels()
    {
        var checks = PropertyCheck.Holds(Gen.Select(StatisticsCases.SampleValues, Gen.Enum<KdeKernel>(), Gen.Int[-StatisticsCases.Most, StatisticsCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, kernel, place, onTheEdge) = input;
            var bandwidth = Math.Pow(Scott * Math.Sqrt(Math.PI), StatisticsCases.Third) * Descriptive.StandardDeviation(values) * Math.Pow(values.Length, -StatisticsCases.Third);

            // A point exactly one bandwidth from a value tells an edge of a kernel from the outside of it.
            double[] shifted = [.. values];
            shifted[0] = 0;
            var spread = Math.Pow(Scott * Math.Sqrt(Math.PI), StatisticsCases.Third) * Descriptive.StandardDeviation(shifted) * Math.Pow(shifted.Length, -StatisticsCases.Third);
            var data = onTheEdge ? shifted : values;
            var width = onTheEdge ? spread : bandwidth;
            var x = onTheEdge ? spread : place * StatisticsCases.Box;
            var sum = 0.0;
            foreach (var value in data)
            {
                sum += StatisticsCases.Height(kernel, (x - value) / width);
            }

            var expected = width > 0 ? sum / (data.Length * width) : 0;
            double[] places = [x];
            var one = KernelDensity.Estimate(x, data, kernel);
            var many = 0.0;
            foreach (var estimate in KernelDensity.Estimate(places, data, kernel))
            {
                many = estimate;
            }

            return Math.Abs(one - expected) < StatisticsCases.Close && Math.Abs(many - expected) < StatisticsCases.Close;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a kernel of the caller's own is given how far the point is past each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OwnKernels_SeeTheDistancePast()
    {
        var checks = PropertyCheck.Holds(Gen.Select(StatisticsCases.SampleValues, Gen.Int[-StatisticsCases.Most, StatisticsCases.Most], Gen.Int[1, StatisticsCases.Most], Drawn.Of), static input =>
        {
            var (values, x, width) = input;
            var sum = 0.0;
            foreach (var value in values)
            {
                sum += (x - value) / width;
            }

            double[] none = [];
            return Math.Abs(KernelDensity.Estimate(x, values, static distance => distance, width) - (sum / (values.Length * (double)width))) < StatisticsCases.Close
                && KernelDensity.Estimate(x, none, static _ => 1, width) is 0
                && KernelDensity.Estimate(x, values, static _ => 1, 0) is 0
                && StatisticsCases.Refused<ArgumentNullException>(static () => _ = KernelDensity.Estimate((IEnumerable<double>)null!, [1], static _ => 1, 1));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
