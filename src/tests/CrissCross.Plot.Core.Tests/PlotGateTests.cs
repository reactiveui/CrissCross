// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="PlotGate"/>.</summary>
public sealed class PlotGateTests
{
    /// <summary>A gate is held from entering it until leaving it, once for each entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHeld_FollowsEnterAndExit()
    {
        Lock gate = new();
        var before = PlotGate.IsHeld(gate);

        PlotGate.Enter(gate);
        PlotGate.Enter(gate);
        PlotGate.Exit(gate);
        var during = PlotGate.IsHeld(gate);
        PlotGate.Exit(gate);
        var after = PlotGate.IsHeld(gate);

        await Assert.That(before).IsFalse();
        await Assert.That(during).IsTrue();
        await Assert.That(after).IsFalse();
    }
}
