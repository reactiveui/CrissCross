// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
using Size = Avalonia.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>ImageIcon</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ImageIconPropertyTests
{
    /// <summary>The number of dots per inch of a screen.</summary>
    private const double Dpi = 96;

    /// <summary>Checks picture and path icons take the size of their content and draw it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageAndPathIcons_TakeTheSizeOfTheirContent()
    {
        const int width = 6;
        const int height = 4;
        using var bitmap = new WriteableBitmap(new(width, height), new(Dpi, Dpi), PixelFormat.Bgra8888, AlphaFormat.Premul);
        var image = new ImageIcon();
        var path = new PathIcon();
        var panel = new global::Avalonia.Controls.StackPanel { Orientation = global::Avalonia.Layout.Orientation.Horizontal, Children = { image, path } };
        using var host = new ControlHost(panel);
        using var frame = global::Avalonia.Headless.HeadlessWindowExtensions.CaptureRenderedFrame(host.Window);
        await Assert.That(image.DesiredSize).IsEqualTo(default(Size));
        await Assert.That(path.DesiredSize).IsEqualTo(default(Size));

        image.Source = bitmap;
        path.Data = new RectangleGeometry(new(0, 0, width, height));
        path.Foreground = Brushes.Red;
        Dispatcher.UIThread.RunJobs();
        using var drawn = global::Avalonia.Headless.HeadlessWindowExtensions.CaptureRenderedFrame(host.Window);

        var expected = new Size(width, height);
        await Assert.That(image.Source).IsSameReferenceAs(bitmap);
        await Assert.That(image.DesiredSize).IsEqualTo(expected);
        await Assert.That(path.DesiredSize).IsEqualTo(expected);
        await Assert.That(() => path.Render(null!)).Throws<ArgumentNullException>();
    }
}
