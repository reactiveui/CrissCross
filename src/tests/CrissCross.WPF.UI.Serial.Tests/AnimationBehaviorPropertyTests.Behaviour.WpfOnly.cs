// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Media.Animation;
using CsCheck;
using Image = System.Windows.Controls.Image;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>AnimationBehavior</c> that need WPF.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies each handler hears its event until it is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_HearTheirEventsUntilRemoved() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Image(),
            Gen.Select(Gen.Int, Gen.Enum<AnimationErrorKind>(), Drawn.Of),
            static (image, input) =>
            {
                var (progress, kind) = input;
                List<RoutedEvent> heard = [];
                var failure = new InvalidOperationException();
                AnimationCompletedEventHandler completed = (_, args) => heard.Add(args.RoutedEvent);
                AnimationStartedEventHandler started = (_, args) => heard.Add(args.RoutedEvent);
                DownloadProgressEventHandler downloaded = (_, args) =>
                {
                    if (args.Progress == progress)
                    {
                        heard.Add(args.RoutedEvent);
                    }
                };
                AnimationErrorEventHandler failed = (_, args) =>
                {
                    if (args.Kind == kind && ReferenceEquals(args.Exception, failure))
                    {
                        heard.Add(args.RoutedEvent);
                    }
                };
                RoutedEventHandler loaded = (_, args) => heard.Add(args.RoutedEvent);
                AnimationBehavior.AddAnimationCompletedHandler(image, completed);
                AnimationBehavior.AddAnimationStartedHandler(image, started);
                AnimationBehavior.AddDownloadProgressHandler(image, downloaded);
                AnimationBehavior.AddErrorHandler(image, failed);
                AnimationBehavior.AddLoadedHandler(image, loaded);

                void Raise()
                {
                    image.RaiseEvent(new AnimationCompletedEventArgs(image));
                    image.RaiseEvent(new AnimationStartedEventArgs(image));
                    AnimationBehavior.OnDownloadProgress(image, progress);
                    AnimationBehavior.OnError(image, failure, kind);
                    image.RaiseEvent(new(AnimationBehavior.LoadedEvent, image));
                }

                Raise();
                AnimationBehavior.RemoveAnimationCompletedHandler(image, completed);
                AnimationBehavior.RemoveAnimationStartedHandler(image, started);
                AnimationBehavior.RemoveDownloadProgressHandler(image, downloaded);
                AnimationBehavior.RemoveErrorHandler(image, failed);
                AnimationBehavior.RemoveLoadedHandler(image, loaded);
                Raise();
                RoutedEvent[] expected =
                [
                    AnimationBehavior.AnimationCompletedEvent,
                    AnimationBehavior.AnimationStartedEvent,
                    AnimationBehavior.DownloadProgressEvent,
                    AnimationBehavior.ErrorEvent,
                    AnimationBehavior.LoadedEvent,
                ];
                return System.Runtime.InteropServices.CollectionsMarshal.AsSpan(heard).SequenceEqual(expected);
            })).IsTrue();

    /// <summary>Verifies the attached values are kept, and an image off screen does not start animating.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AttachedValues_AreKeptOffScreen() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Image(),
            Gen.Select(Gen.Bool, Gen.Int[1, 10], Drawn.Of),
            static (image, input) =>
            {
                var (flag, repeats) = input;
                using var stream = new MemoryStream();
                RepeatBehavior repeat = new(repeats);
                AnimationBehavior.SetRepeatBehavior(image, repeat);
                AnimationBehavior.SetCacheFramesInMemory(image, flag);
                AnimationBehavior.SetAnimateInDesignMode(image, flag);
                AnimationBehavior.SetSourceStream(image, stream);
                image.RaiseEvent(new(FrameworkElement.LoadedEvent));
                image.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                var kept = AnimationBehavior.GetRepeatBehavior(image) == repeat
                    && AnimationBehavior.GetCacheFramesInMemory(image) == flag
                    && ReferenceEquals(AnimationBehavior.GetSourceStream(image), stream)
                    && AnimationBehavior.GetAnimator(image) is null
                    && image.Source is null;
                AnimationBehavior.SetSourceStream(image, null!);
                return kept && AnimationBehavior.GetSourceStream(image) is null;
            })).IsTrue();

    /// <summary>Verifies a source that cannot be decoded is reported as a loading error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SourceStream_ThatIsBroken_ReportsALoadingError()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var image = new System.Windows.Controls.Image();
            var reported = new TaskCompletionSource<AnimationErrorKind>(TaskCreationOptions.RunContinuationsAsynchronously);
            AnimationBehavior.AddErrorHandler(image, (_, args) => reported.TrySetResult(args.Kind));
            var window = new System.Windows.Window { Content = image };
            await using var broken = new MemoryStream("GIF89a"u8.ToArray());
            try
            {
                window.Show();
                AnimationBehavior.SetSourceStream(image, broken);
                return await UiWait.Within(reported.Task) && await reported.Task == AnimationErrorKind.Loading;
            }
            finally
            {
                AnimationBehavior.SetSourceStream(image, null!);
                window.Close();
            }
        }
    }

    /// <summary>Verifies an address set in code or as markup sets it is kept, read back and cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetSourceUri_SetsThePropertyMarkupSets() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Image(),
            Gen.Int[0, int.MaxValue],
            static (image, number) =>
            {
                var address = new Uri($"https://example.com/{number}.gif");
                AnimationBehavior.SetSourceUri(image, address);
                var fromCode = ReferenceEquals(image.GetValue(AnimationBehavior.SourceUriProperty), address);
                AnimationBehavior.SetSourceUri(image, null!);
                var cleared = AnimationBehavior.GetSourceUri(image) is null;
                image.SetValue(AnimationBehavior.SourceUriProperty, address);
                var fromMarkup = ReferenceEquals(AnimationBehavior.GetSourceUri(image), address);
                image.ClearValue(AnimationBehavior.SourceUriProperty);
                return fromCode && cleared && fromMarkup;
            })).IsTrue();
}
