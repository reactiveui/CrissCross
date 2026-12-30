// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rules of interval handles for any interval.</summary>
public sealed class IntervalHandlesPropertyTests
{
    /// <summary>The two edges and a pointer position.</summary>
    private static readonly Gen<Drawn<double, double, double>> _inputs =
        Gen.Select(Gen.Double[-1000D, 1000D], Gen.Double[-1000D, 1000D], Gen.Double[-1000D, 1000D], Drawn.Of);

    /// <summary>Moving the body keeps the length and centers the interval on the position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Move_Body_CentersAndKeepsLength() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            const double Allowed = 1e-9;
            const double Half = 0.5;
            var (one, other, position) = input;
            var moved = IntervalHandles.Move(IntervalHandles.Body, new(one, other), position);
            return Math.Abs(moved.Second - moved.First - Math.Abs(other - one)) <= Allowed
                && Math.Abs(((moved.First + moved.Second) * Half) - position) <= Allowed;
        })).IsGreaterThan(0);

    /// <summary>With no edge under the pointer, the order of the edges does not matter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_Body_IgnoresTheOrderOfTheEdges() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            var (one, other, position) = input;
            InteractiveVerticalSpan parent = new();
            IntervalPointer pointer = new(false, false, position);
            IntervalEdges[] orders = [new(one, other), new(other, one)];
            var inside = position >= Math.Min(one, other) && position <= Math.Max(one, other);
            foreach (var edges in orders)
            {
                if ((IntervalHandles.Find(parent, pointer, edges, Cursor.Hand, Cursor.SizeAll) is not null) != inside)
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);
}
