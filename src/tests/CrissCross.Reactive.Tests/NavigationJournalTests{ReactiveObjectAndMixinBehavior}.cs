// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="NavigationJournal"/>.</summary>
public sealed class NavigationJournalTests
{
    /// <summary>Verifies forward-navigation boundaries and journal clearing use their documented empty state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationJournal_HandlesForwardBoundariesAndClear()
    {
        var journal = new List<string> { "home" };
        var currentIndex = -1;

        var movesFromBeforeStart = NavigationJournal.TryMoveForward(journal, currentIndex, out var unchangedIndex, out var missingEntry);
        currentIndex = 0;
        var movesFromFinalEntry = NavigationJournal.TryMoveForward(journal, currentIndex, out var finalIndex, out var finalEntry);
        NavigationJournal.Clear(journal, ref currentIndex);

        await Assert.That(movesFromBeforeStart).IsFalse();
        await Assert.That(unchangedIndex).IsEqualTo(-1);
        await Assert.That(missingEntry).IsNull();
        await Assert.That(movesFromFinalEntry).IsFalse();
        await Assert.That(finalIndex).IsEqualTo(0);
        await Assert.That(finalEntry).IsNull();
        await Assert.That(journal).IsEmpty();
        await Assert.That(currentIndex).IsEqualTo(-1);
    }
}
