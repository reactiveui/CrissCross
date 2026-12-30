// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DynamicScrollViewer</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class DynamicScrollViewerTests
{
    /// <summary>Without a wait, the axis that scrolled is marked and cleared again, and the other is left alone.</summary>
    /// <param name="isVertical">Whether the vertical axis scrolled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ShowScrollingAsync_WithoutAWait_MarksAndClearsItsAxis(bool isVertical)
    {
        var viewer = new DynamicScrollViewer { Timeout = -1, IsScrollingVertically = true, IsScrollingHorizontally = true };

        await DynamicScrollViewer.ShowScrollingAsync(viewer, isVertical);

        await Assert.That(viewer.IsScrollingVertically == !isVertical && viewer.IsScrollingHorizontally == isVertical).IsTrue();
    }
}
