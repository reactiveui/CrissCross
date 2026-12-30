// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the positions given to isolines are changed through its methods.</summary>
public sealed class IsoLinesTests
{
    /// <summary>Checks added positions are kept until cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualPositions_AreAddedAndCleared()
    {
        Plottables.IsoLines lines = new();

        lines.AddManualPosition(new(1, "one"));
        var held = lines.ManualPositions.Count;
        lines.ClearManualPositions();

        await Assert.That(held).IsEqualTo(1);
        await Assert.That(lines.ManualPositions).IsEmpty();
    }
}
