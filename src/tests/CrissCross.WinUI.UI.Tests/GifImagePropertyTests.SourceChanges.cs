// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="GifImage"/> passes its source to the image of its template.</summary>
public sealed partial class GifImagePropertyTests
{
    /// <summary>The delay of a frame in hundredths of a second.</summary>
    private const int FrameDelay = 2;

    /// <summary>A speed that differs from the normal one.</summary>
    private const double DoubleSpeed = 2D;

    /// <summary>A new source loads, and a setting that leaves the address alone does not load it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_SetAfterTheTemplate_LoadsOnlyWhenTheAddressChanges()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        await using (var gif = new GifDrawingBuilder("..")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .ToStream())
        {
            await File.WriteAllBytesAsync(path, gif.ToArray());
        }

        var control = new GifImage { AutoStart = false };
        Uri? passed = null;
        var keptAnimator = false;
        var cleared = false;
        await TestWindow.Show(control, async () =>
        {
            var image = TestWindow.Find<Image>(control, "PART_Image")!;
            control.Source = new(path);
            passed = AnimationBehavior.GetSourceUri(image);
            _ = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is not null);
            var animator = AnimationBehavior.GetAnimator(image);

            control.AnimationSpeedRatio = DoubleSpeed;
            keptAnimator = ReferenceEquals(AnimationBehavior.GetAnimator(image), animator);
            control.Source = null;
            cleared = AnimationBehavior.GetSourceUri(image) is null && AnimationBehavior.GetAnimator(image) is null;
        });

        File.Delete(path);
        await Assert.That(passed).IsEqualTo(new(path));
        await Assert.That(keptAnimator).IsTrue();
        await Assert.That(cleared).IsTrue();
    }
}
