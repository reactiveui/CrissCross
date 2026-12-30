// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Provides an image brush that shows each frame of an animated GIF.</summary>
/// <remarks>Create and use an animator on the thread of the window that shows it. Frames are decoded on other threads.</remarks>
/// <seealso cref="IAnimator" />
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class BrushAnimator : IAnimator
{
    /// <summary>The animator that decodes and draws the frames.</summary>
    private Animator _animator = null!;

    /// <summary>Initializes a new instance of the <see cref="BrushAnimator"/> class.</summary>
    /// <param name="repeatBehavior">The repeat behavior passed to the initial playback timer.</param>
    private BrushAnimator(RepeatBehavior repeatBehavior) => _state = new() { RepeatBehavior = repeatBehavior };

    /// <inheritdoc/>
    public event EventHandler<AnimationCompletedEventArgs>? AnimationCompleted
    {
        add => _animator.AnimationCompleted += value;
        remove => _animator.AnimationCompleted -= value;
    }

    /// <inheritdoc/>
    public event EventHandler<AnimationStartedEventArgs>? AnimationStarted
    {
        add => _animator.AnimationStarted += value;
        remove => _animator.AnimationStarted -= value;
    }

    /// <inheritdoc/>
    public event EventHandler? CurrentFrameChanged
    {
        add => _animator.CurrentFrameChanged += value;
        remove => _animator.CurrentFrameChanged -= value;
    }

    /// <inheritdoc/>
    public event EventHandler<AnimationErrorEventArgs>? Error
    {
        add => _animator.Error += value;
        remove => _animator.Error -= value;
    }

    /// <inheritdoc/>
    public int CurrentFrameIndex => _animator.CurrentFrameIndex;

    /// <inheritdoc/>
    public int FrameCount => _animator.FrameCount;

    /// <inheritdoc/>
    public bool IsComplete => _animator.IsComplete;

    /// <inheritdoc/>
    public bool IsPaused => _animator.IsPaused;

    /// <summary>Creates a brush animator from a GIF URI. Disposing the animator closes its stream.</summary>
    /// <param name="sourceUri">The file, WinUI resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <param name="progress">An optional receiver for download percentages. A report of -1 means the download size is unknown.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        IProgress<int>? progress)
    {
        var limits = ControlResourceLimits.Default;
        return Animator.CreateAsyncCore(
            sourceUri,
            progress,
            limits,
            (stream, metadata) =>
                Attach(stream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory, limits));
    }

    /// <summary>Stops playback and closes the GIF stream if the animator opened it.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => _animator.Dispose();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pause() => _animator.Pause();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Play() => _animator.Play();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Rewind() => _animator.Rewind();

    /// <summary>Describes where the animator reads its GIF.</summary>
    /// <returns>The GIF label followed by its source.</returns>
    public override string ToString() => _animator.ToString();

    /// <summary>Creates a brush animator over an open stream.</summary>
    /// <param name="sourceStream">The stream that holds the GIF.</param>
    /// <param name="sourceUri">The URI that provided the stream, or null if the caller owns it.</param>
    /// <param name="metadata">The parsed GIF header and frame information.</param>
    /// <param name="repeatBehavior">The repeat behavior passed to the initial playback timer.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data in memory. False to decode each frame on demand.</param>
    /// <param name="limits">The most pixels and the most cached frame bytes to accept.</param>
    /// <returns>The brush animator.</returns>
    private static BrushAnimator Attach(
        Stream sourceStream,
        Uri? sourceUri,
        in GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits)
    {
        var brush = new BrushAnimator(repeatBehavior);
        AnimatorHost host = new(brush, () => brush.Brush, () => brush.RepeatBehavior);
        brush._animator = new(sourceStream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory, limits, host);
        brush.Brush.ImageSource = brush._animator.Bitmap;
        return brush;
    }
}
