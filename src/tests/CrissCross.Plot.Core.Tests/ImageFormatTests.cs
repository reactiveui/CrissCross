// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ImageFormat</c>.</summary>
public sealed class ImageFormatTests
{
    /// <summary>Checks a plot refuses sizes and formats that it cannot draw.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidPicture_IsRefused()
    {
        using var plot = new Plot();

        await Assert.That(() => plot.GetImage(0, PlotImageCases.Height)).Throws<ArgumentException>();
        await Assert.That(() => plot.GetImage(PlotImageCases.Width, 0)).Throws<ArgumentException>();
        await Assert.That(() => plot.Save("unused.png", PlotImageCases.Width, PlotImageCases.Height, (ImageFormat)(-1))).Throws<Exception>();
    }
}
