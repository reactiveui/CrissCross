// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Input;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="TitleBarPointer"/> with a maximize button.</summary>
public sealed class TitleBarPointerTests
{
    /// <summary>The longest wait for the queued report, in seconds.</summary>
    private const int Patience = 10;

    /// <summary>The maximize button is hovered while the pointer is over its region only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnteredAndExited_HoverTheMaximizeButtonOnly()
    {
        var button = new TitleBarButton();
        var state = new TitleBarRegionsState { AppliedInteractive = [], MaximizeButton = button, WasMaximized = true };
        TitleBarPointer.Entered(in state, NonClientRegionKind.Caption);
        var elsewhere = button.IsHovered;
        TitleBarPointer.Entered(in state, NonClientRegionKind.Maximize);
        var entered = button.IsHovered;
        var kept = TitleBarPointer.Exited(in state, NonClientRegionKind.Caption);
        var stillHovered = button.IsHovered;
        var left = TitleBarPointer.Exited(in state, NonClientRegionKind.Maximize);
        var seen = new MaximizeHoverState(elsewhere, entered, kept.WasMaximized, stillHovered, button.IsHovered, left.WasMaximized);

        await Assert.That(seen).IsEqualTo(new (false, true, true, true, false, null));
    }

    /// <summary>A click is reported later with the state at the press, and nothing is queued without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Report_QueuesOnlyAClick()
    {
        TaskCompletionSource<bool> reported = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var queue = DispatcherQueue.GetForCurrentThread();
        Action<bool> report = reported.SetResult;
        var queued = new QueuedReports(TitleBarPointer.Report(queue, report, null), TitleBarPointer.Report(queue, null, true), TitleBarPointer.Report(queue, report, true));

        await Assert.That(queued).IsEqualTo(new (false, false, true));
        await Assert.That(await reported.Task.WaitAsync(TimeSpan.FromSeconds(Patience))).IsTrue();
    }
}
