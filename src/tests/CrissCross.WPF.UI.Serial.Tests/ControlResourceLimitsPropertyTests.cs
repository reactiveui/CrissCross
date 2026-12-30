// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Controls.Decoding;
#endif
using Image = System.Windows.Controls.Image;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that every limit holds at its value and refuses one past it.</summary>
/// <remarks>The tests that replace <see cref="ControlResourceLimits.Default"/> do not run beside others.</remarks>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Verifies an animation is played at the pixel limit and refused one pixel past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumAnimationPixels_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumAnimationPixels = limit },
            static width => width,
            static async (width, own) =>
            {
                await using var stream = Animation(width);
                return await Loads(own, image => AnimationBehavior.SetSourceStream(image, stream));
            },
            static async width =>
            {
                await using var stream = Animation(width);
                return await Creates(() => BrushAnimator.CreateAsync(stream, new(1)));
            })).IsTrue();

    /// <summary>Verifies frames are kept in memory at the cache limit and decoded on demand one byte past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumFrameCacheBytes_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumFrameCacheBytes = limit },
            static width => width + width,
            CachesFrames,
            static width => CachesFrames(width, null))).IsTrue();

    /// <summary>Verifies an animation is downloaded at the limit and refused one byte past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumDownloadBytes_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumDownloadBytes = limit },
            static width => Animation(width).Length,
            static (width, own) => InNewCache(async _ =>
            {
                using var server = Server(width);
                return await Loads(own, image => image.SetValue(AnimationBehavior.SourceUriProperty, server.Address));
            }),
            static width => InNewCache(async _ =>
            {
                using var server = Server(width);
                return await Creates(() => BrushAnimator.CreateAsync(server.Address, new(1)));
            }))).IsTrue();

    /// <summary>Verifies older downloads are kept at the cache limit and deleted one byte past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumDownloadCacheBytes_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumDownloadCacheBytes = limit },
            static width => Animation(width).Length + width,
            static (width, own) => InNewCache(async folder =>
            {
                using var server = Server(width);
                var older = Older(folder, width);
                var loaded = await Loads(own, image => image.SetValue(AnimationBehavior.SourceUriProperty, server.Address));
                return loaded && File.Exists(older);
            }),
            static width => InNewCache(async folder =>
            {
                using var server = Server(width);
                var older = Older(folder, width);
                using var animator = await BrushAnimator.CreateAsync(server.Address, new(1));
                return File.Exists(older);
            }))).IsTrue();

    /// <summary>Verifies a still picture is shown at the pixel limit and refused one pixel past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImagePixels_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumImagePixels = limit },
            static width => width,
            static async (width, own) =>
            {
                await using var stream = new MemoryStream(Png(width));
                return await Loads(own, image => AnimationBehavior.SetSourceStream(image, stream));
            },
            static width => ShowsWebImage(width, null))).IsTrue();

    /// <summary>Verifies a web picture is shown at the byte limit and left out one byte past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImageBytes_IsHonoured() =>
        await Assert.That(await Check(
            static (width, limit) => new() { MaximumImageBytes = limit },
            static width => Png(width).Length,
            ShowsWebImage,
            static width => ShowsWebImage(width, null))).IsTrue();

    /// <summary>Verifies a block loads its picture under its own byte limit rather than the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImageBytes_OfABlock_ReplacesTheDefault()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int Width = 4;
            var before = ControlResourceLimits.Default;
            try
            {
                ControlResourceLimits.Default = new() { MaximumImageBytes = 1 };
                return await BlockShowsWebImage(Width, new() { MaximumImageBytes = Png(Width).Length });
            }
            finally
            {
                ControlResourceLimits.Default = before;
            }
        }
    }

    /// <summary>Verifies a block hangs up on a picture one byte over its own limit and shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImageBytes_OfABlock_RefusesALargerPicture()
    {
        const int Width = 4;
        var picture = Png(Width);
        using var server = new LoopbackServer(picture, picture.Length) { WithholdsBody = true };
        var limits = new ControlResourceLimits { MaximumImageBytes = picture.Length - 1 };
        var block = new BBCodeBlock { AllowRemoteImages = true, ResourceLimits = limits, BBCode = $"[img]{server.Address}[/img]" };

        // A block that took the picture would wait for the withheld body and keep the connection open.
        var image = FindImage(block)!;
        await Assert.That(await UiWait.Within(server.HungUp) && server.Requests == 1 && image.Source is null).IsTrue();
    }

    /// <summary>Verifies a tag is read as a tag at the length limit and kept as text one character past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumTagLength_IsHonoured() =>
        await Assert.That(await Check(
            static (length, limit) => new() { MaximumTagLength = (int)limit },
            static length => Tag(length).Length,
            static (length, own) => Task.FromResult(Rendered($"{Tag(length)}x[/color]", own) == "x"),
            static length => Task.FromResult(Rendered($"{Tag(length)}x[/color]", null) == "x"))).IsTrue();

    /// <summary>Verifies tags nest up to the depth limit and the next one stays as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNestingDepth_IsHonoured() =>
        await Assert.That(await Check(
            static (depth, limit) => new() { MaximumNestingDepth = (int)limit },
            static depth => depth,
            static (depth, own) => Task.FromResult(Rendered(Nested(depth), own) == "x"),
            static depth => Task.FromResult(Rendered(Nested(depth), null) == "x"))).IsTrue();

    /// <summary>Verifies the limit of snackbars wait and the oldest is dropped for one more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumQueuedMessages_IsHonoured() =>
        await Assert.That(await Check(
            static (count, limit) => new() { MaximumQueuedMessages = (int)limit },
            static count => count,
            static (count, own) => Task.FromResult(AllWait(count, own)),
            static count => Task.FromResult(AllWait(count, null)))).IsTrue();

    /// <summary>Verifies a navigation view follows its own history limit, or the default when it has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNavigationHistory_IsHonoured()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var before = ControlResourceLimits.Default;
            try
            {
                Gen.Int[1, Cases].Sample(
                    static limit =>
                    {
                        using var view = new NavigationView();
                        ControlResourceLimits.Default = new() { MaximumNavigationHistory = limit };
                        var followsDefault = NavigationView.SavedPathLimit(view.ResourceLimits) == limit;
                        view.ResourceLimits = new() { MaximumNavigationHistory = limit + 1 };
                        List<int> saved = [];
                        for (var i = 0; i <= NavigationView.SavedPathLimit(view.ResourceLimits); i++)
                        {
                            NavigationHistory.Save(saved, i, NavigationView.SavedPathLimit(view.ResourceLimits));
                        }

                        return followsDefault && saved.Count == limit + 1 && saved[0] == 1;
                    },
                    iter: Cases,
                    threads: 1);
                return true;
            }
            finally
            {
                ControlResourceLimits.Default = before;
            }
        }
    }

    /// <summary>Checks that input of generated sizes is accepted at a limit and refused one past it.</summary>
    /// <param name="create">Makes the limits for a size and a limit value.</param>
    /// <param name="measure">Gets how much of the limit input of a size uses.</param>
    /// <param name="onControl">Tries the input on a control with its own limits.</param>
    /// <param name="byDefault">Tries the input under the default limits.</param>
    /// <returns>True when both accepted and refused as expected.</returns>
    private static async Task<bool> Check(
        Func<int, long, ControlResourceLimits> create,
        Func<int, long> measure,
        Func<int, ControlResourceLimits, Task<bool>> onControl,
        Func<int, Task<bool>> byDefault)
    {
        const int Smallest = 2;
        const int Largest = 20;
        var before = ControlResourceLimits.Default;
        var sizes = Gen.Int[Smallest, Largest].Array[Cases].Single();
        try
        {
            foreach (var size in sizes)
            {
                var used = measure(size);
                if (!await onControl(size, create(size, used)) || await onControl(size, create(size, used - 1)))
                {
                    return false;
                }

                ControlResourceLimits.Default = create(size, used);
                var within = await byDefault(size);
                ControlResourceLimits.Default = create(size, used - 1);
                var past = await byDefault(size);
                ControlResourceLimits.Default = before;
                if (!within || past)
                {
                    return false;
                }
            }

            return true;
        }
        finally
        {
            ControlResourceLimits.Default = before;
        }
    }

    /// <summary>Makes a GIF of two frames, each one row of a width.</summary>
    /// <param name="width">The width.</param>
    /// <returns>The file.</returns>
    private static MemoryStream Animation(int width)
    {
        const byte GlobalTableOfFour = 0x81;
        const int Colors = 4;
        const byte Trailer = 0x3B;
        var builder = new GifBuilder().Header((ushort)width, 1, GlobalTableOfFour).ColorTable(Colors);
        _ = builder.Frame(GifFrameDisposalMethod.None, 0, new byte[width])
            .Frame(GifFrameDisposalMethod.None, 0, new byte[width]);
        return builder.Bytes(Trailer).ToStream();
    }

    /// <summary>Decides whether an animation keeps its frames, under its own limits or the default.</summary>
    /// <param name="width">The width of the animation.</param>
    /// <param name="own">The animation's limits, or null to follow the default.</param>
    /// <returns>True when the frames are kept.</returns>
    private static async Task<bool> CachesFrames(int width, ControlResourceLimits? own)
    {
        await using var stream = Animation(width);
        var metadata = await GifDataStream.ReadAsync(stream);
        return Animator.CachesFramesFor(true, metadata.Frames!, (own ?? ControlResourceLimits.Default).MaximumFrameCacheBytes);
    }

    /// <summary>Makes a PNG one row high.</summary>
    /// <param name="width">The width.</param>
    /// <returns>The file.</returns>
    private static byte[] Png(int width)
    {
        const int Dpi = 96;
        var bitmap = BitmapSource.Create(width, 1, Dpi, Dpi, PixelFormats.Gray8, null, new byte[width], width);
        PngBitmapEncoder encoder = new();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var written = new MemoryStream();
        encoder.Save(written);
        return written.ToArray();
    }

    /// <summary>Serves an animation.</summary>
    /// <param name="width">The width of the animation.</param>
    /// <returns>The server.</returns>
    private static LoopbackServer Server(int width)
    {
        using var animation = Animation(width);
        var body = animation.ToArray();
        return new(body, body.Length);
    }

    /// <summary>Runs work with an empty download cache folder.</summary>
    /// <param name="work">The work, given the folder.</param>
    /// <returns>The work's result.</returns>
    private static async Task<bool> InNewCache(Func<string, Task<bool>> work)
    {
        var before = AnimationBehavior.DownloadCacheLocation;
        var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
        AnimationBehavior.SetDownloadCacheLocation(folder.FullName);
        try
        {
            return await work(folder.FullName);
        }
        finally
        {
            AnimationBehavior.SetDownloadCacheLocation(before);
            folder.Delete(true);
        }
    }

    /// <summary>Puts an older download into the cache folder.</summary>
    /// <param name="folder">The folder.</param>
    /// <param name="length">Its length in bytes.</param>
    /// <returns>Its path.</returns>
    private static string Older(string folder, int length)
    {
        var path = Path.Combine(folder, new('0', DownloadCache.FileNameLength));
        File.WriteAllBytes(path, new byte[length]);
        File.SetLastWriteTimeUtc(path, new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        return path;
    }

    /// <summary>Gets whether an animator is made rather than refused.</summary>
    /// <param name="create">Makes the animator.</param>
    /// <returns>True when it is made.</returns>
    private static async Task<bool> Creates(Func<Task<BrushAnimator>> create)
    {
        try
        {
            using var animator = await create();
            return true;
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }

    /// <summary>Shows an image in a window and waits until it has loaded or failed.</summary>
    /// <param name="own">The image's limits.</param>
    /// <param name="setSource">Sets the source.</param>
    /// <returns>True when it loaded without an error.</returns>
    /// <exception cref="TimeoutException">The image reported neither in time.</exception>
    private static async Task<bool> Loads(ControlResourceLimits own, Action<Image> setSource)
    {
        var image = new Image();
        var outcome = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        AnimationBehavior.AddErrorHandler(image, (_, _) => outcome.TrySetResult(false));
        AnimationBehavior.AddLoadedHandler(
            image,
            (_, _) =>
            {
                if (outcome.Task.IsCompleted)
                {
                    return;
                }

                _ = outcome.TrySetResult(true);
            });
        AnimationBehavior.SetResourceLimits(image, own);
        setSource(image);
        var window = new Window { Content = image };
        try
        {
            window.Show();
            return await UiWait.Within(outcome.Task) ? await outcome.Task : throw new TimeoutException("The image did not report.");
        }
        finally
        {
            await Release(window, image);
        }
    }

    /// <summary>Takes an image out of its window, so it lets go of the file it is playing, and closes the window.</summary>
    /// <param name="window">The window.</param>
    /// <param name="image">The image it shows.</param>
    /// <returns>A task that completes when the image has been unloaded.</returns>
    /// <exception cref="TimeoutException">The image was not unloaded in time.</exception>
    private static async Task Release(Window window, Image image)
    {
        try
        {
            if (!image.IsLoaded)
            {
                return;
            }

            var unloaded = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            image.Unloaded += (_, _) => unloaded.TrySetResult(true);
            window.Content = null;
            if (!await UiWait.Within(unloaded.Task))
            {
                throw new TimeoutException("The image was not unloaded.");
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Loads a web picture as a block does, under its own limits or the default.</summary>
    /// <param name="width">The width of the picture.</param>
    /// <param name="own">The block's limits, or null to follow the default.</param>
    /// <returns>True when the picture is shown.</returns>
    private static async Task<bool> ShowsWebImage(int width, ControlResourceLimits? own)
    {
        var picture = Png(width);
        using var server = new LoopbackServer(picture, picture.Length);
        var limits = own ?? ControlResourceLimits.Default;
        var image = new Controls.Image();
        await BbRemoteImage.LoadAsync(image, server.Address, limits.MaximumImageBytes, limits.MaximumImagePixels, CancellationToken.None);
        return image.Source is not null;
    }

    /// <summary>Renders an image tag naming a web picture and waits for the picture to appear.</summary>
    /// <param name="width">The width of the picture.</param>
    /// <param name="own">The block's limits.</param>
    /// <returns>True when the picture is shown.</returns>
    private static async Task<bool> BlockShowsWebImage(int width, ControlResourceLimits own)
    {
        var picture = Png(width);
        using var server = new LoopbackServer(picture, picture.Length);
        var block = new BBCodeBlock { AllowRemoteImages = true, ResourceLimits = own, BBCode = $"[img]{server.Address}[/img]" };

        // The renderer draws pictures with the library's own image control.
        var image = FindImage(block)!;
        return await UiWait.Until(image, () => image.Source is not null, Controls.Image.SourceProperty);
    }

    /// <summary>Finds the first picture in a block.</summary>
    /// <param name="root">The element to search from.</param>
    /// <returns>The picture, or null.</returns>
    private static Controls.Image? FindImage(object root)
    {
        Queue<object> pending = new();
        pending.Enqueue(root);
        while (pending.Count > 0)
        {
            var element = pending.Dequeue();
            if (element is Controls.Image image)
            {
                return image;
            }

            if (element is not DependencyObject parent)
            {
                continue;
            }

            foreach (var child in LogicalTreeHelper.GetChildren(parent))
            {
                pending.Enqueue(child);
            }
        }

        return null;
    }

    /// <summary>Makes an opening color tag padded to a length.</summary>
    /// <param name="padding">The number of spaces added.</param>
    /// <returns>The tag.</returns>
    private static string Tag(int padding) => $"[color=red{new string(' ', padding)}]";

    /// <summary>Queues snackbars behind one on screen.</summary>
    /// <param name="count">The number queued.</param>
    /// <param name="own">The presenter's limits, or null to follow the default.</param>
    /// <returns>True when all of them wait.</returns>
    private static bool AllWait(int count, ControlResourceLimits? own)
    {
        var presenter = new ExposedSnackbarPresenter { ResourceLimits = own };
        presenter.AddToQue(new(presenter) { Timeout = TimeSpan.FromHours(1) });
        for (var i = 0; i < count; i++)
        {
            presenter.AddToQue(new(presenter) { Timeout = TimeSpan.FromHours(1) });
        }

        var waiting = presenter.Waiting.Count;
        presenter.Dispose();
        return waiting == count;
    }
}
