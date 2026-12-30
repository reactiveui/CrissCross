// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using Image = CrissCross.Reactive.WPF.UI.Controls.Image;
#else
using CrissCross.WPF.UI.Controls.BBCode;
using Image = CrissCross.WPF.UI.Controls.Image;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BbRemoteImage</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class BbRemoteImageTests
{
    /// <summary>A downloaded picture is shown, and a refused download leaves the image empty without an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoadAsync_ShowsThePictureOrNothing()
    {
        const int Side = 2;
        const int Limit = 4096;
        var content = Picture(Side);
        using var server = new LoopbackServer(content, content.Length);
        var shown = new Image();
        await BbRemoteImage.LoadAsync(shown, server.Address, Limit, Limit, CancellationToken.None);
        var refused = new Image();
        await BbRemoteImage.LoadAsync(refused, server.Address, 1, Limit, CancellationToken.None);
        await Assert.That(shown.Source is not null && refused.Source is null).IsTrue();
    }

    /// <summary>Encodes a square picture as a PNG file.</summary>
    /// <param name="side">The width and height in pixels.</param>
    /// <returns>The file content.</returns>
    internal static byte[] Picture(int side)
    {
        const int Dots = 96;
        const int BytesPerPixel = 4;
        var source = BitmapSource.Create(side, side, Dots, Dots, PixelFormats.Bgra32, null, new byte[side * side * BytesPerPixel], side * BytesPerPixel);
        PngBitmapEncoder encoder = new();
        encoder.Frames.Add(BitmapFrame.Create(source));
        using MemoryStream stream = new();
        encoder.Save(stream);
        return stream.ToArray();
    }
}
