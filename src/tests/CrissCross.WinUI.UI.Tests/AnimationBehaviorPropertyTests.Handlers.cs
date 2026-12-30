// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Image = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the animation handlers hear.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>The longest run of changes.</summary>
    private const int Changes = 12;

    /// <summary>A handler hears its own event once for each time it was added and not removed, and no other event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_HearTheirEventWhileAdded()
    {
        var kinds = Kinds().Length;
        await Assert.That(() => Gen.Select(Gen.Int[0, kinds - 1], Gen.Bool, Drawn.Of).Array[0, Changes].Sample(
                static changes =>
                {
                    var image = new Image();
                    var kinds = Kinds();
                    var added = new int[kinds.Length];
                    foreach (var (kind, add) in changes)
                    {
                        kinds[kind].Change(image, add);
                        added[kind] = add ? added[kind] + 1 : Math.Max(0, added[kind] - 1);
                    }

                    foreach (var kind in kinds)
                    {
                        AnimationBehavior.Raise(image, kind.Event(image));
                    }

                    return Array.ConvertAll(kinds, static kind => kind.Heard()).AsSpan().SequenceEqual(added);
                },
                iter: 25,
                threads: 1)).ThrowsNothing();
    }

    /// <summary>Makes one handler of each kind of event, with what adds it, removes it, raises its event and counts what it heard.</summary>
    /// <returns>The kinds.</returns>
    private static Kind[] Kinds()
    {
        var loads = 0;
        var starts = 0;
        var completions = 0;
        var errors = 0;
        var reports = 0;
        AnimationLoadedEventHandler loaded = (_, _) => loads++;
        AnimationStartedEventHandler started = (_, _) => starts++;
        AnimationCompletedEventHandler completed = (_, _) => completions++;
        AnimationErrorEventHandler error = (_, _) => errors++;
        DownloadProgressEventHandler progress = (_, _) => reports++;
        return
        [
            new(
                image => AnimationBehavior.AddLoadedHandler(image, loaded),
                image => AnimationBehavior.RemoveLoadedHandler(image, loaded),
                static image => new AnimationLoadedEventArgs(image),
                () => loads),
            new(
                image => AnimationBehavior.AddAnimationStartedHandler(image, started),
                image => AnimationBehavior.RemoveAnimationStartedHandler(image, started),
                static image => new AnimationStartedEventArgs(image),
                () => starts),
            new(
                image => AnimationBehavior.AddAnimationCompletedHandler(image, completed),
                image => AnimationBehavior.RemoveAnimationCompletedHandler(image, completed),
                static image => new AnimationCompletedEventArgs(image),
                () => completions),
            new(
                image => AnimationBehavior.AddErrorHandler(image, error),
                image => AnimationBehavior.RemoveErrorHandler(image, error),
                static image => new AnimationErrorEventArgs(image, new InvalidOperationException(), AnimationErrorKind.Loading),
                () => errors),
            new(
                image => AnimationBehavior.AddDownloadProgressHandler(image, progress),
                image => AnimationBehavior.RemoveDownloadProgressHandler(image, progress),
                static image => new DownloadProgressEventArgs(image, 1),
                () => reports),
        ];
    }

    /// <summary>One kind of event.</summary>
    /// <param name="Add">Adds its handler.</param>
    /// <param name="Remove">Removes its handler.</param>
    /// <param name="Event">Makes its event.</param>
    /// <param name="Heard">Counts what the handler heard.</param>
    private sealed record Kind(Action<Image> Add, Action<Image> Remove, Func<Image, IAnimationEventArgs> Event, Func<int> Heard)
    {
        /// <summary>Adds or removes the handler.</summary>
        /// <param name="image">The image.</param>
        /// <param name="add">Whether to add it.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Change(Image image, bool add) => (add ? Add : Remove)(image);
    }
}
