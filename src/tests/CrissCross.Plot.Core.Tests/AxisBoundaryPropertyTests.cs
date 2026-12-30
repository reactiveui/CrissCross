// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.RangedAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the boundary rules over generated views.</summary>
public sealed class AxisBoundaryPropertyTests
{
    /// <summary>A view and a boundary, in whole numbers.</summary>
    private static readonly Gen<Drawn<int, int, int, int>> _inputs =
        Gen.Select(Gen.Int[-50, 50], Gen.Int[-50, 50], Gen.Int[-50, 50], Gen.Int[1, 60], Drawn.Of);

    /// <summary>A view kept within the boundary ends inside it, is no longer than it, and keeps its direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Adjust_KeepWithin_EndsInside() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            var (start, end, low, length) = input;
            CoordinateRange limits = new(low, low + length);
            var axis = CreateAxis(start, end);

            AxisBoundary.Adjust(axis, limits, true);

            var min = Math.Min(axis.Min, axis.Max);
            var max = Math.Max(axis.Min, axis.Max);
            return min >= low && max <= low + length
                && (max - min).CompareTo(Math.Min(Math.Abs(end - start), length)) == 0
                && (axis.Max - axis.Min) * (end - start) >= 0;
        })).IsGreaterThan(0);

    /// <summary>A view that must cover the boundary ends holding all of it, and keeps its direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Adjust_KeepCovering_HoldsTheBoundary() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            var (start, end, low, length) = input;
            CoordinateRange limits = new(low, low + length);
            var axis = CreateAxis(start, end);

            AxisBoundary.Adjust(axis, limits, false);

            var min = Math.Min(axis.Min, axis.Max);
            var max = Math.Max(axis.Min, axis.Max);
            return min <= low && max >= low + length
                && (max - min).CompareTo(Math.Max(Math.Abs(end - start), length)) == 0
                && (axis.Max - axis.Min) * (end - start) >= 0;
        })).IsGreaterThan(0);
}
