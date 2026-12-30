// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalRangeY</c>.</summary>
public sealed class SignalRangeYPropertyTests
{
    /// <summary>Checks a range keeps its ends as given and compares by both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MinAndMax_AreKeptAsGiven()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (min, max) = input;
            SignalRangeY range = new(min, max);
            SignalRangeY same = new(min, max);
            SignalRangeY other = new(range.Max, range.Min);
            return range.Min.CompareTo(min) == 0 && range.Max.CompareTo(max) == 0
                && range == same && (range != same).Equals(false) && range.Equals((object)same) && range.GetHashCode() == same.GetHashCode()
                && (range == other) == (min.CompareTo(max) == 0) && !range.Equals((object)min)
                && range.ToString() == $"Range [{range.Min}, {range.Max}]";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
