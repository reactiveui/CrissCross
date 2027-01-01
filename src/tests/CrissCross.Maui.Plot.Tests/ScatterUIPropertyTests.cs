// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ScatterUI"/>.</summary>
public sealed partial class ScatterUIPropertyTests
{
    /// <summary>Checks the range ignores values that are not finite.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetFiniteRange_IgnoresValuesThatAreNotFinite()
    {
        var value = Weighted.Choose(
            Weighted.Of(1, Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity)),
            Weighted.Of(Several, PlotGenerators.Value));

        value.Array[0, Several].Sample(static values =>
        {
            var finite = Array.FindAll(values, double.IsFinite);
            SortedList<int, double> sorted = [];
            foreach (var item in values)
            {
                sorted.Add(sorted.Count, item);
            }

            // An array, a view of an array and the values of a sorted list are each read in a different way.
            var range = ScatterUI.GetFiniteRange(values);
            if (ScatterUI.GetFiniteRange(new ArraySegment<double>(values)) != range || ScatterUI.GetFiniteRange(sorted.Values) != range)
            {
                return false;
            }

            var (min, max) = range;
            return finite.Length == 0
                ? min > max
                : PlotGenerators.IsNear(min, PlotGenerators.Smallest(finite)) && PlotGenerators.IsNear(max, PlotGenerators.Largest(finite));
        });

        await Assert.That(value).IsNotNull();
    }
}
