// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GifLimits</c>.</summary>
public sealed class GifLimitsTests
{
    /// <summary>An image above the pixel limit is refused.</summary>
    /// <param name="width">The width of the image.</param>
    /// <param name="height">The height of the image.</param>
    /// <param name="limit">The most pixels allowed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(2, 3, 5)]
    public async Task EnsurePixels_RefusesALargeImage(int width, int height, long limit)
    {
        await Assert.That(() => GifLimits.EnsurePixels(width, height, limit + 1)).ThrowsNothing();
        await Assert.That(() => GifLimits.EnsurePixels(width, height, limit)).Throws<InvalidDataException>();
    }
}
