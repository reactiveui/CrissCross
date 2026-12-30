// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
using Image = System.Windows.Controls.Image;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;
using Image = System.Windows.Controls.Image;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>AnimationBehavior</c> loads each kind of source into an image on screen.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>The frames of the animations that are loaded.</summary>
    private const int Frames = 2;

    /// <summary>The side of the window the image is shown in.</summary>
    private const int WindowSide = 40;

    /// <summary>The name of the file a source is written to.</summary>
    private const string FileName = "source.gif";

    /// <summary>The kind of source an image is given.</summary>
    public enum Source
    {
        /// <summary>A stream holding an animation.</summary>
        AnimationStream = 0,

        /// <summary>A stream holding a still picture.</summary>
        PictureStream = 1,

        /// <summary>A stream holding nothing that can be shown.</summary>
        BrokenStream = 2,

        /// <summary>A file holding an animation.</summary>
        AnimationFile = 3,

        /// <summary>A file holding a still picture.</summary>
        PictureFile = 4,

        /// <summary>A file holding text.</summary>
        TextFile = 5,

        /// <summary>A file that is not there.</summary>
        MissingFile = 6,

        /// <summary>A name resolved against the image's base address.</summary>
        NameWithBase = 7,

        /// <summary>A name with no base address to resolve it against.</summary>
        NameWithoutBase = 8,

        /// <summary>A web address serving an animation.</summary>
        AnimationWeb = 9,

        /// <summary>A web address serving a still picture.</summary>
        PictureWeb = 10,

        /// <summary>A web address serving text.</summary>
        TextWeb = 11,

        /// <summary>A file that is not any kind of picture.</summary>
        PlainTextFile = 12,
    }

    /// <summary>Verifies each kind of source is shown, animated or reported, and goes when the image leaves the screen.</summary>
    /// <param name="source">What the image is given.</param>
    /// <param name="autoStart">Whether playback starts by itself.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Source_IsLoadedShownAndDropped(
        [Matrix] Source source,
        [Matrix(false, true)] bool autoStart)
    {
        await Assert.That(await ReadAsync()).IsEqualTo(Expected(source));

        async Task<string> ReadAsync()
        {
            using var given = new Given(source);
            var image = new Image();
            using var events = new Heard(image);
            var window = new Window { Content = image, Width = WindowSide, Height = WindowSide };
            try
            {
                window.Show();
                AnimationBehavior.SetAutoStart(image, autoStart);
                given.GiveTo(image);
                if (!await UiWait.Within(events.Settled))
                {
                    return "nothing was reported";
                }

                var shown = Describe(image, events);
                AnimationBehavior.SetRepeatBehavior(image, new(1));
                window.Content = null;
                if (!await Heard.Unloaded(image))
                {
                    return "the image was not unloaded";
                }

                var dropped = image.Source is null && AnimationBehavior.GetAnimator(image) is null;
                return dropped ? shown : "kept after unloading";
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies an image that comes back to the screen loads its source again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_IsLoadedAgainWhenTheImageReturns()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            using var given = new Given(Source.AnimationStream);
            var image = new Image();
            var window = new Window { Content = image };
            try
            {
                using (var first = new Heard(image))
                {
                    window.Show();
                    given.GiveTo(image);
                    _ = await UiWait.Within(first.Settled);
                    window.Content = null;
                    _ = await Heard.Unloaded(image);
                }

                using var again = new Heard(image);
                window.Content = image;
                return await UiWait.Within(again.Settled) && AnimationBehavior.GetAnimator(image) is not null;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies an animation played once reports its start and its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Animation_ReportsItsStartAndEnd()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            using var given = new Given(Source.AnimationStream);
            var image = new Image();
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            AnimationBehavior.AddAnimationStartedHandler(image, (_, _) => started.TrySetResult());
            AnimationBehavior.AddAnimationCompletedHandler(image, (_, _) => completed.TrySetResult());
            AnimationBehavior.SetRepeatBehavior(image, new(1));
            var window = new Window { Content = image };
            try
            {
                window.Show();
                given.GiveTo(image);
                return await UiWait.Within(started.Task) && await UiWait.Within(completed.Task);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a source replaced while it loads leaves nothing of itself behind.</summary>
    /// <param name="source">What the image is first given.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Source.AnimationStream)]
    [Arguments(Source.AnimationWeb)]
    [Arguments(Source.AnimationFile)]
    public async Task Source_ReplacedWhileLoadingIsDiscarded(Source source)
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        async Task<bool> HoldsAsync()
        {
            using var given = new Given(source);
            using var next = new Given(Source.PictureStream);
            var image = new Image();
            var window = new Window { Content = image };
            try
            {
                window.Show();
                window.UpdateLayout();
                using var events = new Heard(image);
                given.GiveTo(image);
                if (source != Source.AnimationStream)
                {
                    AnimationBehavior.SetSourceUri(image, null!);
                }

                next.GiveTo(image);
                _ = await UiWait.Within(events.Settled);

                // The load that was replaced finishes later; a second one shows nothing of it arrived.
                using var last = new Heard(image);
                using var after = new Given(source);
                AnimationBehavior.SetSourceStream(image, null!);
                after.GiveTo(image);
                return await UiWait.Within(last.Settled) && last.Error is null;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a stream replaced while it is still being read never reaches the image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_StreamReplacedWhileItIsReadIsDiscarded()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            await using var gated = new GatedStream(TestAnimation.Create(Frames, 1).ToArray());
            using var next = new Given(Source.PictureStream);
            var image = new Image();
            var window = new Window { Content = image };
            try
            {
                window.Show();
                window.UpdateLayout();
                using var events = new Heard(image);
                gated.Hold();
                AnimationBehavior.SetSourceStream(image, gated);
                next.GiveTo(image);
                _ = await UiWait.Within(events.Settled);
                var picture = image.Source;
                gated.Release();
                await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                return picture is not null && ReferenceEquals(image.Source, picture) && AnimationBehavior.GetAnimator(image) is null;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a frame that cannot be drawn is reported on the image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_WithAFrameThatCannotBeDrawn_ReportsIt()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const byte TwoColorTable = 0x80;
            const int Colors = 2;
            const byte Missing = 3;
            const byte EndOfFile = 0x3B;
            var builder = new GifBuilder().Header(1, 1, TwoColorTable).ColorTable(Colors);
            _ = builder.Frame(GifFrameDisposalMethod.None, 0, [Missing]).Bytes(EndOfFile);
            await using var stream = builder.ToStream();
            var image = new Image();
            var reported = new TaskCompletionSource<AnimationErrorKind>(TaskCreationOptions.RunContinuationsAsynchronously);
            AnimationBehavior.AddErrorHandler(image, (_, args) => reported.TrySetResult(args.Kind));
            var window = new Window { Content = image };
            try
            {
                window.Show();
                AnimationBehavior.SetSourceStream(image, stream);
                return await UiWait.Within(reported.Task) && await reported.Task == AnimationErrorKind.Rendering;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a designer shows a still picture and starts no animation unless it is asked to.</summary>
    /// <param name="source">What the image is given.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Source.AnimationStream)]
    [Arguments(Source.PictureStream)]
    [Arguments(Source.BrokenStream)]
    [Arguments(Source.AnimationFile)]
    [Arguments(Source.MissingFile)]
    public async Task DesignMode_ShowsAStillPicture(Source source)
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        async Task<bool> HoldsAsync()
        {
            using var given = new Given(source);
            var image = new Image();
            DesignerProperties.SetIsInDesignMode(image, true);
            var window = new Window { Content = image };
            try
            {
                window.Show();
                window.UpdateLayout();
                given.GiveTo(image);
                var still = AnimationBehavior.GetAnimator(image) is null
                    && (image.Source is not null) == (source is not (Source.BrokenStream or Source.MissingFile))
                    && !AnimationBehavior.CheckDesignMode(image, null, null);
                using var events = new Heard(image);
                AnimationBehavior.SetAnimateInDesignMode(image, true);
                return still && (source == Source.BrokenStream || await UiWait.Within(events.Settled))
                    && AnimationBehavior.CheckDesignMode(image, null, null);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies the handler methods ignore an object that has no events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_IgnoreAnObjectWithoutEvents() =>
        await Assert.That(static () =>
        {
            var plain = new DependencyObject();
            AnimationCompletedEventHandler completed = static (_, _) => { };
            AnimationStartedEventHandler started = static (_, _) => { };
            DownloadProgressEventHandler downloaded = static (_, _) => { };
            AnimationErrorEventHandler failed = static (_, _) => { };
            RoutedEventHandler loaded = static (_, _) => { };
            AnimationBehavior.AddAnimationCompletedHandler(plain, completed);
            AnimationBehavior.AddAnimationStartedHandler(plain, started);
            AnimationBehavior.AddDownloadProgressHandler(plain, downloaded);
            AnimationBehavior.AddErrorHandler(plain, failed);
            AnimationBehavior.AddLoadedHandler(plain, loaded);
            AnimationBehavior.RemoveAnimationCompletedHandler(plain, completed);
            AnimationBehavior.RemoveAnimationStartedHandler(plain, started);
            AnimationBehavior.RemoveDownloadProgressHandler(plain, downloaded);
            AnimationBehavior.RemoveErrorHandler(plain, failed);
            AnimationBehavior.RemoveLoadedHandler(plain, loaded);
            plain.SetValue(AnimationBehavior.AnimateInDesignModeProperty, true);
            plain.SetValue(AnimationBehavior.SourceUriProperty, new Uri("https://example.com/a.gif"));
        }).ThrowsNothing();

    /// <summary>Verifies an animation that arrives for a request that has been replaced is not shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowLoadedAsync_ForAReplacedRequest_ShowsNothing()
    {
        await using var stream = TestAnimation.Create(Frames, 1);
        var image = new Image();
        var animator = await ImageAnimator.CreateAsync(stream, default, image, false, ControlResourceLimits.Default);
        await AnimationBehavior.ShowLoadedAsync(image, 1, animator);
        await Assert.That(AnimationBehavior.GetAnimator(image) is null).IsTrue();
    }

    /// <summary>Says what should be seen for a source.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The description.</returns>
    private static string Expected(Source source) => source switch
    {
        Source.AnimationStream or Source.AnimationFile or Source.NameWithBase or Source.AnimationWeb => "animation",
        Source.PictureStream or Source.PictureFile or Source.PictureWeb => "picture",
        _ => "error",
    };

    /// <summary>Says what an image shows once its load has been reported.</summary>
    /// <param name="image">The image.</param>
    /// <param name="events">What was reported.</param>
    /// <returns>The description.</returns>
    private static string Describe(Image image, Heard events)
    {
        if (events.Error is { } kind)
        {
            return kind == AnimationErrorKind.Loading && image.Source is null ? "error" : "an unexpected error";
        }

        return image.Source switch
        {
            null => "nothing",
            _ when AnimationBehavior.GetAnimator(image) is not null => "animation",
            _ => "picture",
        };
    }

    /// <summary>Listens for the report that ends a load.</summary>
    private sealed class Heard : IDisposable
    {
        /// <summary>Completes when a load is reported as done or failed.</summary>
        private readonly TaskCompletionSource _settled = new(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>The image listened to.</summary>
        private readonly Image _image;

        /// <summary>Hears a finished load.</summary>
        private readonly RoutedEventHandler _loaded;

        /// <summary>Hears a failed load.</summary>
        private readonly AnimationErrorEventHandler _failed;

        /// <summary>Initializes a new instance of the <see cref="Heard"/> class.</summary>
        /// <param name="image">The image to listen to.</param>
        internal Heard(Image image)
        {
            _image = image;
            _loaded = (_, _) => _settled.TrySetResult();
            _failed = (sender, args) =>
            {
                Error = args.Kind;
                _ = _settled.TrySetResult();
            };
            AnimationBehavior.AddLoadedHandler(image, _loaded);
            AnimationBehavior.AddErrorHandler(image, _failed);
        }

        /// <summary>Gets the task that completes when a load is reported.</summary>
        internal Task Settled => _settled.Task;

        /// <summary>Gets the kind of failure reported, or null.</summary>
        internal AnimationErrorKind? Error { get; private set; }

        /// <inheritdoc/>
        public void Dispose()
        {
            AnimationBehavior.RemoveLoadedHandler(_image, _loaded);
            AnimationBehavior.RemoveErrorHandler(_image, _failed);
        }

        /// <summary>Waits until an image taken off screen has been told so.</summary>
        /// <param name="image">The image.</param>
        /// <returns>True when it was told in time.</returns>
        internal static async Task<bool> Unloaded(Image image)
        {
            if (!image.IsLoaded)
            {
                return true;
            }

            TaskCompletionSource gone = new(TaskCreationOptions.RunContinuationsAsynchronously);
            image.Unloaded += (_, _) => gone.TrySetResult();
            return await UiWait.Within(gone.Task);
        }
    }

    /// <summary>One source, with whatever serves it.</summary>
    private sealed class Given : IDisposable
    {
        /// <summary>The stream, for a stream source.</summary>
        private readonly MemoryStream? _stream;

        /// <summary>The address, for an address source.</summary>
        private readonly Uri? _address;

        /// <summary>The base address, for a name that has one.</summary>
        private readonly Uri? _base;

        /// <summary>The server, for a web source.</summary>
        private readonly LoopbackServer? _server;

        /// <summary>The folder holding the files, for a file source.</summary>
        private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("crisscross-gif-");

        /// <summary>Initializes a new instance of the <see cref="Given"/> class.</summary>
        /// <param name="source">The kind of source to make.</param>
        internal Given(Source source)
        {
            var content = Content(source);
            var name = Path.Combine(_folder.FullName, FileName);
            if (source != Source.MissingFile)
            {
                File.WriteAllBytes(name, content);
            }

            switch (source)
            {
                case Source.AnimationStream or Source.PictureStream or Source.BrokenStream:
                    {
                        _stream = new(content);
                        break;
                    }

                case Source.AnimationWeb or Source.PictureWeb or Source.TextWeb:
                    {
                        _server = new(content, content.Length);

                        // Ports are used again, so each address is made one that no earlier run has cached.
                        _address = new($"{_server.Address}?id={Guid.NewGuid():N}");
                        break;
                    }

                case Source.NameWithBase:
                    {
                        _base = new(_folder.FullName + Path.DirectorySeparatorChar);
                        _address = new(FileName, UriKind.Relative);
                        break;
                    }

                case Source.NameWithoutBase:
                    {
                        _address = new(FileName, UriKind.Relative);
                        break;
                    }

                default:
                    {
                        _address = new(name);
                        break;
                    }
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            _server?.Dispose();
            _stream?.Dispose();
            try
            {
                _folder.Delete(true);
            }
            catch (IOException)
            {
                // A picture that is still shown can hold its file open; the system clears the folder later.
            }
        }

        /// <summary>Gives the source to an image.</summary>
        /// <param name="image">The image.</param>
        internal void GiveTo(Image image)
        {
            if (_stream is not null)
            {
                AnimationBehavior.SetSourceStream(image, _stream);
                return;
            }

            if (_base is not null)
            {
                image.SetValue(BaseUriHelper.BaseUriProperty, _base);
            }

            AnimationBehavior.SetSourceUri(image, _address!);
        }

        /// <summary>Makes the bytes a source holds.</summary>
        /// <param name="source">The kind of source.</param>
        /// <returns>The bytes.</returns>
        private static byte[] Content(Source source) => source switch
        {
            Source.PictureStream or Source.PictureFile or Source.PictureWeb => Picture(),
            Source.TextFile or Source.TextWeb or Source.BrokenStream => "GIF89a"u8.ToArray(),
            Source.PlainTextFile => "not a picture"u8.ToArray(),
            _ => TestAnimation.Create(Frames, 1).ToArray(),
        };

        /// <summary>Makes a still picture that is not an animation.</summary>
        /// <returns>The encoded picture.</returns>
        private static byte[] Picture()
        {
            PngBitmapEncoder encoder = new();
            const int Dpi = 96;
            const int PixelBytes = 4;
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(1, 1, Dpi, Dpi, PixelFormats.Bgra32, null, new byte[PixelBytes], PixelBytes)));
            using MemoryStream stream = new();
            encoder.Save(stream);
            return stream.ToArray();
        }
    }
}
