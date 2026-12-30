// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>DateTimeFixedInterval</c>.</summary>
public sealed class DateTimeFixedIntervalTests
{
    /// <summary>Checks dates become the same numbers that an axis uses.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateInterval_ConvertsDates()
    {
        List<double> numbers = [.. new DateTimeFixedInterval(new Day()).ConvertToCoordinateSpace([TickGeneratorCases.FirstDay])];

        await Assert.That(numbers.Count).IsEqualTo(1);
        await Assert.That(numbers[0]).IsEqualTo(TickGeneratorCases.FirstDay.ToOADate());
    }
}
