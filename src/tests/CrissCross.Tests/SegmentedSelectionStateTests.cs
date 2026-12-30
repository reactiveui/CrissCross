// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>SegmentedSelectionState</c>.</summary>
public sealed partial class SegmentedSelectionStateTests
{
    /// <summary>Provides the key used for unmatched lookup scenarios.</summary>
    private const string MissingKey = "missing";

    /// <summary>Checks a known key selects its item and an unknown one selects nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedKey_ResolvesOnlyAKnownItem()
    {
        var selected = new SegmentedSelectionState([new SegmentItem("one", "One"), new SegmentItem("two", "Two", false)], "one");
        var missing = new SegmentedSelectionState([new SegmentItem("one", "One")], MissingKey);
        await Assert.That(selected.HasSelection).IsTrue();
        await Assert.That(selected.GetItem(MissingKey)).IsNull();
        await Assert.That(missing.HasSelection).IsFalse();
    }

    /// <summary>Checks a state without items is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoItems_GivesAnEmptyState()
    {
        var segments = new SegmentedSelectionState([]);
        await Assert.That(segments.Items).IsEmpty();
    }
}
