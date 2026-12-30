// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rules of manual ticks.</summary>
public sealed class ManualTicksTests
{
    /// <summary>Different numbers of positions and labels are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfLengthsDiffer_RefusesOnlyDifferences()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () => ManualTicks.ThrowIfLengthsDiffer(1, 1)).ThrowsNothing();
            await Assert.That(static () => ManualTicks.ThrowIfLengthsDiffer(1, 0)).Throws<ArgumentException>()
                .WithMessage("positions must have same length as labels");
        }
    }
}
