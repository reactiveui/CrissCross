// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="QuerySnapshots"/>.</summary>
public sealed class QuerySnapshotsPropertyTests
{
    /// <summary>Checks a panel state builds the same query as the state model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateQueryState_MatchesTheStateModel() =>
        await Assert.That(static () => Gen.Select(Gen.String.Null(), Gen.Int[0, 100].Nullable(), Drawn.Of).Sample(static (text, results) =>
        {
            DataFilterPanelState panel = new(null);
            var expected = panel.ToSearchQueryState(text, results);
            var actual = QuerySnapshots.CreateQueryState(panel, text, results);
            return actual.Text == expected.Text
                && actual.SubmittedText == expected.SubmittedText
                && actual.ResultCount == expected.ResultCount
                && actual.ActiveFilters.Count == expected.ActiveFilters.Count;
        })).ThrowsNothing();

    /// <summary>Checks the visible state keeps the search text and the committing flag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateVisibleState_KeepsTheSearchAndTheCommitFlag() =>
        await Assert.That(static () => Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of).Sample(static (text, committing) =>
        {
            PropertyGridState grid = new(null, null, committing);
            var expected = new PropertyGridState(grid.Descriptors, text, committing);
            var actual = QuerySnapshots.CreateVisibleState(grid, text);
            return actual.SearchText == expected.SearchText && actual.IsCommitting == committing;
        })).ThrowsNothing();
}
