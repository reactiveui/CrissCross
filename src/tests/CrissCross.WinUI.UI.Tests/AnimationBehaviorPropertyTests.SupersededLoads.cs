// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media.Imaging;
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

/// <summary>Checks what <see cref="AnimationBehavior"/> does with loads that a later load replaced, and in a designer.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>A request number that no image has reached.</summary>
    private const int LaterRequest = 99;

    /// <summary>The number of frames in the animation.</summary>
    private const int Frames = 2;

    /// <summary>The delay of a frame in hundredths of a second.</summary>
    private const int ShortDelay = 2;

    /// <summary>The percentage of a finished download.</summary>
    private const int Downloaded = 100;

    /// <summary>A one pixel PNG image.</summary>
    private const string SinglePixelPng = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhWpRnQAAAABJRU5ErkJggg==";

    /// <summary>The source of a load that was replaced must not reach the image.</summary>
    /// <param name="kind">The kind of source.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("gif")]
    [Arguments("png")]
    [Arguments("broken")]
    public async Task LoadAsync_OfAReplacedRequest_LeavesTheImageAlone(string kind)
    {
        var image = new Image();
        var reports = 0;
        AnimationBehavior.AddLoadedHandler(image, (_, _) => reports++);
        AnimationBehavior.AddErrorHandler(image, (_, _) => reports++);
        await using Stream stream = kind switch
        {
            "gif" => TwoFrameGif(),
            "png" => new MemoryStream(Convert.FromBase64String(SinglePixelPng)),
            _ => new MemoryStream("GIF89a"u8.ToArray()),
        };
        AnimationBehavior.SetSourceStream(image, stream);

        await AnimationBehavior.LoadAsync(image, LaterRequest, false);

        await Assert.That(image.Source).IsNull();
        await Assert.That(AnimationBehavior.GetAnimator(image)).IsNull();
        await Assert.That(reports).IsEqualTo(0);
    }

    /// <summary>A stream that already buffers its reads plays like any other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoadAsync_OfABufferedStream_ShowsTheAnimation()
    {
        var image = new Image();
        await using var stream = new BufferedStream(TwoFrameGif());
        AnimationBehavior.SetAutoStart(image, false);
        AnimationBehavior.SetSourceStream(image, stream);

        await AnimationBehavior.LoadAsync(image, 0, false);

        using var animator = AnimationBehavior.GetAnimator(image);
        await Assert.That(animator!.FrameCount).IsEqualTo(Frames);
        await Assert.That(image.Source).IsNotNull();
    }

    /// <summary>A designer shows a GIF still unless the image asks to animate there.</summary>
    /// <param name="animateInDesigner">The setting of the image.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task LoadAsync_InADesigner_AnimatesOnlyWhenAsked(bool animateInDesigner)
    {
        var image = new Image();
        var loaded = 0;
        AnimationBehavior.AddLoadedHandler(image, (_, _) => loaded++);
        await using var stream = TwoFrameGif();
        AnimationBehavior.SetAutoStart(image, false);
        AnimationBehavior.SetAnimateInDesignMode(image, animateInDesigner);
        AnimationBehavior.SetSourceStream(image, stream);

        await AnimationBehavior.LoadAsync(image, 0, true);

        using var animator = AnimationBehavior.GetAnimator(image);
        await Assert.That(animator is not null).IsEqualTo(animateInDesigner);
        await Assert.That(image.Source is BitmapImage).IsEqualTo(!animateInDesigner);
        await Assert.That(loaded).IsEqualTo(1);
    }

    /// <summary>A change of the design-mode setting loads the image again only in a designer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReloadForDesigner_OnScreen_ReloadsOnlyInADesigner()
    {
        var image = new Image();
        await using var stream = TwoFrameGif();
        var keptOutside = false;
        var reloadedInside = false;
        await TestWindow.Show(image, async () =>
        {
            AnimationBehavior.SetAutoStart(image, false);
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is not null);
            var first = AnimationBehavior.GetAnimator(image);

            AnimationBehavior.ReloadForDesigner(image, false);
            AnimationBehavior.ReloadForDesigner(new Microsoft.UI.Xaml.Controls.Grid(), true);
            keptOutside = ReferenceEquals(AnimationBehavior.GetAnimator(image), first);

            AnimationBehavior.ReloadForDesigner(image, true);
            reloadedInside = await TestWindow.WaitUntil(
                () => AnimationBehavior.GetAnimator(image) is { } next && !ReferenceEquals(next, first));
            AnimationBehavior.SetSourceStream(image, null);
        });

        await Assert.That(keptOutside).IsTrue();
        await Assert.That(reloadedInside).IsTrue();
    }

    /// <summary>An image that moves within its window keeps playing the same animation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnImageUnloaded_OfAMovedImage_KeepsTheAnimation()
    {
        var image = new Image();
        var first = new Microsoft.UI.Xaml.Controls.Grid();
        var second = new Microsoft.UI.Xaml.Controls.Grid();
        var root = new Microsoft.UI.Xaml.Controls.StackPanel();
        first.Children.Add(image);
        root.Children.Add(first);
        root.Children.Add(second);
        await using var stream = TwoFrameGif();
        var keptAfterMove = false;
        var keptAfterLateEvent = false;
        await TestWindow.Show(root, async () =>
        {
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is not null);
            var animator = AnimationBehavior.GetAnimator(image);

            var late = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            image.Unloaded += (_, _) => _ = late.TrySetResult();
            _ = first.Children.Remove(image);
            second.Children.Add(image);
            _ = await UiWait.Within(late.Task);
            keptAfterMove = ReferenceEquals(AnimationBehavior.GetAnimator(image), animator);
            AnimationBehavior.OnImageUnloaded(image, new());
            keptAfterLateEvent = ReferenceEquals(AnimationBehavior.GetAnimator(image), animator);
            AnimationBehavior.SetSourceStream(image, null);
        });

        await Assert.That(keptAfterMove).IsTrue();
        await Assert.That(keptAfterLateEvent).IsTrue();
    }

    /// <summary>A download tells the image how far it has got.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetSourceUri_OfAWebAddress_ReportsTheDownload()
    {
        await using var gif = TwoFrameGif();
        var content = gif.ToArray();
        using var server = new LoopbackServer(content, content.Length);
        var address = new Uri($"{server.Address}?{Guid.NewGuid():N}");
        var image = new Image();
        List<int> reported = [];
        var complete = false;
        await TestWindow.Show(image, async () =>
        {
            AnimationBehavior.AddDownloadProgressHandler(image, (_, args) => reported.Add(args.Progress));
            AnimationBehavior.SetSourceUri(image, address);
            complete = await TestWindow.WaitUntil(() => reported.Contains(Downloaded) && AnimationBehavior.GetAnimator(image) is not null);
            AnimationBehavior.SetSourceUri(image, null);
        });

        File.Delete(Path.Combine(AnimationBehavior.DownloadCacheLocation, UriLoader.GetCacheFileName(address)));
        await Assert.That(complete).IsTrue();
    }

    /// <summary>An object that is not an element has no handlers to add or remove.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_OnAnObjectThatIsNotAnElement_AreIgnored()
    {
        var target = new Microsoft.UI.Xaml.Media.SolidColorBrush();

        await Assert.That(() =>
        {
            AnimationCompletedEventHandler completed = static (_, _) => { };
            AnimationStartedEventHandler started = static (_, _) => { };
            Controls.DownloadProgressEventHandler downloaded = static (_, _) => { };
            AnimationErrorEventHandler failed = static (_, _) => { };
            AnimationLoadedEventHandler loaded = static (_, _) => { };
            AnimationBehavior.AddAnimationCompletedHandler(target, completed);
            AnimationBehavior.AddAnimationStartedHandler(target, started);
            AnimationBehavior.AddDownloadProgressHandler(target, downloaded);
            AnimationBehavior.AddErrorHandler(target, failed);
            AnimationBehavior.AddLoadedHandler(target, loaded);
            AnimationBehavior.RemoveAnimationCompletedHandler(target, completed);
            AnimationBehavior.RemoveAnimationStartedHandler(target, started);
            AnimationBehavior.RemoveDownloadProgressHandler(target, downloaded);
            AnimationBehavior.RemoveErrorHandler(target, failed);
            AnimationBehavior.RemoveLoadedHandler(target, loaded);
        }).ThrowsNothing();
    }

    /// <summary>Makes a two frame animation that plays once.</summary>
    /// <returns>The stream of the animation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static MemoryStream TwoFrameGif() =>
        new GifDrawingBuilder("..")
            .Application("NETSCAPE2.0", 1, 1, 0)
            .Control(GifFrameDisposalMethod.None, ShortDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, ShortDelay)
            .Frame("34")
            .ToStream();
}
