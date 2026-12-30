// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks segmented control selection.</summary>
public sealed partial class SegmentedControlTests
{
    /// <summary>Verifies selection works without a command and clearing the state removes the segments.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SegmentedControl_UnavailablePaths_RetainSafeState()
    {
        var segment = new SegmentItem("available", "Available");
        var segmented = new SegmentedControl { State = new([segment], segment.Key) };

        var selected = segmented.SelectSegment(segment.Key);
        segmented.State = null;
        var invalidSelection = segmented.SelectSegment("missing");

        await Assert.That(selected).IsTrue();
        await Assert.That(segmented.Children).IsEmpty();
        await Assert.That(invalidSelection).IsFalse();
    }
}
