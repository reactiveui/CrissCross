// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive.SubplotPreRenderActions;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="SharedVerticalLineState"/> through the action that changes it.</summary>
public sealed class SharedVerticalLineStatePropertyTests
{
    /// <summary>The number of lines.</summary>
    private const int Lines = 3;

    /// <summary>The most moves in one run.</summary>
    private const int MostMoves = 8;

    /// <summary>Checks every line follows whichever line moved since they were last matched.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Invoke_FollowsTheLineThatMoved()
    {
        var move = Gen.Select(Gen.Int[0, Lines - 1], Gen.Int[-9, 9], Drawn.Of);

        var checks = PropertyCheck.Holds(move.Array[1, MostMoves], static run =>
        {
            using var plot = new Plot();
            var lines = new[] { plot.Add.InteractiveVerticalLine(0), plot.Add.InteractiveVerticalLine(0), plot.Add.InteractiveVerticalLine(0) };
            var shared = new SharedVerticalLine(lines);
            var expected = new SharedVerticalLineState(new double[Lines]);
            return Array.TrueForAll(run, one =>
            {
                var (which, to) = one;
                lines[which].X = to;
                shared.Invoke();
                var wanted = new double[Lines];
                Array.Fill(wanted, to);
                expected = expected with { Positions = wanted };
                return Array.TrueForAll(lines, line => line.X.CompareTo(expected.Positions[0]) == 0);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
