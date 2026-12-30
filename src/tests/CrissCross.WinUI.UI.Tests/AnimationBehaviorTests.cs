// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="AnimationBehavior"/> and the animators that it and users create.</summary>
public sealed class AnimationBehaviorTests
{
    /// <summary>The delay of a frame in hundredths of a second.</summary>
    private const int FrameDelay = 2;

    /// <summary>The percentage of a download report.</summary>
    private const int Percentage = 40;

    /// <summary>The repeats that replace the setting of the file.</summary>
    private const int Repeats = 2;

    /// <summary>A one pixel PNG image.</summary>
    private const string PngImage = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhWpRnQAAAABJRU5ErkJggg==";

    /// <summary>Handlers hear their events as the events travel up the tree, until removed or the event is handled.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Handlers_HearTheirEventsUntilRemoved()
    {
        var seen = string.Empty;
        var image = new Image();
        var parent = new Grid();
        parent.Children.Add(image);
        await TestWindow.Show(parent, () =>
        {
            List<string> heard = [];
            var handle = false;
            AnimationCompletedEventHandler completed = (_, args) => heard.Add($"completed {ReferenceEquals(args.Source, image)}");
            AnimationStartedEventHandler started = (_, args) => heard.Add($"started {ReferenceEquals(args.Source, image)}");
            DownloadProgressEventHandler downloaded = (_, args) => heard.Add($"progress {args.Progress}");
            AnimationErrorEventHandler failed = (_, args) => heard.Add($"{args.Kind} {args.Exception.Message}");
            AnimationLoadedEventHandler loaded = (_, _) => heard.Add("loaded");
            AnimationLoadedEventHandler first = (_, args) => args.Handled = handle;
            AnimationBehavior.AddLoadedHandler(image, first);
            AnimationBehavior.AddAnimationCompletedHandler(parent, completed);
            AnimationBehavior.AddAnimationStartedHandler(parent, started);
            AnimationBehavior.AddDownloadProgressHandler(parent, downloaded);
            AnimationBehavior.AddErrorHandler(parent, failed);
            AnimationBehavior.AddLoadedHandler(parent, loaded);

            void Raise()
            {
                AnimationBehavior.Raise(image, new AnimationCompletedEventArgs(image));
                AnimationBehavior.Raise(image, new AnimationStartedEventArgs(image));
                AnimationBehavior.Raise(image, new DownloadProgressEventArgs(image, Percentage));
                AnimationBehavior.Raise(image, new AnimationErrorEventArgs(image, new InvalidOperationException("broken"), AnimationErrorKind.Rendering));
                AnimationBehavior.Raise(image, new AnimationLoadedEventArgs(image));
            }

            Raise();
            handle = true;
            AnimationBehavior.Raise(image, new AnimationLoadedEventArgs(image));
            AnimationBehavior.RemoveAnimationCompletedHandler(parent, completed);
            AnimationBehavior.RemoveAnimationStartedHandler(parent, started);
            AnimationBehavior.RemoveDownloadProgressHandler(parent, downloaded);
            AnimationBehavior.RemoveErrorHandler(parent, failed);
            AnimationBehavior.RemoveLoadedHandler(parent, loaded);
            AnimationBehavior.RemoveLoadedHandler(image, first);
            Raise();
            seen = string.Join("|", heard);
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("completed True|started True|progress 40|Rendering broken|loaded");
    }

    /// <summary>An image that is not loaded keeps its settings and creates no animator.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Settings_AreKeptOffScreen()
    {
        var image = new Image();
        await using var stream = new MemoryStream();
        var address = new Uri("https://example.com/image.gif");
        var limits = ControlResourceLimits.Default;
        AnimationBehavior.SetSourceUri(image, address);
        AnimationBehavior.SetSourceStream(image, stream);
        AnimationBehavior.SetRepeatBehavior(image, new(Repeats));
        AnimationBehavior.SetCacheFramesInMemory(image, true);
        AnimationBehavior.SetAnimateInDesignMode(image, true);
        AnimationBehavior.SetAutoStart(image, false);
        AnimationBehavior.SetAnimationSpeedRatio(image, Repeats);
        AnimationBehavior.SetAnimationDuration(image, new Duration(TimeSpan.FromSeconds(1)));
        AnimationBehavior.SetResourceLimits(image, limits);
        var kept = AnimationBehavior.GetSourceUri(image) == address
            && ReferenceEquals(AnimationBehavior.GetSourceStream(image), stream)
            && AnimationBehavior.GetRepeatBehavior(image) == new RepeatBehavior(Repeats)
            && AnimationBehavior.GetCacheFramesInMemory(image)
            && AnimationBehavior.GetAnimateInDesignMode(image)
            && !AnimationBehavior.GetAutoStart(image)
            && AnimationBehavior.GetAnimationSpeedRatio(image) is Repeats
            && AnimationBehavior.GetAnimationDuration(image)!.Value.TimeSpan == TimeSpan.FromSeconds(1)
            && ReferenceEquals(AnimationBehavior.GetResourceLimits(image), limits);
        var idle = AnimationBehavior.GetAnimator(image) is null && image.Source is null;
        AnimationBehavior.SetSourceStream(image, null);
        AnimationBehavior.SetSourceUri(image, null);
        var before = AnimationBehavior.DownloadCacheLocation;
        var folder = Path.Combine(Path.GetTempPath(), "gif-cache");
        AnimationBehavior.SetDownloadCacheLocation(folder);
        var changed = AnimationBehavior.DownloadCacheLocation == folder;
        AnimationBehavior.SetDownloadCacheLocation(before);
        var seen = ($"{kept} {idle} {changed}");

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>A loaded image plays its stream to the end, and can play and rewind it again.</summary>
    /// <param name="cache">Whether the frames are kept in memory.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task SourceStream_PlaysToTheEnd(bool cache)
    {
        var seen = string.Empty;
        var image = new Image();
        var parent = new Grid();
        parent.Children.Add(image);
        await TestWindow.Show(parent, async () =>
        {
            var started = 0;
            var completed = 0;
            var loaded = 0;
            AnimationBehavior.AddAnimationStartedHandler(image, (_, _) => started++);
            AnimationBehavior.AddAnimationCompletedHandler(image, (_, _) => completed++);
            AnimationBehavior.AddLoadedHandler(image, (_, _) => loaded++);
            await using var stream = Animation(1);
            AnimationBehavior.SetCacheFramesInMemory(image, cache);
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => completed == 1);
            var animator = AnimationBehavior.GetAnimator(image)!;
            var changes = 0;
            EventHandler count = (_, _) => changes++;
            animator.CurrentFrameChanged += count;
            var played = $"{loaded} {started} {completed} {animator.FrameCount} {animator.IsComplete} {image.Source is not null}";

            animator.Play();
            _ = await TestWindow.WaitUntil(() => completed == Repeats);
            var again = $"{started} {completed} {changes > 0}";

            AnimationBehavior.SetAnimationSpeedRatio(image, Repeats);
            AnimationBehavior.SetAnimationDuration(image, new Duration(TimeSpan.FromMilliseconds(Percentage)));
            AnimationBehavior.SetRepeatBehavior(image, RepeatBehavior.Forever);
            AnimationBehavior.SetRepeatBehavior(image, RepeatBehavior.Forever);
            animator.Play();
            animator.Play();
            animator.Rewind();
            animator.Pause();
            var paused = animator.IsPaused;
            animator.Rewind();
            _ = await TestWindow.WaitUntil(() => animator.CurrentFrameIndex == 0);
            var text = animator.ToString()!.StartsWith("GIF: ", StringComparison.Ordinal);
            animator.CurrentFrameChanged -= count;

            _ = parent.Children.Remove(image);
            var released = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is null && image.Source is null);
            animator.Play();
            animator.Rewind();
            animator.Dispose();
            parent.Children.Add(image);
            var back = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is not null);
            AnimationBehavior.SetSourceStream(image, null);
            var cleared = AnimationBehavior.GetAnimator(image) is null && image.Source is null;
            seen = $"{played}|{again}|{paused} {text} {released} {back} {cleared}";
        });

        await Assert.That(seen).IsEqualTo("1 1 1 2 True True|2 2 True|True True True True True");
    }

    /// <summary>Without automatic start the first frame is shown, and a stream that fails then reports it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoStart_Off_ShowsTheFirstFrameAndReportsRenderingErrors()
    {
        var seen = string.Empty;
        var image = new Image();
        await TestWindow.Show(image, async () =>
        {
            List<AnimationErrorKind> errors = [];
            AnimationBehavior.AddErrorHandler(image, (_, args) => errors.Add(args.Kind));
            await using var stream = Animation(0);
            AnimationBehavior.SetAutoStart(image, false);
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is not null);
            var animator = AnimationBehavior.GetAnimator(image)!;
            var waiting = $"{animator.CurrentFrameIndex} {animator.IsPaused} {animator.IsComplete} {errors.Count}";
            await stream.DisposeAsync();
            animator.Play();
            _ = await TestWindow.WaitUntil(() => errors.Count > 0);
            animator.Rewind();
            seen = $"{waiting}|{errors[0]}";
            AnimationBehavior.SetSourceStream(image, null);
        });

        await Assert.That(seen).IsEqualTo("0 True False 0|Rendering");
    }

    /// <summary>An image that is not a GIF is shown still, and one that cannot be read reports a loading error.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Sources_ThatAreNotAnimations_ShowStillOrReportAnError()
    {
        var seen = string.Empty;
        var path = TemporaryFile(Convert.FromBase64String(PngImage));
        var image = new Image();
        await TestWindow.Show(image, async () =>
        {
            var loaded = 0;
            List<AnimationErrorKind> errors = [];
            AnimationBehavior.AddLoadedHandler(image, (_, _) => loaded++);
            AnimationBehavior.AddErrorHandler(image, (_, args) => errors.Add(args.Kind));
            await using var png = new MemoryStream(Convert.FromBase64String(PngImage));
            AnimationBehavior.SetSourceStream(image, png);
            var fromStream = await TestWindow.WaitUntil(() => loaded == 1 && image.Source is not null);
            AnimationBehavior.SetSourceStream(image, null);
            AnimationBehavior.SetSourceUri(image, new(path));
            var fromFile = await TestWindow.WaitUntil(() => loaded == Repeats && image.Source is not null);
            AnimationBehavior.SetSourceUri(image, null);
            await using var broken = new MemoryStream("GIF89a"u8.ToArray());
            AnimationBehavior.SetSourceStream(image, broken);
            _ = await TestWindow.WaitUntil(() => errors.Count == 1);
            seen = $"{fromStream} {fromFile} {string.Join(",", errors)}";
            AnimationBehavior.SetSourceStream(image, null);
        });

        File.Delete(path);
        await Assert.That(seen).IsEqualTo("True True Loading");
    }

    /// <summary>A file source plays in an image.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SourceUri_OfAFile_Plays()
    {
        var played = false;
        await using var animation = Animation(1);
        var path = TemporaryFile(animation.ToArray());
        var image = new Image();
        await TestWindow.Show(image, async () =>
        {
            var completed = 0;
            AnimationBehavior.AddAnimationCompletedHandler(image, (_, _) => completed++);
            AnimationBehavior.SetResourceLimits(image, ControlResourceLimits.Default);
            AnimationBehavior.SetSourceUri(image, new(path));
            played = await TestWindow.WaitUntil(() => completed == 1);
            AnimationBehavior.SetSourceUri(image, null);
        });

        await Assert.That(played).IsTrue();
    }

    /// <summary>A brush animator paints the frames of a stream or a file, and takes a new repeat behavior.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BrushAnimator_PlaysAStreamOrAFile()
    {
        var seen = string.Empty;
        await using var animation = Animation(1);
        var path = TemporaryFile(animation.ToArray());
        await using var stream = Animation(1);
        using var fromStream = await BrushAnimator.CreateAsync(stream, default);
        using var fromFile = await BrushAnimator.CreateAsync(new Uri(path), default);
        using var cached = await BrushAnimator.CreateAsync(new Uri(path), default, true);
        using var reported = await BrushAnimator.CreateAsync(new(path), default, new Progress<int>());
        var completed = 0;
        EventHandler<AnimationCompletedEventArgs> complete = (_, args) => completed += ReferenceEquals(args.Source, fromStream.Brush) ? 1 : 0;
        var started = 0;
        EventHandler<AnimationStartedEventArgs> start = (_, _) => started++;
        fromStream.AnimationCompleted += complete;
        fromStream.AnimationStarted += start;
        fromStream.Play();
        _ = await TestWindow.WaitUntil(() => completed == 1);
        fromStream.RepeatBehavior = new(Repeats);
        var repeats = fromStream.RepeatBehavior == new RepeatBehavior(Repeats);
        fromStream.AnimationCompleted -= complete;
        fromStream.AnimationStarted -= start;
        seen = $"{fromStream.Brush.ImageSource is not null} {started} {completed} {repeats} {fromFile.FrameCount}";
        await using var closed = new MemoryStream();
        await closed.DisposeAsync();
        var refused = false;
        try
        {
            _ = await BrushAnimator.CreateAsync(closed, default);
        }
        catch (ArgumentException)
        {
            refused = true;
        }

        seen += $" {refused}";

        await Assert.That(seen).IsEqualTo("True 1 1 True 2 True");
    }

    /// <summary>Makes a two frame animation.</summary>
    /// <param name="plays">How often the file says it plays; zero means forever.</param>
    /// <returns>The stream of the animation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static MemoryStream Animation(byte plays) =>
        new GifDrawingBuilder("..")
            .Application("NETSCAPE2.0", 1, plays, 0)
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("34")
            .ToStream();

    /// <summary>Writes a file of its own.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string TemporaryFile(byte[] content)
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        File.WriteAllBytes(path, content);
        return path;
    }
}
