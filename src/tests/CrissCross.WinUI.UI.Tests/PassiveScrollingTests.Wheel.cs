// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the passive viewers remember about the mouse wheel.</summary>
public sealed partial class PassiveScrollingTests
{
    /// <summary>A viewer remembers whether its content used the last wheel event.</summary>
    /// <param name="isUsed">Whether the content used it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task RecordContentWheel_KeepsWhetherTheContentUsedIt(bool isUsed)
    {
        IPassiveScrollHost viewer = new PassiveScrollViewer();

        PassiveScrolling.RecordContentWheel(viewer, !isUsed);
        PassiveScrolling.RecordContentWheel(viewer, isUsed);

        await Assert.That(viewer.ScrollState.IsWheelUsedByContent).IsEqualTo(isUsed);
    }

    /// <summary>A wheel event the content used, or a horizontal one, is left alone; one with nothing to scroll goes to the parent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TakeViewerWheel_LeavesTheContentAndHorizontalWheelsAlone()
    {
        const int delta = -120;
        IPassiveScrollHost viewer = new PassiveScrollViewer();
        var scroller = new Microsoft.UI.Xaml.Controls.ScrollViewer();

        PassiveScrolling.RecordContentWheel(viewer, true);
        var used = PassiveScrolling.TakeViewerWheel(viewer, scroller, false, delta);
        var isForgotten = !viewer.ScrollState.IsWheelUsedByContent;
        var horizontal = PassiveScrolling.TakeViewerWheel(viewer, scroller, true, delta);
        var passed = PassiveScrolling.TakeViewerWheel(viewer, scroller, false, delta);

        await Assert.That(used).IsNull();
        await Assert.That(isForgotten).IsTrue();
        await Assert.That(horizontal).IsNull();
        await Assert.That(passed).IsFalse();
    }
}
