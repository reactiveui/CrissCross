// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="VirtualizingWrapPanel"/> against its scroll viewer.</summary>
public sealed partial class VirtualizingWrapPanelTests
{
    /// <summary>The size of the viewer before it changes.</summary>
    private const double Large = 300D;

    /// <summary>The smaller size.</summary>
    private const double Small = 200D;

    /// <summary>The cache around the visible area, in pixels.</summary>
    private const double CachePixels = 100D;

    /// <summary>A panel without a scroll viewer accepts an offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetHorizontalOffset_WithoutAScrollViewer_Succeeds()
    {
        var panel = new VirtualizingWrapPanel();

        await Assert.That(() => panel.SetHorizontalOffset(Small)).ThrowsNothing();
        await Assert.That(panel.ScrollOwner).IsNull();
    }

    /// <summary>A new size of the scroll viewer changes a cache that is measured in pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollOwner_Resized_UpdatesTheCache()
    {
        var content = new Microsoft.UI.Xaml.Controls.Border { Width = Large, Height = Large + Large };
        var viewer = new ScrollViewer { Width = Large, Height = Large, Content = content };
        var panel = new VirtualizingWrapPanel { CacheLengthUnit = VirtualizationCacheLengthUnit.Pixel, CacheLength = CachePixels };
        var followed = false;
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => viewer.ViewportHeight > 0D);
            panel.ScrollOwner = viewer;
            var before = panel.VerticalCacheLength;
            viewer.Width = Small;
            viewer.Height = Small;
            followed = await TestWindow.WaitUntil(() => panel.VerticalCacheLength > before);
        });

        await Assert.That(followed).IsTrue();
    }
}
