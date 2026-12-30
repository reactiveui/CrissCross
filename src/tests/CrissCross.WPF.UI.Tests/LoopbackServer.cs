// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Answers every request on this machine with one body, which may claim any length or none.</summary>
internal sealed class LoopbackServer : IDisposable
{
    /// <summary>The listener.</summary>
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    /// <summary>Stops the accept loop.</summary>
    private readonly CancellationTokenSource _stop = new();

    /// <summary>The body sent to every request.</summary>
    private readonly byte[] _body;

    /// <summary>The length the headers claim, or null to send no length and close instead.</summary>
    private readonly long? _claimedLength;

    /// <summary>Completes when a caller hangs up on a withheld body.</summary>
    private readonly TaskCompletionSource<bool> _hungUp = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>The number of requests answered.</summary>
    private int _requests;

    /// <summary>Initializes a new instance of the <see cref="LoopbackServer"/> class.</summary>
    /// <param name="body">The body to send.</param>
    /// <param name="claimedLength">The length to claim, or null to claim none.</param>
    internal LoopbackServer(byte[] body, long? claimedLength)
    {
        _body = body;
        _claimedLength = claimedLength;
        _listener.Start();
        Address = new($"http://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}/image");
        _ = ServeAsync();
    }

    /// <summary>Gets the address to request.</summary>
    internal Uri Address { get; }

    /// <summary>Gets the number of requests answered.</summary>
    internal int Requests => Volatile.Read(ref _requests);

    /// <summary>Gets a value indicating whether to send the headers alone and wait for the caller to hang up.</summary>
    internal bool WithholdsBody { get; init; }

    /// <summary>Gets a task that completes when a caller hangs up without waiting for a withheld body.</summary>
    internal Task HungUp => _hungUp.Task;

    /// <inheritdoc/>
    public void Dispose()
    {
        _stop.Cancel();
        _listener.Dispose();
        _stop.Dispose();
    }

    /// <summary>Answers requests until disposed.</summary>
    /// <returns>A task that completes when the server stops.</returns>
    private async Task ServeAsync()
    {
        var token = _stop.Token;
        try
        {
            while (!token.IsCancellationRequested)
            {
                using var client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                await AnswerAsync(client).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is SocketException or ObjectDisposedException or InvalidOperationException)
        {
            // The listener was stopped.
        }
    }

    /// <summary>Answers one request.</summary>
    /// <param name="client">The connection.</param>
    /// <returns>A task that completes when the body is sent or the caller hangs up.</returns>
    private async Task AnswerAsync(TcpClient client)
    {
        const int RequestSize = 4096;
        try
        {
            var stream = client.GetStream();
            _ = await stream.ReadAsync(new byte[RequestSize].AsMemory()).ConfigureAwait(false);
            _ = Interlocked.Increment(ref _requests);
            var length = _claimedLength is { } claimed ? $"Content-Length: {claimed}\r\n" : string.Empty;
            var head = Encoding.ASCII.GetBytes($"HTTP/1.1 200 OK\r\nConnection: close\r\n{length}\r\n");
            await stream.WriteAsync(head.AsMemory()).ConfigureAwait(false);
            if (WithholdsBody)
            {
                await AwaitHangUpAsync(stream).ConfigureAwait(false);
                return;
            }

            await stream.WriteAsync(_body.AsMemory()).ConfigureAwait(false);
        }
        catch (IOException)
        {
            // A caller that refuses the body hangs up part way.
        }
    }

    /// <summary>Reads from a caller that is owed a body until it closes or resets the connection.</summary>
    /// <param name="stream">The connection.</param>
    /// <returns>A task that completes when the caller hangs up or the server stops.</returns>
    private async Task AwaitHangUpAsync(NetworkStream stream)
    {
        try
        {
            _ = await stream.ReadAsync(new byte[1].AsMemory(), _stop.Token).ConfigureAwait(false);
            _ = _hungUp.TrySetResult(true);
        }
        catch (IOException)
        {
            _ = _hungUp.TrySetResult(true);
        }
        catch (OperationCanceledException)
        {
            // The server stopped while the caller was still waiting.
        }
    }
}
