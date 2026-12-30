// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using ScrollChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ScrollChangedEventArgs;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ScrollChangedEventArgs = CrissCross.WinUI.UI.Controls.ScrollChangedEventArgs;
using Subject = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reports of <c>DynamicScrollViewer</c>.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>The side of a shown viewer.</summary>
    private const double ViewerSide = 100D;

    /// <summary>Every report reaches the handlers, and the bar visibilities are those of their properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnScrollChangedAndComputedVerticalScrollBarVisibilityPropertyAndComputedHorizontalScrollBarVisibilityProperty_ReportTheContent() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[10, 400], Gen.Int[10, 400], Drawn.Of),
            static (panel, size) =>
            {
                var (width, height) = size;
                var viewer = new Subject { Width = ViewerSide, Height = ViewerSide };
                var events = 0;
                viewer.ScrollChanged += (_, _) => events++;
                _ = ShownSamples.Place(panel, viewer);
                viewer.Content = new NativeGrid { Width = width, Height = height };
                panel.UpdateLayout();
                return events > 0
                    && (Microsoft.UI.Xaml.Visibility)viewer.GetValue(Subject.ComputedVerticalScrollBarVisibilityProperty) == viewer.ComputedVerticalScrollBarVisibility
                    && (Microsoft.UI.Xaml.Visibility)viewer.GetValue(Subject.ComputedHorizontalScrollBarVisibilityProperty) == viewer.ComputedHorizontalScrollBarVisibility;
            })).IsTrue();
}
