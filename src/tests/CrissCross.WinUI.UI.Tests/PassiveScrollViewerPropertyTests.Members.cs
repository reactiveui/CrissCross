// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using PassiveScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using PassiveScrollViewer = CrissCross.WinUI.UI.Controls.PassiveScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PassiveScrollViewer</c>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>The side of the viewer.</summary>
    private const int ViewerSide = 200;

    /// <summary>The extent is that of the content, and nothing before the viewer is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtentHeightAndExtentWidth_AreTheSizeOfTheContent() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[500, 900], Gen.Int[500, 900], Drawn.Of),
            static (panel, size) =>
            {
                var (width, height) = size;
                var viewer = new PassiveScrollViewer { Width = ViewerSide, Height = ViewerSide, Content = new NativeBorder { Width = width, Height = height } };
                var empty = viewer.ExtentHeight == 0 && viewer.ExtentWidth == 0;
                _ = ShownSamples.Place(panel, viewer);
                return empty && viewer.ExtentHeight >= height - 1 && viewer.ExtentWidth >= ViewerSide - 1;
            })).IsTrue();
}
