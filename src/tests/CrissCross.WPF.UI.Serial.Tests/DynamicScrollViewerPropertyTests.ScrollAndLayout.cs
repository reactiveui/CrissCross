// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>DynamicScrollViewer</c>.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>The height of the scrolling viewport.</summary>
    internal const int Viewport = 100;

    /// <summary>The size of the large content, in viewports.</summary>
    private const int LargeContent = 4;

    /// <summary>The time a viewer stays marked as scrolling, in milliseconds.</summary>
    private const int ScrollTimeoutMilliseconds = 25;

    /// <summary>Verifies a large scroll marks the viewer as scrolling and the mark clears after the timeout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DynamicScrollViewer_MarksScrolling()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var viewer = new ProbeDynamic
            {
                Width = Viewport,
                Height = Viewport,
                MinimalChange = 1,
                Timeout = ScrollTimeoutMilliseconds,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new Box { Width = LargeContent * Viewport, Height = LargeContent * Viewport },
            };
            var window = new Window { Content = viewer };
            try
            {
                window.Show();
                viewer.ScrollToVerticalOffset(Viewport);
                viewer.ScrollToHorizontalOffset(Viewport);
                viewer.UpdateLayout();
                var marked = viewer.IsScrollingVertically && viewer.IsScrollingHorizontally;
                var cleared = await UiWait.Until(
                    viewer,
                    () => !viewer.IsScrollingVertically && !viewer.IsScrollingHorizontally,
                    Ui.DynamicScrollViewer.IsScrollingVerticallyProperty,
                    Ui.DynamicScrollViewer.IsScrollingHorizontallyProperty);
                return marked && cleared && viewer.Changes > 0;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A dynamic viewer that counts scroll changes.</summary>
    [DebuggerDisplay("ProbeDynamic: {VerticalOffset}")]
    private sealed class ProbeDynamic : Ui.DynamicScrollViewer
    {
        /// <summary>Gets the number of scroll changes.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnScrollChanged(ScrollChangedEventArgs e)
        {
            base.OnScrollChanged(e);
            Changes++;
        }
    }
}
