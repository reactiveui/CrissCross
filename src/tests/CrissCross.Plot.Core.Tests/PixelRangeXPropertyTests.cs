// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelRangeX</c>.</summary>
public sealed class PixelRangeXPropertyTests
{
    /// <summary>Checks the range orders its ends, grows to take in a value and compares by its ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Ends_FollowTheLeastAndGreatestValues()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (first, second, extra) = input;
            var low = Math.Min(first, second);
            var high = Math.Max(first, second);
            PixelRangeX range = new(first, second);
            PixelRangeX reversed = new(second, first);
            var equal = range == reversed && (range != reversed).Equals(false) && range.Equals((object)reversed) && !range.Equals((object)first)
                && range.GetHashCode() == reversed.GetHashCode()
                && range.Left.CompareTo(low) == 0 && range.Right.CompareTo(high) == 0 && range.Span.CompareTo(high - low) == 0
                && range.ToString() == $"Left={low}, Right={high}, Span={high - low}"
                && range.Contains(extra) == (extra >= low && extra <= high);
            range.Expand(extra);
            return equal && range.Left.CompareTo(Math.Min(low, extra)) == 0 && range.Right.CompareTo(Math.Max(high, extra)) == 0 && range.Contains(extra)
                && range.Equals(reversed) == (extra >= low && extra <= high);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
