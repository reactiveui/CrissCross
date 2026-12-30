// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using NativeScrollViewer = System.Windows.Controls.ScrollViewer;
using ScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks when a scroll viewer leaves the wheel for its parent.</summary>
public sealed class ScrollSpillTests
{
    /// <summary>The height of the content.</summary>
    private const int ContentHeight = 100;

    /// <summary>The width and height of the viewer.</summary>
    private const int ViewportSize = 20;

    /// <summary>A viewer with nothing to scroll leaves the wheel, whichever way it turns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeavesWheel_WhenThereIsNothingToScroll()
    {
        var viewer = new NativeScrollViewer();
        var empty = ScrollSpill.LeavesWheel(viewer, false, 1) && ScrollSpill.LeavesWheel(viewer, false, -1);
        viewer.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        await Assert.That(empty && ScrollSpill.LeavesWheel(viewer, false, 1)).IsTrue();
    }

    /// <summary>A scrollable viewer keeps the wheel, except at the edge it moves towards when spilling.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeavesWheel_OnlyAtTheEdgeWhenSpilling()
    {
        var viewer = new NativeScrollViewer { Content = new FrameworkElement { Height = ContentHeight } };
        viewer.Measure(new(ViewportSize, ViewportSize));
        viewer.Arrange(new(0, 0, ViewportSize, ViewportSize));
        viewer.UpdateLayout();
        await Assert.That(!ScrollSpill.LeavesWheel(viewer, false, 1)
            && ScrollSpill.LeavesWheel(viewer, true, 1)
            && !ScrollSpill.LeavesWheel(viewer, true, -1)
            && !ScrollSpill.LeavesWheel(viewer, true, 0)).IsTrue();
    }

    /// <summary>A missing viewer is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeavesWheel_NeedsAViewer() =>
        await Assert.That(static () => ScrollSpill.LeavesWheel(null!, true, 1)).Throws<ArgumentNullException>();
}
