// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>BusyOverlay</c>.</summary>
public sealed partial class BusyOverlayTests
{
    /// <summary>Verifies that the busy overlay reflects the active operation's visibility and progress.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BusyOverlay_ActiveOperation_ProjectsBusyState()
    {
        var overlay = new BusyOverlay { Operation = new("Saving", "Writing values", progress: BusyOperationProgress) };

        await Assert.That(overlay.IsBusy).IsTrue();
    }
}
