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

/// <summary>Provides a WPF image brush that shows each frame of an animated GIF.</summary>
/// <seealso cref="Animator" />
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class BrushAnimator : DependencyObject, IAnimator
{
    /// <summary>The engine that decodes and times the frames.</summary>
    private Animator _animator = null!;

    /// <summary>The values that change while the instance is in use.</summary>
    private BrushAnimatorState _state;

    /// <summary>Initializes a new instance of the <see cref="BrushAnimator"/> class.</summary>
    /// <param name="repeatBehavior">The repeat behavior.</param>
    private BrushAnimator(RepeatBehavior repeatBehavior) =>
        _state = new(repeatBehavior); // Stored directly: the engine already times playback with it.

    /// <summary>Gets or sets how often to play. A change to the effective repeat behavior rewinds playback.</summary>
    /// <value>A WPF repeat setting, or the default to follow the GIF's repeat count.</value>
    public RepeatBehavior RepeatBehavior
    {
        get => _state.RepeatBehavior;
        set
        {
            _state = _state with { RepeatBehavior = value };
            _animator.OnRepeatBehaviorChanged();
        }
    }

    /// <inheritdoc />
    public int CurrentFrameIndex => _animator.CurrentFrameIndex;

    /// <inheritdoc />
    public int FrameCount => _animator.FrameCount;

    /// <inheritdoc />
    public bool IsComplete => _animator.IsComplete;

    /// <inheritdoc />
    public bool IsPaused => _animator.IsPaused;

    /// <summary>Opens a GIF by URI and creates a brush that decodes frames on demand.</summary>
    /// <param name="sourceUri">The file, WPF resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(Uri sourceUri, RepeatBehavior repeatBehavior) =>
        CreateAsync(sourceUri, repeatBehavior, false, null);

    /// <summary>Reads the brush animator's repeat setting.</summary>
    /// <summary>Creates a brush animator from a GIF URI. Disposing the animator closes its stream.</summary>
    /// <param name="sourceUri">The file, WPF resource, or web URI of the GIF.</param>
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
            (stream, metadata) =>
                Create(stream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory, limits),
            limits);
    }

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Pause() => _animator.Pause();

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Play() => _animator.Play();

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Rewind() => _animator.Rewind();

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => _animator.Dispose();

    /// <inheritdoc />
    public override string ToString() => _animator.ToString();

    /// <summary>Draws the first frame and pauses.</summary>
    /// <returns>A task that completes when the frame is drawn.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal Task ShowFirstFrameAsync() => _animator.ShowFirstFrameAsync();

    /// <summary>Makes a brush animator and the engine that plays for it.</summary>
    /// <param name="sourceStream">The stream.</param>
    /// <param name="sourceUri">The address the stream came from, when it did.</param>
    /// <param name="metadata">The parsed file.</param>
    /// <param name="repeatBehavior">The repeat behavior.</param>
    /// <param name="cacheFrameDataInMemory">Whether frames are decoded ahead.</param>
    /// <param name="limits">The sizes a file may ask for.</param>
    /// <returns>The animator.</returns>
    private static BrushAnimator Create(
        Stream sourceStream,
        Uri? sourceUri,
        in GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits)
    {
        BrushAnimator brush = new(repeatBehavior);
        AnimatorHost host = new(brush, () => brush.Brush, () => brush.RepeatBehavior);
        brush._animator = new(sourceStream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory, limits, host);
        brush.Brush.ImageSource = brush._animator.Bitmap;
        return brush;
    }
}
