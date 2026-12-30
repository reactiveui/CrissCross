// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="PixelRangeEnds"/> through the ranges that hold it.</summary>
public sealed class PixelRangeEndsPropertyTests
{
    /// <summary>The furthest a value is from zero.</summary>
    private const float Reach = 1000;

    /// <summary>The most values.</summary>
    private const int Most = 12;

    /// <summary>Checks both kinds of range end at the smallest and largest value given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Expand_CoversEveryValue()
    {
        var value = Gen.Float[-Reach, Reach];
        var checks = PropertyCheck.Holds(Gen.Select(value, value, value.Array[0, Most], Drawn.Of), static run =>
        {
            var (first, second, values) = run;
            PixelRangeX across = new(first, second);
            PixelRangeY down = new(first, second);
            var state = new PixelRangeEnds(Math.Min(first, second), Math.Max(first, second));
            foreach (var each in values)
            {
                across.Expand(each);
                down.Expand(each);
                state = state with { Low = Math.Min(state.Low, each) };
                state = state with { High = Math.Max(state.High, each) };
            }

            return across.Left.CompareTo(state.Low) == 0 && across.Right.CompareTo(state.High) == 0
                && down.Top.CompareTo(state.Low) == 0 && down.Bottom.CompareTo(state.High) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
