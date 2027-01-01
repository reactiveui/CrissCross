// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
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

/// <summary>Plays an animated GIF in WPF by drawing each frame into a shared bitmap.</summary>
/// <seealso cref="System.Windows.DependencyObject" />
/// <seealso cref="System.IDisposable" />
[System.Diagnostics.DebuggerDisplay("Animator: {CurrentFrameIndex}")]
public sealed partial class Animator : DependencyObject, IAnimator
{
    /// <summary>The BGRA bytes per pixel.</summary>
    private const int BgraBytesPerPixel = 4;

    /// <summary>The bitmap DPI used for decoded GIF frames.</summary>
    private const int BitmapDpi = 96;

    /// <summary>The one-based Green channel offset in BGRA pixels.</summary>
    private const int BgraGreenOffset = 1;

    /// <summary>The one-based Red channel offset in BGRA pixels.</summary>
    private const int BgraRedOffset = 2;

    /// <summary>The one-based Alpha channel offset in BGRA pixels.</summary>
    private const int BgraAlphaOffset = 3;

    /// <summary>The byte padding required for BitReader lookahead.</summary>
    private const int BitReaderLookaheadPaddingBytes = 4;

    /// <summary>The bitmap stride alignment in bits.</summary>
    private const int BitmapStrideAlignmentBits = 32;

    /// <summary>The bitmap stride alignment mask.</summary>
    private const int BitmapStrideAlignmentMask = 31;

    /// <summary>The writable bitmap that displays the current frame.</summary>
    private readonly WriteableBitmap _bitmap;

    /// <summary>The decoded palette indexes for each frame when caching is enabled.</summary>
    private readonly byte[][]? _cachedFrameBytes;

    /// <summary>Controls whether playback uses cached indexes or decodes each frame on demand.</summary>
    private readonly bool _cacheFrameDataInMemory;

    /// <summary>The reusable buffer for compressed GIF frame data.</summary>
    private readonly byte[] _indexStreamBuffer;

    /// <summary>Indicates whether disposing the animator closes the source stream.</summary>
    private readonly bool _isSourceStreamOwner;

    /// <summary>The background task that fills the frame cache, or null if caching is disabled.</summary>
    private readonly Task? _loadFramesDataTask;

    /// <summary>The parsed GIF header, frame locations, and playback metadata.</summary>
    private readonly GifDataStream _metadata;

    /// <summary>The color lookup table and optional transparency index for each frame.</summary>
    private readonly Dictionary<int, GifPalette> _palettes;

    /// <summary>A copy of the bitmap used when a frame asks to restore the previous image.</summary>
    private readonly byte[] _previousBackBuffer;

    /// <summary>The seekable stream that holds the original GIF bytes for decoding.</summary>
    private readonly Stream _sourceStream;

    /// <summary>The URI used to open the GIF, or null if the caller supplied its stream.</summary>
    private readonly Uri? _sourceUri;

    /// <summary>The number of bytes between consecutive bitmap rows.</summary>
    private readonly int _stride;

    /// <summary>One bitmap row, filled again for each row drawn so that playing a frame makes no array.</summary>
    private readonly byte[] _lineBuffer;

    /// <summary>One transparent bitmap row, which is never written to.</summary>
    private readonly byte[] _clearBuffer;

    /// <summary>Tracks frame delays, the pause state, and when the repeat limit is reached.</summary>
    private readonly TimingManager _timingManager;

    /// <summary>Canceled when the animator is disposed, which stops loading frames.</summary>
    private readonly CancellationTokenSource _lifetime = new();

    /// <summary>What the animator plays for.</summary>
    private readonly AnimatorHost _host;

    /// <summary>The values that change while the instance is in use.</summary>
    private AnimatorState _state;

    /// <summary>The palette indexes of the frame being drawn, when frames are not cached. It grows to the largest frame.</summary>
    private byte[] _frameIndexBuffer = [];

    /// <summary>Prevents disposal from running more than once.</summary>
    private int _disposed;

    /// <summary>Prevents playback from reporting errors that occur during cleanup.</summary>
    private volatile bool _disposing;

    /// <summary>Initializes a new instance of the <see cref="Animator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream that contains the GIF.</param>
    /// <param name="sourceUri">The URI used to open the stream. Pass null if the caller owns the stream.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">How often to play. Use the default setting to follow the GIF's repeat count.</param>
    /// <param name="cacheFrameDataInMemory">True to decode and keep every frame's palette indexes before playback. False to decode on demand.</param>
    /// <param name="limits">The limits on this animation.</param>
    /// <param name="host">What the animator plays for.</param>
    internal Animator(
        Stream sourceStream,
        Uri? sourceUri,
        in GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits,
        AnimatorHost host)
    {
        _host = host;
        _sourceStream = sourceStream;
        _sourceUri = sourceUri;
        _isSourceStreamOwner = sourceUri is not null; // stream opened from URI, should close it
        _metadata = metadata;
        var desc = metadata.Header.LogicalScreenDescriptor;

        // The sizes come from the file, so they are checked before anything is allocated from them.
        var maxPixels = limits.MaximumAnimationPixels;
        GifLimits.EnsurePixels(desc!.Width, desc.Height, maxPixels);
        var frames = metadata.Frames!;
        for (var index = 0; index < frames.Count; index++)
        {
            var frame = frames[index];
            GifLimits.EnsurePixels(frame.Descriptor!.Width, frame.Descriptor.Height, maxPixels);
        }

        _palettes = CreatePalettes(metadata);
        _bitmap = CreateBitmap(metadata);
        _stride = checked(
            BgraBytesPerPixel
            * (((desc.Width * BitmapStrideAlignmentBits) + BitmapStrideAlignmentMask) / BitmapStrideAlignmentBits));
        _previousBackBuffer = new byte[checked(desc.Height * _stride)];
        _lineBuffer = new byte[_stride];
        _clearBuffer = new byte[_stride];
        _indexStreamBuffer = CreateIndexStreamBuffer(metadata, _sourceStream);
        _timingManager = CreateTimingManager(metadata, repeatBehavior);

        _cacheFrameDataInMemory = CachesFramesFor(cacheFrameDataInMemory, metadata.Frames, limits.MaximumFrameCacheBytes);

        if (!_cacheFrameDataInMemory)
        {
            return;
        }

        _cachedFrameBytes = new byte[_metadata.Frames!.Count][];
        var cancellationToken = _lifetime.Token;
        _loadFramesDataTask = Task.Run(() => LoadFrames(cancellationToken), cancellationToken);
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
        get => _state.CurrentFrameIndex;
        private set
        {
            _state = _state with { CurrentFrameIndex = value };
            OnCurrentFrameChanged();
        }
    }

    /// <summary>Gets the number of frames stored in the GIF, without counting playback repeats.</summary>
    public int FrameCount => _metadata.Frames!.Count;

    /// <summary>Gets a value indicating whether playback has started and reached its repeat limit.</summary>
    public bool IsComplete => _state.IsStarted && _timingManager.IsComplete;

    /// <summary>Gets a value indicating whether the playback timer is paused.</summary>
    public bool IsPaused => _timingManager.IsPaused;

    /// <summary>Gets the bitmap that displays the latest rendered frame.</summary>
    internal BitmapSource Bitmap => _bitmap;

    /// <summary>Gets what events report as their sender.</summary>
    private object Sender => _host.Owner ?? this;

    /// <summary>Stops playback and closes the GIF stream if the animator opened it.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Release();

    /// <summary>Pauses the playback timer without changing the current frame index.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pause() => _timingManager.Pause();

    /// <summary>Starts or resumes playback without waiting for it to finish.</summary>
    /// <remarks>When a completed run plays again, it resets the timing. Listen to <see cref="Error"/> for rendering failures.</remarks>
    public void Play() => _ = PlayAsync();

    /// <summary>Returns playback to the first frame. If playback is stopped, it redraws the first frame without restarting.</summary>
    public void Rewind() => _ = RewindAsync();

    /// <summary>Describes where the animator reads its GIF.</summary>
    /// <returns>The GIF label followed by its URI, or by the stream's description when no URI is available.</returns>
    public override string ToString()
    {
        var s = _sourceUri?.ToString() ?? _sourceStream.ToString();
        return $"GIF: {s}";
    }

    /// <summary>Opens a GIF by URI and passes its stream and metadata to an animator factory.</summary>
    /// <typeparam name="TAnimator">The animator type that the factory creates.</typeparam>
    /// <param name="sourceUri">The file, application resource, or web URI to open.</param>
    /// <param name="progress">The optional download progress receiver. A report of -1 means the download size is unknown.</param>
    /// <param name="create">The factory that receives the open stream and parsed metadata.</param>
    /// <param name="limits">The limits on the download.</param>
    /// <returns>A task that supplies the new animator. The stream stays open after a successful call.</returns>
    /// <remarks>If reading or construction fails, this method closes the stream.</remarks>
    internal static async Task<TAnimator> CreateAsyncCore<TAnimator>(
        Uri sourceUri,
        IProgress<int>? progress,
        Func<Stream, GifDataStream, TAnimator> create,
        ControlResourceLimits limits)
        where TAnimator : class, IAnimator
    {
        var stream = await UriLoader.GetStreamFromUriAsync(sourceUri, progress, limits);
        var created = false;
        try
        {
            // ReSharper disable once AccessToDisposedClosure
            var animator = await CreateAsyncCore(stream, metadata => create(stream, metadata));
            created = true;
            return animator;
        }
        finally
        {
            // The animator owns the stream once it exists.
            if (!created)
            {
                await stream.DisposeAsync().ConfigureAwait(false);
            }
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
        where TAnimator : class, IAnimator
    {
        if (!sourceStream.CanSeek)
        {
            throw new ArgumentException("The stream is not seekable");
        }

        _ = sourceStream.Seek(0, SeekOrigin.Begin);
        var metadata = await GifDataStream.ReadAsync(sourceStream);
        return create(metadata);
    }

    /// <summary>Decides whether the decoded frames are kept in memory.</summary>
    /// <param name="requested">Whether the caller asked for them to be kept.</param>
    /// <param name="frames">The frames of the image.</param>
    /// <param name="maximumBytes">The most memory the kept frames may use.</param>
    /// <returns>True when they were asked for and fit.</returns>
    internal static bool CachesFramesFor(bool requested, IEnumerable<GifFrame> frames, long maximumBytes) =>
        requested
        && GifLimits.FitsCache(frames, static frame => new(frame.Descriptor!.Width, frame.Descriptor.Height), maximumBytes);

    /// <summary>Runs a load, reporting a failure that follows a cancellation as a cancellation.</summary>
    /// <param name="load">The load.</param>
    /// <param name="cancellationToken">The token that disposing the animator cancels.</param>
    /// <returns>A task that ends as the load does, except that a canceled load never faults.</returns>
    /// <exception cref="OperationCanceledException">The token is canceled while the load runs.</exception>
    internal static async Task LoadUnlessCanceledAsync(Func<CancellationToken, Task> load, CancellationToken cancellationToken)
    {
        try
        {
            await load(cancellationToken);
        }
        catch (Exception exception) when (cancellationToken.IsCancellationRequested && exception is not OperationCanceledException)
        {
            // Disposing closes the stream under a read. A canceled task is never reported as an unobserved exception.
            throw new OperationCanceledException(exception.Message, exception, cancellationToken);
        }
    }

    /// <summary>Updates playback timing and rewinds only when the effective repeat behavior changes.</summary>
    internal void OnRepeatBehaviorChanged()
    {
        var newValue = _host.Repeat();
        var newActualValue = GetActualRepeatBehavior(_metadata, newValue);
        if (_timingManager.RepeatBehavior == newActualValue)
        {
            return;
        }

        _timingManager.RepeatBehavior = newActualValue;
        Rewind();
    }

    /// <summary>Draws and pauses on the first frame. Rendering failures raise <see cref="Error"/>.</summary>
    /// <returns>A task that completes after the first-frame attempt.</returns>
    internal async Task ShowFirstFrameAsync()
    {
        try
        {
            if (_loadFramesDataTask is not null)
            {
                await _loadFramesDataTask;
            }

            await RenderFrameAsync(0, CancellationToken.None);
            CurrentFrameIndex = 0;
            _timingManager.Pause();
        }
        catch (OperationCanceledException)
        {
            // The animator was disposed while its frames were loading, so there is nothing left to draw.
        }
        catch (Exception ex)
        {
            OnError(ex, AnimationErrorKind.Rendering);
        }
    }

    /// <summary>Reports that the animation has reached its repeat limit.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnAnimationCompleted() =>
        AnimationCompleted?.Invoke(Sender, new AnimationCompletedEventArgs(_host.Source()));

    /// <summary>Reports that a new playback run has started.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnAnimationStarted() =>
        AnimationStarted?.Invoke(Sender, new AnimationStartedEventArgs(_host.Source()));

    /// <summary>Reports an assignment to the current frame index.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnCurrentFrameChanged() => CurrentFrameChanged?.Invoke(Sender, EventArgs.Empty);

    /// <summary>Reports an animation failure and identifies the affected target.</summary>
    /// <param name="ex">The exception that caused the failure.</param>
    /// <param name="kind">The stage at which the failure occurred.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void OnError(Exception ex, AnimationErrorKind kind) =>
        Error?.Invoke(Sender, new AnimationErrorEventArgs(_host.Source(), ex, kind));

    /// <summary>Cancels playback, removes the timer callback, and closes the source stream if owned.</summary>
    private void Release()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _disposing = true;
        _lifetime.Cancel();
        _lifetime.Dispose();
        _state.CancellationTokenSource?.Cancel();
        _state.CancellationTokenSource?.Dispose();
        if (_isSourceStreamOwner)
        {
            try
            {
                _sourceStream.Dispose();
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
        }
    }

    /// <summary>Starts a playback loop or resumes the timer for the existing loop.</summary>
    /// <returns>A task that waits for any run it starts. It completes after resuming an existing run.</returns>
    private async Task PlayAsync()
    {
        try
        {
            if (_timingManager.IsComplete)
            {
                _timingManager.Reset();
                _state = _state with { IsStarted = false };
            }

            if (!_state.IsStarted)
            {
                StopLastLoop();
                _state = _state with { CancellationTokenSource = new(), IsStarted = true };
                OnAnimationStarted();
                if (_timingManager.IsPaused)
                {
                    _timingManager.Resume();
                }

                await RunAsync(_state.CancellationTokenSource.Token);
            }
            else if (_timingManager.IsPaused)
            {
                _timingManager.Resume();
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            // ignore errors that might occur during Dispose
            if (!_disposing)
            {
                OnError(ex, AnimationErrorKind.Rendering);
            }
        }
    }

    /// <summary>Cancels the last playback loop, which a rewind while paused leaves waiting, so only one loop plays.</summary>
    private void StopLastLoop()
    {
        _state.CancellationTokenSource?.Cancel();
        _state.CancellationTokenSource?.Dispose();
    }

    /// <summary>Resets the frame index and timer. It redraws the first frame if playback was stopped.</summary>
    /// <returns>A task that completes once the reset and any first-frame draw finish.</returns>
    private async Task RewindAsync()
    {
        CurrentFrameIndex = 0;
        var isStopped = _timingManager.IsPaused || _timingManager.IsComplete;
        _timingManager.Reset();
        if (!isStopped)
        {
            return;
        }

        _timingManager.Pause();
        _state = _state with { IsStarted = false };
        try
        {
            await RenderFrameAsync(0, CancellationToken.None);
        }
        catch (Exception ex)
        {
            OnError(ex, AnimationErrorKind.Rendering);
        }
    }
}
