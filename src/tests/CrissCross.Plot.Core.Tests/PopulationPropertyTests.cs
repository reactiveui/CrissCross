// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Population</c>.</summary>
public sealed class PopulationPropertyTests
{
    /// <summary>Checks the figures of a population against the same figures worked out here.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Population_DescribesItsValues()
    {
        var checks = PropertyCheck.Holds(
            Gen.Int[-GeometryModelCases.Largest, GeometryModelCases.Largest].Array[GeometryModelCases.Two, GeometryModelCases.Largest / GeometryModelCases.Two],
            static input =>
        {
            var values = Array.ConvertAll(input, static v => (double)v);
            var population = new Population(values);
            var sorted = (double[])values.Clone();
            Array.Sort(sorted);
            double sum = 0;
            foreach (var value in values)
            {
                sum += value;
            }

            var mean = sum / values.Length;
            double squares = 0;
            foreach (var value in values)
            {
                squares += (value - mean) * (value - mean);
            }

            var variance = squares / (values.Length - 1);
            var middle = sorted.Length / GeometryModelCases.Two;
            var median = sorted.Length % GeometryModelCases.Two == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / GeometryModelCases.Two;
            return population.Count == values.Length
                && GeometryModelCases.Near(population.Min, sorted[0]) && GeometryModelCases.Near(population.Max, sorted[^1])
                && GeometryModelCases.Near(population.Mean, mean) && GeometryModelCases.Near(population.Variance, variance)
                && GeometryModelCases.Near(population.StandardDeviation, Math.Sqrt(variance))
                && GeometryModelCases.Near(population.StandardError, Math.Sqrt(variance / values.Length))
                && GeometryModelCases.Near(population.Median, median)
                && GeometryModelCases.Near(population.GetPercentile(0), sorted[0])
                && GeometryModelCases.Near(population.GetPercentile(GeometryModelCases.Largest), sorted[^1])
                && population.Values.Count == values.Length
                && GeometryModelCases.Near(population.SortedValues[0], sorted[0]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
