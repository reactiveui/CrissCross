// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IScatterSource</c>.</summary>
public sealed class IScatterSourcePropertyTests
{
    /// <summary>Checks a grown view gives each value as many places as the factor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GrownView_RepeatsEachValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ListViewCases.SampleValues, Gen.Int[1, ListViewCases.Most], Drawn.Of), static input =>
        {
            var (values, factor) = input;
            var grown = ((IReadOnlyList<double>)values).GrowView((uint)factor, static (part, index, list) => (list[index] * ListViewCases.Reach * ListViewCases.Reach) + part);
            var expected = new List<double>();
            foreach (var value in values)
            {
                for (var part = 0; part < factor; part++)
                {
                    expected.Add((value * ListViewCases.Reach * ListViewCases.Reach) + part);
                }
            }

            return ListViewCases.Same(grown, [.. expected]);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
