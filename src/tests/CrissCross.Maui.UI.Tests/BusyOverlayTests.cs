// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the busy overlay state.</summary>
public sealed partial class BusyOverlayTests
{
    /// <summary>Verifies an operation with a blank title leaves the overlay idle.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BusyOverlay_BlankOperation_IsNotBusy()
    {
        var busyOverlay = new BusyOverlay { Operation = new(string.Empty) };

        await Assert.That(busyOverlay.IsBusy).IsFalse();
    }
}
