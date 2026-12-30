// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>SegmentedControl</c>.</summary>
public sealed partial class SegmentedControlTests
{
    /// <summary>Verifies that the segment state supplies the rendered buttons and that a click sends the segment key.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SegmentedControl_State_RendersSegmentsAndInvokesSelectionCommand()
    {
        var command = new CaptureCommand();
        var target = new SegmentedControl { SelectionCommand = command, State = new([new SegmentItem("open", "Open"), new SegmentItem(ClosedSegmentKey, "Closed")], "open"), };

        _ = target.SelectSegment(ClosedSegmentKey);

        await Assert.That(target.Children.Count).IsEqualTo(ExpectedRenderedItemCount);
        await Assert.That(target.SelectedKey).IsEqualTo(ClosedSegmentKey);
        await Assert.That(GetButtonTexts(target)).IsEquivalentTo(["Open", "Closed"]);
        await Assert.That(command.LastParameter).IsEqualTo(ClosedSegmentKey);
    }
}
