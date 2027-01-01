// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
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

/// <summary>Plays an animated GIF by drawing each frame into a shared bitmap.</summary>
/// <remarks>Create and use an animator on the thread of the window that shows it. Frames are decoded on other threads.</remarks>
/// <seealso cref="IAnimator" />
[DebuggerDisplay("Animator: {CurrentFrameIndex}")]
public sealed class Animator : IAnimator
{
    /// <summary>The bitmap that displays the current frame.</summary>
    private readonly WriteableBitmap _bitmap;

    /// <summary>Indicates whether disposing the animator closes the source stream.</summary>
    private readonly bool _isSourceStreamOwner;

    /// <summary>The parsed GIF header, frame locations, and playback metadata.</summary>
    private readonly GifDataStream _metadata;

    /// <summary>Draws the frames in memory.</summary>
    private readonly GifFrameRenderer _renderer;

    /// <summary>The seekable stream that holds the original GIF bytes for decoding.</summary>
    private readonly Stream _sourceStream;

    /// <summary>The URI used to open the GIF, or null if the caller supplied its stream.</summary>
    private readonly Uri? _sourceUri;

    /// <summary>Tracks frame delays, the pause state, and when the repeat limit is reached.</summary>
    private readonly TimingManager _timing;

    /// <summary>Stops the decoding of cached frames, or null if frames are not cached.</summary>
    private readonly CancellationTokenSource? _lifetime;

    /// <summary>What the animator plays for.</summary>
    private readonly AnimatorHost _host;

    /// <summary>Draws the pending frame. Made once, so that playing a frame makes no closure.</summary>
    private readonly Func<GifRect> _renderPendingFrame;

    /// <summary>The values that change.</summary>
    private AnimatorState _state = new() { LastRender = Task.CompletedTask };

    /// <summary>Initializes a new instance of the <see cref="Animator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream that contains the GIF.</param>
    /// <param name="sourceUri">The URI used to open the stream. Pass null if the caller owns the stream.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">How often to play. Use the default setting to follow the GIF's repeat count.</param>
    /// <param name="cacheFrameDataInMemory">True to decode and keep every frame before playback. False to decode on demand.</param>
    /// <param name="limits">The most pixels and the most cached frame bytes to accept.</param>
    /// <param name="host">What the animator plays for.</param>
    /// <exception cref="InvalidDataException">The image or one of its frames has more pixels than the limit.</exception>
    internal Animator(
        Stream sourceStream,
        Uri? sourceUri,
        in GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits,
        in AnimatorHost host)
    {
        _host = host;
        _sourceStream = sourceStream;
        _sourceUri = sourceUri;
        _isSourceStreamOwner = sourceUri is not null;
        _metadata = metadata;
        _renderer = new(metadata, sourceStream, cacheFrameDataInMemory, limits);
        _renderPendingFrame = () => _renderer.Render(_state.PendingFrame);
        _bitmap = new(_renderer.Width, _renderer.Height);
        _timing = new(TimingManager.GetDelays(metadata.Frames!), GetRepeat(metadata, repeatBehavior));
        if (!cacheFrameDataInMemory)
        {
            return;
        }

        _lifetime = new();
        var cancellationToken = _lifetime.Token;
        var lastRender = Task.Run(() => _renderer.CacheFrames(cancellationToken), cancellationToken);
        _state = _state with { LastRender = lastRender };
    }

    /// <summary>Occurs when playback reaches the configured repeat limit.</summary>
    public event EventHandler<AnimationCompletedEventArgs>? AnimationCompleted;

    /// <summary>Occurs when a new playback run starts, but not when a paused run resumes.</summary>
    public event EventHandler<AnimationStartedEventArgs>? AnimationStarted;

    /// <summary>Occurs when playback assigns a frame index, including when it returns to the first frame.</summary>
    public event EventHandler? CurrentFrameChanged;

    /// <summary>Occurs when the animator reports a failure.</summary>
    public event EventHandler<AnimationErrorEventArgs>? Error;

    /// <summary>Gets the index of the current frame.</summary>
    /// <value>A zero-based index in the GIF's frame list.</value>
    public int CurrentFrameIndex
    {
        get => field;
        private set
        {
            field = value;
            OnCurrentFrameChanged();
        }
    }

    /// <summary>Gets the number of frames stored in the GIF, without counting playback repeats.</summary>
    public int FrameCount => _metadata.Frames!.Count;

    /// <summary>Gets a value indicating whether playback has started and reached its repeat limit.</summary>
    public bool IsComplete => _state.IsStarted && _timing.IsComplete;

    /// <summary>Gets a value indicating whether the playback timer is paused.</summary>
    public bool IsPaused => _timing.IsPaused;

    /// <summary>Gets the bitmap that displays the latest rendered frame.</summary>
    internal BitmapSource Bitmap => _bitmap;

    /// <summary>Gets the animation target reported as the source of playback events.</summary>
    private object AnimationSource => _host.Source();

    /// <summary>Gets the object named as the sender of the events.</summary>
    private object Sender => _host.Owner ?? this;

    /// <summary>Stops playback and closes the GIF stream if the animator opened it.</summary>
    public void Dispose()
    {
        if (_state.IsDisposed)
        {
            return;
        }

        _state = _state with { IsDisposed = true };
        _lifetime?.Cancel();
        _lifetime?.Dispose();
        _state.Playback?.Cancel();
        _state.Playback?.Dispose();
        if (!_isSourceStreamOwner)
        {
            return;
        }

        _ = CloseSourceStreamAsync();
    }

    /// <summary>Pauses the playback timer without changing the current frame index.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pause() => _timing.Pause();

    /// <summary>Starts or resumes playback without waiting for it to finish.</summary>
    /// <remarks>When a completed run plays again, it starts with the first frame. Listen to <see cref="Error"/> for rendering failures.</remarks>
    public void Play() => _ = PlayAsync();

    /// <summary>Returns playback to the first frame. If playback is stopped, it redraws the first frame without restarting.</summary>
    public void Rewind() => _ = RewindAsync();

    /// <summary>Describes where the animator reads its GIF.</summary>
    /// <returns>The GIF label followed by its URI, or by the stream's description when no URI is available.</returns>
    public override string ToString() => $"GIF: {_sourceUri?.ToString() ?? _sourceStream.ToString()}";

    /// <summary>Opens a GIF by URI and passes its stream and metadata to an animator factory.</summary>
    /// <typeparam name="TAnimator">The animator type that the factory creates.</typeparam>
    /// <param name="sourceUri">The file, application, or web URI to open.</param>
    /// <param name="progress">The optional download progress receiver. A report of -1 means the download size is unknown.</param>
    /// <param name="limits">The largest download and the largest download cache.</param>
    /// <param name="create">The factory that receives the open stream and parsed metadata.</param>
    /// <returns>A task that supplies the new animator. The stream stays open after a successful call.</returns>
    /// <remarks>If reading or construction fails, this method closes the stream.</remarks>
    internal static async Task<TAnimator> CreateAsyncCore<TAnimator>(
        Uri sourceUri,
        IProgress<int>? progress,
        ControlResourceLimits limits,
        Func<Stream, GifDataStream, TAnimator> create)
        where TAnimator : class, IAnimator
    {
        var stream = await UriLoader.GetStreamFromUriAsync(sourceUri, progress, limits);
        try
        {
            return create(stream, await ReadMetadataAsync(stream));
        }
        catch
        {
            Close(stream);
            throw;
        }
    }

    /// <summary>Reads GIF metadata from the start of a stream, then calls an animator factory.</summary>
    /// <typeparam name="TAnimator">The animator type that the factory creates.</typeparam>
    /// <param name="sourceStream">The GIF stream. It must support seeking and remains open after the call.</param>
    /// <param name="create">The factory that receives the parsed GIF metadata.</param>
    /// <returns>A task that supplies the animator made by the factory.</returns>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    internal static async Task<TAnimator> CreateAsyncCore<TAnimator>(
        Stream sourceStream,
        Func<GifDataStream, TAnimator> create)
        where TAnimator : class, IAnimator => create(await ReadMetadataAsync(sourceStream));

    /// <summary>Picks the playback limit for a repeat setting.</summary>
    /// <param name="metadata">The metadata that holds the GIF's own repeat count.</param>
    /// <param name="repeatBehavior">The requested setting, or the default to follow the GIF.</param>
    /// <returns>The playback limit.</returns>
    internal static GifRepeat GetRepeat(in GifDataStream metadata, RepeatBehavior repeatBehavior)
    {
        if (repeatBehavior == default)
        {
            return GifRepeat.FromGif(metadata);
        }

        if (repeatBehavior.HasCount)
        {
            return new(repeatBehavior.Count, null);
        }

        return repeatBehavior.HasDuration ? new(null, repeatBehavior.Duration) : default;
    }

    /// <summary>Updates playback timing and rewinds only when the effective repeat behavior changes.</summary>
    internal void OnRepeatBehaviorChanged()
    {
        var repeat = GetRepeat(_metadata, GetSpecifiedRepeatBehavior());
        if (_timing.Repeat == repeat)
        {
            return;
        }

        _timing.Repeat = repeat;
        Rewind();
    }

    /// <summary>Changes the playback speed from the next frame on.</summary>
    /// <param name="duration">The requested duration of one pass, or null to keep the GIF's own.</param>
    /// <param name="speedRatio">The speed multiplier, or null for normal speed.</param>
    internal void SetSpeed(TimeSpan? duration, double? speedRatio) =>
        _timing.DelayScale = TimingManager.GetDelayScale(_timing.PassDuration, duration, speedRatio);

    /// <summary>Draws and pauses on the first frame. Rendering failures raise <see cref="Error"/>.</summary>
    /// <returns>A task that completes after the first-frame attempt.</returns>
    internal async Task ShowFirstFrameAsync()
    {
        CurrentFrameIndex = 0;
        _timing.Pause();
        try
        {
            await RenderAsync(0, CancellationToken.None);
        }
        catch (Exception ex)
        {
            ReportRenderingError(ex);
        }
    }

    /// <summary>Reads the playback repeat setting from the animation target.</summary>
    /// <returns>The requested repeat behavior. The default lets the GIF choose.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal RepeatBehavior GetSpecifiedRepeatBehavior() => _host.Repeat();

    /// <summary>Reports that the animation has reached its repeat limit.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnAnimationCompleted() => AnimationCompleted?.Invoke(Sender, new(AnimationSource));

    /// <summary>Reports that a new playback run has started.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnAnimationStarted() => AnimationStarted?.Invoke(Sender, new(AnimationSource));

    /// <summary>Reports an assignment to the current frame index.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnCurrentFrameChanged() => CurrentFrameChanged?.Invoke(Sender, EventArgs.Empty);

    /// <summary>Reports an animation failure and identifies the affected target.</summary>
    /// <param name="ex">The exception that caused the failure.</param>
    /// <param name="kind">The stage at which the failure occurred.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnError(Exception ex, AnimationErrorKind kind) => Error?.Invoke(Sender, new(AnimationSource, ex, kind));

    /// <summary>Closes a stream that was only read. It has nothing to flush, so closing it does not block.</summary>
    /// <param name="stream">The stream.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Close(Stream stream) => stream.Dispose();

    /// <summary>Reads the metadata from the start of a GIF stream.</summary>
    /// <param name="stream">The stream to read. It must support seeking.</param>
    /// <returns>A task that supplies the metadata.</returns>
    /// <exception cref="ArgumentException">The stream does not support seeking.</exception>
    private static Task<GifDataStream> ReadMetadataAsync(Stream stream)
    {
        if (!stream.CanSeek)
        {
            throw new ArgumentException("The stream is not seekable", nameof(stream));
        }

        _ = stream.Seek(0, SeekOrigin.Begin);
        return GifDataStream.ReadAsync(stream);
    }

    /// <summary>Starts a playback run or resumes the timer of the existing run.</summary>
    /// <returns>A task that waits for any run it starts. It completes after resuming an existing run.</returns>
    private async Task PlayAsync()
    {
        if (_state.IsDisposed)
        {
            return;
        }

        if (_timing.IsComplete)
        {
            _timing.Reset();
            _state = _state with { IsStarted = false };
            CurrentFrameIndex = 0;
        }

        _timing.Resume();
        var isRunning = _state.IsStarted;
        _state = _state with { IsStarted = true };
        if (isRunning)
        {
            return;
        }

        OnAnimationStarted();
        await RunAsync();
    }

    /// <summary>Resets the frame index and timer. It redraws the first frame if playback was stopped.</summary>
    /// <returns>A task that completes once the first frame is drawn, or once the new run ends.</returns>
    private async Task RewindAsync()
    {
        if (_state.IsDisposed)
        {
            return;
        }

        var isPlaying = _state.IsStarted && !_timing.IsPaused && !_timing.IsComplete;
        StopPlayback();
        _timing.Reset();
        if (isPlaying)
        {
            CurrentFrameIndex = 0;
            await RunAsync();
            return;
        }

        _state = _state with { IsStarted = false };
        await ShowFirstFrameAsync();
    }

    /// <summary>Asks the playback loop to stop.</summary>
    private void StopPlayback()
    {
        _state.Playback?.Cancel();
        _state = _state with { Playback = null };
    }

    /// <summary>Replaces the playback loop and reports the errors of the new one.</summary>
    /// <returns>A task that completes when playback ends or is stopped.</returns>
    private async Task RunAsync()
    {
        StopPlayback();
        using var playback = new CancellationTokenSource();
        _state = _state with { Playback = playback };
        try
        {
            await PlayFramesAsync(playback.Token);
        }
        catch (OperationCanceledException) when (playback.IsCancellationRequested) { }
        catch (Exception ex)
        {
            _state = _state with { IsStarted = false };
            ReportRenderingError(ex);
        }

        if (_state.Playback != playback)
        {
            return;
        }

        _state = _state with { Playback = null };
    }

    /// <summary>Draws each frame while its timer runs. It waits for both operations before advancing.</summary>
    /// <param name="cancellationToken">A token that stops the playback loop.</param>
    /// <returns>A task that completes when the timer reaches its repeat limit.</returns>
    /// <exception cref="OperationCanceledException">The playback token is canceled.</exception>
    private async Task PlayFramesAsync(CancellationToken cancellationToken)
    {
        // The timer says whether another frame follows.
        var isPlaying = true;
        while (isPlaying)
        {
            var timing = _timing.NextAsync(cancellationToken);
            await Task.WhenAll(timing, RenderAsync(CurrentFrameIndex, cancellationToken));
            cancellationToken.ThrowIfCancellationRequested();
            isPlaying = await timing;
            if (isPlaying)
            {
                CurrentFrameIndex = (CurrentFrameIndex + 1) % FrameCount;
            }
        }

        OnAnimationCompleted();
    }

    /// <summary>Draws a frame after the drawing steps that were requested before it.</summary>
    /// <param name="frameIndex">The zero-based number of the frame.</param>
    /// <param name="cancellationToken">Cancels a step that has not begun.</param>
    /// <returns>A task that completes when the bitmap shows the frame.</returns>
    private Task RenderAsync(int frameIndex, CancellationToken cancellationToken)
    {
        var render = RenderAfterAsync(_state.LastRender, frameIndex, cancellationToken);
        _state = _state with { LastRender = render };
        return render;
    }

    /// <summary>Waits for the previous drawing step and draws a frame.</summary>
    /// <param name="previous">The previous step. Its failure was reported to its own caller.</param>
    /// <param name="frameIndex">The zero-based number of the frame.</param>
    /// <param name="cancellationToken">Cancels the step before it begins.</param>
    /// <returns>A task that completes when the bitmap shows the frame.</returns>
    private async Task RenderAfterAsync(Task previous, int frameIndex, CancellationToken cancellationToken)
    {
        await previous.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing | ConfigureAwaitOptions.ContinueOnCapturedContext);
        cancellationToken.ThrowIfCancellationRequested();
        if (_state.IsDisposed)
        {
            return;
        }

        // Steps run one at a time, so no other step changes the pending frame until this one has drawn it.
        _state = _state with { PendingFrame = frameIndex };
        var changed = await Task.Run(_renderPendingFrame, CancellationToken.None);
        if (changed.IsEmpty || _state.IsDisposed)
        {
            return;
        }

        var offset = changed.Y * _renderer.Stride;
        _renderer.Pixels.CopyTo(offset, _bitmap.PixelBuffer, (uint)offset, changed.Height * _renderer.Stride);
        _bitmap.Invalidate();
    }

    /// <summary>Closes the source stream after the last drawing step has finished with it.</summary>
    /// <returns>A task that completes when the stream is closed.</returns>
    private async Task CloseSourceStreamAsync()
    {
        await _state.LastRender.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        await _sourceStream.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>Raises <see cref="Error"/> unless the animator was disposed, which can interrupt drawing.</summary>
    /// <param name="exception">The exception that caused the failure.</param>
    private void ReportRenderingError(Exception exception)
    {
        if (_state.IsDisposed)
        {
            return;
        }

        OnError(exception, AnimationErrorKind.Rendering);
    }
}
