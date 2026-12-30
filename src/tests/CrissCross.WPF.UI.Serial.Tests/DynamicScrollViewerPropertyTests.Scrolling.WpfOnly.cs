// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what a shown viewer reports while it is scrolled and after.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>The size of the viewer.</summary>
    private const int ViewSize = 100;

    /// <summary>The size of what it shows.</summary>
    private const int ContentSize = 1000;

    /// <summary>A wait longer than the viewer allows, so it is cut to the longest one.</summary>
    private const int TooLong = 20_000;

    /// <summary>How far each step scrolls.</summary>
    private const int Step = 300;

    /// <summary>Verifies scrolling either way, forward and back, is reported until the wait after the last step ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scrolling_IsReportedUntilItStops()
    {
        var viewer = new DynamicScrollViewer
        {
            Width = ViewSize,
            Height = ViewSize,
            Timeout = TooLong,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Border { Width = ContentSize, Height = ContentSize },
        };
        var window = new Window { Content = viewer };
        try
        {
            window.Show();
            window.UpdateLayout();

            // Each step starts a wait of its own, and only the last one may end the report.
            foreach (var offset in new[] { Step, Step + Step, Step })
            {
                viewer.ScrollToHorizontalOffset(offset);
                viewer.ScrollToVerticalOffset(offset);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            }

            var scrolling = viewer.IsScrollingHorizontally && viewer.IsScrollingVertically;
            var ended = await UiWait.Until(viewer, () => !viewer.IsScrollingVertically, DynamicScrollViewer.IsScrollingVerticallyProperty)
                && await UiWait.Until(viewer, () => !viewer.IsScrollingHorizontally, DynamicScrollViewer.IsScrollingHorizontallyProperty);

            // Something else ends the report while the wait still runs.
            viewer.ScrollToHorizontalOffset(0);
            viewer.ScrollToVerticalOffset(0);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            viewer.IsScrollingHorizontally = false;
            viewer.IsScrollingVertically = false;
            viewer.Timeout = 1;
            viewer.ScrollToHorizontalOffset(Step);
            viewer.ScrollToVerticalOffset(Step);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(scrolling
                        && ended
                        && await UiWait.Until(viewer, () => !viewer.IsScrollingVertically, DynamicScrollViewer.IsScrollingVerticallyProperty)
                        && await UiWait.Until(viewer, () => !viewer.IsScrollingHorizontally, DynamicScrollViewer.IsScrollingHorizontallyProperty)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
