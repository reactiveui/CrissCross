// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ScatterSourceCoordinatesList</c>.</summary>
public sealed partial class ScatterSourceCoordinatesListPropertyTests
{
    /// <summary>Checks the views of a list show what they were made from, however they are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListViews_ShowTheirList()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataSourceContractCases.Heights, Gen.Int[0, DataSourceContractCases.Maximum], Drawn.Of), static input =>
        {
            var (values, count) = input;
            IReadOnlyList<double> list = values;
            var doubled = list.SelectView(static value => value + value);
            var summed = list.ZipView(values, static (first, second) => first + second);
            var skipped = list.SkipView(count);
            var same = DataSourceContractCases.Same(doubled, summed) && skipped.Count == Math.Max(0, values.Length - count);
            var refused = false;
            try
            {
                _ = skipped[skipped.Count];
            }
            catch (ArgumentOutOfRangeException)
            {
                refused = true;
            }

            return same && refused;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
