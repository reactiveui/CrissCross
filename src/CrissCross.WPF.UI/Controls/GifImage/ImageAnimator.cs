// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Makes the animators that play on an image control.</summary>
internal static class ImageAnimator
{
    /// <summary>Loads an animator from an address.</summary>
    /// <param name="sourceUri">The address.</param>
    /// <param name="repeatBehavior">The repeat behavior.</param>
    /// <param name="progress">Receives the download progress.</param>
    /// <param name="image">The image the animation plays on.</param>
    /// <param name="cacheFrameDataInMemory">Whether frames are decoded ahead.</param>
    /// <param name="limits">The sizes a file may ask for.</param>
    /// <returns>The animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<Animator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int> progress,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits) =>
        Animator.CreateAsyncCore(
            sourceUri,
            progress,
            (stream, metadata) => Create(stream, sourceUri, metadata, repeatBehavior, image, cacheFrameDataInMemory, limits),
            limits);

    /// <summary>Loads an animator from a stream.</summary>
    /// <param name="sourceStream">The stream.</param>
    /// <param name="repeatBehavior">The repeat behavior.</param>
    /// <param name="image">The image the animation plays on.</param>
    /// <param name="cacheFrameDataInMemory">Whether frames are decoded ahead.</param>
    /// <param name="limits">The sizes a file may ask for.</param>
    /// <returns>The animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<Animator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits) =>
        Animator.CreateAsyncCore(
            sourceStream,
            metadata => Create(sourceStream, null, metadata, repeatBehavior, image, cacheFrameDataInMemory, limits));

    /// <summary>Makes an animator for an image.</summary>
    /// <param name="sourceStream">The stream.</param>
    /// <param name="sourceUri">The address the stream came from, when it did.</param>
    /// <param name="metadata">The parsed file.</param>
    /// <param name="repeatBehavior">The repeat behavior.</param>
    /// <param name="image">The image.</param>
    /// <param name="cacheFrameDataInMemory">Whether frames are decoded ahead.</param>
    /// <param name="limits">The sizes a file may ask for.</param>
    /// <returns>The animator.</returns>
    private static Animator Create(
        Stream sourceStream,
        Uri? sourceUri,
        in GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits)
    {
        var animator = new Animator(
            sourceStream,
            sourceUri,
            metadata,
            repeatBehavior,
            cacheFrameDataInMemory,
            limits,
            new(null, () => image, () => AnimationBehavior.GetRepeatBehavior(image)));
        animator.OnRepeatBehaviorChanged(); // in case the value has changed during creation
        return animator;
    }
}
