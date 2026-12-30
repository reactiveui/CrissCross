// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using BusyOperation = CrissCross.Reactive.BusyOperation;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BusyOperation = CrissCross.BusyOperation;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the ring of a <c>BusyOverlay</c>.</summary>
public sealed partial class BusyOverlayPropertyTests
{
    /// <summary>The ring shows the share of an operation that reports progress, and turns for one that does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operation_WithAndWithoutProgress_DrivesTheRing()
    {
        var overlay = new BusyOverlay();
        var seen = string.Empty;

        await TestWindow.Show(overlay, () =>
        {
            var ring = TestWindow.Find<ProgressRing>(overlay, "PART_ProgressRing")!;
            overlay.Operation = new("Loading", progress: 0.5D);
            var determinate = $"{ring.IsIndeterminate} {ring.Progress}";
            overlay.Operation = new("Loading");
            var indeterminate = $"{ring.IsIndeterminate} {ring.Progress}";
            overlay.Operation = null;
            seen = $"{determinate}|{indeterminate}|{ring.IsIndeterminate} {ring.Progress}";
        });

        await Assert.That(seen).IsEqualTo("False 50|True 0|False 0");
    }
}
