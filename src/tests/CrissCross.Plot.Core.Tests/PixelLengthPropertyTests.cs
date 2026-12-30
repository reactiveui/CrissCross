// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelLength</c>.</summary>
public sealed class PixelLengthPropertyTests
{
    /// <summary>Checks a length keeps its value, converts from a number and compares by it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LengthAndEquals_FollowTheNumber()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (first, second) = input;
            PixelLength length = first;
            PixelLength same = new(first);
            PixelLength other = new(second);
            return length.Length.CompareTo(first) == 0 && length.ToPixelLength() == length
                && length == same && (length != same).Equals(false) && length.Equals((object)same) && length.GetHashCode() == same.GetHashCode()
                && (length == other) == (first.CompareTo(second) == 0) && !length.Equals((object)first)
                && length.ToString() == $"{first} pixels";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
