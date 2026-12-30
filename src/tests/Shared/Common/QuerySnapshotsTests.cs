// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="QuerySnapshots"/>.</summary>
public sealed class QuerySnapshotsTests
{
    /// <summary>Checks a panel with no state submits the search text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateQueryState_WithoutAState_SubmitsTheSearchText()
    {
        const int Results = 4;
        var query = QuerySnapshots.CreateQueryState(null, "pump", Results);

        await Assert.That(query.Text).IsEqualTo("pump");
        await Assert.That(query.SubmittedText).IsEqualTo("pump");
        await Assert.That(query.ResultCount).IsEqualTo(Results);
    }

    /// <summary>Checks a grid with no state shows no rows and keeps the search text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateVisibleState_WithoutAState_HasNoRows()
    {
        var state = QuerySnapshots.CreateVisibleState(null, "pump");

        await Assert.That(state.Descriptors.Count).IsEqualTo(0);
        await Assert.That(state.SearchText).IsEqualTo("pump");
    }
}
