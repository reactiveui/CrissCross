// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IDataSource</c>.</summary>
public sealed class IDataSourcePropertyTests
{
    /// <summary>Checks the views that skip, take and zip hold what the arrays hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Views_HoldWhatTheirArraysHold()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ListViewCases.SampleValues, ListViewCases.SampleValues, Gen.Int[-1, ListViewCases.Most], Drawn.Of), static input =>
        {
            var (first, second, count) = input;
            IReadOnlyList<double> list = first;
            var bounded = Math.Max(0, count);
            var skipped = list.SkipView(count);
            var taken = list.TakeView(count);
            var zipped = list.ZipView((IReadOnlyList<double>)second, Drawn.Of);
            var pairs = new Drawn<double, double>[Math.Min(first.Length, second.Length)];
            for (var index = 0; index < pairs.Length; index++)
            {
                pairs[index] = new(first[index], second[index]);
            }

            return ListViewCases.Same(skipped, first[Math.Min(bounded, first.Length)..])
                && ListViewCases.Same(taken, first[..Math.Min(bounded, first.Length)])
                && ListViewCases.Same(zipped, pairs)
                && ListViewCases.Refuses(taken, -1)
                && ListViewCases.Refuses(taken, taken.Count);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
