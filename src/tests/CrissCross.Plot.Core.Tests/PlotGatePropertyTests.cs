// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for <see cref="PlotGate"/>.</summary>
public sealed class PlotGatePropertyTests
{
    /// <summary>Any depth of entry is held until the same number of exits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHeld_UntilEveryEntryIsLeft() =>
        await Assert.That(static () => Gen.Int[1, 20].Sample(static depth =>
        {
            Lock gate = new();
            for (var level = 0; level < depth; level++)
            {
                PlotGate.Enter(gate);
            }

            var held = true;
            for (var level = 0; level < depth; level++)
            {
                held &= PlotGate.IsHeld(gate);
                PlotGate.Exit(gate);
            }

            return held && !PlotGate.IsHeld(gate);
        })).ThrowsNothing();
}
