// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A memory stream whose asynchronous reads can be made to wait, as a slow source would.</summary>
internal sealed class HeldStream : MemoryStream
{
    /// <summary>Finishes with a fault when the stream is closed.</summary>
    private readonly TaskCompletionSource<int> _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Whether reads wait.</summary>
    private volatile bool _held;

    /// <summary>Whether a waiting read ends when its token is canceled.</summary>
    private bool _heedsToken;

    /// <summary>Initializes a new instance of the <see cref="HeldStream"/> class.</summary>
    /// <param name="bytes">The content.</param>
    internal HeldStream(byte[] bytes)
        : base(bytes)
    {
    }

    /// <inheritdoc/>
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        _held ? Wait(cancellationToken) : base.ReadAsync(buffer, offset, count, cancellationToken);

    /// <inheritdoc/>
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
        _held ? new(Wait(cancellationToken)) : base.ReadAsync(buffer, cancellationToken);

    /// <summary>Makes later asynchronous reads wait until the stream is closed or, if asked, their token is canceled.</summary>
    /// <param name="heedsToken">Whether canceling a read's token ends it.</param>
    internal void Hold(bool heedsToken)
    {
        _heedsToken = heedsToken;
        _held = true;
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        _ = _closed.TrySetException(new ObjectDisposedException(nameof(HeldStream)));
        base.Dispose(disposing);
    }

    /// <summary>Waits as a read from a source that sends nothing.</summary>
    /// <param name="cancellationToken">The read's token.</param>
    /// <returns>A task that never supplies bytes.</returns>
    private Task<int> Wait(CancellationToken cancellationToken) =>
        _heedsToken ? _closed.Task.WaitAsync(cancellationToken) : _closed.Task;
}
