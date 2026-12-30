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
}
