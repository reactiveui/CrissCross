// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A stream whose reads can be held, and whose closing can be made to fail.</summary>
/// <param name="content">The bytes of the stream.</param>
internal sealed class GatedStream(byte[] content) : MemoryStream(content)
{
    /// <summary>Completes when held reads may go on.</summary>
    private TaskCompletionSource? _gate;

    /// <summary>Whether the next close throws.</summary>
    private bool _failClose;

    /// <inheritdoc/>
    public override bool CanSeek => Seekable;

    /// <summary>Gets or sets a value indicating whether the stream says it can seek.</summary>
    internal bool Seekable { get; set; } = true;

    /// <summary>Gets a value indicating whether a close was made to fail.</summary>
    internal bool CloseFailed { get; private set; }

    /// <inheritdoc/>
    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        if (_gate is { } gate)
        {
            await gate.Task;
        }

        return Read(buffer, offset, count);
    }

    /// <inheritdoc/>
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_gate is { } gate)
        {
            await gate.Task;
        }

        return Read(buffer.Span);
    }

    /// <summary>Holds every read from now on.</summary>
    internal void Hold() => _gate = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Lets held reads go on.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Release() => _gate?.TrySetResult();

    /// <summary>Makes the next close throw.</summary>
    internal void FailNextClose() => _failClose = true;

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (_failClose)
        {
            _failClose = false;
            CloseFailed = true;
            throw new IOException("The stream did not close.");
        }

        base.Dispose(disposing);
    }
}
