// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using NativeScrollViewer = System.Windows.Controls.ScrollViewer;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the wheel rule of scroll viewers.</summary>
public sealed class ScrollSpillPropertyTests
{
    /// <summary>The height of the content.</summary>
    private const int ContentHeight = 100;

    /// <summary>The width and height of the viewer.</summary>
    private const int ViewportSize = 20;

    /// <summary>A viewer scrolled anywhere in its range leaves the wheel only when spilling past the edge ahead.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeavesWheel_FollowsTheEdgeRule()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var viewer = new NativeScrollViewer { Content = new FrameworkElement { Height = ContentHeight } };
            viewer.Measure(new(ViewportSize, ViewportSize));
            viewer.Arrange(new(0, 0, ViewportSize, ViewportSize));
            viewer.UpdateLayout();
            Gen.Select(Gen.Int[0, ContentHeight], Gen.Bool, Gen.Int[-2, 2], Drawn.Of).Sample(
                (offset, spill, delta) =>
                {
                    viewer.ScrollToVerticalOffset(offset);
                    viewer.UpdateLayout();
                    var atTop = viewer.VerticalOffset == 0;
                    var atBottom = viewer.VerticalOffset >= viewer.ScrollableHeight;
                    var expected = spill && ((delta > 0 && atTop) || (delta < 0 && atBottom));
                    return ScrollSpill.LeavesWheel(viewer, spill, delta) == expected;
                },
                threads: 1);
            return true;
        }
    }
}
