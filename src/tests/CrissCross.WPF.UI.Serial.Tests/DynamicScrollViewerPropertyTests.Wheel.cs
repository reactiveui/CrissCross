// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the mouse wheel of the viewer.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>The height of the content.</summary>
    private const int ContentHeight = 100;

    /// <summary>The width and height of the viewer.</summary>
    private const int ViewportSize = 20;

    /// <summary>The viewer takes the wheel unless it may spill past an edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMouseWheel_LeavesTheWheelOnlyWhenSpilling()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (spill, up) =>
                {
                    WheeledViewer viewer = new() { IsScrollSpillEnabled = spill, Content = new FrameworkElement { Height = ContentHeight } };
                    _ = viewer.ApplyTemplate();
                    viewer.Measure(new(ViewportSize, ViewportSize));
                    viewer.Arrange(new(0, 0, ViewportSize, ViewportSize));
                    viewer.UpdateLayout();
                    if (up)
                    {
                        viewer.ScrollToTop();
                    }
                    else
                    {
                        viewer.ScrollToBottom();
                    }

                    viewer.UpdateLayout();
                    MouseWheelEventArgs args = new(Mouse.PrimaryDevice, 0, up ? 1 : -1) { RoutedEvent = UIElement.MouseWheelEvent };
                    viewer.Wheel(args);
                    return args.Handled != spill;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A viewer whose wheel handler the test can call.</summary>
    private sealed class WheeledViewer : DynamicScrollViewer
    {
        /// <summary>Turns the wheel.</summary>
        /// <param name="e">The turn.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Wheel(MouseWheelEventArgs e) => OnMouseWheel(e);
    }
}
