// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Single</c>.</summary>
public sealed partial class SinglePropertyTests
{
    /// <summary>Checks a range with no length is moved apart, and any other is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PadSingleValue_MovesOnlyEqualEndsApart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(AutoScalerCases.Value, AutoScalerCases.Value, Drawn.Of), static input =>
        {
            var (first, second) = input;
            if (!Finite(first) || !Finite(second))
            {
                return true;
            }

            var range = new CoordinateRange(first, second);
            var actual = FractionalAutoScaler.PadSingleValue(range);
            var (low, high) = Padded(range.Min, range.Max);
            return first.CompareTo(second) == 0
                ? AutoScalerCases.Same(actual.Min, low) && AutoScalerCases.Same(actual.Max, high)
                : AutoScalerCases.Same(actual.Value1, first) && AutoScalerCases.Same(actual.Value2, second);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
