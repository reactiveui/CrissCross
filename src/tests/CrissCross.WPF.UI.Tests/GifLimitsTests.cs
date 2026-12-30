// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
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
