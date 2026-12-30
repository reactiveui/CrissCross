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

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public sealed partial class BrushAnimator
{
    /// <inheritdoc />
    public event EventHandler<AnimationCompletedEventArgs>? AnimationCompleted
    {
        add => _animator.AnimationCompleted += value;
        remove => _animator.AnimationCompleted -= value;
    }

    /// <inheritdoc />
    public event EventHandler<AnimationStartedEventArgs>? AnimationStarted
    {
        add => _animator.AnimationStarted += value;
        remove => _animator.AnimationStarted -= value;
    }

    /// <inheritdoc />
    public event EventHandler? CurrentFrameChanged
    {
        add => _animator.CurrentFrameChanged += value;
        remove => _animator.CurrentFrameChanged -= value;
    }

    /// <inheritdoc />
    public event EventHandler<AnimationErrorEventArgs>? Error
    {
        add => _animator.Error += value;
        remove => _animator.Error -= value;
    }

    /// <summary>Gets the brush that displays the animator's current bitmap.</summary>
    public ImageBrush Brush { get; } = new();

    /// <summary>Opens a GIF by URI, reports download progress, and creates a brush that decodes frames on demand.</summary>
    /// <param name="sourceUri">The file, WPF resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="progress">An optional receiver for download percentages. A report of -1 means the download size is unknown.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int>? progress) => CreateAsync(sourceUri, repeatBehavior, false, progress);

    /// <summary>Creates a brush animator from a GIF URI, with optional in-memory frame caching.</summary>
    /// <param name="sourceUri">The file, WPF resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory) => CreateAsync(sourceUri, repeatBehavior, cacheFrameDataInMemory, null);

    /// <summary>Creates a brush animator that decodes frames on demand from the caller's stream.</summary>
    /// <param name="sourceStream">A seekable GIF stream. Keep it open for the lifetime of the animator.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    /// <exception cref="ArgumentNullException">The source stream is null.</exception>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(Stream sourceStream, RepeatBehavior repeatBehavior) =>
        CreateAsync(sourceStream, repeatBehavior, false);

    /// <summary>Creates a brush animator with optional frame caching. The caller retains ownership of the stream.</summary>
    /// <param name="sourceStream">A seekable stream with a GIF at its start. Keep it open for the lifetime of the animator.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    /// <exception cref="ArgumentNullException">The source stream is null.</exception>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    public static Task<BrushAnimator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory)
    {
        ArgumentExceptionHelper.ThrowIfNull(sourceStream);

        var limits = ControlResourceLimits.Default;
        return Animator.CreateAsyncCore(
            sourceStream,
            metadata => Create(sourceStream, null, metadata, repeatBehavior, cacheFrameDataInMemory, limits));
    }
}
