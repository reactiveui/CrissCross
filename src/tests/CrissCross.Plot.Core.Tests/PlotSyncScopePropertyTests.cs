// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks nested scopes over random depths.</summary>
public sealed class PlotSyncScopePropertyTests
{
    /// <summary>The deepest nesting tried.</summary>
    private const int Deepest = 20;

    /// <summary>Checks the gate stays held until the outermost scope is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scopes_LeaveTheGateWithTheOutermost()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Deepest], static depth =>
        {
            using Plot plot = new();
            return Nest(plot, depth) && !plot.IsSyncEntered;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks disposing each scope by hand gives the gate up with the last of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_GivesUpOneLevelAtATime()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Deepest], static depth =>
        {
            using Plot plot = new();
            var scope = plot.EnterSync();
            var held = plot.IsSyncEntered && (depth == 1 || Nest(plot, depth - 1));
            scope.Dispose();
            return held && !plot.IsSyncEntered;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Enters scopes one inside another.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="depth">The number of scopes.</param>
    /// <returns>Whether the gate was held after each inner scope was left.</returns>
    private static bool Nest(Plot plot, int depth)
    {
        using var scope = plot.EnterSync();
        return depth == 1 || (Nest(plot, depth - 1) && plot.IsSyncEntered);
    }
}
